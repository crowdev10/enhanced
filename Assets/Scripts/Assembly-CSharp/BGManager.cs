using UnityEngine;
using UnityEngine.UI;

public partial class BGManager : MonoBehaviour
{
	public GameObject MusicG;
	public Toggle Music;
	public AudioSource Attic;
	public AudioSource Outside;
	public AudioSource House;
	public AudioSource Cellar;
	public AudioSource CavernBG;
	public AudioSource HouseMusic;
	public AudioSource CavernMusic;
	public AudioSource ChaseNormal;
	public AudioSource OtherChase;
	public bool CanFade;
	public bool InAttic;
	public bool InHouse;
	public bool InOutside;
	public bool InCellar;
	public bool InCavern;
	public float Speed;
	public float MaxHouse;
	public float MaxAttic;
	public float MaxOutside;
	public float MaxCellar;
	public float MaxCavernBG;
	public float MaxHouseMusic;
	public float MaxCavernMusic;
	public bool GrannyHunting;
	public bool OtherHunting;
	public float MaxGranny;
	public float MaxOther;
	public float FadeBackBG;
	public float SpeedChaseFade;
	public bool caveAvailable;
}
