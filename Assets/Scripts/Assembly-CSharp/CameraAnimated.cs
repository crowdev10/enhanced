using UnityEngine;

public partial class CameraAnimated : MonoBehaviour
{
	[Header("Core")]
	public GameObject CheckingObject;
	public Animation Anim;
	public AnimationClip AnimClip;
	public Camera Cam;
	public Security Sec;
	[Header("Vision")]
	public float Range;
	public float SquareMagnitude;
	public bool InThePort;
	public Light Spot;
	public Renderer Lamp;
	public GameObject Player;
	public LayerMask LayersVision;
	[Header("Mission")]
	public bool ActiveCamera;
	public float MiniTimer;
	public float MaxPoint1;
	public float MaxPoint2;
	public bool PlayedOnce;
	public bool CaughtCam;
	public float TimerRestartCaught;
	[Header("Noisy")]
	public AudioClip Bip;
	public AudioClip BipBad;
	public GameObject NoiseGrandpa;
	public Transform Spawn;
	public AudioSource CameraAudioGrandpa;
	public AudioClip[] GrandpaLines;
	public AI_Grandpa AIGrandpa;
}
