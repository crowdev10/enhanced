using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TriggerCavernEntrance.c (Granny 2 Enhanced, IL2CPP x64).
public partial class TriggerCavernEntrance
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (EnemyEyes1.IsChasing) EnemyEyes1.TimerStopVision = 100f;
			if (EnemyEyes2.IsChasing) EnemyEyes2.TimerStopVision = 100f;
			if (BGManager.InCavern) return;
			BGManager.InAttic = false;
			BGManager.InHouse = false;
			BGManager.InOutside = false;
			BGManager.InCellar = false;
			BGManager.InCavern = true;
			FH.HandleLanding(false);
		}
}
