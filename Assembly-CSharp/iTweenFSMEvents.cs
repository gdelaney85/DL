using System;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

// Token: 0x020008A4 RID: 2212
public class iTweenFSMEvents : MonoBehaviour
{
	// Token: 0x06003F0B RID: 16139 RVA: 0x0010E188 File Offset: 0x0010C388
	private void iTweenOnStart(int aniTweenID)
	{
		if (this.itweenID == aniTweenID)
		{
			this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.startEvent);
		}
	}

	// Token: 0x06003F0C RID: 16140 RVA: 0x0010E1B4 File Offset: 0x0010C3B4
	private void iTweenOnComplete(int aniTweenID)
	{
		if (this.itweenID == aniTweenID)
		{
			if (this.islooping)
			{
				if (!this.donotfinish)
				{
					this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.finishEvent);
					this.itweenFSMAction.Finish();
				}
			}
			else
			{
				this.itweenFSMAction.Fsm.Event(this.itweenFSMAction.finishEvent);
				this.itweenFSMAction.Finish();
			}
		}
	}

	// Token: 0x0400313C RID: 12604
	public static int itweenIDCount;

	// Token: 0x0400313D RID: 12605
	public int itweenID;

	// Token: 0x0400313E RID: 12606
	public iTweenFsmAction itweenFSMAction;

	// Token: 0x0400313F RID: 12607
	public bool donotfinish;

	// Token: 0x04003140 RID: 12608
	public bool islooping;
}
