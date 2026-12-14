using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ClockNoise.c (Granny 2 Enhanced, IL2CPP x64).
public partial class ClockNoise
{
		public void DisturbClock()
		{
			Instantiate(Noise, SP.position, Quaternion.identity);
			GetComponent<Animation>().Play("backyardClock");
			GetComponent<AudioSource>().Play();
		}
}
