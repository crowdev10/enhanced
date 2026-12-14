using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/BabyDetectors.c (Granny 2 Enhanced, IL2CPP x64).
public partial class BabyDetectors
{
		public void UnaliveGun()
		{
			BabyAI.UnaliveBaby(BabyAI.DeadShot);
		}
		public void UnaliveTaserGun()
		{
			BabyAI.UnaliveBaby(BabyAI.DeadElec);
		}
}
