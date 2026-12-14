using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Ladder_Forwarding.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Ladder_Forwarding
{
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (LT.Climbing) LT.ForwardSlipSpeed = 3.3f;
		}
}
