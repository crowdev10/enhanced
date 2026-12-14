using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/MiniGamePresence.c (Granny 2 Enhanced, IL2CPP x64).
public partial class MiniGamePresence
{
		private void Update()
		{
			if (PS.Killed || MG.BeatGame) MG.Running = false;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player" && !MG.BeatGame) MG.Running = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") MG.Running = false;
		}
}
