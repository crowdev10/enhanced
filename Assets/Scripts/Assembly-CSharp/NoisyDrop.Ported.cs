using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/NoisyDrop.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).
public partial class NoisyDrop
{
	private void Start()
	{
		OtherNoises = GameObject.FindGameObjectsWithTag(AppliedTagName);
		foreach (GameObject noise in OtherNoises)
		{
			if (noise != gameObject)
			{
				UnityEngine.Object.Destroy(noise);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		string tag = other.gameObject.tag;
		if (tag != "golv" && tag != "water" && tag != "Noice" && tag != "grass")
		{
			return;
		}
		Rigidbody body = GetComponent<Rigidbody>();
		if (body != null)
		{
			body.isKinematic = true;
		}
	}
}
