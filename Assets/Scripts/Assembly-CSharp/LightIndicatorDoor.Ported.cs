using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/LightIndicatorDoor.c (Granny 2 Enhanced, IL2CPP x64).
public partial class LightIndicatorDoor
{
		private void Update()
		{
			if (Electricity.activeSelf) return;
			Light.material.color = new Color(0f, 1f, 0f, 1f);
			Destroy(GetComponent<LightIndicatorDoor>());
		}
}
