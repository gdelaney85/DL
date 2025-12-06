using System;
using UnityEngine;

// Token: 0x02000A49 RID: 2633
public class StartFSMBoss : MonoBehaviour
{
	// Token: 0x06004DAC RID: 19884 RVA: 0x0015D078 File Offset: 0x0015B278
	public void InitFSMBoss()
	{
		if (this.FSM != null)
		{
			this.FSM.SendEvent(this.FsmEvent);
		}
	}

	// Token: 0x04003CED RID: 15597
	public PlayMakerFSM FSM;

	// Token: 0x04003CEE RID: 15598
	public string FsmEvent = "Boss_Start";
}
