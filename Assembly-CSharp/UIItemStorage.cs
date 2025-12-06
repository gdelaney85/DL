using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000285 RID: 645
[AddComponentMenu("NGUI/Examples/UI Item Storage")]
public class UIItemStorage : MonoBehaviour
{
	// Token: 0x17000284 RID: 644
	// (get) Token: 0x060014FB RID: 5371 RVA: 0x0004C844 File Offset: 0x0004AA44
	public List<InvGameItem> items
	{
		get
		{
			while (this.mItems.Count < this.maxItemCount)
			{
				this.mItems.Add(null);
			}
			return this.mItems;
		}
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x0004C874 File Offset: 0x0004AA74
	public InvGameItem GetItem(int slot)
	{
		return (slot >= this.items.Count) ? null : this.mItems[slot];
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x0004C89C File Offset: 0x0004AA9C
	public InvGameItem Replace(int slot, InvGameItem item)
	{
		if (slot < this.maxItemCount)
		{
			InvGameItem result = this.items[slot];
			this.mItems[slot] = item;
			return result;
		}
		return item;
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x0004C8D4 File Offset: 0x0004AAD4
	private void Start()
	{
		if (this.template != null)
		{
			int num = 0;
			Bounds bounds = default(Bounds);
			for (int i = 0; i < this.maxRows; i++)
			{
				for (int j = 0; j < this.maxColumns; j++)
				{
					GameObject gameObject = NGUITools.AddChild(base.gameObject, this.template);
					Transform transform = gameObject.transform;
					transform.localPosition = new Vector3((float)this.padding + ((float)j + 0.5f) * (float)this.spacing, (float)(-(float)this.padding) - ((float)i + 0.5f) * (float)this.spacing, 0f);
					UIStorageSlot component = gameObject.GetComponent<UIStorageSlot>();
					if (component != null)
					{
						component.storage = this;
						component.slot = num;
					}
					bounds.Encapsulate(new Vector3((float)this.padding * 2f + (float)((j + 1) * this.spacing), (float)(-(float)this.padding) * 2f - (float)((i + 1) * this.spacing), 0f));
					if (++num >= this.maxItemCount)
					{
						if (this.background != null)
						{
							this.background.transform.localScale = bounds.size;
						}
						return;
					}
				}
			}
			if (this.background != null)
			{
				this.background.transform.localScale = bounds.size;
			}
		}
	}

	// Token: 0x04000EA4 RID: 3748
	public int maxItemCount = 8;

	// Token: 0x04000EA5 RID: 3749
	public int maxRows = 4;

	// Token: 0x04000EA6 RID: 3750
	public int maxColumns = 4;

	// Token: 0x04000EA7 RID: 3751
	public GameObject template;

	// Token: 0x04000EA8 RID: 3752
	public UIWidget background;

	// Token: 0x04000EA9 RID: 3753
	public int spacing = 128;

	// Token: 0x04000EAA RID: 3754
	public int padding = 10;

	// Token: 0x04000EAB RID: 3755
	private List<InvGameItem> mItems = new List<InvGameItem>();
}
