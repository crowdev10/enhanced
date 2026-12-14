using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EscapeRouteChecks.c (Granny 2 Enhanced, IL2CPP x64).
public partial class EscapeRouteChecks
{
		public void SetDoorHandlePlaced()
		{
			DoorHandlePlaced = true;
		}
		public void SetGridUp()
		{
			GridUp = true;
		}
		public void SetPlank1Down()
		{
			Plank1Down = true;
		}
		public void SetPlank2Down()
		{
			Plank2Down = true;
		}
		public void SetPadlockDown()
		{
			PadlockDoorDown = true;
		}
		public void SetElectricityOff()
		{
			ElectricityOff = true;
		}
		public void SetTankBoatFilled()
		{
			TankBoatFilled = true;
		}
		public void SetSteeringWheelPlaced()
		{
			SteeringWheelPlaced = true;
		}
		public void SetSparkPlugPlaced()
		{
			SparkPlugPlacd = true;
		}
		public void SetGateOpened()
		{
			GateOpened = true;
		}
		public void SetTankHeliFilled()
		{
			TankHeliFilled = true;
		}
		public void SetRepairedRotorBlade()
		{
			RepairedRotorBlade = true;
		}
		public void SetTookManual()
		{
			TookManual = true;
		}
		public void SetHandleCartPlaced()
		{
			HandleCartPlaced = true;
		}
		public void SetBoxingGlovePlaced()
		{
			BoxingGlovePlaced = true;
		}
		private void Update()
		{
			if (TankBoatFilled && SteeringWheelPlaced && SparkPlugPlacd && GateOpened && !BoatAvailable) BoatAvailable = true;
			if (TankHeliFilled && RepairedRotorBlade && !HelicopterAvailable) HelicopterAvailable = true;
			if (DoorHandlePlaced && GridUp && Plank1Down && Plank2Down && PadlockDoorDown && ElectricityOff && !DoorAvailable) DoorAvailable = true;
			if (HandleCartPlaced && BoxingGlovePlaced) CartAvailable = true;
			// Every escape prepared (with Extras on, the mineshaft cart too); on Extreme this unlocks EX_AllRoutesExtras.
			bool extras = PlayerPrefs.GetInt("Extras") == 1;
			if (!TankBoatFilled) return;
			bool core = SteeringWheelPlaced && SparkPlugPlacd && GateOpened && TankHeliFilled && RepairedRotorBlade
				&& DoorHandlePlaced && GridUp && Plank1Down && Plank2Down && PadlockDoorDown && ElectricityOff && TookManual;
			if (extras)
			{
				if (core && CartAvailable)
				{
					AllRoutesOpen = true;
					if (PlayerPrefs.GetInt("Diff") == 3) PlayerPrefs.SetInt("EX_AllRoutesExtras", 1);
				}
			}
			else if (core) AllRoutesOpen = true;
		}
}
