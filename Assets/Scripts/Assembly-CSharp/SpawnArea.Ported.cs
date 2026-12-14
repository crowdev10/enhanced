using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SpawnArea.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class SpawnArea
{
	public SpawnArea()
	{
		maxItems = 1;
		usedSpots = new List<Transform>();
		allowedItemNames = new List<string>();
	}
}
