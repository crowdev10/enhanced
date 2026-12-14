using System.Collections.Generic;
using UnityEngine;

public partial class ItemRepositionSeed : MonoBehaviour
{
	public bool RepositionedItem;
	[Header("Items")]
	public Transform Crowbar;
	public Transform HandWheel;
	public Transform PDKey;
	public Transform Handle;
	public Transform SafeKey;
	public Transform Wrench;
	public Transform WPKey;
	public Transform Taser;
	public Transform TaserArrow;
	public Transform DoorLock;
	public Transform Gas;
	public Transform BoatKey;
	public Transform SparkPlug;
	public Transform BoatWheel;
	public Transform GlassFuse;
	public Transform HeliKey;
	public Transform DuctTape;
	public Transform Manual;
	public Transform SecKey;
	public Transform EXLock;
	public Transform Pliers;
	public Transform Glove;
	public Transform Shovel;
	public Transform Wheels;
	public Transform Lever;
	public bool Rigid;
	public Dictionary<string, (Transform item, string spotName)> itemMap;
}
