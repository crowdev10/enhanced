using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public partial class AI_Baby : MonoBehaviour
{
	public Transform SpawnStart;
	[Header("Animation")]
	public Animation Anim;
	public AnimationClip Idle;
	public AnimationClip Walk;
	public AnimationClip Sleep;
	public AnimationClip Attack;
	public AnimationClip Eat;
	public AnimationClip DeadShot;
	public AnimationClip DeadElec;
	[Header("Sounds")]
	public AudioSource LoopBreath;
	public AudioSource Aggro;
	public AudioSource DieRoar;
	public AudioSource BitePlayer;
	public AudioSource Eating;
	public BGManager BGM;
	[Header("Patrol / Routines")]
	public NavMeshAgent Agent;
	public float DistanceStop;
	public float TimerIdle;
	public float TimerMaxIdle;
	public float WalkSpeed;
	public float RunSpeed;
	public int WaypointNumb;
	public int lPointWay;
	public Transform DistantP1;
	public Transform DistantP2;
	public Transform RingBell;
	public Transform OutsideHome;
	public GameObject MeatExistent;
	public Transform PlateRunPoint;
	public float MeatEatingTimer;
	public float FinishMealTimer;
	[Header("Chase / Attack / Death")]
	public bool Neutral;
	public bool Chasing;
	public bool Killed;
	public bool IsBiting;
	public bool Devouring;
	public float TimerChase;
	public float MaxTimerChase;
	public BabyArea BA;
	public GameObject Player;
	public GameObject Pl_Head;
	public PlayerStatus PS;
	public GameObject HeadSlendrina;
	public float FadingSpeed;
	public bool SlendrinaFades;
	public Renderer Head;
	public Renderer Hair;
	public Color StartSlendrinaBody;
	public Color StartSlendrinaHair;
	public AudioSource Screams;
	public AI_Slendrina Slendrina;
	public ClockNoise CS;
	public bool CalledGranny;
	public GameObject BYDoor;
	public GameObject BloodSplat;
	public TeddyHunt TH;
	public EnemyController EC;
	public FadingScreen FS;
	public RegPuzzle PuzzlePlate;
	public Collider[] CollidersBody;
	public GameObject meatHand;
	[Header("Achievement")]
	public float timesFed;
	public string achievementName;
	public Escapes E;
}
