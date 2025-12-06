using System;
using UnityEngine;

// Token: 0x02000319 RID: 793
[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class TweenScale : UITweener
{
	// Token: 0x17000345 RID: 837
	// (get) Token: 0x060019E2 RID: 6626 RVA: 0x0007186C File Offset: 0x0006FA6C
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000346 RID: 838
	// (get) Token: 0x060019E3 RID: 6627 RVA: 0x00071894 File Offset: 0x0006FA94
	// (set) Token: 0x060019E4 RID: 6628 RVA: 0x000718A4 File Offset: 0x0006FAA4
	public Vector3 value
	{
		get
		{
			return this.cachedTransform.localScale;
		}
		set
		{
			this.cachedTransform.localScale = value;
		}
	}

	// Token: 0x17000347 RID: 839
	// (get) Token: 0x060019E5 RID: 6629 RVA: 0x000718B4 File Offset: 0x0006FAB4
	// (set) Token: 0x060019E6 RID: 6630 RVA: 0x000718BC File Offset: 0x0006FABC
	[Obsolete("Use 'value' instead")]
	public Vector3 scale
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

	// Token: 0x060019E7 RID: 6631 RVA: 0x000718C8 File Offset: 0x0006FAC8
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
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

	// Token: 0x060019E8 RID: 6632 RVA: 0x00071950 File Offset: 0x0006FB50
	public static TweenScale Begin(GameObject go, float duration, Vector3 scale)
	{
		TweenScale tweenScale = UITweener.Begin<TweenScale>(go, duration);
		tweenScale.from = tweenScale.value;
		tweenScale.to = scale;
		if (duration <= 0f)
		{
			tweenScale.Sample(1f, true);
			tweenScale.enabled = false;
		}
		return tweenScale;
	}

	// Token: 0x060019E9 RID: 6633 RVA: 0x00071998 File Offset: 0x0006FB98
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x000719A8 File Offset: 0x0006FBA8
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x060019EB RID: 6635 RVA: 0x000719B8 File Offset: 0x0006FBB8
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x060019EC RID: 6636 RVA: 0x000719C8 File Offset: 0x0006FBC8
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040012DE RID: 4830
	public Vector3 from = Vector3.one;

	// Token: 0x040012DF RID: 4831
	public Vector3 to = Vector3.one;

	// Token: 0x040012E0 RID: 4832
	public bool updateTable;

	// Token: 0x040012E1 RID: 4833
	private Transform mTrans;

	// Token: 0x040012E2 RID: 4834
	private UITable mTable;
}
