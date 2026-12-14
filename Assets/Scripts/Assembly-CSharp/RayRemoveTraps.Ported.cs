using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/RayRemoveTraps.c (Granny 2 Enhanced, IL2CPP x64).
public partial class RayRemoveTraps
{
		public RayRemoveTraps() { RaycastDis = 5; SpeedRev = .2f; SpeedShovelDig = .2f; }
		private bool holdTrapRemoval;
		private bool holdShovelDig;
		private void Start()
		{
			TouchControlsManager.BindHold(TrapRemoval, held => holdTrapRemoval = held);
			TouchControlsManager.BindHold(InteractShovelDigOver, held => holdShovelDig = held);
		}
		// Holding the interact button frees the player from a bear trap or digs away dirt with the shovel;
		// LadderHit tells the ladder that the player is looking at it.
		private void Update()
		{
			FillBar.fillAmount = ValueClock;
			FillBarShovel.fillAmount = ValueShovel;
			RaycastHit hit;
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, RaycastDis, LS) && !Paused.IsPaused
				&& !falling.isFalling && !PlayerStatus.IsJumpscared)
			{
				GameObject target = hit.collider.gameObject;
				if (target.tag == "BearTrapActivated")
				{
					BearTrapLogic trap = hit.collider.GetComponent<BearTrapLogic>();
					if (trap.TrappedPlayer && !trap.ItemCaughtIt && Trapped)
					{
						TrapRemoval.SetActive(true);
						LadderHit = false;
						if (!holdTrapRemoval) { ValueClock = 0; return; }
						ValueClock += Time.deltaTime * SpeedRev;
						if (ValueClock < 1) return;
						AudioSource.PlayClipAtPoint(PlayerPrefs.GetInt("Textures") == 1 ? KillTrapNM : KillTrap, hit.collider.transform.position);
						Trapped = false;
						Destroy(hit.collider.gameObject);
						ScreenEffects.Hurt = false;
						Player.GetComponent<MobileFPS>().AbleToMove = true;
						return;
					}
				}
				if (target.name == "DirtRemovable")
				{
					InteractShovelDigOver.SetActive(true);
					LadderHit = false;
					if (!holdShovelDig) { ValueShovel = 0; return; }
					if (!ShovelH.activeSelf)
					{
						ValueShovel = 0;
						RayP.StopSetOfTexts();
						RayP.TimedTextInitiate("I need a shovel");
						return;
					}
					ValueShovel += Time.deltaTime * SpeedShovelDig;
					if (ValueShovel < 1) return;
					target.name = "DirtRemovableUsed";
					hit.collider.GetComponent<Dirt>().StartDig();
					return;
				}
				if (target.name == "LadderObject") { LadderHit = true; return; }
			}
			ValueClock = 0;
			holdTrapRemoval = false;
			TrapRemoval.SetActive(false);
			LadderHit = false;
			ValueShovel = 0;
			holdShovelDig = false;
			InteractShovelDigOver.SetActive(false);
		}
}
