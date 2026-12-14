using System;

using System.Collections;

using System.Collections.Generic;

using TMPro;

using UnityEngine;

using UnityEngine.AI;

using UnityEngine.SceneManagement;

using UnityEngine.UI;



// Ported from Annotated-Pseudocode/HE_Spawn.c (Granny 2 Enhanced, IL2CPP x64; reused from the Granny Legacy port).

public partial class HE_Spawn
{
	public void EnterF1()
	{
		Floor1 = true;
		Floor2 = false;
	}

	public void EnterF2()
	{
		Floor1 = false;
		Floor2 = true;
	}
}
