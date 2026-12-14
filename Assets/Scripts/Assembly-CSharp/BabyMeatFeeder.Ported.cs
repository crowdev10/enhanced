using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BabyMeatFeeder.c (Granny 2 Enhanced, IL2CPP x64).
public partial class BabyMeatFeeder
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag != "granny") return;
			if (!Meat.activeSelf) Meat.SetActive(true);
		}
}
