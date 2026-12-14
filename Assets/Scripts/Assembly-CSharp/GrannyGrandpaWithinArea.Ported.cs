using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/GrannyGrandpaWithinArea.c (Granny 2 Enhanced, IL2CPP x64).
public partial class GrannyGrandpaWithinArea
{
		private void OnTriggerStay(Collider other)
		{
			if (other.gameObject.tag == "granpa") Grandpa.InSecurityRoom = true;
			if (other.gameObject.tag == "granny") Granny.InSecurityRoom = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "granpa") Grandpa.InSecurityRoom = false;
			if (other.gameObject.tag == "granny") Granny.InSecurityRoom = false;
		}
}
