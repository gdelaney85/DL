using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200099E RID: 2462
public class SpikyStaticBehavior : EnemyBehavior
{
	// Token: 0x0600482B RID: 18475 RVA: 0x0013E1B4 File Offset: 0x0013C3B4
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._animator = base.GetComponentInChildren<Animator>();
		base.StartCoroutine(this.WaitAndStart());
	}

	// Token: 0x0600482C RID: 18476 RVA: 0x0013E1E4 File Offset: 0x0013C3E4
	private void Update()
	{
		if (this._started)
		{
			this._timeCounter += Time.deltaTime;
			if (this._spikesOn && this._timeCounter > this.TimeSpikesUp)
			{
				this._spikesOn = false;
				this._animator.SetTrigger("Spikes_IN");
				this._timeCounter = 0f;
			}
			else if (!this._spikesOn && this._timeCounter > this.TimeSpikesDown)
			{
				this._spikesOn = true;
				this._animator.SetTrigger("Spikes_IDLE_OUT");
				this._timeCounter = 0f;
			}
		}
	}

	// Token: 0x0600482D RID: 18477 RVA: 0x0013E290 File Offset: 0x0013C490
	public override Vector3 GetFrameMovement()
	{
		return Vector3.zero;
	}

	// Token: 0x0600482E RID: 18478 RVA: 0x0013E298 File Offset: 0x0013C498
	public override bool CanBeHit()
	{
		return !this._spikesOn && this._timeCounter > 0.5f;
	}

	// Token: 0x0600482F RID: 18479 RVA: 0x0013E2B8 File Offset: 0x0013C4B8
	private IEnumerator WaitAndStart()
	{
		yield return new WaitForSeconds(this.Delay);
		this._started = true;
		this._spikesOn = true;
		this._animator.SetTrigger("Spikes_IDLE_OUT");
		yield break;
	}

	// Token: 0x04003840 RID: 14400
	private bool _spikesOn;

	// Token: 0x04003841 RID: 14401
	public float Delay;

	// Token: 0x04003842 RID: 14402
	public float TimeSpikesUp = 1f;

	// Token: 0x04003843 RID: 14403
	public float TimeSpikesDown = 1f;

	// Token: 0x04003844 RID: 14404
	private Animator _animator;

	// Token: 0x04003845 RID: 14405
	private bool _started;

	// Token: 0x04003846 RID: 14406
	private float _timeCounter;
}
