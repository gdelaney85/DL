using System;

// Token: 0x0200097E RID: 2430
public class OnMobActionStart : EventArgs
{
	// Token: 0x06004726 RID: 18214 RVA: 0x00138778 File Offset: 0x00136978
	public OnMobActionStart(BehaviorController.BehaviorState state, ProxyPlayer dragon)
	{
		this._state = state;
		this._dragon = dragon;
	}

	// Token: 0x17000897 RID: 2199
	// (get) Token: 0x06004727 RID: 18215 RVA: 0x00138790 File Offset: 0x00136990
	// (set) Token: 0x06004728 RID: 18216 RVA: 0x00138798 File Offset: 0x00136998
	public BehaviorController.BehaviorState _state { get; set; }

	// Token: 0x17000898 RID: 2200
	// (get) Token: 0x06004729 RID: 18217 RVA: 0x001387A4 File Offset: 0x001369A4
	// (set) Token: 0x0600472A RID: 18218 RVA: 0x001387AC File Offset: 0x001369AC
	public ProxyPlayer _dragon { get; set; }
}
