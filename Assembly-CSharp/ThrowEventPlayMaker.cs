using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CD4 RID: 3284
public class ThrowEventPlayMaker : MonoBehaviour
{
	// Token: 0x060060EA RID: 24810 RVA: 0x001C24C8 File Offset: 0x001C06C8
	private void Start()
	{
		List<PlayMakerFSM> fsmList = PlayMakerFSM.FsmList;
		for (int i = 0; i < fsmList.Count; i++)
		{
			if (fsmList[i].FsmName.Contains(this.playMakerName))
			{
				this._playMakerFSM = fsmList[i];
				break;
			}
		}
	}

	// Token: 0x060060EB RID: 24811 RVA: 0x001C2520 File Offset: 0x001C0720
	public void ThrowEventPMaker(string name)
	{
		if (this._playMakerFSM != null)
		{
			this._playMakerFSM.SendEvent(name);
		}
	}

	// Token: 0x04005287 RID: 21127
	public string playMakerName;

	// Token: 0x04005288 RID: 21128
	private PlayMakerFSM _playMakerFSM;
}
