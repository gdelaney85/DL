using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009A0 RID: 2464
public class SpikyWormBossMinionBehavior : EnemyBehavior
{
	// Token: 0x06004833 RID: 18483 RVA: 0x0013E30C File Offset: 0x0013C50C
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		if (this._roamPositions == null)
		{
			this._roamPositions = new List<Vector3>();
		}
		this._animator = base.GetComponentInChildren<Animator>();
		this._animator.SetTrigger("Spikes_OUT");
	}

	// Token: 0x06004834 RID: 18484 RVA: 0x0013E354 File Offset: 0x0013C554
	public void FollowEnemy(IEnemy enemy)
	{
		this._enemyToFollow = enemy;
	}

	// Token: 0x06004835 RID: 18485 RVA: 0x0013E360 File Offset: 0x0013C560
	public void AddRoamPoint(Vector3 roamPos)
	{
		this._roamPositions.Add(roamPos);
	}

	// Token: 0x06004836 RID: 18486 RVA: 0x0013E370 File Offset: 0x0013C570
	public override bool CanBeHit()
	{
		return false;
	}

	// Token: 0x06004837 RID: 18487 RVA: 0x0013E374 File Offset: 0x0013C574
	private void FixedUpdate()
	{
		this._speed = this.WormHead.GetSpeed();
		Vector3 destination = this.GetDestination();
		this._movement = destination - base.transform.position;
		this._movement.y = 0f;
		this._movement.Normalize();
		float d = Mathf.Lerp(this._speed, this._speed + 0.1f, Vector3.Distance(base.transform.position, destination) - 1f);
		this._movement *= d;
		base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + this._movement * Time.deltaTime * this._baseEnemy.GetSpeedModifierFactor());
	}

	// Token: 0x06004838 RID: 18488 RVA: 0x0013E448 File Offset: 0x0013C648
	public Vector3 GetDestination()
	{
		if (this._enemyToFollow != null)
		{
			Vector3 b = base.transform.position - this._enemyToFollow.transform.position;
			if (b.magnitude > 2f)
			{
				b = b.normalized * 2f;
			}
			if (this._roamPositions.Count > 0)
			{
				SpikyWormBossMinionBehavior component = this._enemyToFollow.GetComponent<SpikyWormBossMinionBehavior>();
				if (component && component.GetRoamPositions().Count > 0 && component.GetRoamPositions()[0] == this._roamPositions[0])
				{
					return this._enemyToFollow.transform.position + b;
				}
				if (Vector3.SqrMagnitude(base.transform.position - this._roamPositions[0]) < 0.2f)
				{
					this._roamPositions.RemoveAt(0);
				}
				if (this._roamPositions.Count > 0)
				{
					return this._roamPositions[0];
				}
			}
			return this._enemyToFollow.transform.position + b;
		}
		return base.transform.position;
	}

	// Token: 0x06004839 RID: 18489 RVA: 0x0013E594 File Offset: 0x0013C794
	public List<Vector3> GetRoamPositions()
	{
		return this._roamPositions;
	}

	// Token: 0x0600483A RID: 18490 RVA: 0x0013E59C File Offset: 0x0013C79C
	public void SetRoamPositions(List<Vector3> roamPositions)
	{
		this._roamPositions = new List<Vector3>(roamPositions);
	}

	// Token: 0x04003847 RID: 14407
	[HideInInspector]
	public AngryWalkerWormBehavior WormHead;

	// Token: 0x04003848 RID: 14408
	private float _speed = 1f;

	// Token: 0x04003849 RID: 14409
	private Animator _animator;

	// Token: 0x0400384A RID: 14410
	private IEnemy _enemyToFollow;

	// Token: 0x0400384B RID: 14411
	private List<Vector3> _roamPositions;
}
