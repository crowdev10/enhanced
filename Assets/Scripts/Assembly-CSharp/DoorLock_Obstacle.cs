using UnityEngine;

public partial class DoorLock_Obstacle : MonoBehaviour
{
	[Header("Core")]
	public GameObject DropLock;
	public DoorLogic Door;
	public GameObject DoorLockH;
	[Header("Values")]
	public bool Victim;
	public GameObject PlacedLock;
}
