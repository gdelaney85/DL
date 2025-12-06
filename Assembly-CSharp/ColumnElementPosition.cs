using System;
using UnityEngine;

// Token: 0x0200097A RID: 2426
public class ColumnElementPosition : IElementPosition
{
	// Token: 0x06004703 RID: 18179 RVA: 0x00137CE0 File Offset: 0x00135EE0
	private void SetBehaviour(BehaviorController.BehaviorState state)
	{
		if (this._enemy != null && this._enemy._behaviorController != null && !this._withLerp)
		{
			this._enemy._behaviorController.SetBehavior(state);
		}
	}

	// Token: 0x06004704 RID: 18180 RVA: 0x00137D30 File Offset: 0x00135F30
	public void SetEnemyBehaviour()
	{
		if (this._enemy != null)
		{
			if (this._elementPosition == ElementPosition.FIRST)
			{
				this.SetBehaviour(BehaviorController.BehaviorState.Passive);
			}
			else if (this._enemy.GetEnemyType() == EnemyType.WALKER)
			{
				this.SetBehaviour(BehaviorController.BehaviorState.None);
			}
			else
			{
				this.SetBehaviour(BehaviorController.BehaviorState.Passive);
			}
		}
	}

	// Token: 0x06004705 RID: 18181 RVA: 0x00137D88 File Offset: 0x00135F88
	public override void InitializeFirstPosition()
	{
		if (this._elementPosition == ElementPosition.FIRST)
		{
			if (this._stackableEnemy.useRoamBehaviour && this._stackableEnemy.RoamRoamPositions != null && this._stackableEnemy.RoamRoamPositions.childCount > 0)
			{
				base.transform.position = this._stackableEnemy.RoamRoamPositions.GetChild(0).position;
				if (this._stackableEnemy.RoamRoamPositions.childCount > 1)
				{
					base.transform.LookAt(this._stackableEnemy.RoamRoamPositions.GetChild(1).position);
				}
			}
		}
		else if (this._elementPosition != ElementPosition.FIRST && this._previous._element != null)
		{
			base.transform.position = this._previous._position.GetTopPosition() + this._current._position.GetBottomOffset() + this._current._position.GetFrontMiddleOffset();
		}
	}

	// Token: 0x06004706 RID: 18182 RVA: 0x00137EA0 File Offset: 0x001360A0
	public override void SetValues()
	{
		switch (this._elementPosition)
		{
		case ElementPosition.FIRST:
			if (this._withLerp)
			{
				int layerMask = 1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Platform");
				RaycastHit raycastHit;
				if (Physics.Raycast(base.transform.position + Vector3.up * 0.5f, Vector3.down, out raycastHit, 30f, layerMask))
				{
					this.Dest = raycastHit.point + 0.01f * Vector3.up;
				}
			}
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

	// Token: 0x06004707 RID: 18183 RVA: 0x00137F70 File Offset: 0x00136170
	protected virtual void FixedUpdate()
	{
		if (this._current._element != null)
		{
			if (this._withLerp)
			{
				this._actualTime += Time.deltaTime;
				if (this._actualTime >= this._timeToStartFalling)
				{
					Vector3 vector = Vector3.zero;
					if (this._elementPosition == ElementPosition.FIRST)
					{
						vector = this.Dest + this._current._position.GetBottomOffset() + this._current._position.GetFrontMiddleOffset();
					}
					else
					{
						vector = this._previous._position.GetTopPosition() + this._current._position.GetBottomOffset() + this._current._position.GetFrontMiddleOffset();
					}
					Vector3 position = Vector3.MoveTowards(base.transform.position, vector, -Physics.gravity.y * Time.deltaTime);
					if (base.GetComponent<Rigidbody>() != null && !base.GetComponent<Rigidbody>().isKinematic)
					{
						base.GetComponent<Rigidbody>().MovePosition(position);
					}
					else
					{
						base.transform.position = position;
					}
					if (Vector3.Distance(base.transform.position, vector) < 0.1f)
					{
						this._actualTime = 0f;
						this._withLerp = false;
						this.Dest = Vector3.zero;
						this.SetEnemyBehaviour();
					}
				}
			}
			else if (this._elementPosition != ElementPosition.FIRST && this._previous._element != null)
			{
				base.transform.position = this._previous._position.GetTopPosition() + this._current._position.GetBottomOffset() + this._current._position.GetFrontMiddleOffset();
			}
		}
	}

	// Token: 0x04003710 RID: 14096
	private float _timeToStartFalling = 0.4f;

	// Token: 0x04003711 RID: 14097
	private float _actualTime;
}
