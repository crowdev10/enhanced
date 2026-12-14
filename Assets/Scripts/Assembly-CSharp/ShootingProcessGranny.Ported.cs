using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ShootingProcessGranny.c (Granny 2 Enhanced, IL2CPP x64).
public partial class ShootingProcessGranny
{
		// Granny throws grenades: far (at the player, with a short fuse delay) or close (down at her feet).
		private void Start()
		{
			Anim["ThrowGrenade"].speed = 1.6f;
			Anim["ThrowGrenadeSelf"].speed = 1.6f;
		}
		private void Update()
		{
			GrenadeSP.LookAt(Player.position);
			GrenadeSP2.LookAt(DownPoint.position);
		}
		public void ThrowGrenadeFar()
		{
			GameObject grenade = Instantiate(GrenadeThrow, GrenadeSP.position, GrenadeSP.rotation);
			grenade.GetComponent<GrenadeBoom>().Timer = 1.2f;
			grenade.layer = LayerMask.NameToLayer("Default");
			grenade.GetComponent<Rigidbody>().AddForce(grenade.transform.forward * ForceSendFar, ForceMode.Impulse);
		}
		public void ThrowGrenadeClose()
		{
			GameObject grenade = Instantiate(GrenadeThrow, GrenadeSP2.position, GrenadeSP2.rotation);
			grenade.GetComponent<GrenadeBoom>().Timer = .1f;
			grenade.GetComponent<Rigidbody>().AddForce(grenade.transform.forward * ForceSendClose, ForceMode.Impulse);
		}
		public void DustExplode()
		{
			dustExplosion.SetActive(true);
		}
}
