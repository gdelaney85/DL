using System;
using UnityEngine;

// Token: 0x02000995 RID: 2453
public class RowEnemyPosition : RowElementPosition
{
	// Token: 0x060047D0 RID: 18384 RVA: 0x0013BDB4 File Offset: 0x00139FB4
	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		this._enemy = current._gameObject.GetComponent<IEnemy>();
		this._animator = current._gameObject.GetComponentInChildren<Animator>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	// Token: 0x060047D1 RID: 18385 RVA: 0x0013BDF0 File Offset: 0x00139FF0
	public override bool IsWalkable()
	{
		return this._enemy != null && this._enemy.GetEnemyType() == EnemyType.WALKER && this.RoamBehaviour != null && this._enemy.StackableEnemy.useRoamBehaviour;
	}

	// Token: 0x060047D2 RID: 18386 RVA: 0x0013BE44 File Offset: 0x0013A044
	public override void SetFirstValues()
	{
		if (this._enemy != null && this._enemy._behaviorController != null)
		{
			this.RoamBehaviour = this._enemy.GetComponent<RoamBehavior>();
			if (this.IsWalkable())
			{
				this.RoamBehaviour.BehaviourRoamType = this._stackableEnemy.RoamBehaviourRoamType;
				this.RoamBehaviour.RoamPositions = this._stackableEnemy.RoamRoamPositions;
				this.RoamBehaviour.RandomPath = this._stackableEnemy.RoamRandomPath;
				this.RoamBehaviour.RoamSpeed = this._stackableEnemy.RoamRoamSpeed;
				this.RoamBehaviour.WaitTime = this._stackableEnemy.RoamWaitTime;
				this.RoamBehaviour.RoamArround = this._stackableEnemy.RoamRoamArround;
				this.RoamBehaviour.RoamRadius = this._stackableEnemy.RoamRoamRadius;
				this.RoamBehaviour._goToFollow = this._stackableEnemy.Roam_goToFollow;
				this.RoamBehaviour.CurrentRoamDest = this._stackableEnemy.CurrentRoamDest;
				this._enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			}
			else
			{
				this._enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
		base.SetFirstValues();
	}

	// Token: 0x060047D3 RID: 18387 RVA: 0x0013BF88 File Offset: 0x0013A188
	public override void SetMiddleValues()
	{
		if (this._enemy != null)
		{
			if (this._enemy.GetEnemyType() == EnemyType.WALKER)
			{
				this._enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			}
			else
			{
				this._enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
		base.SetMiddleValues();
	}

	// Token: 0x060047D4 RID: 18388 RVA: 0x0013BFE4 File Offset: 0x0013A1E4
	public override void SetLastValues()
	{
		if (this._enemy != null)
		{
			if (this._enemy.GetEnemyType() == EnemyType.WALKER)
			{
				this._enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			}
			else
			{
				this._enemy._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			}
		}
		base.SetLastValues();
	}
}
