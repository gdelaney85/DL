using System;
using UnityEngine;

// Token: 0x02000CE1 RID: 3297
public class ItemBoughtArgs : EventArgs
{
	// Token: 0x06006145 RID: 24901 RVA: 0x001C40A0 File Offset: 0x001C22A0
	public ItemBoughtArgs(SHOP_KIND purchageKind, int itemId, string iapIdentifier, GameObject item)
	{
		this.PurchaseKind = purchageKind;
		this.ItemId = itemId;
		this.IAPIdentifier = iapIdentifier;
		this.Item = item;
	}

	// Token: 0x17000B3B RID: 2875
	// (get) Token: 0x06006146 RID: 24902 RVA: 0x001C40D0 File Offset: 0x001C22D0
	// (set) Token: 0x06006147 RID: 24903 RVA: 0x001C40D8 File Offset: 0x001C22D8
	public SHOP_KIND PurchaseKind { get; private set; }

	// Token: 0x17000B3C RID: 2876
	// (get) Token: 0x06006148 RID: 24904 RVA: 0x001C40E4 File Offset: 0x001C22E4
	// (set) Token: 0x06006149 RID: 24905 RVA: 0x001C40EC File Offset: 0x001C22EC
	public int ItemId { get; private set; }

	// Token: 0x17000B3D RID: 2877
	// (get) Token: 0x0600614A RID: 24906 RVA: 0x001C40F8 File Offset: 0x001C22F8
	// (set) Token: 0x0600614B RID: 24907 RVA: 0x001C4100 File Offset: 0x001C2300
	public string IAPIdentifier { get; private set; }

	// Token: 0x17000B3E RID: 2878
	// (get) Token: 0x0600614C RID: 24908 RVA: 0x001C410C File Offset: 0x001C230C
	// (set) Token: 0x0600614D RID: 24909 RVA: 0x001C4114 File Offset: 0x001C2314
	public GameObject Item { get; private set; }
}
