using UnityEngine;

public partial class AI_Spiders : MonoBehaviour
{
	[Header("General")]
	public float TimerIdle;
	public float TimerMaxIdle;
	public float walkSpeed;
	public float MinTargetDistance;
	public float MaxTargetDistance;
	public float ArriveDistance;
	public Transform groundCheck;
	public Rigidbody Body;
	public Vector3 TravelPoint;
	public bool isGrounded;
	public float RangeGround;
	public bool Walking;
	public float ObsDistance;
	public float ObsHeight;
	public LayerMask ObsLayers;
	public float GroundHeightC;
	public float GroundDistanceR;
	public LayerMask GroundLayers;
	public float Timer;
	public float DirTime;
	public Vector3 MoveDir;
	[Header("Personalities")]
	public Animator Animator;
	public GameObject SpiderWalkSound;
	public AudioSource Hissing;
	public LayerMask AngryTriggerLayers;
	public float JumpForce;
	public float ImpactForce;
	public float AngryCooldown;
	public bool CanMadAtPlayer;
	public float MadTimer;
	public bool IsJumping;
	public bool HissPlayedThisJump;
}
