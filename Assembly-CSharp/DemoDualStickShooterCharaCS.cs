using System;
using UnityEngine;

// Token: 0x02000002 RID: 2
[AddComponentMenu("ControlFreak-Demos-CS/DemoDualStickShooterCharaCS")]
public class DemoDualStickShooterCharaCS : MonoBehaviour
{
	// Token: 0x06000002 RID: 2 RVA: 0x0000217C File Offset: 0x0000037C
	public void Init(DemoDualStickShooterGameCS game)
	{
		this.charaCtrl = (CharacterController)base.gameObject.GetComponent(typeof(CharacterController));
		if (this.spineBone != null)
		{
			this.spineInitialRot = this.spineBone.localRotation;
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000021CC File Offset: 0x000003CC
	public void Move(Vector3 worldDir, float speed)
	{
		this.moveSpeed = Mathf.Clamp01(speed);
		if (this.moveSpeed < 0.001f)
		{
			this.worldMoveVec = Vector3.zero;
		}
		else
		{
			Vector3 a = DemoDualStickShooterCharaCS.RotateVec(worldDir, -this.orientCur);
			if (a.z > 0f)
			{
				a.z *= this.runForwardSpeed;
			}
			else
			{
				a.z *= this.runBackSpeed;
			}
			a.x *= this.runSideSpeed;
			this.worldMoveVec = DemoDualStickShooterCharaCS.RotateVec(a * speed, this.orientCur);
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002280 File Offset: 0x00000480
	public void Aim(float angle, float pow)
	{
		this.aimInputAngle = angle;
		this.aimInputPow = pow;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002290 File Offset: 0x00000490
	public void SetTriggerState(bool on)
	{
		this.isShooting = on;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x0000229C File Offset: 0x0000049C
	public void UpdateChara()
	{
		if (this.gun != null)
		{
			this.gun.SetTriggerState(this.isShooting);
		}
		if (this.aimInputPow > this.aimStickDeadZone && this.aimInputPow > 0.0001f)
		{
			float t = Mathf.Clamp01((this.aimInputPow - this.aimStickDeadZone) / (1f - this.aimStickDeadZone));
			this.orientTarget = Mathf.MoveTowardsAngle(this.orientTarget, this.aimInputAngle, Time.deltaTime * Mathf.Lerp(this.aimStickMinSpeed, this.aimStickMaxSpeed, t));
		}
		this.orientCur = Mathf.SmoothDampAngle(this.orientCur, this.orientTarget, ref this.orientVel, this.turnSmoothingTime * 0.2f, this.maxTurnSpeed);
		this.swayBlend = Mathf.MoveTowards(this.swayBlend, this.moveSpeed, Time.deltaTime * (1f / this.swayFadeTime));
		if (this.spineBone != null)
		{
			this.spineBone.localRotation = this.spineInitialRot * Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(this.swayAngles * Mathf.Sin(3.1415927f * (Time.time / this.swayFreq))), this.swayBlend);
		}
		base.transform.localRotation = Quaternion.Euler(0f, this.orientCur, 0f);
		if (this.charaCtrl != null)
		{
			this.charaCtrl.Move(this.worldMoveVec * Time.deltaTime);
		}
		else
		{
			base.transform.position += this.worldMoveVec * Time.deltaTime;
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000246C File Offset: 0x0000066C
	public void OnPause()
	{
		this.Move(Vector3.zero, 0f);
		this.SetTriggerState(false);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002488 File Offset: 0x00000688
	public void OnUnpause()
	{
	}

	// Token: 0x06000009 RID: 9 RVA: 0x0000248C File Offset: 0x0000068C
	private static Vector3 RotateVec(Vector3 vec, float angle)
	{
		return Quaternion.Euler(0f, angle, 0f) * vec;
	}

	// Token: 0x04000001 RID: 1
	public GunCS gun;

	// Token: 0x04000002 RID: 2
	public Transform spineBone;

	// Token: 0x04000003 RID: 3
	public float swayFreq = 0.3f;

	// Token: 0x04000004 RID: 4
	public Vector3 swayAngles = new Vector3(0f, 0f, 10f);

	// Token: 0x04000005 RID: 5
	public float swayFadeTime = 0.4f;

	// Token: 0x04000006 RID: 6
	private float swayBlend;

	// Token: 0x04000007 RID: 7
	private Quaternion spineInitialRot;

	// Token: 0x04000008 RID: 8
	public float runForwardSpeed = 6f;

	// Token: 0x04000009 RID: 9
	public float runSideSpeed = 4f;

	// Token: 0x0400000A RID: 10
	public float runBackSpeed = 3f;

	// Token: 0x0400000B RID: 11
	public float maxTurnSpeed = 500f;

	// Token: 0x0400000C RID: 12
	public float turnSmoothingTime = 0.3f;

	// Token: 0x0400000D RID: 13
	public float aimStickDeadZone = 0.2f;

	// Token: 0x0400000E RID: 14
	public float aimStickMinSpeed;

	// Token: 0x0400000F RID: 15
	public float aimStickMaxSpeed = 500f;

	// Token: 0x04000010 RID: 16
	private float aimInputAngle;

	// Token: 0x04000011 RID: 17
	private float aimInputPow;

	// Token: 0x04000012 RID: 18
	private bool isShooting;

	// Token: 0x04000013 RID: 19
	private bool isWalking;

	// Token: 0x04000014 RID: 20
	private float orientCur;

	// Token: 0x04000015 RID: 21
	private float orientTarget;

	// Token: 0x04000016 RID: 22
	private float orientVel;

	// Token: 0x04000017 RID: 23
	private float moveSpeed;

	// Token: 0x04000018 RID: 24
	private Vector3 worldMoveVec;

	// Token: 0x04000019 RID: 25
	private CharacterController charaCtrl;
}
