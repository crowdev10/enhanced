using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ColorMaterialChange.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).
public partial class ColorMaterialChange
{
	private void Start()
	{
		Renderer.material.color = ColorSwitch;
	}
}
