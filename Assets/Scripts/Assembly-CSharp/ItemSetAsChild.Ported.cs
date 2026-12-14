using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/ItemSetAsChild.c (Granny 2 Enhanced, IL2CPP x64).
public partial class ItemSetAsChild
{
		private void Start()
		{
			StartCoroutine(SetItOff());
		}
		private IEnumerator SetItOff()
		{
			yield return new WaitForSeconds(6.2f);
			PlacedItemIn = true;
			if (AnimationLater) Anim.Play(CloseDoor.name);
		}
		private void OnTriggerEnter(Collider other)
		{
			if (PlacedItemIn) return;
			if (other.gameObject.layer == LayerMask.NameToLayer("Item"))
				other.transform.SetParent(transform);
		}
}
