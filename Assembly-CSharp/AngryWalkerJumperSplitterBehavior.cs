using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000976 RID: 2422
public class AngryWalkerJumperSplitterBehavior : EnemyBehavior
{
	// Token: 0x060046DC RID: 18140 RVA: 0x00136C78 File Offset: 0x00134E78
	private void Start()
	{
		this._startScale = this._baseEnemy.EnemyVisual.transform.localScale;
	}

	// Token: 0x060046DD RID: 18141 RVA: 0x00136C98 File Offset: 0x00134E98
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._timeCounter = 0f;
		if (this._centerTarget == null)
		{
			this._centerTarget = GameObject.Find("BossCenter");
		}
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
		this.PrepareToChase();
	}

	// Token: 0x060046DE RID: 18142 RVA: 0x00136D00 File Offset: 0x00134F00
	private void FixedUpdate()
	{
		if (this._baseEnemy.UseGravity)
		{
			this._baseEnemy.UseGravity = false;
		}
		if (!this._waiting && !this._baseEnemy.IsDead())
		{
			this._timeCounter += Time.deltaTime;
			if (this._preparingJump)
			{
				Vector3 startScale = this._startScale;
				startScale.y = Mathf.Lerp(this._startScale.y, this._startScale.y / 2f, this._timeCounter / this.JumpPreparation);
				this._baseEnemy.EnemyVisual.transform.localScale = startScale;
				if (this._timeCounter > this.JumpPreparation)
				{
					this._timeCounter = 0f;
					this._preparingJump = false;
					this._baseEnemy.EnemyVisual.transform.localScale = this._startScale;
					MasterAudio.PlaySoundAndForget("GPBossJump", 1f, null, 0f, null);
				}
			}
			else
			{
				Vector3 position = Vector3.Lerp(this._jumpStart, this._jumpEnd, this._timeCounter / this._jumpDuration);
				float num;
				if (this._timeCounter < this._jumpDuration / 2f)
				{
					float f = this._timeCounter / (this._jumpDuration / 2f);
					num = Mathf.Lerp(0f, 1f, Mathf.Pow(f, 0.33333334f));
				}
				else
				{
					float num2 = (this._timeCounter - this._jumpDuration / 2f) / (this._jumpDuration / 2f);
					num = Mathf.Lerp(1f, 0f, num2 * num2 * num2);
				}
				position.y += num * this.JumpHeight;
				base.GetComponent<Rigidbody>().MovePosition(position);
				if (this._timeCounter > this._jumpDuration)
				{
					UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, Quaternion.LookRotation(Vector3.up)), 2f);
					base.StartCoroutine(this.WaitAndChaseAgain(this.JumpsDelay));
					MasterAudio.PlaySoundAndForget("GPBossStomp", 1f, null, 0f, null);
					this._movement = Vector3.zero;
				}
			}
		}
	}

	// Token: 0x060046DF RID: 18143 RVA: 0x00136F74 File Offset: 0x00135174
	private void InitChase()
	{
		this._direction.y = 0f;
		this._direction.Normalize();
		this._timeCounter = 0f;
		this._preparingJump = true;
		this._waiting = false;
	}

	// Token: 0x060046E0 RID: 18144 RVA: 0x00136FB8 File Offset: 0x001351B8
	private void PrepareToChase()
	{
		this.InitChase();
		this.GetPositionsJump();
		this.CheckCorrectnessPosition();
		this.UpdateDirection();
	}

	// Token: 0x060046E1 RID: 18145 RVA: 0x00136FD4 File Offset: 0x001351D4
	private void UpdateDirection()
	{
		this._direction = (this._jumpEnd - base.transform.position).normalized;
		this._movement = this._direction;
	}

	// Token: 0x060046E2 RID: 18146 RVA: 0x00137014 File Offset: 0x00135214
	private IEnumerator WaitAndChaseAgain(float seconds)
	{
		this._waiting = true;
		yield return new WaitForSeconds(seconds);
		this.PrepareToChase();
		yield break;
	}

	// Token: 0x060046E3 RID: 18147 RVA: 0x00137040 File Offset: 0x00135240
	private void CheckCorrectnessPosition()
	{
		int num = 0;
		int num2 = 20;
		while (!PhysicsHelper.IsGroundCollision(this._jumpEnd, 2f) && num < num2)
		{
			num++;
			this.GetPositionsJump();
		}
		if (num == num2)
		{
			this.InitChase();
			this.GetPositionsJumpsFromTarget();
			this.UpdateDirection();
		}
	}

	// Token: 0x060046E4 RID: 18148 RVA: 0x00137098 File Offset: 0x00135298
	private void GetPositionsJumpsFromTarget()
	{
		this._jumpDuration = this.JumpDuration + UnityEngine.Random.Range(-this.RandomTime, this.RandomTime);
		this._jumpStart = base.transform.position;
		Vector3 vector = this._centerTarget.transform.position - this._jumpStart;
		vector.y = 0f;
		this._jumpEnd = this._centerTarget.transform.position + vector.normalized * 5f;
		this._jumpEnd.y = this.HorizontalPlaneY;
		this._jumpEnd.x = this._jumpEnd.x + UnityEngine.Random.Range(-5f, 5f);
		this._jumpEnd.z = this._jumpEnd.z + UnityEngine.Random.Range(-5f, 5f);
	}

	// Token: 0x060046E5 RID: 18149 RVA: 0x0013717C File Offset: 0x0013537C
	private void GetPositionsJump()
	{
		this._jumpDuration = this.JumpDuration + UnityEngine.Random.Range(-this.RandomTime, this.RandomTime);
		this._jumpStart = base.transform.position;
		Vector3 vector = this._player.GetDragon().transform.position - this._jumpStart;
		vector.y = 0f;
		this._jumpEnd = this._jumpStart + vector.normalized * this.JumpDistance;
		this._jumpEnd.y = this.HorizontalPlaneY;
		this._jumpEnd.x = this._jumpEnd.x + UnityEngine.Random.Range(-this.RandomRadius, this.RandomRadius);
		this._jumpEnd.z = this._jumpEnd.z + UnityEngine.Random.Range(-this.RandomRadius, this.RandomRadius);
	}

	// Token: 0x060046E6 RID: 18150 RVA: 0x00137264 File Offset: 0x00135464
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawSphere(this._jumpEnd, 0.5f);
	}

	// Token: 0x040036E6 RID: 14054
	private const float kMaxRandomRadiusTarget = 5f;

	// Token: 0x040036E7 RID: 14055
	private const float kMaxDistanceTarget = 5f;

	// Token: 0x040036E8 RID: 14056
	public float JumpPreparation = 1f;

	// Token: 0x040036E9 RID: 14057
	public float JumpDuration = 1f;

	// Token: 0x040036EA RID: 14058
	public float JumpDistance = 2f;

	// Token: 0x040036EB RID: 14059
	public float JumpHeight = 2f;

	// Token: 0x040036EC RID: 14060
	public float JumpsDelay = 1f;

	// Token: 0x040036ED RID: 14061
	public float RandomRadius = 1f;

	// Token: 0x040036EE RID: 14062
	public float RandomTime = 0.2f;

	// Token: 0x040036EF RID: 14063
	private GameObject _centerTarget;

	// Token: 0x040036F0 RID: 14064
	private Vector3 _jumpStart;

	// Token: 0x040036F1 RID: 14065
	private Vector3 _jumpEnd;

	// Token: 0x040036F2 RID: 14066
	private bool _preparingJump = true;

	// Token: 0x040036F3 RID: 14067
	private float _timeCounter;

	// Token: 0x040036F4 RID: 14068
	private bool _waiting = true;

	// Token: 0x040036F5 RID: 14069
	private Vector3 _startScale;

	// Token: 0x040036F6 RID: 14070
	private Vector3 _direction;

	// Token: 0x040036F7 RID: 14071
	private float _jumpDuration;

	// Token: 0x040036F8 RID: 14072
	[HideInInspector]
	public float HorizontalPlaneY = 11.652f;

	// Token: 0x040036F9 RID: 14073
	private GameObject _dustParticles;
}
