using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public partial class HandleObjects : MonoBehaviour
{
	public GameObject MainItems;
	public GameObject TaserCartridge;
	public GameObject AmmoThere;
	public GameObject Meat;
	public GameObject CurrentMeat;
	public bool MeatInProduction;
	public Transform[] MeatSpawns;
	public GameObject[] GrenadeBoxes;
	public GameObject TB1;
	public GameObject TB2;
	public GameObject TB3;
	public Transform[] TB1_POSES;
	public Transform[] TB2_POSES;
	public Transform[] TB3_POSES;
	public float PresetChoosenCurrent;
	public GameObject Seed_Main;
	public GameObject Seed_Extra;
	public GameObject Seed_10;
	public GameObject Seed_08;
	public GameObject SeedStuff;
	public GameObject NumberPad;
	public Mesh PadOne;
	public Mesh PadTwo;
	public Transform[] PositionsNumberPad;
	public RegPuzzle RPuzzleCable1;
	public RegPuzzle RPuzzleCable2;
	public UnityEvent EventSuccessWire1;
	public UnityEvent EventSuccessWire2;
	public UnityEvent EventFailedWire1;
	public UnityEvent EventFailedWire2;
	public PlayerStatus PS;
	public GameObject ShotgunLocker;
	public GameObject[] ExtrasItems;
	public GameObject FloorPiece;
	public GameObject ExtrasPlace;
	public Renderer HatchMineshaft;
	public TriggerFall TriggerHatchMineshaft;
	public Material MineShaftCover;
	[Header("Pliers Preset Spawn")]
	public GameObject Pliers;
	public Transform Pliers_Preset1Spot;
	public Transform Pliers_Preset2Spot;
	public Transform Pliers_Preset2SpotEX;
	public Transform Pliers_Preset3Spot;
	public Transform Pliers_Preset4Spot;
	public Transform Pliers_Preset5Spot;
}
