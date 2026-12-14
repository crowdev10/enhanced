using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class CartManager : MonoBehaviour
{
	public float WallHealth;
	public GameObject CartMovingAudio;
	public Animation CartAnim;
	public Escapes EscapeManager;
	public EscapeRouteChecks ERC;
	public bool Behind;
	public bool CartMoving;
	public bool Forward;
	public CartHide CartHide;
	public PickRay RayP;
	public GameObject ReverseB;
	public GameObject ForwardB;
	public KeyCode ReverseKey;
	public KeyCode ForwardKey;
	public AudioSource cartBumpBack;
	public AudioSource cartLeverPull;
}
