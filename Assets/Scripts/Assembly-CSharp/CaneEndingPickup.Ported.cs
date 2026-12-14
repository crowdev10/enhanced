using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/CaneEndingPickup.c (Granny 2 Enhanced, IL2CPP x64).
public partial class CaneEndingPickup
{
		// Cane ending: the squid surfaces at the lake; touching the weapon game-over collider calls it to attack.
		private void Start()
		{
			WPSignal.SetActive(true);
			Squid.SetActive(true);
			Squid.transform.position = SquidPos.position;
			Squid.transform.rotation = SquidPos.rotation;
			SquidAnim.Play("Splash");
			Splash.SetActive(true);
		}
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.name != "GameOverCollider_Weapon") return;
			CallSound.SetActive(true);
			if (SquidAppeared) return;
			SquidAppeared = true;
			StartCoroutine(SquidAppearance());
		}
		private IEnumerator SquidAppearance()
		{
			yield return new WaitForSeconds(1f);
			SquidAngry.SetActive(true);
			SquidAnim.Play("attack");
		}
}
