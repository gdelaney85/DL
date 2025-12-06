using System;
using UnityEngine;

// Token: 0x02000009 RID: 9
[AddComponentMenu("ControlFreak-Demos-CS/DemoRpgCharaCS")]
public class DemoRpgCharaCS : MonoBehaviour
{
	// Token: 0x06000052 RID: 82 RVA: 0x0000499C File Offset: 0x00002B9C
	private void Start()
	{
		this.charaAnim = base.GetComponent<Animation>();
		if (this.charaAnim == null)
		{
			Debug.LogError("Character Animation Component is not available!");
		}
		this.charaCtrl = (base.GetComponent<Collider>() as CharacterController);
		if (this.charaCtrl == null)
		{
			Debug.LogError("CharacterController is not assigned!");
		}
		if (this.charaAnim != null && this.charaAnim.GetClip(this.ANIM_USE) != null)
		{
			this.charaAnim[this.ANIM_USE].layer = 2;
			this.useAnimDuration = this.charaAnim.GetClip(this.ANIM_USE).length;
		}
		this.StartIdle();
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00004A64 File Offset: 0x00002C64
	public void ControlByTouch(TouchController ctrl, DemoRpgGameCS game)
	{
		TouchStick stick = ctrl.GetStick(0);
		TouchZone zone = ctrl.GetZone(0);
		TouchZone zone2 = ctrl.GetZone(2);
		TouchZone zone3 = ctrl.GetZone(1);
		Vector3 vec3d = stick.GetVec3d(TouchStick.Vec3DMode.XZ, true, game.camOrbitalAngle);
		float target = stick.GetAngle() + game.camOrbitalAngle;
		float tilt = stick.GetTilt();
		bool triggerState = zone3.UniPressed(true, false);
		bool flag = zone2.JustUniPressed(true, true) || zone.JustTapped();
		if (this.charaState == DemoRpgCharaCS.CharaState.IDLE || this.charaState == DemoRpgCharaCS.CharaState.WALK || this.charaState == DemoRpgCharaCS.CharaState.RUN)
		{
			if (tilt > this.walkStickThreshold)
			{
				float d;
				if (tilt < this.runStickThreshold)
				{
					d = this.walkSpeed;
					if (this.charaState != DemoRpgCharaCS.CharaState.WALK)
					{
						this.StartWalking();
					}
					this.charaAnim[this.ANIM_WALK_F].speed = this.walkAnimSpeed;
				}
				else
				{
					d = this.runSpeed;
					if (this.charaState != DemoRpgCharaCS.CharaState.RUN)
					{
						this.StartRunning();
					}
					this.charaAnim[this.ANIM_RUN_F].speed = this.runAnimSpeed;
				}
				this.angle = DemoRpgCharaCS.DampAngle(this.angle, target, this.angleSmoothingTime, this.turnMaxSpeed, Time.deltaTime);
				this.charaCtrl.Move(vec3d * d * Time.deltaTime);
			}
			else if (this.charaState == DemoRpgCharaCS.CharaState.WALK || this.charaState == DemoRpgCharaCS.CharaState.RUN)
			{
				this.StartIdle();
			}
			if (flag)
			{
				this.PerformUseAction();
			}
		}
		if (this.charaState != DemoRpgCharaCS.CharaState.USE)
		{
			if (this.gun != null)
			{
				this.gun.SetTriggerState(triggerState);
			}
			if (flag)
			{
				this.PerformUseAction();
			}
		}
		else
		{
			if (this.gun != null)
			{
				this.gun.SetTriggerState(false);
			}
			this.useElapsed += Time.deltaTime;
			if (this.useElapsed > this.useAnimDuration)
			{
				this.StartIdle();
			}
		}
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00004C84 File Offset: 0x00002E84
	private static float DampAngle(float cur, float target, float smoothingTime, float maxSpeed, float dt)
	{
		float num = Mathf.DeltaAngle(cur, target);
		smoothingTime *= 0.2f;
		if (dt < smoothingTime)
		{
			num = Mathf.Lerp(0f, num, dt / smoothingTime);
		}
		maxSpeed *= dt;
		if (num > maxSpeed)
		{
			num = maxSpeed;
		}
		else if (num < -maxSpeed)
		{
			num = -maxSpeed;
		}
		return cur + num;
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00004CDC File Offset: 0x00002EDC
	public void StartIdle()
	{
		this.charaState = DemoRpgCharaCS.CharaState.IDLE;
		this.charaAnim.CrossFade(this.ANIM_IDLE, 0.3f);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00004CFC File Offset: 0x00002EFC
	public void StartWalking()
	{
		this.charaState = DemoRpgCharaCS.CharaState.WALK;
		this.charaAnim.CrossFade(this.ANIM_WALK_F, 0.3f);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00004D1C File Offset: 0x00002F1C
	public void StartRunning()
	{
		this.charaState = DemoRpgCharaCS.CharaState.RUN;
		this.charaAnim.CrossFade(this.ANIM_RUN_F, 0.3f);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00004D3C File Offset: 0x00002F3C
	public void PerformUseAction()
	{
		this.charaState = DemoRpgCharaCS.CharaState.USE;
		this.charaAnim.CrossFade(this.ANIM_IDLE, 0.3f);
		this.charaAnim.CrossFade(this.ANIM_USE, 0.3f, PlayMode.StopSameLayer);
		this.useElapsed = 0f;
		if (this.actionSound != null && base.GetComponent<AudioSource>() != null)
		{
			base.GetComponent<AudioSource>().PlayOneShot(this.actionSound);
		}
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00004DBC File Offset: 0x00002FBC
	public void UpdateChara()
	{
		base.transform.localRotation = Quaternion.Euler(0f, this.angle, 0f);
	}

	// Token: 0x040000AF RID: 175
	public GunCS gun;

	// Token: 0x040000B0 RID: 176
	public float walkSpeed = 7f;

	// Token: 0x040000B1 RID: 177
	public float runSpeed = 15f;

	// Token: 0x040000B2 RID: 178
	public float walkAnimSpeed = 0.8f;

	// Token: 0x040000B3 RID: 179
	public float runAnimSpeed = 1.6f;

	// Token: 0x040000B4 RID: 180
	public float walkStickThreshold = 0.2f;

	// Token: 0x040000B5 RID: 181
	public float runStickThreshold = 0.9f;

	// Token: 0x040000B6 RID: 182
	public float angle;

	// Token: 0x040000B7 RID: 183
	public float angleSmoothingTime = 0.6f;

	// Token: 0x040000B8 RID: 184
	public float turnMaxSpeed = 400f;

	// Token: 0x040000B9 RID: 185
	private Animation charaAnim;

	// Token: 0x040000BA RID: 186
	private CharacterController charaCtrl;

	// Token: 0x040000BB RID: 187
	private DemoRpgCharaCS.CharaState charaState = DemoRpgCharaCS.CharaState.NONE;

	// Token: 0x040000BC RID: 188
	private float useAnimDuration = 1f;

	// Token: 0x040000BD RID: 189
	private float useElapsed;

	// Token: 0x040000BE RID: 190
	public AudioClip actionSound;

	// Token: 0x040000BF RID: 191
	public string ANIM_IDLE = "idle";

	// Token: 0x040000C0 RID: 192
	public string ANIM_WALK_F = "run_forward";

	// Token: 0x040000C1 RID: 193
	public string ANIM_RUN_F = "run_forward";

	// Token: 0x040000C2 RID: 194
	public string ANIM_USE = "use";

	// Token: 0x0200000A RID: 10
	public enum CharaState
	{
		// Token: 0x040000C4 RID: 196
		IDLE,
		// Token: 0x040000C5 RID: 197
		WALK,
		// Token: 0x040000C6 RID: 198
		RUN,
		// Token: 0x040000C7 RID: 199
		USE,
		// Token: 0x040000C8 RID: 200
		NONE
	}
}
