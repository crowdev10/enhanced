using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/GasExplosion.c (Granny 2 Enhanced, IL2CPP x64).
public partial class GasExplosion
{
		public GasExplosion() { RadiusImpact = 20f; PushImpact = 15f; CanKillPlayer = true; }
		// A gas canister explosion: kills Granny/Grandpa (also asleep on the sofa), the player, the baby, hurts the Nos and
		// the pissed-off monsters, and pushes rigidbodies away inside RadiusImpact.
		private void Start()
		{
			PlayerStatus = GameObject.Find("PlayerManage");
			foreach (Collider hit in Physics.OverlapSphere(transform.position, RadiusImpact))
			{
				if (hit.tag == "granny")
				{
					EnemyController ec = GameObject.Find("EnemyController").GetComponent<EnemyController>();
					if (!ec.GrannyKilled && !ec.Granny.GetComponent<AI_Granny>().CaughtPlayer)
					{
						ec.GrannyDeathS();
						GameObject impact = Instantiate(ImpactObject, transform.position, Quaternion.identity);
						impact.GetComponent<ImpactBodies>().PushImpact = 12f;
					}
				}
				if (hit.tag == "granpa")
				{
					EnemyController ec = GameObject.Find("EnemyController").GetComponent<EnemyController>();
					if (!ec.GrandpaKilled && !ec.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer)
					{
						ec.GrandpaDeathS();
						GameObject impact = Instantiate(ImpactObject, transform.position, Quaternion.identity);
						impact.GetComponent<ImpactBodies>().PushImpact = 12f;
					}
				}
				Rigidbody body = hit.GetComponent<Rigidbody>();
				if (CanKillPlayer && hit.tag == "Player")
				{
					PlayerStatus status = PlayerStatus.GetComponent<PlayerStatus>();
					if (!status.Killed && status.Player.activeSelf) status.NormalDeath(false);
				}
				PissedOffMonster monster = hit.gameObject.GetComponent<PissedOffMonster>();
				if (monster) monster.HurtMonster();
				BabyDetectors baby = hit.gameObject.GetComponent<BabyDetectors>();
				if (baby && !baby.BabyAI.Killed) baby.UnaliveGun();
				NosDetectors nos = hit.gameObject.GetComponent<NosDetectors>();
				if (nos) nos.Injure();
				if (hit.gameObject.name == "GrandpaHitBodySofa")
				{
					EnemyController ec = GameObject.Find("EnemyController").GetComponent<EnemyController>();
					if (!ec.GrandpaKilled && !ec.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer) ec.GrandpaDeathSBed();
				}
				if (body != null) body.AddForce((hit.transform.position - transform.position).normalized * PushImpact, ForceMode.Impulse);
			}
		}
		private void Update()
		{
			PlayerStatus = GameObject.Find("PlayerManage");
		}
}
