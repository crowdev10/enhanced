using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FadingScreen.c (Granny 2 Enhanced, IL2CPP x64).
public partial class FadingScreen
{
		public void TurnItOn()
		{
			Value = 1f;
		}
		private void Update()
		{
			if (Value > 0f) Value -= Time.deltaTime * FadeSpeed;
			var c = Screen.color;
			Screen.color = new Color(c.r, c.g, c.b, Value);
		}
}
