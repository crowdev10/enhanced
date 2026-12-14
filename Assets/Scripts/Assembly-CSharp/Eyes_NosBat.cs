using UnityEngine;

public partial class Eyes_NosBat : MonoBehaviour
{
	public Camera CameraView;
	public float ViewRange;
	public float ViewRangeSelect;
	public GameObject Player;
	public bool IsChasing;
	public bool Seeing;
	public float TimerStopVision;
	public float MaxVisionConvinced;
	public float SquareMagnitude;
	public GameObject ScreamSee;
	public PlayerStatus PlayerStatus;
	public AI_Nos AI;
	public LayerMask LayerIgnore;
	public GameObject EyesSleepCover;
}
