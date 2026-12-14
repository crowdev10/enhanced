using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class SquidAttack : MonoBehaviour
{
	public bool GotIn;
	public float TimerCatch;
	public AudioClip Splash;
	public GameObject Monster;
	public Animation MonsterAnim;
	public Transform CatchPlayerPos;
	public AudioSource AttackS;
	public PlayerStatus PS;
	public GameObject SplashRev;
	public Transform PosBack;
	public AI_Granny Granny;
	public AI_Grandpa Grandpa;
	public FootStep F;
}
