using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/JumpWindowTrigger.c (Granny 2 Enhanced, IL2CPP x64).
public partial class JumpWindowTrigger
{
		private void Update()
		{
			if (!Player.activeSelf) PlayerNear = false;
		}
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerNear = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") PlayerNear = false;
		}
}
