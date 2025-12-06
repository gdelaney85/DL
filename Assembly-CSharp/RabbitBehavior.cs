using System;
using UnityEngine;

// Token: 0x0200098A RID: 2442
public class RabbitBehavior : EnemyBehavior
{
	// Token: 0x0600478B RID: 18315 RVA: 0x00139EEC File Offset: 0x001380EC
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._escapeDirection = this.FindEscapeFleePosition();
		this._timeCounter = 0f;
	}

	// Token: 0x0600478C RID: 18316 RVA: 0x00139F10 File Offset: 0x00138110
	public override float GetSpeed()
	{
		if (this._timeCounter < this.AccelTime)
		{
			return 5f;
		}
		return this.CurrentSpeed();
	}

	// Token: 0x0600478D RID: 18317 RVA: 0x00139F30 File Offset: 0x00138130
	protected float CurrentSpeed()
	{
		float num = 1f;
		if (this._timeCounter < this.AccelTime)
		{
			num = Mathf.Lerp(0f, 1f, this._timeCounter / this.AccelTime * (this._timeCounter / this.AccelTime));
		}
		return this.RunSpeed * num;
	}

	// Token: 0x0600478E RID: 18318 RVA: 0x00139F88 File Offset: 0x00138188
	private void FixedUpdate()
	{
		this._directionTimeCounter += Time.deltaTime;
		if (this._directionTimeCounter > this._nextDirectionChangeTime || !this.CanMoveDirection(this._escapeDirection))
		{
			this._escapeDirection = this.FindEscapeFleePosition();
			this._directionTimeCounter = 0f;
			this._nextDirectionChangeTime = UnityEngine.Random.Range(0.5f, 2f);
		}
		this._movement = this._escapeDirection * this.CurrentSpeed();
		Vector3 andResetExternalMovement = this._baseEnemy.GetAndResetExternalMovement();
		base.GetComponent<Rigidbody>().MovePosition(base.transform.position + this._escapeDirection * this.CurrentSpeed() * Time.deltaTime + andResetExternalMovement);
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > this.FleeTime)
		{
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			return;
		}
	}

	// Token: 0x0600478F RID: 18319 RVA: 0x0013A084 File Offset: 0x00138284
	private bool CanMoveDirection(Vector3 direction)
	{
		RaycastHit raycastHit;
		return Physics.Raycast(base.transform.position + direction + Vector3.up * 0.1f, Vector3.down, out raycastHit, 0.5f, PhysicsHelper.GetDefaultGroundAndPlatformCollision()) && !raycastHit.collider.isTrigger;
	}

	// Token: 0x06004790 RID: 18320 RVA: 0x0013A0E8 File Offset: 0x001382E8
	private Vector3 FindEscapeFleePosition()
	{
		if (IGameController.IGCInstance == null)
		{
			return Vector3.zero;
		}
		if (!IGameController.IGCInstance.Is2DLevel)
		{
			return Quaternion.Euler(0f, UnityEngine.Random.Range(-120f, 120f), 0f) * -base.transform.forward;
		}
		if (base.transform.forward.x < 0f)
		{
			return base.transform.position + Vector3.right * this.FleeDistance;
		}
		return base.transform.position + Vector3.left * this.FleeDistance;
	}

	// Token: 0x06004791 RID: 18321 RVA: 0x0013A1AC File Offset: 0x001383AC
	public override bool ShouldPlaySurpriseAnimation()
	{
		return false;
	}

	// Token: 0x04003791 RID: 14225
	public float RunSpeed = 5f;

	// Token: 0x04003792 RID: 14226
	public float AccelTime = 0.5f;

	// Token: 0x04003793 RID: 14227
	public float FleeTime = 10f;

	// Token: 0x04003794 RID: 14228
	public float FleeDistance = 10f;

	// Token: 0x04003795 RID: 14229
	public bool ShowGizmos;

	// Token: 0x04003796 RID: 14230
	private Vector3 _escapeDirection;

	// Token: 0x04003797 RID: 14231
	private float _timeCounter;

	// Token: 0x04003798 RID: 14232
	private float _directionTimeCounter;

	// Token: 0x04003799 RID: 14233
	private float _nextDirectionChangeTime = 4f;
}
