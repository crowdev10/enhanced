using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PuzzleDef.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class PuzzleDef
{
	public PuzzleDef()
	{
		allowedItemNames = new List<string>();
		excludeItemNames = new List<string>();
		Priority = 16;
		requiredItemNames = new List<string>();
		forbiddenCombos = new List<PuzzleForbiddenCombo>();
		containedItems = new List<string>();
	}
}
