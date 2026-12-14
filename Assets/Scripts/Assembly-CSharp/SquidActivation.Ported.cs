using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SquidActivation.c (Granny 2 Enhanced, IL2CPP x64).
public partial class SquidActivation
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			Squid.SetActive(true);
			Destroy(gameObject);
		}
}
