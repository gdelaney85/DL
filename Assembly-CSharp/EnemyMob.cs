using System;
using UnityEngine;

// Token: 0x02000980 RID: 2432
public class EnemyMob : MonoBehaviour
{
	// Token: 0x14000091 RID: 145
	// (add) Token: 0x0600472D RID: 18221 RVA: 0x001387C8 File Offset: 0x001369C8
	// (remove) Token: 0x0600472E RID: 18222 RVA: 0x001387E4 File Offset: 0x001369E4
	public event EventHandler<OnMobActionStart> EventMobActionStart;

	// Token: 0x14000092 RID: 146
	// (add) Token: 0x0600472F RID: 18223 RVA: 0x00138800 File Offset: 0x00136A00
	// (remove) Token: 0x06004730 RID: 18224 RVA: 0x0013881C File Offset: 0x00136A1C
	public event EventHandler<OnMobActionEnd> EventMobActionEnd;

	// Token: 0x06004731 RID: 18225 RVA: 0x00138838 File Offset: 0x00136A38
	private void Start()
	{
		this._enemyList = base.GetComponentsInChildren<AngryWalkerBehavior>(true);
	}

	// Token: 0x06004732 RID: 18226 RVA: 0x00138848 File Offset: 0x00136A48
	private void LateUpdate()
	{
		if (this._isMobFollowing)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < this._enemyList.Length; i++)
			{
				if (this._enemyList[i] != null)
				{
					num2++;
					if (!this._enemyList[i].IsFollowing)
					{
						num++;
					}
				}
			}
			if (num > 0 && num >= num2)
			{
				this._isMobFollowing = false;
				this.EventMobActionEnd(this, new OnMobActionEnd());
			}
		}
	}

	// Token: 0x06004733 RID: 18227 RVA: 0x001388D0 File Offset: 0x00136AD0
	public void ChangeMobState(BehaviorController.BehaviorState state, ProxyPlayer _dragon)
	{
		this._isMobFollowing = true;
		this.EventMobActionStart(this, new OnMobActionStart(state, _dragon));
	}

	// Token: 0x06004734 RID: 18228 RVA: 0x001388EC File Offset: 0x00136AEC
	public void OnValidate()
	{
	}

	// Token: 0x0400371B RID: 14107
	public DetectAction BehaviourDetectAction;

	// Token: 0x0400371C RID: 14108
	[SerializeField]
	private AngryWalkerBehavior[] _enemyList;

	// Token: 0x0400371D RID: 14109
	private bool _isMobFollowing;
}
