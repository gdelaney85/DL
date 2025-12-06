using System;
using UnityEngine;

// Token: 0x0200031C RID: 796
[AddComponentMenu("NGUI/Tween/Tween Width")]
[RequireComponent(typeof(UIWidget))]
public class TweenWidth : UITweener
{
	// Token: 0x1700034B RID: 843
	// (get) Token: 0x060019FC RID: 6652 RVA: 0x00071DBC File Offset: 0x0006FFBC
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

	// Token: 0x1700034C RID: 844
	// (get) Token: 0x060019FD RID: 6653 RVA: 0x00071DE4 File Offset: 0x0006FFE4
	// (set) Token: 0x060019FE RID: 6654 RVA: 0x00071DEC File Offset: 0x0006FFEC
	[Obsolete("Use 'value' instead")]
	public int width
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

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x060019FF RID: 6655 RVA: 0x00071DF8 File Offset: 0x0006FFF8
	// (set) Token: 0x06001A00 RID: 6656 RVA: 0x00071E08 File Offset: 0x00070008
	public int value
	{
		get
		{
			return this.cachedWidget.width;
		}
		set
		{
			this.cachedWidget.width = value;
		}
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x00071E18 File Offset: 0x00070018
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

	// Token: 0x06001A02 RID: 6658 RVA: 0x00071E9C File Offset: 0x0007009C
	public static TweenWidth Begin(UIWidget widget, float duration, int width)
	{
		TweenWidth tweenWidth = UITweener.Begin<TweenWidth>(widget.gameObject, duration);
		tweenWidth.from = widget.width;
		tweenWidth.to = width;
		if (duration <= 0f)
		{
			tweenWidth.Sample(1f, true);
			tweenWidth.enabled = false;
		}
		return tweenWidth;
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x00071EE8 File Offset: 0x000700E8
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x00071EF8 File Offset: 0x000700F8
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x00071F08 File Offset: 0x00070108
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x00071F18 File Offset: 0x00070118
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040012ED RID: 4845
	public int from = 100;

	// Token: 0x040012EE RID: 4846
	public int to = 100;

	// Token: 0x040012EF RID: 4847
	public bool updateTable;

	// Token: 0x040012F0 RID: 4848
	private UIWidget mWidget;

	// Token: 0x040012F1 RID: 4849
	private UITable mTable;
}
