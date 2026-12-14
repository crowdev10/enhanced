using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BumpDetectionWallCart.c (Granny 2 Enhanced, IL2CPP x64).
public partial class BumpDetectionWallCart
{
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.name != "BoxingGloveOn") return;
			if (Cart.CartAnim.IsPlaying("CartBumpIntoWall")) return;
			if (Cart.WallHealth == 2f)
			{
				Cart.WallHealth = 1f;
				BumpAudio.Play();
				Cart.CartAnim.Play("CartBumpIntoWall");
				Cart.CartMovingAudio.SetActive(false);
				Cart.StartCoroutine(Cart.TimerReturnToIdle());
				foreach (Rigidbody rb in FirstPieces) rb.isKinematic = false;
			}
			else
			{
				if (Cart.WallHealth != 1f) return;
				Cart.WallHealth = 0f;
				BumpAudio.clip = finalSmashSound;
				BumpAudio.Play();
				foreach (Rigidbody rb in LastPieces) rb.isKinematic = false;
				Destroy(GetComponent<BoxCollider>());
			}
			dustBump.Play();
		}
}
