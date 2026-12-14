using UnityEngine;

public partial class Ladder_Trigger : MonoBehaviour
{
	public RayRemoveTraps RayTraps;
	public GameObject Player;
	public GameObject LadderInteractive;
	public GameObject ClimbingSound;
	public bool PlayerClose;
	public bool Climbing;
	public float ForwardSlipSpeed;
	public float SpeedClimb;
	public float CurrentVerticalPosPlayer;
}
