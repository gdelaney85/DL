using System;
using UnityEngine;

// Token: 0x02000317 RID: 791
[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener
{
	// Token: 0x1700033F RID: 831
	// (get) Token: 0x060019C8 RID: 6600 RVA: 0x00071468 File Offset: 0x0006F668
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

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x060019C9 RID: 6601 RVA: 0x00071490 File Offset: 0x0006F690
	// (set) Token: 0x060019CA RID: 6602 RVA: 0x00071498 File Offset: 0x0006F698
	[Obsolete("Use 'value' instead")]
	public Vector3 position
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

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x060019CB RID: 6603 RVA: 0x000714A4 File Offset: 0x0006F6A4
	// (set) Token: 0x060019CC RID: 6604 RVA: 0x000714D8 File Offset: 0x0006F6D8
	public Vector3 value
	{
		get
		{
			return (!this.worldSpace) ? this.cachedTransform.localPosition : this.cachedTransform.position;
		}
		set
		{
			if (this.mRect == null || !this.mRect.isAnchored || this.worldSpace)
			{
				if (this.worldSpace)
				{
					this.cachedTransform.position = value;
				}
				else
				{
					this.cachedTransform.localPosition = value;
				}
			}
			else
			{
				value -= this.cachedTransform.localPosition;
				NGUIMath.MoveRect(this.mRect, value.x, value.y);
			}
		}
	}

	// Token: 0x060019CD RID: 6605 RVA: 0x0007156C File Offset: 0x0006F76C
	private void Awake()
	{
		this.mRect = base.GetComponent<UIRect>();
	}

	// Token: 0x060019CE RID: 6606 RVA: 0x0007157C File Offset: 0x0006F77C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x060019CF RID: 6607 RVA: 0x000715A8 File Offset: 0x0006F7A8
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration);
		tweenPosition.from = tweenPosition.value;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x000715F0 File Offset: 0x0006F7F0
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos, bool worldSpace)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration);
		tweenPosition.worldSpace = worldSpace;
		tweenPosition.from = tweenPosition.value;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x00071640 File Offset: 0x0006F840
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x060019D2 RID: 6610 RVA: 0x00071650 File Offset: 0x0006F850
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x060019D3 RID: 6611 RVA: 0x00071660 File Offset: 0x0006F860
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x060019D4 RID: 6612 RVA: 0x00071670 File Offset: 0x0006F870
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040012D5 RID: 4821
	public Vector3 from;

	// Token: 0x040012D6 RID: 4822
	public Vector3 to;

	// Token: 0x040012D7 RID: 4823
	[HideInInspector]
	public bool worldSpace;

	// Token: 0x040012D8 RID: 4824
	private Transform mTrans;

	// Token: 0x040012D9 RID: 4825
	private UIRect mRect;
}
