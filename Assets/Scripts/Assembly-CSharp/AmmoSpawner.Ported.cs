using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/AmmoSpawner.c (Granny 2 Enhanced, IL2CPP x64).
public partial class AmmoSpawner
{
		public void SpawnAmmo()
		{
			Sound.Play();
			Instantiate(Ammo, SpawnP.position, SpawnP.rotation);
		}
}
