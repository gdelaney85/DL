using System;

// Token: 0x020009F4 RID: 2548
public class GroupBehaviorRevenge : GroupBehavior
{
	// Token: 0x06004B6F RID: 19311 RVA: 0x00151BA4 File Offset: 0x0014FDA4
	public override void Start()
	{
		base.Start();
		for (int i = 0; i < this._group.Length; i++)
		{
			this._group[i].EventDeath += this.EnemyDead;
		}
	}

	// Token: 0x06004B70 RID: 19312 RVA: 0x00151BEC File Offset: 0x0014FDEC
	private void EnemyDead(object sender, HitInfo args)
	{
		if (this._triggered)
		{
			return;
		}
		for (int i = 0; i < this._group.Length; i++)
		{
			if (this._group[i] != null)
			{
				this._group[i].EventDeath -= this.EnemyDead;
				this._group[i].Blind = false;
				this._group[i].SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
				this._triggered = true;
			}
		}
	}
}
