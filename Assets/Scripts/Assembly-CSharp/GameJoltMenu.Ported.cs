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

// Ported from Annotated-Pseudocode/GameJoltMenu.c (Granny 2 Enhanced, IL2CPP x64).
public partial class GameJoltMenu
{
		public GameJoltMenu() { AvailableToTrophy = true; }
		private static readonly (string pref, int id)[] trophyPrefs = {
			("HARD_ESC", 0x464d9), ("HARD_Both", 0x464da), ("AllRoutes", 0x464db), ("EX_ESC", 0x464dc), ("EX_HELI", 0x464dd),
			("EX_BOAT", 0x464de), ("EX_NoDying", 0x464df), ("IM_ESC", 0x464e0), ("IM_Seeds", 0x464e1), ("IM_NoDying", 0x464e2),
			("IM_AllRoutes", 0x464e3), ("EX_DOOR", 0x4b88a), ("EX_CART", 0x4b88b), ("EX_Grenades", 0x4b88c), ("EX_Baby", 0x4b88d),
			("EX_NoKilling", 0x4b88e), ("EX_NoMaiden", 0x4b88f), ("EX_AllRoutesExtras", 0x4b891), ("IM_DOOR", 0x4b892),
			("IM_BOAT", 0x4b893), ("IM_HELI", 0x4b894), ("IM_CART", 0x4b895)
		};
		private void Start()
		{
			StartCoroutine(AvailabilityGone());
		}
		// Game Jolt: shows the signed-in user, syncs trophies and unlocked skins ("unlocked_skins") with the cloud once per
		// session, and (in the first 6 seconds) unlocks the trophies for achievements already earned locally.
		private void Update()
		{
#if UNITY_ANDROID
			if (UsernameText != null) UsernameText.text = "Not signed in";
			sessionSynced = false;
			return;
#else
			var api = GameJolt.API.GameJoltAPI.Instance;
			// Restoration guard: the GameJolt API object is missing when the menu runs in the editor.
			if (api == null || api.CurrentUser == null)
			{
				UsernameText.text = "Not signed in";
				sessionSynced = false;
			}
			else
			{
				UsernameText.text = "Signed in as: " + api.CurrentUser.Name;
				if (!sessionSynced)
				{
					sessionSynced = true;
					GameJolt.API.Trophies.Get(trophies =>
					{
						if (trophies == null) return;
						bool changed = false;
						foreach (var trophy in trophies)
						{
							if (trophy == null || !trophy.Unlocked) continue;
							string key = KeyGrabTrophyID(trophy.ID);
							if (!string.IsNullOrEmpty(key) && PlayerPrefs.GetInt(key) != 1) { PlayerPrefs.SetInt(key, 1); changed = true; }
						}
						if (changed) PlayerPrefs.Save();
					});
					GameJolt.API.DataStore.Get("unlocked_skins", false, SyncSkins);
				}
			}
			if (!AvailableToTrophy || api == null || api.CurrentUser == null) return;
			foreach (var t in trophyPrefs) if (PlayerPrefs.GetInt(t.pref) == 1) GameJolt.API.Trophies.Unlock(t.id);
#endif
		}
		// Cloud skins: unlocks the skins saved in the cloud locally, then uploads the local ones the cloud lacks.
		private void SyncSkins(string cloudJson)
		{
#if !UNITY_ANDROID
			var data = new CloudSkinData { skinKeys = new List<string>() };
			if (!string.IsNullOrEmpty(cloudJson))
			{
				data = JsonUtility.FromJson<CloudSkinData>(cloudJson);
				if (data == null || data.skinKeys == null) return;
				bool unlocked = false;
				foreach (string key in data.skinKeys) if (PlayerPrefs.GetInt(key) != 1) { PlayerPrefs.SetInt(key, 1); unlocked = true; }
				if (unlocked) PlayerPrefs.Save();
			}
			if (skinsPossibility == null) return;
			bool added = false;
			foreach (string key in skinsPossibility)
			{
				if (PlayerPrefs.GetInt(key) != 1) continue;
				if (!data.skinKeys.Contains(key)) { data.skinKeys.Add(key); added = true; }
			}
			if (added) GameJolt.API.DataStore.Set("unlocked_skins", JsonUtility.ToJson(data), false, success => { });
#endif
		}
		public void SkinToCloud(string newSkinKey)
		{
#if !UNITY_ANDROID
			GameJolt.API.DataStore.Get("unlocked_skins", false, cloudJson =>
			{
				var data = new CloudSkinData { skinKeys = new List<string>() };
				if (!string.IsNullOrEmpty(cloudJson)) data = JsonUtility.FromJson<CloudSkinData>(cloudJson);
				if (data == null || data.skinKeys == null || data.skinKeys.Contains(newSkinKey)) return;
				data.skinKeys.Add(newSkinKey);
				GameJolt.API.DataStore.Set("unlocked_skins", JsonUtility.ToJson(data), false, success =>
				{
					if (success) UnityEngine.Debug.Log("Cloud saved new skin unlock: " + newSkinKey);
				});
			});
#endif
		}
		private string KeyGrabTrophyID(int id)
		{
			foreach (var t in trophyPrefs) if (t.id == id) return t.pref;
			return null;
		}
		private IEnumerator AvailabilityGone()
		{
			yield return new WaitForSeconds(6f);
			AvailableToTrophy = false;
		}
		public void SignInStart()
		{
#if !UNITY_ANDROID
			GameJolt.UI.GameJoltUI.Instance.ShowSignIn();
#endif
		}
		public void UnlockTrophy(int t)
		{
#if !UNITY_ANDROID
			GameJolt.API.Trophies.Unlock(t);
#endif
		}
}
