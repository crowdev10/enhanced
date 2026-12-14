using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TriggerBackgroundNoise.c (Granny 2 Enhanced, IL2CPP x64).
public partial class TriggerBackgroundNoise
{
		// Which ambience zone the player entered (the sewer trigger uses BGManager's cellar slot).
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (Attic) Set(true, false, false, false, false);
			else if (Outside) Set(false, false, true, false, false);
			else if (Inside) Set(false, true, false, false, false);
			else if (Sewer) Set(false, false, false, true, false);
			else if (Cavern) Set(false, false, false, false, true);
		}
		private void Set(bool attic, bool house, bool outside, bool cellar, bool cavern)
		{
			BGManager.InAttic = attic;
			BGManager.InHouse = house;
			BGManager.InOutside = outside;
			BGManager.InCellar = cellar;
			BGManager.InCavern = cavern;
		}
}
