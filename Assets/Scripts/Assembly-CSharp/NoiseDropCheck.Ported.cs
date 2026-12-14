using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/NoiseDropCheck.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).
public partial class NoiseDropCheck
{
	private void OnTriggerEnter(Collider other)
	{
		string tag = other.gameObject.tag;
		if (tag == "noiseobject_nos" && CanRepos)
		{
			other.gameObject.transform.position = RespawnPoint.position;
		}
	}
}
