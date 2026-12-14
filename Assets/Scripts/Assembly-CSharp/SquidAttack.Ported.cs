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

// Ported from Annotated-Pseudocode/SquidAttack.c (Granny 2 Enhanced, IL2CPP x64).
public partial class SquidAttack
{
		// Walking into the lake: the squid grabs and eats the player (Granny and Grandpa stop), then dives back.
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag == "Player" && !GotIn)
			{
				if (PlayerPrefs.GetInt("Granny") == 1) Granny.StopAI();
				if (PlayerPrefs.GetInt("Grandpa") == 1) Grandpa.StopAI();
				StartCoroutine(CatchWaiter());
				GotIn = true;
				AudioSource.PlayClipAtPoint(Splash, other.transform.position);
				PS.Player.GetComponent<MobileFPS>().InWeb = true;
				PS.Player.GetComponent<MobileFPS>().CanFade = true;
				F.Water = true;
				F.House = false;
			}
			if (other.gameObject.tag == "granny" && !GetComponent<AudioSource>().isPlaying) GetComponent<AudioSource>().Play();
			if (other.gameObject.tag == "granpa" && !GetComponent<AudioSource>().isPlaying) GetComponent<AudioSource>().Play();
		}
		private IEnumerator CatchWaiter()
		{
			yield return new WaitForSeconds(TimerCatch);
			Monster.SetActive(true);
			Monster.transform.position = CatchPlayerPos.position;
			MonsterAnim.Play("attack");
			AttackS.Play();
			PS.SquidDeath();
			PS.ShakeAnim.Play("playerEaten_0");
			yield return new WaitForSeconds(6f);
			Monster.transform.position = PosBack.position;
			MonsterAnim.Play("idle_0");
			GotIn = false;
		}
}
