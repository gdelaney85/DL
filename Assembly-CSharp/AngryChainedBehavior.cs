using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000960 RID: 2400
public class AngryChainedBehavior : EnemyBehavior
{
	// Token: 0x0600462E RID: 17966 RVA: 0x001320C0 File Offset: 0x001302C0
	public override Vector3 GetFrameOrientation()
	{
		return (this._player.GetDragon().transform.position - base.transform.position).normalized;
	}

	// Token: 0x0600462F RID: 17967 RVA: 0x001320FC File Offset: 0x001302FC
	public override float GetSpeed()
	{
		if (!this._canMoveByDistance)
		{
			return 0f;
		}
		return this._movement.magnitude;
	}

	// Token: 0x06004630 RID: 17968 RVA: 0x0013211C File Offset: 0x0013031C
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._player = player;
		this._timeCounter = 0f;
		this.AngryDirection = Vector3.zero;
		EnemyChained component = base.GetComponent<EnemyChained>();
		this.House = component.House;
		this.MaxDistance = component.MaxDistance;
		this._dirSet = false;
		this.EffectAngry();
	}

	// Token: 0x06004631 RID: 17969 RVA: 0x0013217C File Offset: 0x0013037C
	private void FixedUpdate()
	{
		this._timeCounter += Time.fixedDeltaTime;
		if (this._timeCounter > this.FocusTime)
		{
			if (!this._dirSet)
			{
				this.SetAngryDirection();
			}
			this._canMoveByDistance = ((base.GetComponent<Rigidbody>().position - this.House.transform.position).sqrMagnitude < this.MaxDistance * this.MaxDistance);
			if (this._canMoveByDistance)
			{
				this._movement = this.AngryDirection * this.ChaseSpeed;
				base.GetComponent<Rigidbody>().MovePosition(base.transform.position + this._movement * Time.fixedDeltaTime * this._baseEnemy.GetSpeedModifierFactor());
			}
		}
		if (this._timeCounter > this.FocusTime + this.AngryTime)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	// Token: 0x06004632 RID: 17970 RVA: 0x0013227C File Offset: 0x0013047C
	private void SetAngryDirection()
	{
		this.AngryDirection = this._player.GetDragon().transform.position - base.transform.position;
		this.AngryDirection.y = 0f;
		this.AngryDirection.Normalize();
		MasterAudio.PlaySoundAndForget("GPEnemyDogCharge", 1f, null, 0f, null);
		this._dirSet = true;
	}

	// Token: 0x06004633 RID: 17971 RVA: 0x001322F4 File Offset: 0x001304F4
	private void EffectAngry()
	{
		MasterAudio.PlaySoundAndForget("GPEnemyAlert", 1f, null, 0f, null);
	}

	// Token: 0x040035FF RID: 13823
	public float FocusTime = 1f;

	// Token: 0x04003600 RID: 13824
	public float AngryTime = 2f;

	// Token: 0x04003601 RID: 13825
	public float ChaseSpeed = 10f;

	// Token: 0x04003602 RID: 13826
	private GameObject House;

	// Token: 0x04003603 RID: 13827
	private float MaxDistance;

	// Token: 0x04003604 RID: 13828
	private bool _canMoveByDistance;

	// Token: 0x04003605 RID: 13829
	private bool _dirSet;

	// Token: 0x04003606 RID: 13830
	private Vector3 AngryDirection;

	// Token: 0x04003607 RID: 13831
	private float _timeCounter;
}
