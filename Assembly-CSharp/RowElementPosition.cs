using System;
using UnityEngine;

// Token: 0x02000994 RID: 2452
public class RowElementPosition : IElementPosition
{
	// Token: 0x060047C5 RID: 18373 RVA: 0x0013B838 File Offset: 0x00139A38
	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		this._rigidBody = current._gameObject.GetComponent<Rigidbody>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	// Token: 0x060047C6 RID: 18374 RVA: 0x0013B864 File Offset: 0x00139A64
	public override void SetValues()
	{
		switch (this._elementPosition)
		{
		case ElementPosition.FIRST:
			this.SetFirstValues();
			break;
		case ElementPosition.MIDDLE:
			this.SetMiddleValues();
			break;
		case ElementPosition.LAST:
			this.SetLastValues();
			break;
		}
	}

	// Token: 0x060047C7 RID: 18375 RVA: 0x0013B8B0 File Offset: 0x00139AB0
	public override void InitializeFirstPosition()
	{
		if (this._elementPosition == ElementPosition.FIRST)
		{
			if (this._stackableEnemy.useRoamBehaviour)
			{
				if (this._stackableEnemy.RoamRoamPositions != null && this._stackableEnemy.RoamRoamPositions.childCount > 0)
				{
					Vector3 positionForSnakePosition = this._stackableEnemy.GetPositionForSnakePosition(0);
					positionForSnakePosition.y = base.transform.position.y;
					base.transform.position = positionForSnakePosition;
				}
				else
				{
					this.LogWarning("Horizontal stackable enemy has no RoamPosition attached");
				}
			}
			else
			{
				this.LogWarning("Horizontal stackable enemy is not using roam");
			}
		}
		else if (this._elementPosition != ElementPosition.FIRST && this._previous._element != null)
		{
			Vector3 positionForSnakePosition2 = this._stackableEnemy.GetPositionForSnakePosition(this.InitialPos);
			positionForSnakePosition2.y = base.transform.position.y;
			base.transform.position = positionForSnakePosition2;
		}
	}

	// Token: 0x060047C8 RID: 18376 RVA: 0x0013B9B8 File Offset: 0x00139BB8
	public override void SetFirstValues()
	{
		base.SetFirstValues();
	}

	// Token: 0x060047C9 RID: 18377 RVA: 0x0013B9C0 File Offset: 0x00139BC0
	protected bool IsWalkableWaiting()
	{
		return this._stackableEnemy._first._element != null && this._stackableEnemy._first._element.IsWalkable() && this._stackableEnemy._first._element.RoamBehaviour.State == BehaviourRoamState.WAITING;
	}

	// Token: 0x060047CA RID: 18378 RVA: 0x0013BA24 File Offset: 0x00139C24
	protected bool IsWalkableMoving()
	{
		return this._stackableEnemy._first._element != null && this._stackableEnemy._first._element.IsWalkable() && this._stackableEnemy._first._element.RoamBehaviour.State == BehaviourRoamState.MOVING;
	}

	// Token: 0x060047CB RID: 18379 RVA: 0x0013BA88 File Offset: 0x00139C88
	private void FixedUpdate()
	{
		if (this.Dest == Vector3.zero)
		{
			this.GetNextRoamPoint();
		}
		Vector3 position = Vector3.zero;
		Quaternion b = Quaternion.identity;
		Vector3 forward = this.Dest - base.transform.position;
		forward.y = 0f;
		b = Quaternion.LookRotation(forward);
		float num = this._stackableEnemy.RoamRoamSpeed;
		if (this._previous != null && this._previous._element != null && Vector3.SqrMagnitude(base.transform.position - this._previous._element.transform.position) > 4f)
		{
			num *= 1.5f;
		}
		if (this._enemy != null)
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, 0.15f);
		}
		if (this._previous != null && this._previous._element && this._previous._element.Dest == this.Dest)
		{
			Vector3 target = this._previous._element.transform.position + (base.transform.position - this._previous._element.transform.position).normalized * 1.5f;
			target.y = base.transform.position.y;
			position = Vector3.MoveTowards(base.transform.position, target, num * Time.deltaTime * 1.5f);
		}
		else
		{
			Vector3 dest = this.Dest;
			dest.y = base.transform.position.y;
			position = Vector3.MoveTowards(base.transform.position, dest, num * Time.deltaTime);
		}
		if (this._rigidBody != null)
		{
			this._rigidBody.MovePosition(position);
		}
		else
		{
			base.transform.position = position;
		}
		if (PrototypeHelper.HorizontalDistance(base.transform.position, this.Dest) < 0.05f)
		{
			this.GetNextRoamPoint();
		}
		if (this._enemy != null && this._animator != null)
		{
			this._animator.SetFloat("speed", this._stackableEnemy.RoamRoamSpeed);
		}
	}

	// Token: 0x060047CC RID: 18380 RVA: 0x0013BD24 File Offset: 0x00139F24
	private void GetNextRoamPoint()
	{
		int childCount = this._stackableEnemy.RoamRoamPositions.childCount;
		this.nextRoamPoint++;
		if (this.nextRoamPoint >= childCount)
		{
			this.nextRoamPoint = 0;
		}
		this.Dest = this._stackableEnemy.RoamRoamPositions.GetChild(this.nextRoamPoint).transform.position;
	}

	// Token: 0x060047CD RID: 18381 RVA: 0x0013BD8C File Offset: 0x00139F8C
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawSphere(this.Dest, 0.6f);
	}

	// Token: 0x060047CE RID: 18382 RVA: 0x0013BDA8 File Offset: 0x00139FA8
	private void LogWarning(object message)
	{
	}

	// Token: 0x040037CA RID: 14282
	protected int nextRoamPoint = -1;
}
