using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/PickRay.c (Granny 2 Enhanced, IL2CPP x64).
public partial class PickRay
{
		public PickRay() { RaycastDis = 5f; RaycastCheckItemDis = 1f; CanDropDis = true; DropForceItem = 5f; ImpactS2 = 25f; Gun2RayDistance = 25f; AmmoAmount = 1f; }
		private bool shootRequested;
		private bool refuelHeld;
		private void Start()
		{
			TouchControlsManager.BindClick(Ring, () =>
			{
				FallingHolder f = Player != null ? Player.GetComponent<FallingHolder>() : null;
				if (Ring != null && Ring.activeSelf && !Paused.IsPaused && (f == null || !Blocked(f)) && !PlayerStatus.IsJumpscared)
					buttonClicked = true;
			});
			TouchControlsManager.BindClick(Drop1, () =>
			{
				FallingHolder f = Player != null ? Player.GetComponent<FallingHolder>() : null;
				if (Drop1 != null && Drop1.activeSelf && !Paused.IsPaused && (f == null || (!f.isLanding && !f.isFalling)) && !LadderStuff.Climbing && !WJ.IsJumping && !PlayerStatus.IsJumpscared && CanDropDis)
					buttonClicked2 = true;
			});
			TouchControlsManager.BindClick(ShootT, () => shootRequested = true);
			TouchControlsManager.BindClick(ThrowG, () => shootRequested = true);
			TouchControlsManager.BindClick(ShootB2, () => shootRequested = true);
			TouchControlsManager.BindHold(FuelTankButton_Boat, held => refuelHeld = held);
			TouchControlsManager.BindHold(FuelTankButton_Heli, held => refuelHeld = held);
			if (BoatTank != null && BoatTank.UIForTask != null && BoatTank.UIForTask != FuelTankButton_Boat)
				TouchControlsManager.BindHold(BoatTank.UIForTask, held => refuelHeld = held);
			if (HeliTank != null && HeliTank.UIForTask != null && HeliTank.UIForTask != FuelTankButton_Heli)
				TouchControlsManager.BindHold(HeliTank.UIForTask, held => refuelHeld = held);
		}
		private bool ConsumeShootRequest()
		{
			if (!shootRequested) return false;
			shootRequested = false;
			return true;
		}
		private bool Blocked(FallingHolder falling) { return falling.isFalling || falling.isLanding || LadderStuff.Climbing || WJ.IsJumping; }
		private void Update()
		{
			FallingHolder falling = Player.GetComponent<FallingHolder>();
			// Shells in the shotgun.
			AmmoUI1.SetActive(AmmoAmount >= 1);
			AmmoUI2.SetActive(AmmoAmount >= 2);
			UpdateTaser(falling);
			UpdateGrenade(falling);
			UpdateShotgun(falling);
			// Keyboard interact/drop disabled for Touch Controls.
			if (Paused.IsPaused) { shootRequested = false; return; }
			// Key hints are hidden while landing.
			bool hints = !falling.isLanding;
			Space.enabled = hints;
			Shoot1.enabled = hints;
			Shoot2.enabled = hints;
			Throw.enabled = hints;
			AmmoUI1.GetComponent<Image>().enabled = hints;
			AmmoUI2.GetComponent<Image>().enabled = hints;
			Crosshair.enabled = !EButton_Door.gameObject.activeSelf && !EButton_Pick.gameObject.activeSelf;
			if (buttonClicked2 && !PlayerStatus.IsJumpscared && !LadderStuff.Climbing) CheckItemDropping();
			// Too close to a wall to drop or throw anything.
			Vector3 forward = transform.TransformDirection(Vector3.forward);
			UnityEngine.Debug.DrawRay(transform.position, forward * RaycastCheckItemDis, Color.green);
			CanDropDis = !Physics.Raycast(transform.position, forward, RaycastCheckItemDis, GunLayers);
			UnityEngine.Debug.DrawRay(transform.position, forward * RaycastDis, Color.red);
			RaycastHit hit;
			if (!Physics.Raycast(transform.position, forward, out hit, RaycastDis, LayersIncluded) || Blocked(falling) || PlayerStatus.IsJumpscared)
			{
				NothingInSight();
				return;
			}
			Interact(hit);
		}
		private void NothingInSight()
		{
			T_HighlightItem.SetActive(false);
			buttonClicked = false;
			Ring.SetActive(false);
			FuelTankButton_Boat.SetActive(false);
			FuelTankButton_Heli.SetActive(false);
			BoatTank.FillingTank = false;
			HeliTank.FillingTank = false;
		}
		private void Launch(GameObject prefab, Transform from, float force)
		{
			GameObject shot = Instantiate(prefab, from.position, from.rotation);
			shot.GetComponent<Rigidbody>().AddForce(shot.transform.forward * force, ForceMode.Impulse);
		}
		// The stun gun fires one dart per cartridge.
		private void UpdateTaser(FallingHolder falling)
		{
			if (!H_TASER.activeSelf || Paused.IsPaused || !IsCharged) { ShootT.SetActive(false); return; }
			if (ConsumeShootRequest() && !Blocked(falling) && CanDropDis)
			{
				IsCharged = false;
				TaserLoadH.SetActive(false);
				GetComponent<AudioSource>().PlayOneShot(ShootTaser);
				Launch(TaserShot, PosShootTaser, ShootSpeed);
			}
			ShootT.SetActive(true);
		}
		private void UpdateGrenade(FallingHolder falling)
		{
			if (!H_GRE.activeSelf || Paused.IsPaused) { ThrowG.SetActive(false); return; }
			if (ConsumeShootRequest() && !Blocked(falling) && CanDropDis)
			{
				H_GRE.SetActive(false);
				buttonClicked2 = false;
				Drop1.SetActive(false);
				Launch(LethalGrenade, PosThrowGrenade, SpeedForceThrowGrenade);
			}
			ThrowG.SetActive(true);
		}
		private void UpdateShotgun(FallingHolder falling)
		{
			if (!ShotgunPickHand.activeSelf || Paused.IsPaused)
			{
				AmmoCounterUI.SetActive(false);
				ShootB2.SetActive(false);
				return;
			}
			AmmoCounterUI.SetActive(true);
			if (AmmoAmount <= 0)
			{
				ShootB2.SetActive(false);
				if (ConsumeShootRequest()) GetComponent<AudioSource>().PlayOneShot(EmptyGun);
				return;
			}
			if (ConsumeShootRequest() && !Blocked(falling))
			{
				Animation gun = H_DSH.GetComponent<Animation>();
				if ((AmmoAmount == 1 || AmmoAmount == 2) && !gun.isPlaying)
				{
					string clip = AmmoAmount == 1 ? "ShootShootyEmpty" : "ShootShooty";
					AmmoAmount -= 1f;
					gun.Stop();
					gun.Play(clip);
					ShootGun2();
				}
			}
			ShootB2.SetActive(true);
		}
		private void Highlight(string text)
		{
			T_HighlightItem.SetActive(false);
			T_HighlightItem.SetActive(true);
			T_HighlightItem.GetComponent<TMP_Text>().text = text;
			Ring.SetActive(true);
		}
		private bool Clicked()
		{
			if (!buttonClicked) return false;
			buttonClicked = false;
			return true;
		}
		private void Say(string text)
		{
			StopSetOfTexts();
			T_NeedShit.SetActive(true);
			T_NeedShit.GetComponent<TextManager>().Add();
			T_NeedShit.GetComponent<TMP_Text>().text = text;
		}
		private void PickedUp(GameObject held)
		{
			held.SetActive(true);
			Drop1.SetActive(true);
			Ring.SetActive(false);
			GetComponent<AudioSource>().PlayOneShot(PickUp);
		}
		private void Interact(RaycastHit hit)
		{
			GameObject target = hit.collider.gameObject;
			string name = target.name;
			RegPuzzle puzzle = hit.collider.GetComponent<RegPuzzle>();
			if (puzzle && puzzle.enabled)
			{
				AudioSource sound = hit.collider.GetComponent<AudioSource>();
				if (sound == null || !sound.isPlaying)
				{
					T_HighlightItem.SetActive(false);
					Ring.SetActive(true);
					if (Clicked()) puzzle.Interacted();
					return;
				}
			}
			ItemSeedData seed = hit.collider.GetComponent<ItemSeedData>();
			if (seed && seed.itemName == "HeliManual")
			{
				Highlight("Helicopter manual");
				if (!Clicked()) return;
				T_HighlightItem.SetActive(false);
				Destroy(target);
				ManualUI.SetActive(true);
				ERC.TookManual = true;
				Say("You can now control a helicopter");
				return;
			}
			if (seed && seed.itemName == "TaserArrow")
			{
				Highlight("Stun gun cartridge");
				if (!Clicked()) return;
				if (!H_TASER.activeSelf) { Say("I need a stun gun"); return; }
				if (IsCharged) { Say("It's already loaded"); return; }
				TaserLoadH.SetActive(true);
				GetComponent<AudioSource>().PlayOneShot(PickUp);
				IsCharged = true;
				Destroy(target);
				return;
			}
			if (seed && seed.itemName == "Taser")
			{
				Highlight("Stun gun");
				if (!Clicked()) return;
				CheckItemDropping();
				Destroy(target);
				T_HighlightItem.SetActive(false);
				PickedUp(H_TASER);
				return;
			}
			// Regular items come from the inventory definitions.
			if (seed)
			{
				T_HighlightItem.SetActive(false);
				ItemDefs def = Inventory.GetItemDefByName(seed.itemName);
				if (def == null) return;
				T_HighlightItem.SetActive(true);
				T_HighlightItem.GetComponent<TMP_Text>().text = def.textHighlighted;
				Ring.SetActive(true);
				if (!Clicked()) return;
				CheckItemDropping();
				Inventory.PickupItem(seed.itemName);
				Destroy(target);
				T_HighlightItem.SetActive(false);
				Drop1.SetActive(true);
				Ring.SetActive(false);
				return;
			}
			if (name == "ShotgunParentG" || target.tag == "shotgun")
			{
				Highlight("Double barrel shotgun");
				if (!Clicked()) return;
				PickShooty();
				CheckItemDropping();
				// Taking it from Grandpa (or his bedside) leaves him unarmed.
				if (name == "ShotgunParentG" || name == "ShotgunBed") target.SetActive(false);
				else Destroy(target);
				EnemyControl.ShotgunGrandpa.SetActive(false);
				T_HighlightItem.SetActive(false);
				ShotgunPickHand.SetActive(true);
				Drop1.SetActive(true);
				Ring.SetActive(false);
				return;
			}
			if (target.tag == "ammo")
			{
				Highlight("Shotgun ammo");
				if (!Clicked()) return;
				if (!ShotgunPickHand.activeSelf) { Say("I need a shotgun"); return; }
				Animation gun = H_DSH.GetComponent<Animation>();
				if (AmmoAmount == 0 && !gun.isPlaying) { Load(gun, "Load_0", target); return; }
				if (AmmoAmount == 1 && !gun.isPlaying) { Load(gun, "Reload", target); return; }
				if (AmmoAmount == 2) Say("It's already loaded");
				return;
			}
			// Refuelling: hold the interact key with the gas can at the boat or helicopter tank.
			if (name == "BoatTanklockParent" && !BoatTank.FilledUp)
			{
				T_HighlightItem.SetActive(false);
				if (!BoatTank.OpenedTank)
				{
					BoatTank.TankLockAnimated.Play("tanklockOpen");
					BoatTank.OpenedTank = true;
				}
				Refuel(BoatTank);
				return;
			}
			if (name == "FuelCollider-Helicopter" && !HeliTank.FilledUp)
			{
				T_HighlightItem.SetActive(false);
				Refuel(HeliTank);
				return;
			}
			if (name == "DoorHouseSecurity")
			{
				DoorLogic door = hit.collider.GetComponent<DoorLogic>();
				if (!hit.collider.GetComponent<Animation>().isPlaying && door.Locked && door.Closed)
				{
					T_HighlightItem.SetActive(false);
					Ring.SetActive(true);
					if (!Clicked()) return;
					if (!H_SEC.activeSelf) { Say("I need a security key"); door.OpeningClosingAttempts(); return; }
					StopSetOfTexts();
					Ring.SetActive(false);
					door.Locked = false;
					hit.collider.GetComponent<AudioSource>().PlayOneShot(DoorUnlockSecurity);
					door.OpeningClosingAttempts();
					target.name = "DoorHouse";
					return;
				}
			}
			if (name == "PicturePlacingLogic")
			{
				T_HighlightItem.SetActive(false);
				Ring.SetActive(true);
				if (!Clicked()) return;
				// The painting pieces go back one at a time.
				GameObject piece = H_PP1.activeSelf ? PC.P1 : H_PP2.activeSelf ? PC.P2 : H_PP3.activeSelf ? PC.P3 : null;
				if (piece == null) { Say("There are missing painting pieces"); return; }
				(H_PP1.activeSelf ? H_PP1 : H_PP2.activeSelf ? H_PP2 : H_PP3).SetActive(false);
				Drop1.SetActive(false);
				piece.SetActive(true);
				StopSetOfTexts();
				return;
			}
			if (name == "CollisionDoorHandleLeave")
			{
				AudioSource handle = hit.collider.GetComponent<AudioSource>();
				if (!handle.isPlaying)
				{
					T_HighlightItem.SetActive(false);
					Ring.SetActive(true);
					if (!Clicked()) return;
					if (!ERC.DoorAvailable) { Say("I can't escape yet"); handle.Play(); return; }
					Drop1.SetActive(false);
					StopSetOfTexts();
					Ring.SetActive(false);
					GetComponent<AudioSource>().PlayOneShot(UnlockDoor);
					Escapes.EscapeDoor();
					return;
				}
			}
			// A door lock can be put on a closed, unlocked door.
			DoorLock_Obstacle obstacle = hit.collider.GetComponent<DoorLock_Obstacle>();
			if (!obstacle) obstacle = hit.collider.GetComponentInParent<DoorLock_Obstacle>();
			if (obstacle && obstacle.Door && !obstacle.Door.AnimatedObject.isPlaying && obstacle.Door.Closed && !obstacle.Door.Locked && H_DOORLOCK.activeSelf)
			{
				T_HighlightItem.SetActive(false);
				Ring.SetActive(true);
				if (!Clicked()) return;
				Drop1.SetActive(false);
				H_DOORLOCK.SetActive(false);
				obstacle.PlaceLock();
				StopSetOfTexts();
				return;
			}
			if (name == "DoorLockInPlace(Clone)" && !hit.collider.GetComponent<AudioSource>().isPlaying)
			{
				T_HighlightItem.SetActive(false);
				Ring.SetActive(true);
				if (!Clicked()) return;
				CheckItemDropping();
				Destroy(target);
				T_HighlightItem.SetActive(false);
				PickedUp(H_DOORLOCK);
				return;
			}
			NothingInSight();
		}
		private void Refuel(TankHandler tank)
		{
			if (H_GAS.activeSelf)
			{
				tank.UIForTask.SetActive(true);
				Ring.SetActive(false);
				tank.FillingTank = refuelHeld;
				return;
			}
			refuelHeld = false;
			if (Clicked()) Say("I need a gasoline can");
			Ring.SetActive(true);
			tank.UIForTask.SetActive(false);
			tank.FillingTank = false;
		}
		private void Load(Animation gun, string clip, GameObject shells)
		{
			AmmoAmount += 1f;
			T_HighlightItem.SetActive(false);
			gun.Stop();
			gun.Play(clip);
			Destroy(shells);
			buttonClicked = false;
		}
		// Picking up the shotgun shows its load state.
		public void PickShooty()
		{
			MoreAmmo.SetActive(true);
			Animation gun = H_DSH.GetComponent<Animation>();
			if (AmmoAmount == 0) { gun.Stop(); gun.CrossFade("PickUpShootyEmpty"); }
			else if (AmmoAmount == 1 || AmmoAmount == 2) { gun.Stop(); gun.CrossFade("PickUpShooty"); }
		}
		private void Blood(RaycastHit hit)
		{
			Instantiate(ImpactLord, hit.point, hit.transform.rotation);
			Instantiate(BloodEffect, hit.point, hit.transform.rotation);
		}
		public void ShootGun2()
		{
			Vector3 forward = RayShoot2.TransformDirection(Vector3.forward);
			ShootHead.Play("shootGun");
			Instantiate(MuzzleFront, DropP.position, DropP.transform.rotation);
			// The blast is loud.
			Instantiate(Noisy1, Player.transform.position, Player.transform.rotation);
			Instantiate(Noisy2, Player.transform.position, Player.transform.rotation);
			RaycastHit hit;
			if (!Physics.Raycast(RayShoot2.position, forward, out hit, Gun2RayDistance, GunLayers)) return;
			if (IsPOWER) Instantiate(ExplosionGas, hit.point, hit.collider.transform.rotation);
			AudioSource.PlayClipAtPoint(ImpactSound, hit.point);
			GameObject target = hit.collider.gameObject;
			string name = target.name;
			// Candlesticks get knocked over.
			if (name == "CandleStick" || name == "CandleStick2" || name == "CandleStickCellar") hit.collider.GetComponent<Rigidbody>().isKinematic = false;
			if (target.tag == "BearTrapActivated") hit.collider.GetComponent<BearTrapLogic>().ShootGun();
			if (target.tag == "bloodshootable") Instantiate(BloodEffect, hit.point, hit.transform.rotation);
			if (name == "GrandpaHitBodySofa")
			{
				// Grandpa napping.
				if (!EnemyControl.GrandpaKilled && !EnemyControl.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer) EnemyControl.GrandpaDeathSBed();
				Blood(hit);
			}
			if (target.tag == "granpa")
			{
				if (!EnemyControl.GrandpaKilled && !EnemyControl.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer) EnemyControl.GrandpaDeathS();
				Blood(hit);
			}
			if (target.tag == "granny")
			{
				if (!EnemyControl.GrannyKilled && !EnemyControl.Granny.GetComponent<AI_Granny>().CaughtPlayer) EnemyControl.GrannyDeathS();
				Blood(hit);
			}
			// Gas cans go up.
			ItemSeedData seed = target.GetComponent<ItemSeedData>();
			if (seed && seed.itemName == "Gas")
			{
				Instantiate(ExplosionGas, hit.collider.transform.position, hit.collider.transform.rotation);
				Destroy(target);
			}
			if (name == "ShootButtonCollider") hit.collider.GetComponent<ButtonShootableAttic>().OpenGrid();
			if (name == "PlateHit") hit.collider.GetComponent<PlateEnemy>().PlateKill();
			BabyDetectors baby = hit.collider.GetComponent<BabyDetectors>();
			if (baby && !baby.BabyAI.Killed) baby.UnaliveGun();
			NosDetectors nos = hit.collider.GetComponent<NosDetectors>();
			if (nos)
			{
				nos.Injure();
				Instantiate(BloodEffect, hit.point, hit.transform.rotation);
			}
			PissedOffMonster monster = target.GetComponent<PissedOffMonster>();
			if (monster) monster.HurtMonster();
			if (hit.collider == null) return;
			Rigidbody body = hit.collider.GetComponent<Rigidbody>();
			if (body != null) body.AddForce(forward * ImpactS2, ForceMode.Impulse);
		}
		private void HandleButtonClick() { buttonClicked = true; }
		private void HandleButtonClick1() { buttonClicked2 = true; }
		public void DeathAction()
		{
			CheckItemDropping();
			TextManager text = T_NeedShit.GetComponent<TextManager>();
			if (text == null) return;
			text.Stop();
			T_HighlightItem.SetActive(false);
			ShootT.SetActive(false);
			ThrowG.SetActive(false);
			ShootB2.SetActive(false);
		}
		// The stun gun and shotgun are their own drops; everything else goes through the inventory.
		public void CheckItemDropping()
		{
			if (H_TASER.activeSelf)
			{
				H_TASER.SetActive(false);
				GameObject taser = Instantiate(IsCharged ? TaserDropFull : TaserDrop, DropP.position, DropP.rotation);
				taser.GetComponent<Rigidbody>().AddForce(taser.transform.forward * DropForceItem, ForceMode.Impulse);
				buttonClicked2 = false;
				Drop1.SetActive(false);
				return;
			}
			if (!ShotgunPickHand.activeSelf)
			{
				buttonClicked2 = false;
				Drop1.SetActive(false);
				Inventory.DropLogic();
				return;
			}
			ShotgunPickHand.SetActive(false);
			buttonClicked2 = false;
			Drop1.SetActive(false);
			GameObject dropped = Instantiate(ShotgunDrop, DropP.position, DropP.rotation);
			ShotgunHandMain.localPosition = ShotgunHandMain_ZeroPos;
			ShotgunHandMain.localEulerAngles = ShotgunHandMain_ZeroRot;
			Vector3 pipes = ShotgunHandPipes.localEulerAngles;
			ShotgunHandPipes.localEulerAngles = new Vector3(9.6f, pipes.y, pipes.z);
			Rigidbody body = dropped.GetComponent<Rigidbody>();
			if (body != null) body.AddForce(dropped.transform.forward * DropForceItem, ForceMode.Impulse);
		}
		public void FellObjectCellar() { TimedTextInitiate("Item fell out of bounds. It has been teleported in the basement"); }
		public void FellObjectSewer() { TimedTextInitiate("Item fell in the water and it is now in the sewer"); }
		public void OffHoldingItemLogic() { buttonClicked2 = false; Drop1.SetActive(false); }
		public void TimedTextInitiate(string t)
		{
			TextManager text = T_NeedShit.GetComponent<TextManager>();
			if (text == null) return;
			text.Stop();
			T_NeedShit.SetActive(true);
			text.Add();
			TMP_Text label = T_NeedShit.GetComponent<TMP_Text>();
			if (label != null) label.text = t;
		}
		public void StopSetOfTexts()
		{
			TextManager text = T_NeedShit.GetComponent<TextManager>();
			if (text != null) text.Stop();
		}
		public void TurnOffItemTexts() { T_HighlightItem.SetActive(false); }
		public void ClearEscapePrompts()
		{
			StopSetOfTexts();
			T_HighlightItem.SetActive(false);
			T_NeedShit.SetActive(false);
			Ring.SetActive(false);
			Drop1.SetActive(false);
			buttonClicked = false;
			buttonClicked2 = false;
		}
}
