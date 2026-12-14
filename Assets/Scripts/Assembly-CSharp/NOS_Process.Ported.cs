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

// Ported from Annotated-Pseudocode/NOS_Process.c (Granny 2 Enhanced, IL2CPP x64).
public partial class NOS_Process
{
		// The Nos' dissolving body after it is beaten: tint, then fade out and drop the bat key effect.
		private void Start()
		{
			StartCoroutine(StartCountdown());
		}
		private void Update()
		{
			if (fadingProcessOn)
			{
				render.material.mainTexture = null;
				render.material.color = new Color(colorToFade.r, colorToFade.g, colorToFade.b, alphaColor);
				alphaColor -= Time.deltaTime * speedFading;
				if (alphaColor <= 0f) Destroy(gameObject);
			}
			if (!partialFading) return;
			render.material.color = Color.Lerp(render.material.color, colorToFade, Time.deltaTime * .4f);
		}
		private IEnumerator StartCountdown()
		{
			yield return new WaitForSeconds(1.6f);
			partialFading = true;
			yield return new WaitForSeconds(2.3f);
			OrangeEffect.SetActive(true);
			partialFading = false;
			render.material.shader = Shader.Find("Legacy Shaders/Transparent/Diffuse");
			fadingProcessOn = true;
		}
}
