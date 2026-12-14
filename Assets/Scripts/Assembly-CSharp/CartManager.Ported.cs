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

// Ported from Annotated-Pseudocode/CartManager.c (Granny 2 Enhanced, IL2CPP x64).
public partial class CartManager
{
		private bool forwardRequested;
		private bool reverseRequested;
		private void Start()
		{
			TouchControlsManager.BindClick(ForwardB, () => forwardRequested = true);
			TouchControlsManager.BindClick(ReverseB, () => reverseRequested = true);
		}
		private bool ConsumeForward() { if (!forwardRequested) return false; forwardRequested = false; return true; }
		private bool ConsumeReverse() { if (!reverseRequested) return false; reverseRequested = false; return true; }
		public CartManager() { WallHealth = 2f; Forward = true; ReverseKey = KeyCode.S; ForwardKey = KeyCode.W; }
		// Mineshaft escape: from inside the cart W rams the wall (two hits break it, the last one escapes), S rolls back.
		public IEnumerator TimerReturnToIdle()
		{
			CartAnim.Play("CartBumpIntoWall");
			yield return new WaitForSeconds(CartAnim["CartBumpIntoWall"].length);
			CartMoving = false;
			CartMovingAudio.SetActive(false);
		}
		private IEnumerator TimerBackward()
		{
			CartAnim.Play("CartGoBack");
			yield return new WaitForSeconds(CartAnim["CartGoBack"].length);
			CartMoving = false;
			CartMovingAudio.SetActive(false);
		}
		public void HitWall()
		{
			if (WallHealth != 1f) CartMovingAudio.SetActive(false);
			WallHealth -= 1f;
		}
		private void Update()
		{
			if (CartHide.InCart && ERC.CartAvailable && !CartMoving)
			{
				if (!Forward)
				{
					ForwardB.SetActive(true);
					ReverseB.SetActive(false);
					if (!ConsumeForward()) return;
					CartMoving = true;
					Forward = true;
					CartAnim.Play(WallHealth != 1f ? "CartGoForward_1" : "CartGoForwardEscape");
					CartMovingAudio.SetActive(true);
				}
				else
				{
					ForwardB.SetActive(false);
					ReverseB.SetActive(true);
					if (!ConsumeReverse()) return;
					CartMoving = true;
					Forward = false;
					CartMovingAudio.SetActive(true);
					StartCoroutine(TimerBackward());
				}
				return;
			}
			ReverseB.SetActive(false);
			ForwardB.SetActive(false);
		}
		public void CartLever()
		{
			cartLeverPull.Play();
		}
		public void CartImpactBack()
		{
			cartBumpBack.Play();
		}
		public void EscapeWithCart()
		{
			EscapeManager.EscapeCart();
			gameObject.SetActive(false);
		}
		public void DarkFade()
		{
			EscapeManager.BlackFade();
		}
}
