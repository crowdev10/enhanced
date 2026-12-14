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

// Ported from Annotated-Pseudocode/HatchTrigger.c (Granny 2 Enhanced, IL2CPP x64).
public partial class HatchTrigger
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			if (Hatch.isPlaying) return;
			Hatch.Play("FalluckaNer");
			GetComponent<AudioSource>().Play();
			FH.isFalling = true;
			FH.fallDuration = 2f;
			FH.GetComponent<MobileFPS>().FallSpeed = 20f;
			StartCoroutine(TimerSetBackSpeed());
		}
		private IEnumerator TimerSetBackSpeed()
		{
			yield return new WaitForSeconds(0.15f);
			FH.fallDuration = 2.6f;
			yield return new WaitForSeconds(2f);
			FH.GetComponent<MobileFPS>().FallSpeed = 13f;
		}
}
