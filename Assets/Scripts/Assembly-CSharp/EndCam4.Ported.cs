using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EndCam4.c (Granny 2 Enhanced, IL2CPP x64).
public partial class EndCam4
{
		private void Start()
		{
			Electrocuted.SetActive(false);
			GridOpen.SetActive(false);
			GridClosed.SetActive(true);
		}
		public void BloodSc()
		{
			BloodScreen.SetActive(true);
		}
		public void Fade()
		{
			GO.Fadin = true;
		}
		public void FadeOut()
		{
			GO.Fadin = false;
		}
		public void Send()
		{
			GO.StartCoroutine(GO.EndOver());
		}
		public void GrandpaNoisy()
		{
			GrandpaVoice.SetActive(true);
		}
		public void GrannyNoisy()
		{
			GrannyVoice.SetActive(true);
		}
		public void BatNoisy()
		{
			BatHitCeiling.SetActive(true);
		}
		public void InShock()
		{
			Electrocuted.SetActive(true);
			SmokeInitiate.SetActive(true);
		}
}
