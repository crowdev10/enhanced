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

// Ported from Annotated-Pseudocode/CoffinHold.c (Granny 2 Enhanced, IL2CPP x64).
public partial class CoffinHold
{
		private void Update()
		{
			if (ChainPartOneCut && ChainPartTwoCut && !OpenedIt)
			{
				OpenedIt = true;
				Nosferatu.SetActive(true);
				Box.GetComponent<Rigidbody>().isKinematic = false;
			}
		}
		public void CutAChain(string h)
		{
			if (h == "one") StartCoroutine(TimerOnChain("one"));
			if (h == "two") StartCoroutine(TimerOnChain("two"));
		}
		private IEnumerator TimerOnChain(string h)
		{
			yield return new WaitForSeconds(0.25f);
			if (h == "one") ChainPartOneCut = true;
			if (h == "two") ChainPartTwoCut = true;
		}
}
