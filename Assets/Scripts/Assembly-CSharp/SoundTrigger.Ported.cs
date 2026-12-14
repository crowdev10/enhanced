using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SoundTrigger.c (Granny 2 Enhanced, IL2CPP x64).
public partial class SoundTrigger
{
		private void Start()
		{
			SpawnBack = GameObject.Find("ObjectResetPoint");
			SpawnBackSewer = GameObject.Find("ObjectResetPointMonster");
		}
		// A dropped item landing: on the floor it makes a noise Granny (and optionally Grandpa) hears; on "Noice" surfaces
		// only the sound; in water it stops (and may sink away); items that fall through the map are put back.
		private void OnTriggerEnter(Collider other)
		{
			GameObject hit = other.gameObject;
			if (hit.name == "CarpetObject" && !HouseMaterial) { Destroy(gameObject); return; }
			if (hit.tag == "water")
			{
				Stopped = true;
				if (!WaterDes) return;
				gameObject.AddComponent<DestroyTimer>();
				GetComponent<DestroyTimer>().TimeW = 15;
				return;
			}
			if (hit.tag == "golv" && hit.name != "CarpetObject")
			{
				if (Stopped) return;
				Instantiate(NoiseOBJ_Granny, transform.position, transform.rotation);
				if (!OnlyOnce)
				{
					if (DestroyOnSound) gameObject.AddComponent<DestroyTimer>();
					PlayRandomSound();
				}
				else if (TimesDropped == 0)
				{
					PlayRandomSound();
					if (DestroyOnSound) gameObject.AddComponent<DestroyTimer>();
					transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
					TimesDropped = 1;
				}
				if (AlertsGrandpa) Instantiate(NoiseOBJ_Grandpa, transform.position, transform.rotation);
				return;
			}
			if (hit.tag == "Noice")
			{
				if (Stopped) return;
				if (!OnlyOnce)
				{
					if (DestroyOnSound) gameObject.AddComponent<DestroyTimer>();
					PlayRandomSound();
				}
				else if (TimesDropped == 0)
				{
					PlayRandomSound();
					if (DestroyOnSound)
					{
						gameObject.AddComponent<DestroyTimer>();
						GetComponent<DestroyTimer>().TimeW = 15;
					}
					transform.parent.gameObject.layer = LayerMask.NameToLayer("Door");
					TimesDropped = 1;
				}
				return;
			}
			bool house = hit.name == "ResetFloor";
			if (!house && hit.name != "ResetFloorBY") return;
			// Fell out of the map: back to the house reset point (or the monster/sewer one from the backyard).
			Transform parent = transform.parent;
			Rigidbody body = parent.GetComponent<Rigidbody>();
			body.isKinematic = true;
			body.linearVelocity = Vector3.zero;
			parent.position = (house ? SpawnBack : SpawnBackSewer).transform.position;
			body.isKinematic = false;
			GameObject ray = GameObject.Find("PickRay");
			if (ray == null) return;
			PickRay pick = ray.GetComponent<PickRay>();
			if (house) pick.FellObjectCellar();
			else pick.FellObjectSewer();
		}
		// Plays one of Sounds from a separate, self-destroying object so the sound outlives the item.
		public void PlayRandomSound()
		{
			if (Sounds.Length == 0) return;
			int i = UnityEngine.Random.Range(0, Sounds.Length);
			GameObject go = new GameObject("SoundDrop" + transform.parent.name);
			go.transform.position = transform.position;
			AudioSource source = go.AddComponent<AudioSource>();
			source.clip = Sounds[i];
			AudioSource mine = GetComponent<AudioSource>();
			source.volume = mine.volume;
			source.pitch = mine.pitch;
			source.spatialBlend = mine.spatialBlend;
			source.minDistance = mine.minDistance;
			source.maxDistance = mine.maxDistance;
			SoundSelfDestruct destruct = go.AddComponent<SoundSelfDestruct>();
			destruct.Audio = source;
			source.Play();
			destruct.AbleToDestruct = true;
		}
}
