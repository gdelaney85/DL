using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000982 RID: 2434
public class GoToPointBehavior : EnemyBehavior
{
	// Token: 0x06004743 RID: 18243 RVA: 0x00138C24 File Offset: 0x00136E24
	private void Start()
	{
		this.NextActiveBehavior.enabled = false;
	}

	// Token: 0x06004744 RID: 18244 RVA: 0x00138C34 File Offset: 0x00136E34
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._currentDest = 0;
	}

	// Token: 0x06004745 RID: 18245 RVA: 0x00138C48 File Offset: 0x00136E48
	public override float GetSpeed()
	{
		return this.Speed;
	}

	// Token: 0x06004746 RID: 18246 RVA: 0x00138C50 File Offset: 0x00136E50
	public override bool ShouldPlaySurpriseAnimation()
	{
		return false;
	}

	// Token: 0x06004747 RID: 18247 RVA: 0x00138C54 File Offset: 0x00136E54
	private void FixedUpdate()
	{
		Vector3 position = this.PathToGo.transform.GetChild(this._currentDest).transform.position;
		this._movement = (position - base.transform.position).normalized * this.Speed;
		base.GetComponent<Rigidbody>().MovePosition(Vector3.MoveTowards(base.transform.position, position, this.Speed * Time.deltaTime));
		if (Vector3.Distance(base.transform.position, position) < 0.2f)
		{
			this._currentDest++;
		}
		if (this._currentDest >= this.PathToGo.transform.childCount)
		{
			EventDelegate.Execute(this.OnArriveDestination);
			this._behaviorController.ActiveBehavior = this.NextActiveBehavior;
			UnityEngine.Object.Destroy(this);
			this._behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	// Token: 0x0400372D RID: 14125
	public GameObject PathToGo;

	// Token: 0x0400372E RID: 14126
	public float Speed;

	// Token: 0x0400372F RID: 14127
	public EnemyBehavior NextActiveBehavior;

	// Token: 0x04003730 RID: 14128
	public List<EventDelegate> OnArriveDestination;

	// Token: 0x04003731 RID: 14129
	private int _currentDest;
}
