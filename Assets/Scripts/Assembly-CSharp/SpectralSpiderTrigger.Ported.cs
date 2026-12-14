using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SpectralSpiderTrigger.c (Granny 2 Enhanced, IL2CPP x64).
public partial class SpectralSpiderTrigger
{
		private void OnTriggerEnter(Collider other)
		{
			if ((AI.AngryTriggerLayers.value >> (other.gameObject.layer & 31) & 1) != 0)
				AI.AttackLogic();
		}
}
