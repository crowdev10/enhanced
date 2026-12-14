using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EndCam1_1.c (Granny 2 Enhanced, IL2CPP x64).
public partial class EndCam1_1
{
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
		public void MaidenLogic()
		{
			IM.SwitchIt();
		}
		public void Send()
		{
			GO.EndProcess();
		}
		public void LaughterOn()
		{
			GrannyLaughter.SetActive(true);
		}
}
