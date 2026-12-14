using UnityEngine;

public partial class EscapeRouteChecks : MonoBehaviour
{
	public bool AllRoutesOpen;
	[Header("Door Escape")]
	public bool DoorHandlePlaced;
	public bool GridUp;
	public bool Plank1Down;
	public bool Plank2Down;
	public bool PadlockDoorDown;
	public bool ElectricityOff;
	public bool DoorAvailable;
	[Header("Boat Escape")]
	public bool TankBoatFilled;
	public bool SteeringWheelPlaced;
	public bool SparkPlugPlacd;
	public bool GateOpened;
	public bool BoatAvailable;
	[Header("Helicopter Escape")]
	public bool TankHeliFilled;
	public bool RepairedRotorBlade;
	public bool TookManual;
	public bool HelicopterAvailable;
	[Header("Mineshaft Escape")]
	public bool HandleCartPlaced;
	public bool BoxingGlovePlaced;
	public bool CartAvailable;
}
