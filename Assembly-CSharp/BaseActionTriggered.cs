using System;
using UnityEngine;

// Token: 0x02000B6D RID: 2925
public class BaseActionTriggered : MonoBehaviour
{
	// Token: 0x0600587C RID: 22652 RVA: 0x00191DB8 File Offset: 0x0018FFB8
	public virtual bool ThrowEvent()
	{
		return true;
	}

	// Token: 0x0600587D RID: 22653 RVA: 0x00191DBC File Offset: 0x0018FFBC
	public void AddCallbackStateButton(Action callback)
	{
		this._activateStateButtonCallback = callback;
	}

	// Token: 0x040049C0 RID: 18880
	protected Action _activateStateButtonCallback;
}
