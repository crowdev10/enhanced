using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/AI_Spiders.c (Granny 2 Enhanced, IL2CPP x64).
public partial class AI_Spiders
{
		public AI_Spiders()
		{
			MinTargetDistance = 4f; MaxTargetDistance = 10f; ArriveDistance = .5f; ObsDistance = 2f; ObsHeight = .6f;
			GroundHeightC = 1.2f; GroundDistanceR = 2.5f; DirTime = 1.5f; JumpForce = 6f; ImpactForce = 4f; AngryCooldown = 15f; CanMadAtPlayer = true;
		}
		private void Start()
		{
			ChoosePoint();
			Timer = DirTime;
			TimerIdle = UnityEngine.Random.Range(.5f, TimerMaxIdle);
			if (SpiderWalkSound) SpiderWalkSound.SetActive(false);
			if (Animator) Animator.Play("idle");
			ChoosePoint();
			Timer = DirTime;
		}
		private void SetIdleLook()
		{
			if (SpiderWalkSound && SpiderWalkSound.activeSelf) SpiderWalkSound.SetActive(false);
			if (Animator) Animator.Play("idle");
		}
		// Small spiders wander between random ground points, pausing in between; AttackLogic makes them jump at the player.
		private void FixedUpdate()
		{
			Vector3 origin = groundCheck ? groundCheck.position : Body.position + Vector3.up * .1f;
			isGrounded = Physics.Raycast(origin, Vector3.down, RangeGround, GroundLayers, QueryTriggerInteraction.Ignore);
			if (!CanMadAtPlayer)
			{
				MadTimer -= Time.fixedDeltaTime;
				if (MadTimer <= 0f) { CanMadAtPlayer = true; MadTimer = 0; }
			}
			if (IsJumping)
			{
				SetIdleLook();
				if (isGrounded && Mathf.Abs(Body.linearVelocity.y) < .2f)
				{
					IsJumping = false;
					HissPlayedThisJump = false;
					Walking = false;
					TimerIdle = UnityEngine.Random.Range(.5f, TimerMaxIdle);
					if (Animator) Animator.Play("idle");
				}
				return;
			}
			if (!Walking)
			{
				TimerIdle -= Time.fixedDeltaTime;
				SetIdleLook();
				MoveDir = Vector3.zero;
				if (TimerIdle > 0f) return;
				Walking = true;
				TimerIdle = UnityEngine.Random.Range(1f, TimerMaxIdle + 2f);
				if (SpiderWalkSound) SpiderWalkSound.SetActive(true);
				if (Animator) Animator.Play("run");
			}
			else
			{
				TimerIdle -= Time.fixedDeltaTime;
				if (SpiderWalkSound && !SpiderWalkSound.activeSelf) SpiderWalkSound.SetActive(true);
				if (Animator) Animator.Play("run");
				Vector3 pos = Body.position;
				Vector3 to = new Vector3(TravelPoint.x - pos.x, 0f, TravelPoint.z - pos.z);
				if (to.magnitude > ArriveDistance)
				{
					MoveDir = to.normalized;
					Vector3 next = pos + MoveDir * walkSpeed * Time.fixedDeltaTime;
					if (!Physics.Raycast(pos + Vector3.up * ObsHeight, MoveDir, ObsDistance, ObsLayers, QueryTriggerInteraction.Ignore)
						&& Physics.Raycast(next + Vector3.up * GroundHeightC, Vector3.down, GroundDistanceR, GroundLayers, QueryTriggerInteraction.Ignore))
					{
						Body.MovePosition(next);
						if (MoveDir.sqrMagnitude > .001f)
							Body.MoveRotation(Quaternion.Slerp(Body.rotation, Quaternion.LookRotation(MoveDir, Vector3.up), Time.fixedDeltaTime * 10f));
						if (TimerIdle > 0f) return;
						Walking = false;
						TimerIdle = UnityEngine.Random.Range(.5f, TimerMaxIdle);
						if (SpiderWalkSound) SpiderWalkSound.SetActive(false);
						if (Animator) Animator.Play("idle");
						MoveDir = Vector3.zero;
						return;
					}
				}
			}
			ChoosePoint();
		}
		private void OnTriggerEnter(Collider other)
		{
		}
		public void AttackLogic()
		{
			if (!CanMadAtPlayer) return;
			MadTimer = AngryCooldown;
			CanMadAtPlayer = false;
			Walking = false;
			TimerIdle = UnityEngine.Random.Range(.5f, TimerMaxIdle);
			if (Hissing && !HissPlayedThisJump) { Hissing.Play(); HissPlayedThisJump = true; }
			Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
			IsJumping = true;
			Body.linearVelocity = Vector3.zero;
			Body.AddForce(new Vector3(dir.x * ImpactForce, 0f, dir.y * ImpactForce) + Vector3.up * JumpForce, ForceMode.Impulse);
			Vector3 v = Body.linearVelocity;
			if (v.sqrMagnitude > 36f) v = v.normalized * 6f;
			Body.linearVelocity = v;
			if (SpiderWalkSound) SpiderWalkSound.SetActive(false);
			if (Animator) Animator.Play("idle");
		}
		public void ChoosePoint()
		{
			Vector3 pos = Body.position;
			for (int i = 0; i < 20; i++)
			{
				float r = UnityEngine.Random.value;
				float t = Mathf.Clamp01(r * r);
				float dist = Mathf.Lerp(MinTargetDistance, MaxTargetDistance, t);
				Vector2 dir = UnityEngine.Random.insideUnitCircle.normalized;
				Vector3 origin = pos + new Vector3(dir.x * dist, 0f, dir.y * dist) + Vector3.up * GroundHeightC;
				RaycastHit hit;
				if (!Physics.Raycast(origin, Vector3.down, out hit, GroundDistanceR + 5f, GroundLayers, QueryTriggerInteraction.Ignore)) continue;
				TravelPoint = new Vector3(hit.point.x, pos.y, hit.point.z);
				Vector3 flat = new Vector3(TravelPoint.x - pos.x, 0f, TravelPoint.z - pos.z);
				if (flat.magnitude < MinTargetDistance) continue;
				MoveDir = flat.normalized;
				return;
			}
		}
}
