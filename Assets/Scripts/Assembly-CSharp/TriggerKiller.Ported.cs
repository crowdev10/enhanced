using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TriggerKiller.c (Granny 2 Enhanced, IL2CPP x64).
public partial class TriggerKiller
{
		private void OnTriggerEnter(Collider hit)
		{
			if (hit.gameObject.tag == "granpa" && !EC.GrandpaKilled) EC.GrandpaDeath();
			if (hit.gameObject.tag == "granny" && !EC.GrannyKilled) EC.GrannyDeath();
			if (hit.gameObject.tag != "Player") return;
			var falling = PS.Player.GetComponent<FallingHolder>();
			if (falling.isFalling || falling.isLanding) return;
			PS.NormalDeath(false);
		}
}
