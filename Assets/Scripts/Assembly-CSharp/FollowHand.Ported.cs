using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/FollowHand.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class FollowHand
{
	public FollowHand()
	{
		RotateSpeed = 3f;
	}

	private void Start()
	{
		OffSet = transform.position - Head.transform.position;
	}

	private void LateUpdate()
	{
		transform.position = Head.transform.position + OffSet;
		transform.rotation = Quaternion.Slerp(transform.rotation, Head.transform.rotation, Time.deltaTime * RotateSpeed);
	}
}
