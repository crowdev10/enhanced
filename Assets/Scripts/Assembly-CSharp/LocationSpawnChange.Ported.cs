using System;

using System.Collections;

using System.Collections.Generic;

using TMPro;

using UnityEngine;

using UnityEngine.AI;

using UnityEngine.SceneManagement;

using UnityEngine.UI;



// Ported from Annotated-Pseudocode/LocationSpawnChange.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).

public partial class LocationSpawnChange
{
	// Enhanced has only the two house floors and sets HE_Spawn's flags directly.
	private void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag != "Player") return;
		if (LocationPoint == 1f) { HE.Floor1 = true; HE.Floor2 = false; }
		if (LocationPoint == 2f) { HE.Floor1 = false; HE.Floor2 = true; }
	}
}
