using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/TaserTeleporter.c (Granny 2 Enhanced, IL2CPP x64).
public partial class TaserTeleporter
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.name != "ShootTaser(Clone)") return;
			other.gameObject.transform.position = TeleportPS.position;
			other.gameObject.transform.rotation = TeleportPS.rotation;
		}
}
