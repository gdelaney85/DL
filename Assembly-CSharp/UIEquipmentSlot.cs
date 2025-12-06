using System;
using UnityEngine;

// Token: 0x02000283 RID: 643
[AddComponentMenu("NGUI/Examples/UI Equipment Slot")]
public class UIEquipmentSlot : UIItemSlot
{
	// Token: 0x17000282 RID: 642
	// (get) Token: 0x060014EF RID: 5359 RVA: 0x0004C358 File Offset: 0x0004A558
	protected override InvGameItem observedItem
	{
		get
		{
			return (!(this.equipment != null)) ? null : this.equipment.GetItem(this.slot);
		}
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x0004C390 File Offset: 0x0004A590
	protected override InvGameItem Replace(InvGameItem item)
	{
		return (!(this.equipment != null)) ? item : this.equipment.Replace(this.slot, item);
	}

	// Token: 0x04000E99 RID: 3737
	public InvEquipment equipment;

	// Token: 0x04000E9A RID: 3738
	public InvBaseItem.Slot slot;
}
