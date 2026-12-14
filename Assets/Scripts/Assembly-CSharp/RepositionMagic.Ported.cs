using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/RepositionMagic.c (Granny 2 Enhanced, IL2CPP x64).
public partial class RepositionMagic
{
		public void ChangePositionAction()
		{
			if (!isLocal) transform.position = newPosition;
			else transform.localPosition = newPosition;
		}
}
