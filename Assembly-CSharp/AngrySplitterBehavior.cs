using System;

// Token: 0x02000970 RID: 2416
public class AngrySplitterBehavior : EnemyBehavior
{
	// Token: 0x060046BC RID: 18108 RVA: 0x00135944 File Offset: 0x00133B44
	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		this._eps = base.GetComponent<EnemySplitterBoss>();
		this._eps.ActivateBigDaddy();
		GUIMain.Instance.ActivateBoss(this._baseEnemy, "ic-enemy_wolkerfrog");
	}

	// Token: 0x040036BB RID: 14011
	private EnemySplitterBoss _eps;
}
