using System;
using UnityEngine;

// Token: 0x020009FD RID: 2557
[RequireComponent(typeof(BehaviorController))]
[RequireComponent(typeof(EnemyKillReward))]
public class HitInfo : EventArgs
{
	// Token: 0x06004BA2 RID: 19362 RVA: 0x00153694 File Offset: 0x00151894
	public HitInfo(ProxyPlayer dragon, bool phisical)
	{
		this._hitBy = dragon;
		this._isPhisical = phisical;
	}

	// Token: 0x170008CA RID: 2250
	// (get) Token: 0x06004BA3 RID: 19363 RVA: 0x001536AC File Offset: 0x001518AC
	// (set) Token: 0x06004BA4 RID: 19364 RVA: 0x001536B4 File Offset: 0x001518B4
	public ProxyPlayer _hitBy { get; set; }

	// Token: 0x170008CB RID: 2251
	// (get) Token: 0x06004BA5 RID: 19365 RVA: 0x001536C0 File Offset: 0x001518C0
	// (set) Token: 0x06004BA6 RID: 19366 RVA: 0x001536C8 File Offset: 0x001518C8
	public bool _isPhisical { get; set; }
}
