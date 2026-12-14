using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/SpecificAnimInitiate.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny 3 Evolved port).
public partial class SpecificAnimInitiate
{
		private void Start()
		{
			if (Anim == null) Anim = GetComponent<Animation>();
		}
		public void PlayAnimation(string name) { Anim.Play(name); }
}
