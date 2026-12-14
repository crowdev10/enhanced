using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/EnemyFootstep.c (Granny 2 Enhanced, IL2CPP x64).
public partial class EnemyFootstep
{
		public EnemyFootstep() { CurrentGround = 1f; RayDistance = 1.5f; }
		private void Start()
		{
			InWater = false;
		}
		private void Update()
		{
			RaycastHit hit;
			if (!Physics.Raycast(transform.position, Vector3.down, out hit, RayDistance)) return;
			if (!hit.collider.CompareTag("water"))
			{
				if (!hit.collider.CompareTag("golv") && !hit.collider.gameObject.CompareTag("Noice")) return;
				if (!InWater) { CurrentGround = 1f; return; }
			}
			CurrentGround = 3f;
		}
		public void SoundEffectStep()
		{
			AudioClip[] clips;
			if (CurrentGround == 1f) clips = House;
			else if (CurrentGround == 2f) clips = Grass;
			else if (CurrentGround == 3f) clips = Water;
			else return;
			FeetSource.PlayOneShot(clips[UnityEngine.Random.Range(0, clips.Length)]);
		}
}
