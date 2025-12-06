using System;
using UnityEngine;

// Token: 0x02000768 RID: 1896
public class PlayMakerRPCProxy : MonoBehaviour
{
	// Token: 0x0600396F RID: 14703 RVA: 0x000F6110 File Offset: 0x000F4310
	public void Reset()
	{
		this.fsms = base.GetComponents<PlayMakerFSM>();
	}

	// Token: 0x06003970 RID: 14704 RVA: 0x000F6120 File Offset: 0x000F4320
	public void ForwardEvent(string eventName)
	{
		foreach (PlayMakerFSM playMakerFSM in this.fsms)
		{
			playMakerFSM.SendEvent(eventName);
		}
	}

	// Token: 0x04002AD5 RID: 10965
	public PlayMakerFSM[] fsms;
}
