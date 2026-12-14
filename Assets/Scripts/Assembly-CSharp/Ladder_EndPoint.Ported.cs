using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Ladder_EndPoint.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Ladder_EndPoint
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (!LT.Climbing) return;
			LT.Climbing = false;
			LT.Player.GetComponent<MobileFPS>().isAllowedToMove = true;
			LT.Player.GetComponent<CrouchHolder>().Disabled = false;
			LT.ClimbingSound.SetActive(false);
			LT.ForwardSlipSpeed = 0f;
		}
}
