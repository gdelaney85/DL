using System;
using UnityEngine;

// Token: 0x020008B1 RID: 2225
public class ActivationBaseItem : MonoBehaviour
{
	// Token: 0x06003F32 RID: 16178 RVA: 0x0010E7A8 File Offset: 0x0010C9A8
	public virtual void ActivateItem()
	{
		this._isEnabled = true;
	}

	// Token: 0x06003F33 RID: 16179 RVA: 0x0010E7B4 File Offset: 0x0010C9B4
	public virtual void DeactivateItem()
	{
		this._isEnabled = false;
	}

	// Token: 0x04003164 RID: 12644
	protected bool _isEnabled;
}
