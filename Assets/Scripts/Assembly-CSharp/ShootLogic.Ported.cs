using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ShootLogic.c (Granny 2 Enhanced, IL2CPP x64).
public partial class ShootLogic
{
		public ShootLogic() { CanPlayerGetShoot = true; }
		// Grandpa's shotgun: while he aims, his spine turns to the player; a shot travels along the barrel ray and hits the
		// player (death), Granny, a gas canister (explodes) or anything else (impact, pushes rigidbodies).
		private void Update()
		{
			AI_Grandpa grandpa = EC.Grandpa.GetComponent<AI_Grandpa>();
			if (grandpa.IsShooting)
			{
				Vector3 dir = (Player.position - SpineGrandpa.position).normalized;
				SpineGrandpa.TransformDirection(Vector3.forward);
				SpineGrandpa.rotation = Quaternion.Slerp(SpineGrandpa.rotation, Quaternion.LookRotation(dir, Vector3.up), Time.deltaTime * 5f);
			}
			if (!Shooting) { Distance = 0; return; }
			Distance += Time.deltaTime * ShootSpeed;
			Rotater.LookAt(Target);
			Debug.DrawRay(Rotater.position, Rotater.forward * Distance, new Color(0f, 1f, 0f, 1f));
			RaycastHit hit;
			if (!Physics.Raycast(Rotater.position, Rotater.forward, out hit, Distance, LayersShoot)) return;
			if (grandpa.IsDying) return;
			GameObject target = hit.collider.gameObject;
			FallingHolder falling = Status.Player.GetComponent<FallingHolder>();
			if (target.tag == "Player" && !WJ.IsJumping && !Status.Killed && !falling.isFalling && !falling.isLanding && !grandpa.IsDying && CanPlayerGetShoot)
			{
				Instantiate(Impactus, hit.point, Quaternion.identity);
				Instantiate(BloodEffect, hit.point, Quaternion.identity);
				AudioSource.PlayClipAtPoint(ImpactS, hit.point);
				Shooting = false;
				Status.NormalDeath(false);
				if (PlayerPrefs.GetInt("Granny") == 1) EC.Granny.GetComponent<AI_Granny>().StopAI();
			}
			else if (target.tag == "granny" && !Status.IsJumpscared)
			{
				Instantiate(BloodEffect, hit.point, Quaternion.identity);
				AudioSource.PlayClipAtPoint(ImpactS, hit.point);
				Shooting = false;
				EC.GrannyDeathS();
			}
			else
			{
				ItemSeedData seed = target.GetComponent<ItemSeedData>();
				if (seed && seed.itemName == "Gas")
				{
					Instantiate(ExplosionGas, hit.collider.transform.position, hit.collider.transform.rotation);
					Destroy(hit.collider.gameObject);
				}
				else
				{
					Instantiate(SpawnImpact, hit.point, Quaternion.identity);
					Rigidbody body = hit.collider.GetComponent<Rigidbody>();
					if (body != null) body.AddForce(Rotater.forward, ForceMode.Impulse);
					AudioSource.PlayClipAtPoint(ImpactS, hit.point);
					Shooting = false;
				}
			}
			Debug.Log(hit.collider.gameObject.name);
		}
		public void Shoot()
		{
			Shooting = true;
			Shot.Play();
			Instantiate(Smoke, Spawner.position, Spawner.rotation);
		}
}
