using System;
using UnityEngine;

// Token: 0x02000315 RID: 789
[RequireComponent(typeof(UIWidget))]
[AddComponentMenu("NGUI/Tween/Tween Height")]
public class TweenHeight : UITweener
{
	// Token: 0x17000339 RID: 825
	// (get) Token: 0x060019B2 RID: 6578 RVA: 0x000711F0 File Offset: 0x0006F3F0
	public UIWidget cachedWidget
	{
		get
		{
			if (this.mWidget == null)
			{
				this.mWidget = base.GetComponent<UIWidget>();
			}
			return this.mWidget;
		}
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x060019B3 RID: 6579 RVA: 0x00071218 File Offset: 0x0006F418
	// (set) Token: 0x060019B4 RID: 6580 RVA: 0x00071220 File Offset: 0x0006F420
	[Obsolete("Use 'value' instead")]
	public int height
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x060019B5 RID: 6581 RVA: 0x0007122C File Offset: 0x0006F42C
	// (set) Token: 0x060019B6 RID: 6582 RVA: 0x0007123C File Offset: 0x0006F43C
	public int value
	{
		get
		{
			return this.cachedWidget.height;
		}
		set
		{
			this.cachedWidget.height = value;
		}
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x0007124C File Offset: 0x0006F44C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Mathf.RoundToInt((float)this.from * (1f - factor) + (float)this.to * factor);
		if (this.updateTable)
		{
			if (this.mTable == null)
			{
				this.mTable = NGUITools.FindInParents<UITable>(base.gameObject);
				if (this.mTable == null)
				{
					this.updateTable = false;
					return;
				}
			}
			this.mTable.repositionNow = true;
		}
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x000712D0 File Offset: 0x0006F4D0
	public static TweenHeight Begin(UIWidget widget, float duration, int height)
	{
		TweenHeight tweenHeight = UITweener.Begin<TweenHeight>(widget.gameObject, duration);
		tweenHeight.from = widget.height;
		tweenHeight.to = height;
		if (duration <= 0f)
		{
			tweenHeight.Sample(1f, true);
			tweenHeight.enabled = false;
		}
		return tweenHeight;
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x0007131C File Offset: 0x0006F51C
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x0007132C File Offset: 0x0006F52C
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x0007133C File Offset: 0x0006F53C
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x0007134C File Offset: 0x0006F54C
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040012CD RID: 4813
	public int from = 100;

	// Token: 0x040012CE RID: 4814
	public int to = 100;

	// Token: 0x040012CF RID: 4815
	public bool updateTable;

	// Token: 0x040012D0 RID: 4816
	private UIWidget mWidget;

	// Token: 0x040012D1 RID: 4817
	private UITable mTable;
}
