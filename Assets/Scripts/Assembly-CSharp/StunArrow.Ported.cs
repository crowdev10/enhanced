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

// Ported from Annotated-Pseudocode/StunArrow.c (Granny 2 Enhanced, IL2CPP x64).
public partial class StunArrow
{
		// A taser dart: stuns Granny or Grandpa (sticks to them), kills the baby, or electrocutes Grandpa asleep on the sofa.
		private void Start()
		{
			EC = GameObject.Find("EnemyController");
			StartCoroutine(TimerStop());
		}
		private void OnTriggerEnter(Collider other)
		{
			if (DidTheJob) return;
			EnemyController ec = EC.GetComponent<EnemyController>();
			if (other.gameObject.tag == "granny")
			{
				AI_Granny granny = ec.Granny.GetComponent<AI_Granny>();
				if (!granny.CaughtPlayer && !granny.IsDying && !ec.GrannyKilled)
				{
					DidTheJob = true;
					granny.ShootElectric();
					Stick(other, true);
				}
			}
			if (other.gameObject.tag == "granpa")
			{
				AI_Grandpa grandpa = ec.Grandpa.GetComponent<AI_Grandpa>();
				if (!grandpa.CaughtPlayer && !grandpa.IsDying && !ec.GrandpaKilled)
				{
					DidTheJob = true;
					grandpa.ShootElectric();
					Stick(other, true);
				}
			}
			BabyDetectors baby = other.gameObject.GetComponent<BabyDetectors>();
			if (baby && !baby.BabyAI.Killed)
			{
				baby.BabyAI.UnaliveBaby(baby.BabyAI.DeadElec);
				DidTheJob = true;
				Stick(other, false);
			}
			if (other.gameObject.name == "GrandpaHitBodySofa")
			{
				if (!ec.GrandpaKilled && !ec.Grandpa.GetComponent<AI_Grandpa>().CaughtPlayer) ec.GrandpaDeathBedElectro();
				DidTheJob = true;
			}
		}
		private void Stick(Collider other, bool enemy)
		{
			DustElectric.SetActive(true);
			GetComponent<Rigidbody>().isKinematic = true;
			transform.parent = other.gameObject.transform;
			StartCoroutine(enemy ? TimerGo() : TimerGoShort());
		}
		// Darts that hit nothing stop counting after 4 seconds.
		private IEnumerator TimerStop()
		{
			yield return new WaitForSeconds(4f);
			DidTheJob = true;
		}
		private IEnumerator TimerGo()
		{
			yield return new WaitForSeconds(2.3f);
			transform.parent = null;
			GetComponent<Rigidbody>().isKinematic = false;
			yield return new WaitForSeconds(1.5f);
			DustElectric.SetActive(false);
		}
		private IEnumerator TimerGoShort()
		{
			yield return new WaitForSeconds(1.3f);
			transform.parent = null;
			GetComponent<Rigidbody>().isKinematic = false;
			yield return new WaitForSeconds(2f);
			DustElectric.SetActive(false);
		}
		public void InitiateDrop()
		{
			transform.parent = null;
			DustElectric.SetActive(false);
			GetComponent<Rigidbody>().isKinematic = false;
		}
}
