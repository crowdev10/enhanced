using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public partial class DoorLogic : MonoBehaviour
{
	public float OpeningTimer;
	public float ClosingTimer;
	public AudioSource Audio;
	public AudioClip CloseSound;
	public AudioClip OpenSound;
	public AudioClip LockedSound;
	public Animation AnimatedObject;
	public AnimationClip OpenAnimation;
	public AnimationClip CloseAnimation;
	public AnimationClip LockedAnim;
	public bool Locked;
	public bool Closed;
	public bool CanBeLayer;
	public bool EnabledAnim;
	[Header("Door Lock Related")]
	public bool DoorLockPlaced;
	public float TimerLock;
	public float MaxTimerLock;
	public DoorLock_Obstacle DLO;
	public DoorLock_Obstacle DLO2;
	public GameObject CurrentDoorLock;
	public bool TimerEndedDrop;
}
