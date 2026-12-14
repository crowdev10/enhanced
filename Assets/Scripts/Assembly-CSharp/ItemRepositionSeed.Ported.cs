using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ItemRepositionSeed.c (Granny 2 Enhanced, IL2CPP x64).
public partial class ItemRepositionSeed
{
		// Seed system: each item has a named spot under this object; the first item that touches it moves there.
		public void Awake()
		{
			itemMap = new Dictionary<string, (Transform item, string spotName)>();
			itemMap.Add("Pliers", (Pliers, "SpotReposition_Pliers"));
			itemMap.Add("PDKey", (PDKey, "SpotReposition_PDKey"));
			itemMap.Add("SafeKey", (SafeKey, "SpotReposition_SafeKey"));
			itemMap.Add("WPKey", (WPKey, "SpotReposition_WPKey"));
			itemMap.Add("Gas", (Gas, "SpotReposition_Gas"));
			itemMap.Add("Wrench", (Wrench, "SpotReposition_Wrench"));
			itemMap.Add("HandWheel", (HandWheel, "SpotReposition_HandWheel"));
			itemMap.Add("Handle", (Handle, "SpotReposition_Handle"));
			itemMap.Add("Taser", (Taser, "SpotReposition_Taser"));
			itemMap.Add("DoorLock", (DoorLock, "SpotReposition_DoorLock"));
			itemMap.Add("BoatKey", (BoatKey, "SpotReposition_BoatKey"));
			itemMap.Add("SparkPlug", (SparkPlug, "SpotReposition_SparkPlug"));
			itemMap.Add("BoatWheel", (BoatWheel, "SpotReposition_BoatWheel"));
			itemMap.Add("Fuse", (GlassFuse, "SpotReposition_GlassFuse"));
			itemMap.Add("HeliKey", (HeliKey, "SpotReposition_HeliKey"));
			itemMap.Add("DuctTape", (DuctTape, "SpotReposition_DuctTape"));
			itemMap.Add("HeliManual", (Manual, "SpotReposition_Manual"));
			itemMap.Add("SecKey", (SecKey, "SpotReposition_SecKey"));
			itemMap.Add("CrowBar", (Crowbar, "SpotReposition_Crowbar"));
			itemMap.Add("EXLock", (EXLock, "SpotReposition_EXLock"));
			itemMap.Add("Shovel", (Shovel, "SpotReposition_Shovel"));
			itemMap.Add("Wheels", (Wheels, "SpotReposition_Wheels"));
			itemMap.Add("Lever", (Lever, "SpotReposition_Lever"));
			itemMap.Add("Glove", (Glove, "SpotReposition_Glove"));
		}
		public void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.layer != LayerMask.NameToLayer("Item") || RepositionedItem) return;
			ItemSeedData data = other.GetComponent<ItemSeedData>();
			if (data == null) return;
			if (itemMap.TryGetValue(data.itemName, out var entry))
			{
				Transform spot = FindChildByName(transform, entry.spotName);
				if (spot != null && entry.item != null)
				{
					entry.item.position = spot.position;
					if (data.itemName == "Taser")
					{
						// The taser's dart comes along to its own spot.
						entry.item.rotation = spot.rotation;
						TaserArrow.parent = null;
						Transform arrowSpot = FindChildByName(transform, "SpotReposition_TaserArrow");
						TaserArrow.position = arrowSpot.position;
						TaserArrow.rotation = arrowSpot.rotation;
					}
					else entry.item.rotation = spot.rotation;
					RepositionedItem = true;
				}
			}
			if (Rigid) other.GetComponent<Rigidbody>().isKinematic = false;
		}
		public Transform FindChildByName(Transform parent, string name)
		{
			foreach (Transform child in parent) if (child.name == name) return child;
			return null;
		}
}
