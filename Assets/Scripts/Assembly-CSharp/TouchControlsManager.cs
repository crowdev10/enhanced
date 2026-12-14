using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Unified multi-touch controller for Granny 2: Enhanced (Virtual Joystick, Touch Look, Crouch, Pause, and Sleep Skip).
/// Can be placed manually in Scene.unity (via Tools -> G2E Restoration -> Create Touch Controls UI in Scene)
/// so you can freely position/resize GameObjects and swap sprites. Runtime HUD generation is disabled in Android player builds.
/// </summary>
public class TouchControlsManager : MonoBehaviour
{
	public static TouchControlsManager Instance { get; private set; }
	public static Vector2 MoveInput { get; private set; }
	public static Vector2 LookDelta { get; private set; }

#if UNITY_ANDROID && !UNITY_EDITOR
	private const bool IsAndroidPlayerBuild = true;
#else
	private const bool IsAndroidPlayerBuild = false;
#endif

	[Header("Manual UI References (Optional - drag or edit in Scene)")]
	public Canvas touchCanvas;
	public GameObject controlsRoot;
	public VirtualTouchJoystick joystick;
	public FixedJoystick fixedJoystick;
	public Button crouchButton;
	public Image crouchIconImage;
	public Button pauseButton;
	public Button sleepSkipButton;

	[Header("Custom Icons")]
	public Sprite standSprite;
	public Sprite crouchSprite;
	public Sprite pauseSprite;
	public Sprite joystickBgSprite;
	public Sprite joystickKnobSprite;

	private bool lastCrouchState;
	private bool hasAppliedCrouchIcon;
	private bool endingControlsHidden;
	private CrouchHolder cachedCrouch;
	private Paused cachedPaused;
	private Days cachedDays;
	private PlayerStatus cachedStatus;

	private int lookFingerId = -1;
	private Vector2 lastMousePos;
	private bool mouseLooking;

	private static Sprite fallbackCircleSprite;

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}
		Instance = this;
	}

	private void Start()
	{
		InitializeForCurrentScene(SceneManager.GetActiveScene());
	}

	private void InitializeForCurrentScene(Scene scene)
	{
		endingControlsHidden = false;
		MoveInput = Vector2.zero;
		LookDelta = Vector2.zero;
		lookFingerId = -1;
		mouseLooking = false;

		cachedCrouch = null;
		cachedPaused = null;
		cachedDays = null;
		cachedStatus = null;

		if (scene.name != "Scene") return;

		LoadDefaultSprites();

		if (touchCanvas == null)
		{
			BuildTouchHUD(transform);
		}
		else
		{
			WireManualButtons();
			if (!IsAndroidPlayerBuild)
				ApplyIconsIfUnset();
		}
	}

	private void Update()
	{
		if (touchCanvas == null)
		{
			LookDelta = Vector2.zero;
			MoveInput = Vector2.zero;
			return;
		}

		if (cachedCrouch == null) cachedCrouch = FindFirstObjectByType<CrouchHolder>();
		if (cachedPaused == null) cachedPaused = FindFirstObjectByType<Paused>();
		if (cachedDays == null) cachedDays = FindFirstObjectByType<Days>();
		if (cachedStatus == null) cachedStatus = FindFirstObjectByType<PlayerStatus>();

		bool inBedWakeAnim = cachedDays != null
			&& cachedDays.PlayerBedAnim != null
			&& cachedDays.PlayerBedAnim.transform.parent.gameObject.activeSelf;

		bool hidingUnderBed = cachedStatus != null
			&& (cachedStatus.InBed1
				|| cachedStatus.InBed2
				|| cachedStatus.InBed3
				|| cachedStatus.InBed4
				|| cachedStatus.InBed5);

		bool hideControls = endingControlsHidden
			|| (cachedStatus != null && cachedStatus.TimerStopped)
			|| Paused.IsPaused
			|| inBedWakeAnim
			|| hidingUnderBed
			|| (cachedStatus != null && (cachedStatus.IsJumpscared || cachedStatus.Killed));

		if (!hideControls && fixedJoystick != null)
			MoveInput = fixedJoystick.Direction;

		if (controlsRoot != null && controlsRoot.activeSelf == hideControls)
		{
			controlsRoot.SetActive(!hideControls);
		}

		if (sleepSkipButton != null)
		{
			bool showSkip = !endingControlsHidden && (cachedStatus == null || !cachedStatus.TimerStopped)
				&& inBedWakeAnim && !hidingUnderBed && !Paused.IsPaused && Time.timeScale < 5f;
			if (sleepSkipButton.gameObject.activeSelf != showSkip)
				sleepSkipButton.gameObject.SetActive(showSkip);
		}

		UpdateCrouchIcon();

		if (hideControls)
		{
			MoveInput = Vector2.zero;
			LookDelta = Vector2.zero;
			lookFingerId = -1;
			mouseLooking = false;
			if (fixedJoystick != null) fixedJoystick.OnPointerUp(null);
			if (joystick != null) joystick.ResetHandle();
			return;
		}

		UpdateTouchLook();
	}

	private void UpdateTouchLook()
	{
		Vector2 delta = Vector2.zero;

		if (Input.touchCount > 0)
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch t = Input.GetTouch(i);
				if (t.phase == TouchPhase.Began && lookFingerId == -1)
				{
					if (!IsPointerOverUI(t.fingerId) && t.position.x >= Screen.width * 0.35f)
					{
						lookFingerId = t.fingerId;
					}
				}
				else if (t.fingerId == lookFingerId)
				{
					if (t.phase == TouchPhase.Moved)
					{
						delta = t.deltaPosition * 0.18f;
					}
					else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
					{
						lookFingerId = -1;
					}
				}
			}
		}
		else if (Application.isEditor)
		{
			if (Input.GetMouseButtonDown(0) && !IsPointerOverUI(-1) && Input.mousePosition.x >= Screen.width * 0.35f)
			{
				mouseLooking = true;
				lastMousePos = Input.mousePosition;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				mouseLooking = false;
			}
			if (mouseLooking && Input.GetMouseButton(0))
			{
				Vector2 cur = Input.mousePosition;
				delta = (cur - lastMousePos) * 0.18f;
				lastMousePos = cur;
			}
		}

		LookDelta = delta;
	}

	private static bool IsPointerOverUI(int fingerId)
	{
		if (EventSystem.current == null) return false;
		return fingerId >= 0
			? EventSystem.current.IsPointerOverGameObject(fingerId)
			: EventSystem.current.IsPointerOverGameObject();
	}

	public static void SetMoveInput(Vector2 value)
	{
		MoveInput = value;
	}

	public void HideForEnding()
	{
		endingControlsHidden = true;
		MoveInput = Vector2.zero;
		LookDelta = Vector2.zero;
		if (controlsRoot != null) controlsRoot.SetActive(false);
		else if (touchCanvas != null) touchCanvas.gameObject.SetActive(false);
		if (sleepSkipButton != null) sleepSkipButton.gameObject.SetActive(false);
		if (fixedJoystick != null) fixedJoystick.OnPointerUp(null);
		if (joystick != null) joystick.ResetHandle();
		lookFingerId = -1;
		mouseLooking = false;
	}

	public void LoadDefaultSprites()
	{
		if (standSprite == null) standSprite = Resources.Load<Sprite>("TouchIcons/Standpls");
		if (crouchSprite == null) crouchSprite = Resources.Load<Sprite>("TouchIcons/Lazy");
		if (pauseSprite == null) pauseSprite = Resources.Load<Sprite>("TouchIcons/SettingsIconG2");
		if (joystickBgSprite == null) joystickBgSprite = Resources.Load<Sprite>("TouchIcons/joystick_bg");
		if (joystickKnobSprite == null) joystickKnobSprite = Resources.Load<Sprite>("TouchIcons/SmokingBigBoss");
#if UNITY_EDITOR
		if (standSprite == null) standSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mobile/Standpls.png");
		if (crouchSprite == null) crouchSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mobile/Lazy.png");
		if (pauseSprite == null) pauseSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mobile/SettingsIconG2.png");
		if (joystickBgSprite == null) joystickBgSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mobile/joystick_bg.png");
		if (joystickKnobSprite == null) joystickKnobSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Mobile/SmokingBigBoss.png");
#endif
	}

	private void WireManualButtons()
	{
		if (joystick != null)
		{
			joystick.EnsureRaycastSetup();
		}
		if (crouchButton != null)
		{
			crouchButton.onClick.RemoveListener(OnCrouchClicked);
			crouchButton.onClick.AddListener(OnCrouchClicked);
		}
		if (pauseButton != null)
		{
			pauseButton.onClick.RemoveListener(OnPauseClicked);
			pauseButton.onClick.AddListener(OnPauseClicked);
		}
		if (sleepSkipButton != null)
		{
			sleepSkipButton.onClick.RemoveListener(OnSleepSkipClicked);
			sleepSkipButton.onClick.AddListener(OnSleepSkipClicked);
		}
	}

	private void ApplyIconsIfUnset()
	{
		if (crouchIconImage != null && crouchSprite != null && standSprite != null)
		{
			lastCrouchState = cachedCrouch != null && cachedCrouch.IsCrouched;
			crouchIconImage.sprite = GetCrouchIconSprite(lastCrouchState);
		}
		if (pauseButton != null && pauseSprite != null)
		{
			var img = pauseButton.GetComponent<Image>();
			if (img != null && img.sprite == null) img.sprite = pauseSprite;
		}
	}

	private void UpdateCrouchIcon()
	{
		if (crouchIconImage == null || cachedCrouch == null || standSprite == null || crouchSprite == null)
			return;

		bool isCrouched = cachedCrouch.IsCrouched;
		if (!hasAppliedCrouchIcon || isCrouched != lastCrouchState || crouchIconImage.sprite == null)
		{
			lastCrouchState = isCrouched;
			hasAppliedCrouchIcon = true;
			crouchIconImage.sprite = GetCrouchIconSprite(isCrouched);
		}
	}

	private Sprite GetCrouchIconSprite(bool isCrouched)
	{
		return IsAndroidPlayerBuild
			? (isCrouched ? crouchSprite : standSprite)
			: (isCrouched ? standSprite : crouchSprite);
	}

	private void OnCrouchClicked()
	{
		if (cachedCrouch != null) cachedCrouch.ToggleCrouch();
	}

	private void OnPauseClicked()
	{
		if (cachedPaused == null) return;
		if (!Paused.IsPaused) cachedPaused.PauseGame();
		else cachedPaused.ResumeGame();
	}

	private void OnSleepSkipClicked()
	{
		if (cachedDays != null) cachedDays.SkipBedWait();
	}

	public void BuildTouchHUD(Transform canvasParent)
	{
		if (IsAndroidPlayerBuild)
		{
			Debug.LogWarning("TouchControlsManager: automatic touch UI generation is disabled in Android builds; configure the controls in the scene.", this);
			return;
		}

		LoadDefaultSprites();

		var canvasGO = new GameObject("TouchControlsCanvas");
		if (canvasParent != null) canvasGO.transform.SetParent(canvasParent, false);
		touchCanvas = canvasGO.AddComponent<Canvas>();
		touchCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
		touchCanvas.sortingOrder = 50;

		var scaler = canvasGO.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 0.5f;

		canvasGO.AddComponent<GraphicRaycaster>();

		controlsRoot = new GameObject("ControlsRoot");
		var rootRect = controlsRoot.AddComponent<RectTransform>();
		rootRect.SetParent(canvasGO.transform, false);
		rootRect.anchorMin = Vector2.zero;
		rootRect.anchorMax = Vector2.one;
		rootRect.offsetMin = Vector2.zero;
		rootRect.offsetMax = Vector2.zero;

		CreateJoystick(controlsRoot.transform);
		CreateCrouchButton(controlsRoot.transform);
		CreatePauseButton(controlsRoot.transform);
		// Parent SleepSkipButton directly under TouchControlsCanvas so it stays visible while ControlsRoot is hidden in bed!
		CreateSleepSkipButton(canvasGO.transform);
	}

	private void CreateJoystick(Transform parent)
	{
		var bgGO = new GameObject("TouchJoystick");
		var bgRect = bgGO.AddComponent<RectTransform>();
		bgRect.SetParent(parent, false);
		bgRect.anchorMin = new Vector2(0f, 0f);
		bgRect.anchorMax = new Vector2(0f, 0f);
		bgRect.pivot = new Vector2(0.5f, 0.5f);
		bgRect.anchoredPosition = new Vector2(210f, 210f);
		bgRect.sizeDelta = new Vector2(250f, 250f);

		var bgImg = bgGO.AddComponent<Image>();
		bgImg.sprite = joystickBgSprite != null ? joystickBgSprite : GetFallbackCircleSprite();
		bgImg.preserveAspect = true;
		bgImg.color = new Color(1f, 1f, 1f, 0.45f);

		var knobGO = new GameObject("Knob");
		var knobRect = knobGO.AddComponent<RectTransform>();
		knobRect.SetParent(bgRect, false);
		knobRect.anchorMin = new Vector2(0.5f, 0.5f);
		knobRect.anchorMax = new Vector2(0.5f, 0.5f);
		knobRect.pivot = new Vector2(0.5f, 0.5f);
		knobRect.anchoredPosition = Vector2.zero;
		knobRect.sizeDelta = new Vector2(105f, 105f);

		var knobImg = knobGO.AddComponent<Image>();
		knobImg.sprite = joystickKnobSprite != null ? joystickKnobSprite : GetFallbackCircleSprite();
		knobImg.preserveAspect = true;
		knobImg.color = new Color(1f, 1f, 1f, 0.75f);
		knobImg.raycastTarget = false;

		joystick = bgGO.AddComponent<VirtualTouchJoystick>();
		joystick.Initialize(bgRect, knobRect, 95f);
	}

	private void CreateCrouchButton(Transform parent)
	{
		bool hasIcons = standSprite != null && crouchSprite != null;
		var btnGO = CreateCircleButton(parent, "CrouchTouchButton", new Vector2(1f, 0f), new Vector2(-150f, 160f), new Vector2(130f, 130f), hasIcons ? "" : "CROUCH", OnCrouchClicked);
		crouchButton = btnGO.GetComponent<Button>();
		var bgImg = btnGO.GetComponent<Image>();
		bgImg.sprite = joystickBgSprite != null ? joystickBgSprite : GetFallbackCircleSprite();
		bgImg.color = new Color(0.15f, 0.15f, 0.15f, 0.55f);

		if (hasIcons)
		{
			var iconGO = new GameObject("Icon");
			var iconRect = iconGO.AddComponent<RectTransform>();
			iconRect.SetParent(btnGO.transform, false);
			iconRect.anchorMin = new Vector2(0.15f, 0.15f);
			iconRect.anchorMax = new Vector2(0.85f, 0.85f);
			iconRect.offsetMin = Vector2.zero;
			iconRect.offsetMax = Vector2.zero;

			crouchIconImage = iconGO.AddComponent<Image>();
			crouchIconImage.preserveAspect = true;
			crouchIconImage.raycastTarget = false;
			crouchIconImage.color = Color.white;
			lastCrouchState = cachedCrouch != null && cachedCrouch.IsCrouched;
			crouchIconImage.sprite = GetCrouchIconSprite(lastCrouchState);
		}
	}

	private void CreatePauseButton(Transform parent)
	{
		bool hasPauseIcon = pauseSprite != null;
		var btnGO = CreateCircleButton(parent, "PauseTouchButton", new Vector2(1f, 1f), new Vector2(-95f, -95f), new Vector2(105f, 105f), hasPauseIcon ? "" : "||", OnPauseClicked);
		pauseButton = btnGO.GetComponent<Button>();
		var img = btnGO.GetComponent<Image>();
		if (hasPauseIcon)
		{
			img.sprite = pauseSprite;
			img.preserveAspect = true;
			img.color = Color.white;
		}
		else
		{
			img.color = new Color(0.15f, 0.15f, 0.15f, 0.55f);
		}
	}

	private void CreateSleepSkipButton(Transform parent)
	{
		var btnGO = CreateCircleButton(parent, "SleepSkipButton", new Vector2(0.5f, 0f), new Vector2(0f, 130f), new Vector2(220f, 80f), "SKIP", OnSleepSkipClicked);
		sleepSkipButton = btnGO.GetComponent<Button>();
		btnGO.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.7f);
		btnGO.SetActive(false);
	}

	private GameObject CreateCircleButton(Transform parent, string name, Vector2 anchor, Vector2 anchoredPos, Vector2 size, string labelText, Action onClick)
	{
		var go = new GameObject(name);
		var rect = go.AddComponent<RectTransform>();
		rect.SetParent(parent, false);
		rect.anchorMin = anchor;
		rect.anchorMax = anchor;
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = anchoredPos;
		rect.sizeDelta = size;

		var img = go.AddComponent<Image>();
		img.sprite = GetFallbackCircleSprite();
		img.color = new Color(0f, 0f, 0f, 0.5f);

		var btn = go.AddComponent<Button>();
		btn.targetGraphic = img;
		btn.onClick.AddListener(() => onClick?.Invoke());

		if (!string.IsNullOrEmpty(labelText))
		{
			var txtGO = new GameObject("Label");
			var txtRect = txtGO.AddComponent<RectTransform>();
			txtRect.SetParent(rect, false);
			txtRect.anchorMin = Vector2.zero;
			txtRect.anchorMax = Vector2.one;
			txtRect.offsetMin = Vector2.zero;
			txtRect.offsetMax = Vector2.zero;

			var txt = txtGO.AddComponent<Text>();
			txt.text = labelText;
			txt.alignment = TextAnchor.MiddleCenter;
			txt.fontSize = 24;
			txt.fontStyle = FontStyle.Bold;
			txt.color = Color.white;
			txt.raycastTarget = false;
			txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		}

		return go;
	}

	private static Sprite GetFallbackCircleSprite()
	{
		if (fallbackCircleSprite != null) return fallbackCircleSprite;
		const int size = 64;
		var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
		float center = (size - 1) * 0.5f;
		float radius = size * 0.5f - 1f;
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
				float alpha = Mathf.Clamp01(radius - dist + 1f);
				tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
			}
		}
		tex.Apply();
		fallbackCircleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
		return fallbackCircleSprite;
	}

	public static void BindClick(GameObject target, Action onPressed)
	{
		if (target == null || onPressed == null) return;
		EnsureRaycastableGraphic(target);
		var trigger = target.GetComponent<EventTrigger>() ?? target.AddComponent<EventTrigger>();
		var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
		entry.callback.AddListener(_ => onPressed());
		trigger.triggers.Add(entry);
	}

	public static void BindHold(GameObject target, Action<bool> onHoldChanged)
	{
		if (target == null || onHoldChanged == null) return;
		EnsureRaycastableGraphic(target);
		var trigger = target.GetComponent<EventTrigger>() ?? target.AddComponent<EventTrigger>();

		var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
		down.callback.AddListener(_ => onHoldChanged(true));
		trigger.triggers.Add(down);

		var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
		up.callback.AddListener(_ => onHoldChanged(false));
		trigger.triggers.Add(up);

		var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
		exit.callback.AddListener(_ => onHoldChanged(false));
		trigger.triggers.Add(exit);
	}

	private static void EnsureRaycastableGraphic(GameObject target)
	{
		var graphic = target.GetComponent<Graphic>();
		if (graphic != null)
		{
			graphic.raycastTarget = true;
			return;
		}
		foreach (var childGraphic in target.GetComponentsInChildren<Graphic>(true))
		{
			childGraphic.raycastTarget = true;
		}
	}
}

public class VirtualTouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
	[SerializeField] private RectTransform background;
	[SerializeField] private RectTransform knob;
	[SerializeField] private float handleRange = 95f;
	[SerializeField] private float deadZone = 0.08f;
	[SerializeField] private float smoothSpeed = 14f;

	private Vector2 targetInput;
	private Vector2 currentInput;

	public void Initialize(RectTransform bg, RectTransform handle, float range)
	{
		background = bg;
		knob = handle;
		handleRange = range;
	}

	public void ResetHandle()
	{
		targetInput = Vector2.zero;
		currentInput = Vector2.zero;
		if (knob != null) knob.anchoredPosition = Vector2.zero;
	}

	public void EnsureRaycastSetup()
	{
		if (background != null)
		{
			var bgImg = background.GetComponent<Graphic>();
			if (bgImg != null) bgImg.raycastTarget = true;
		}
		if (knob != null)
		{
			var knobImg = knob.GetComponent<Graphic>();
			if (knobImg != null) knobImg.raycastTarget = false;
		}
	}

	private void Update()
	{
		float speed = smoothSpeed > 0.01f ? smoothSpeed : 14f;
		float range = handleRange > 1f ? handleRange : 95f;
		float dt = Time.unscaledDeltaTime > 0f ? Time.unscaledDeltaTime : Time.deltaTime;
		float t = dt > 0f ? 1f - Mathf.Exp(-speed * dt) : 1f;

		currentInput = Vector2.Lerp(currentInput, targetInput, t);
		if (currentInput.sqrMagnitude < 0.0001f && targetInput == Vector2.zero)
			currentInput = Vector2.zero;

		if (knob != null)
			knob.anchoredPosition = Vector2.Lerp(knob.anchoredPosition, targetInput * range, t);

		TouchControlsManager.SetMoveInput(currentInput);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		OnDrag(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (background == null || knob == null) return;
		Vector2 localPoint;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out localPoint))
			return;

		float range = handleRange > 1f ? handleRange : 95f;
		Vector2 normalized = Vector2.ClampMagnitude(localPoint / range, 1f);
		if (normalized.magnitude < deadZone)
			normalized = Vector2.zero;

		targetInput = normalized;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		targetInput = Vector2.zero;
	}
}
