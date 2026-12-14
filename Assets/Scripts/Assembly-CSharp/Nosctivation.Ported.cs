using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Nosctivation.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Nosctivation
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "Player") return;
			CavernEnemy.SetActive(true);
			soundAppearance.Play();
			BGM.caveAvailable = true;
			var music = musicCavern.GetComponent<AudioSource>();
			music.Play();
			music.volume = 0.2f;
			CavernEnemy.GetComponent<AI_Nos>().enabled = true;
			Destroy(gameObject);
		}
}
