using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public partial class Escapes : MonoBehaviour
{
	public GameObject MobileFPS;
	public PickRay Ray;
	public Image Black;
	public GameObject SpaceT;
	public GameObject HandHold;
	public GameObject UIElem;
	public GameObject Texts;
	public BGManager BG;
	public Transform GameOverTurnOff;
	public GameObject GrannyS;
	public GameObject GrandpaS;
	public GameObject TheEndT;
	public ScreenEffects ScreenEffects;
	public EnemyController EC;
	public GameObject Granny;
	public GameObject Grandpa;
	public Paused PauseLogic;
	public GameObject BloodScreens;
	public GameObject ManualUI;
	public GameObject UINew;
	public GameObject TimerUISwitch;
	public PlayerStatus PS;
	public bool DiedOnce;
	public bool UsedWPOnce;
	public bool SeenOnce;
	public bool usedMaiden;
	public EscapeRouteChecks ERC;
	[Header("Boat Stuff")]
	public Transform PosGrannyEndBoat;
	public Transform PosGrandpaEndBoat;
	public GameObject BoatAnim;
	public GameObject PlayerInBoat;
	public GameObject CamEndBoat;
	public GameObject MusicBoat;
	public GameObject DrivingBoat;
	public Animation Squid;
	[Header("Heli Stuff")]
	public Transform PosGrannyEndHeli;
	public Transform PosGrandpaEndHeli;
	public GameObject MusicHelicopter;
	public Transform PlayerHeadHeli;
	[Header("Cart Stuff")]
	public Transform PosGrannyEndCart;
	public Transform PosGrannyEndCart2;
	public Transform PosGrandpaEndCart;
	public Transform PosNosEndCart;
	public GameObject MusicCart;
	public GameObject cameraGoTowardsRoom;
	public GameObject cameraBahindGranny;
	public GameObject Nos;
	public GameObject NosElement1;
	public GameObject NosElement2;
	public GameObject NosEyesClose;
	public GameObject LaughterGrannyCart;
}
