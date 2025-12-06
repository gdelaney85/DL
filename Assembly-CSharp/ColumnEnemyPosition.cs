using System;
using UnityEngine;

// Token: 0x0200097B RID: 2427
public class ColumnEnemyPosition : ColumnElementPosition
{
	// Token: 0x06004709 RID: 18185 RVA: 0x00138158 File Offset: 0x00136358
	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		this._enemy = current._gameObject.GetComponent<IEnemy>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	// Token: 0x0600470A RID: 18186 RVA: 0x00138184 File Offset: 0x00136384
	public override bool IsWalkable()
	{
		return this._enemy != null && this._enemy.GetEnemyType() == EnemyType.WALKER && this.RoamBehaviour != null && this._enemy.StackableEnemy.useRoamBehaviour;
	}

	// Token: 0x0600470B RID: 18187 RVA: 0x001381D8 File Offset: 0x001363D8
	private void SetRigidbody(bool kinematic, bool gravity)
	{
		if (this._enemy != null && this._enemy.GetComponent<Rigidbody>() != null)
		{
			this._enemy.GetComponent<Rigidbody>().WakeUp();
		}
	}

	// Token: 0x0600470C RID: 18188 RVA: 0x00138214 File Offset: 0x00136414
	private void EnableHit(bool enable)
	{
		if (this._enemy != null && this._enemy.HitByPlayerCollider != null)
		{
			this._enemy.HitByPlayerCollider.EnableBeHit(enable);
		}
	}

	// Token: 0x0600470D RID: 18189 RVA: 0x0013825C File Offset: 0x0013645C
	private void EnableMagnet(bool enable)
	{
		if (this._enemy != null && this._enemy.MagnetCollider != null)
		{
			this._enemy.MagnetCollider.enabled = enable;
		}
	}

	// Token: 0x0600470E RID: 18190 RVA: 0x001382A4 File Offset: 0x001364A4
	public override void SetFirstValues()
	{
		if (this._enemy != null)
		{
			if (this._enemy.GetEnemyType() == EnemyType.WALKER)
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
					this.RoamBehaviour.RefreshRoamLogic();
				}
			}
			base.SetEnemyBehaviour();
			this.SetRigidbody(false, true);
			this.EnableHit(base.GetIsOnlyOne());
			this.EnableMagnet(this._isOnlyOne);
		}
		base.SetFirstValues();
	}

	// Token: 0x0600470F RID: 18191 RVA: 0x001383EC File Offset: 0x001365EC
	public override void SetMiddleValues()
	{
		if (this._enemy != null)
		{
			base.SetEnemyBehaviour();
			this.SetRigidbody(true, true);
			this.EnableHit(false);
			this.EnableMagnet(false);
		}
		base.SetMiddleValues();
	}

	// Token: 0x06004710 RID: 18192 RVA: 0x0013842C File Offset: 0x0013662C
	public override void SetLastValues()
	{
		if (this._enemy != null)
		{
			base.SetEnemyBehaviour();
			this.SetRigidbody(true, false);
			this.EnableHit(true);
			this.EnableMagnet(true);
		}
		base.SetLastValues();
	}

	// Token: 0x06004711 RID: 18193 RVA: 0x0013846C File Offset: 0x0013666C
	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (this._enemy != null && (this._enemy._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive || this._enemy._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.None) && this._followBaseOrientation && this._stackableEnemy._first != null && this._stackableEnemy._first._element != null)
		{
			if (base.GetComponent<Rigidbody>() != null && !base.GetComponent<Rigidbody>().isKinematic)
			{
				base.GetComponent<Rigidbody>().MoveRotation(this._stackableEnemy._first._element.transform.rotation);
			}
			else
			{
				base.transform.rotation = this._stackableEnemy._first._element.transform.rotation;
			}
		}
	}
}
