using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/DoorLock_Obstacle.c (Granny 2 Enhanced, IL2CPP x64).
public partial class DoorLock_Obstacle
{
		private void Update()
		{
			BoxCollider box = GetComponent<BoxCollider>();
			if (!DoorLockH.activeSelf) { if (box.enabled) box.enabled = false; }
			else if (!box.enabled) box.enabled = true;
		}
		public void PlaceLock()
		{
			GameObject placed = Instantiate(PlacedLock, transform.position, transform.rotation);
			Victim = true;
			Door.CurrentDoorLock = placed;
			Door.Locked = true;
			placed.transform.parent = transform;
		}
		public void EliminateItself()
		{
			Instantiate(DropLock, transform.position, transform.rotation);
			Victim = false;
		}
}
