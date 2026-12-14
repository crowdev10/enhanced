using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/DeathRagdoll.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class DeathRagdoll
{
		private void Start()
		{
			if (!ElectricDeath) return;
			Electrify.SetActive(true);
			Anim.Play("playerElectric");
		}
}
