using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BabyArea.c (Granny 2 Enhanced, IL2CPP x64).
public partial class BabyArea
{
		private void Update()
		{
			if (!Player.activeSelf || PS.Killed) PlayerPresent = false;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerPresent = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerPresent = false;
		}
}
