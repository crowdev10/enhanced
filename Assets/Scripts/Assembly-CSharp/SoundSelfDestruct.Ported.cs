using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SoundSelfDestruct.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class SoundSelfDestruct
{
	private void Update()
	{
		if (AbleToDestruct && Audio != null && !Audio.isPlaying)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
