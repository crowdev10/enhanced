using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors.BoneControllers;

public partial class AI_Nos : MonoBehaviour
{
	[Header("Animation")]
	public Animation Anim;
	public AnimationClip Idle;
	public AnimationClip Fly;
	public AnimationClip Scream;
	public AnimationClip Sleep;
	public AnimationClip WakeUp;
	public AnimationClip Attack;
	public AnimationClip Hurt;
	[Header("Sound Effects")]
	public AudioSource breathingAudio;
	public AudioSource sleepingAudio;
	public AudioSource screamingAudio;
	public AudioSource hurtAudio;
	public AudioSource laughAudio;
	public AudioSource aggroAudio;
	public AudioSource wakeUpAudio;
	public AudioSource alertedAudio;
	public AudioSource HitSound;
	[Header("Navigation")]
	public float Walk_Speed;
	public float Run_Speed;
	public float Walk_Anim;
	public float Run_Anim;
	[Header("Navigation")]
	public NavMeshAgent Agent;
	public Vector3 CurrentTarget;
	public int CurrentWaypoint;
	public List<Transform> Waypoints;
	public int WaypointNumb;
	public Transform Player;
	public float TimerMaxNewNav;
	public float TimerChoosing;
	public float DistanceFromNav;
	public float DistanceFromNoisy;
	public Transform Run1;
	public Transform Run2;
	[Header("Events")]
	public float distanceCatchPlayer;
	public bool RunningToPoint;
	public bool IsAngry;
	public bool IsChasing;
	public bool IsWalking;
	public bool IsIdle;
	public bool IsHit;
	public bool IsKilling;
	public bool IsFollowingSound;
	public bool IsSearching;
	public bool IsSleeping;
	public bool PlayerClose;
	public bool PlayerCaught;
	public float SearchTimer;
	public float MaxSearch;
	public bool LongRangeAttacking;
	public float LongRangeTimer;
	public float LongRangeMaxTimer;
	public GameObject NoiseObjectPresence;
	[Header("Others")]
	public Eyes_NosBat Eyes;
	public BoneController BC;
	public Transform PlayerHead;
	public ScreenEffects ScreenEffects;
	public BGManager BG;
	public PlayerStatus PS;
	public NosAnimator NA;
}
