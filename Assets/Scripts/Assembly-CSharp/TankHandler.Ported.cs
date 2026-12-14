using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TankHandler.c (Granny 2 Enhanced, IL2CPP x64).
public partial class TankHandler
{
		public TankHandler() { SpeedFill = 0.1f; GasFill = 0.03f; }
		private void Update()
		{
			if (FilledUp)
			{
				FillingTank = false;
				if (OpenedTank) { OpenedTank = false; TankLockAnimated.Play("tanklockClose"); }
			}
			FillMeter.fillAmount = AmountIn;
			if (!FillingTank) { FillingGasSound.gameObject.SetActive(false); return; }
			FillingGasSound.gameObject.SetActive(true);
			AmountIn += Time.deltaTime * SpeedFill;
			FillingGasSound.pitch += GasFill * Time.deltaTime;
			if (AmountIn < 1f) return;
			if (Boat) ERC.TankBoatFilled = true;
			if (Helicopter) ERC.TankHeliFilled = true;
			FilledUp = true;
		}
}
