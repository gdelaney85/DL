using System;
using UnityEngine;

// Token: 0x02000CD3 RID: 3283
public class HitEnemyPlayMaker : MonoBehaviour
{
	// Token: 0x060060E8 RID: 24808 RVA: 0x001C2490 File Offset: 0x001C0690
	public void EventTakesDamage()
	{
		if (this.playMakerFSM != null)
		{
			this.playMakerFSM.SendEvent(this.nameEventPlayMaker);
		}
	}

	// Token: 0x04005285 RID: 21125
	public PlayMakerFSM playMakerFSM;

	// Token: 0x04005286 RID: 21126
	public string nameEventPlayMaker;
}
