using System;
using UnityEngine;

// Token: 0x020009A7 RID: 2471
public class StunBehavior : EnemyBehavior
{
	// Token: 0x0600484F RID: 18511 RVA: 0x0013EC9C File Offset: 0x0013CE9C
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._timeCounter = 0f;
		this._movement = Vector3.zero;
		this._orientation = base.transform.forward;
		this._usePlayMaker = (base.GetComponent<PlayMakerFSM>() && this._behaviorController.ActiveBehavior == null && this._behaviorController.PassiveBehavior == null);
		if (!this._usePlayMaker)
		{
			this._particles = (UnityEngine.Object.Instantiate(Resources.Load("PFX_Stunned"), base.transform.position + base.transform.up * 1.5f, Quaternion.LookRotation(Vector3.up)) as GameObject);
			this._particles.transform.parent = base.transform;
		}
	}

	// Token: 0x06004850 RID: 18512 RVA: 0x0013ED84 File Offset: 0x0013CF84
	private void OnDisable()
	{
		if (this._particles)
		{
			UnityEngine.Object.Destroy(this._particles);
		}
	}

	// Token: 0x06004851 RID: 18513 RVA: 0x0013EDA4 File Offset: 0x0013CFA4
	private void Update()
	{
		if (IGameController.IGCInstance && IGameController.IGCInstance.LevelStarted)
		{
			this._timeCounter += Time.deltaTime;
			if (this._timeCounter > this._stunTime)
			{
				this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
	}

	// Token: 0x06004852 RID: 18514 RVA: 0x0013EE00 File Offset: 0x0013D000
	private void FixedUpdate()
	{
		base.PerformBaseExternalMotion();
	}

	// Token: 0x06004853 RID: 18515 RVA: 0x0013EE08 File Offset: 0x0013D008
	public virtual void SetStunTime(float stunTime)
	{
		this._stunTime = stunTime;
	}

	// Token: 0x06004854 RID: 18516 RVA: 0x0013EE14 File Offset: 0x0013D014
	public override Vector3 GetFrameOrientation()
	{
		return this._orientation;
	}

	// Token: 0x04003877 RID: 14455
	private Vector3 _orientation;

	// Token: 0x04003878 RID: 14456
	private float _stunTime = 2f;

	// Token: 0x04003879 RID: 14457
	private float _timeCounter;

	// Token: 0x0400387A RID: 14458
	private GameObject _particles;

	// Token: 0x0400387B RID: 14459
	private bool _usePlayMaker;
}
