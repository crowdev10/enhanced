using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/NOSStaircase.c (Granny 2 Enhanced, IL2CPP x64).
public partial class NOSStaircase
{
		public NOSStaircase() { catchDistanceNew = 5f; }
		private void Start()
		{
			startCatchDistance = AI.distanceCatchPlayer;
		}
		private void Update()
		{
			if (!player.activeSelf) AI.distanceCatchPlayer = startCatchDistance;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player") AI.distanceCatchPlayer = catchDistanceNew;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") AI.distanceCatchPlayer = startCatchDistance;
		}
}
