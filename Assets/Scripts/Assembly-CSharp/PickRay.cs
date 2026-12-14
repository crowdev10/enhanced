using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class PickRay : MonoBehaviour
{
	[Header("General")]
	public GameObject Button;
	public GameObject Ring;
	public GameObject Drop1;
	public GameObject Player;
	[Header("Raycasting & Drop")]
	public float RaycastDis;
	public float RaycastCheckItemDis;
	public bool CanDropDis;
	public float DropForceItem;
	public Transform DropP;
	[Header("Systems")]
	public PlayerStatus PlayerStatus;
	public WindowJumping WJ;
	public Escapes Escapes;
	[Header("Taser")]
	public GameObject ShootT;
	public Transform PosShootTaser;
	public GameObject TaserLoadH;
	public GameObject TaserShot;
	public AudioClip ShootSoundTaser;
	public float ShootSpeed;
	public bool IsCharged;
	[Header("Grenade")]
	public GameObject ThrowG;
	public GameObject LethalGrenade;
	public Transform PosThrowGrenade;
	public float SpeedForceThrowGrenade;
	[Header("Shotgun/s")]
	public GameObject ShootB2;
	public float ImpactS2;
	public GameObject MuzzleFront;
	public float Gun2RayDistance;
	public Transform RayShoot2;
	public float AmmoAmount;
	public Transform ShotgunHandMain;
	public Transform ShotgunHandPipes;
	public Vector3 ShotgunHandMain_ZeroPos;
	public Vector3 ShotgunHandMain_ZeroRot;
	public AudioClip EmptyGun;
	public Animation ShootHead;
	public GameObject BloodEffect;
	public GameObject ExplosionGas;
	public bool IsPOWER;
	public GameObject MoreAmmo;
	[Header("Fuel")]
	public GameObject FuelTankButton_Boat;
	public GameObject FuelTankButton_Heli;
	[Header("UI Others")]
	public TMP_Text Space;
	public TMP_Text Shoot1;
	public TMP_Text Shoot2;
	public TMP_Text Throw;
	public Image Crosshair;
	public Image EButton_Door;
	public Image EButton_Pick;
	public GameObject AmmoCounterUI;
	public GameObject AmmoUI1;
	public GameObject AmmoUI2;
	[Header("Objects Prefabs & Others")]
	public GameObject ShotgunPickHand;
	public GameObject H_DSH;
	public GameObject H_GAS;
	public GameObject H_TASER;
	public GameObject H_GRE;
	public GameObject H_PP1;
	public GameObject H_PP2;
	public GameObject H_PP3;
	public GameObject H_SEC;
	public GameObject H_DOORLOCK;
	public GameObject ShotgunDrop;
	public GameObject TaserDrop;
	public GameObject TaserDropFull;
	public GameObject ImpactLord;
	[Header("Text Items")]
	public GameObject T_HighlightItem;
	public GameObject T_NeedShit;
	[Header("Sound effects")]
	public AudioClip PickUp;
	public AudioClip Screwy;
	public AudioClip OpenedKey;
	public AudioClip UnlockDoor;
	public AudioClip DoorUnlockSecurity;
	public AudioClip ShootTaser;
	public AudioClip ImpactSound;
	[Header("Other Important Components")]
	public bool buttonClicked;
	public bool buttonClicked2;
	public EnemyController EnemyControl;
	public Ladder_Trigger LadderStuff;
	public EscapeRouteChecks ERC;
	public Picture_Checking PC;
	public Inventory Inventory;
	public LayerMask GunLayers;
	public LayerMask DropDistanceCheckLayers;
	public GameObject Noisy1;
	public GameObject Noisy2;
	public LayerMask LayersIncluded;
	public GameObject ManualUI;
	public TankHandler BoatTank;
	public TankHandler HeliTank;
	[Header("KeyCodes")]
	public KeyCode MainInteract;
	public KeyCode DropKey;
	public KeyCode ShootKey;
}
