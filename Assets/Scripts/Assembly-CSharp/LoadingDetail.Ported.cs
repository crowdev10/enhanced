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

// Ported from Annotated-Pseudocode/LoadingDetail.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class LoadingDetail
{
		public LoadingDetail() { SecondPass = .3f; }
		private void Start() { StartCoroutine(TimerGo()); }
		private IEnumerator TimerGo()
		{
			string[] frames = { "Loading.", "Loading..", "Loading...", "Loading.", "Loading..", "Loading..." };
			foreach (string frame in frames)
			{
				Text.text = frame;
				yield return new WaitForSeconds(SecondPass);
			}
			StartCoroutine(TimerGo());
		}
}
