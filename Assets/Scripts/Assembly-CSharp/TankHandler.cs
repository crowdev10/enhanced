using UnityEngine;
using UnityEngine.UI;

public partial class TankHandler : MonoBehaviour
{
	public bool Boat;
	public bool Helicopter;
	public bool FilledUp;
	public float AmountIn;
	public float SpeedFill;
	public bool OpenedTank;
	public float GasFill;
	public bool FillingTank;
	[Header("Action")]
	public Animation TankLockAnimated;
	public AudioSource FillingGasSound;
	public GameObject UIForTask;
	public Image FillMeter;
	public EscapeRouteChecks ERC;
}
