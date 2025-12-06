using System;
using UnityEngine;

// Token: 0x02000AEB RID: 2795
public class SPScrollItemView : MonoBehaviour
{
	// Token: 0x060052AF RID: 21167 RVA: 0x0017D720 File Offset: 0x0017B920
	private void Start()
	{
		this.thisCollider = base.GetComponent<BoxCollider>();
	}

	// Token: 0x060052B0 RID: 21168 RVA: 0x0017D730 File Offset: 0x0017B930
	private void Update()
	{
		this.CheckVisibilty(false);
	}

	// Token: 0x060052B1 RID: 21169 RVA: 0x0017D73C File Offset: 0x0017B93C
	public bool verifyVisibility()
	{
		return this.verifyVisibilityDel == null || this.verifyVisibilityDel();
	}

	// Token: 0x060052B2 RID: 21170 RVA: 0x0017D758 File Offset: 0x0017B958
	public void CheckVisibilty(bool non = false)
	{
		if (this.panel == null || non)
		{
			return;
		}
		bool flag = this.panel.GetPercentageVisibility(this.backgroundSprite) > 0.5f;
		if (flag != this.isVisible && this.thisCollider != null)
		{
			this.isVisible = flag;
			this.thisCollider.enabled = this.isVisible;
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			if (!this.isVisible)
			{
				base.StartCoroutine(this.listPopulator.ItemIsInvisible(this.itemNumber));
			}
		}
	}

	// Token: 0x04004356 RID: 17238
	public UISprite backgroundSprite;

	// Token: 0x04004357 RID: 17239
	public UIPanel panel;

	// Token: 0x04004358 RID: 17240
	public SPScrollView listPopulator;

	// Token: 0x04004359 RID: 17241
	private BoxCollider thisCollider;

	// Token: 0x0400435A RID: 17242
	public int itemNumber;

	// Token: 0x0400435B RID: 17243
	public int itemDataIndex;

	// Token: 0x0400435C RID: 17244
	private bool isVisible = true;

	// Token: 0x0400435D RID: 17245
	[HideInInspector]
	public SPScrollItemView.VisibilityDelegate verifyVisibilityDel;

	// Token: 0x0400435E RID: 17246
	public int sizeCell;

	// Token: 0x02000E92 RID: 3730
	// (Invoke) Token: 0x06007006 RID: 28678
	[HideInInspector]
	public delegate bool VisibilityDelegate();
}
