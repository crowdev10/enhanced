using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PendelNoises.c (Granny 2 Enhanced, IL2CPP x64).
public partial class PendelNoises
{
		public void Clock1()
		{
			GetComponent<AudioSource>().PlayOneShot(t1);
		}
		public void Clock2()
		{
			GetComponent<AudioSource>().PlayOneShot(t2);
		}
}
