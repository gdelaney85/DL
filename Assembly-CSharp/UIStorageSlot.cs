using System;
using UnityEngine;

// Token: 0x02000286 RID: 646
[AddComponentMenu("NGUI/Examples/UI Storage Slot")]
public class UIStorageSlot : UIItemSlot
{
	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06001500 RID: 5376 RVA: 0x0004CA5C File Offset: 0x0004AC5C
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.storage != null)) ? null : this.storage.GetItem(this.slot);
		}
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x0004CA94 File Offset: 0x0004AC94
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.storage != null)) ? item : this.storage.Replace(this.slot, item);
	}

	// Token: 0x04000EAC RID: 3756
	public UIItemStorage storage;

	// Token: 0x04000EAD RID: 3757
	public int slot;
}
