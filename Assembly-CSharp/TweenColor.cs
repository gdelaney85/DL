using System;
using UnityEngine;

// Token: 0x02000313 RID: 787
[AddComponentMenu("NGUI/Tween/Tween Color")]
public class TweenColor : UITweener
{
	// Token: 0x0600199A RID: 6554 RVA: 0x00070DFC File Offset: 0x0006EFFC
	private void Cache()
	{
		this.mCached = true;
		this.mWidget = base.GetComponent<UIWidget>();
		if (this.mWidget != null)
		{
			return;
		}
		this.mSr = base.GetComponent<SpriteRenderer>();
		if (this.mSr != null)
		{
			return;
		}
		Renderer component = base.GetComponent<Renderer>();
		if (component != null)
		{
			this.mMat = component.material;
			return;
		}
		this.mLight = base.GetComponent<Light>();
		if (this.mLight == null)
		{
			this.mWidget = base.GetComponentInChildren<UIWidget>();
		}
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x0600199B RID: 6555 RVA: 0x00070E98 File Offset: 0x0006F098
	// (set) Token: 0x0600199C RID: 6556 RVA: 0x00070EA0 File Offset: 0x0006F0A0
	[Obsolete("Use 'value' instead")]
	public Color color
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

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x0600199D RID: 6557 RVA: 0x00070EAC File Offset: 0x0006F0AC
	// (set) Token: 0x0600199E RID: 6558 RVA: 0x00070F44 File Offset: 0x0006F144
	public Color value
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mWidget != null)
			{
				return this.mWidget.color;
			}
			if (this.mMat != null)
			{
				return this.mMat.color;
			}
			if (this.mSr != null)
			{
				return this.mSr.color;
			}
			if (this.mLight != null)
			{
				return this.mLight.color;
			}
			return Color.black;
		}
		set
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mWidget != null)
			{
				this.mWidget.color = value;
			}
			else if (this.mMat != null)
			{
				this.mMat.color = value;
			}
			else if (this.mSr != null)
			{
				this.mSr.color = value;
			}
			else if (this.mLight != null)
			{
				this.mLight.color = value;
				this.mLight.enabled = (value.r + value.g + value.b > 0.01f);
			}
		}
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x00071010 File Offset: 0x0006F210
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Color.Lerp(this.from, this.to, factor);
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x0007102C File Offset: 0x0006F22C
	public static TweenColor Begin(GameObject go, float duration, Color color)
	{
		TweenColor tweenColor = UITweener.Begin<TweenColor>(go, duration);
		tweenColor.from = tweenColor.value;
		tweenColor.to = color;
		if (duration <= 0f)
		{
			tweenColor.Sample(1f, true);
			tweenColor.enabled = false;
		}
		return tweenColor;
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x00071074 File Offset: 0x0006F274
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x00071084 File Offset: 0x0006F284
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x00071094 File Offset: 0x0006F294
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x000710A4 File Offset: 0x0006F2A4
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040012C3 RID: 4803
	public Color from = Color.white;

	// Token: 0x040012C4 RID: 4804
	public Color to = Color.white;

	// Token: 0x040012C5 RID: 4805
	private bool mCached;

	// Token: 0x040012C6 RID: 4806
	private UIWidget mWidget;

	// Token: 0x040012C7 RID: 4807
	private Material mMat;

	// Token: 0x040012C8 RID: 4808
	private Light mLight;

	// Token: 0x040012C9 RID: 4809
	private SpriteRenderer mSr;
}
