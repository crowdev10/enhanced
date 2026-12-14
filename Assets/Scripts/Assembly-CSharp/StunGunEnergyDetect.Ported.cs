using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/StunGunEnergyDetect.c (Granny 2 Enhanced, IL2CPP x64).
public partial class StunGunEnergyDetect
{
		// The stun gun's hit effect, coloured by the "Colored_StunGun" shop skin (1 red, 2 pink, 3 yellow, 4 gas, 5 rainbow).
		private void Start()
		{
			switch (PlayerPrefs.GetInt("Colored_StunGun"))
			{
				case 1:
					SetColor(new Color(1f, 0f, 0f, 1f));
					ParticlesElec.startSpeed = 1.8f;
					ElectricSound.pitch = .85f;
					break;
				case 2:
					SetColor(new Color(1f, 0f, 1f, 1f));
					ParticlesElec.playbackSpeed = 3f;
					ParticlesSmoke.playbackSpeed = 1f;
					ElectricSound.pitch = 1.3f;
					ElectricSound.volume = .6f;
					ElectricSound.clip = PinkEnergySound;
					ElectricSound.Play();
					Instantiate(EnergyHitObj, transform.position, Quaternion.identity);
					break;
				case 3:
					SetColor(new Color(1f, .921569f, .0156863f, 1f));
					ParticlesElec.startSpeed = 3f;
					ElectricSound.pitch = 1.21f;
					break;
				case 4:
					SetColor(new Color(0f, 1f, 0f, 1f));
					ParticlesElec.startSpeed = .45f;
					ElectricSound.clip = GassySound;
					ElectricSound.Play();
					break;
				case 5:
					var elec = ParticlesElec.main; elec.startColor = new ParticleSystem.MinMaxGradient(rainbowGradient);
					var smoke = ParticlesSmoke.main; smoke.startColor = new ParticleSystem.MinMaxGradient(rainbowGradient);
					ParticlesElec.playbackSpeed = 3f;
					ParticlesSmoke.playbackSpeed = 1f;
					ParticlesElec.startSpeed = 2.3f;
					ElectricSound.pitch = .98f;
					ElectricSound.volume = .85f;
					ElectricSound.clip = elecRainbowSound;
					ElectricSound.Play();
					break;
			}
			if (PlayerPrefs.GetInt("Textures") != 1) return;
			Instantiate(bloodEffect, transform.position, transform.rotation);
		}
		private void SetColor(Color c)
		{
			ParticlesElec.startColor = c;
			ParticlesSmoke.startColor = c;
		}
}
