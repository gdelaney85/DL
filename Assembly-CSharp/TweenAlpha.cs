using System;
using UnityEngine;

// Token: 0x02000312 RID: 786
[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener
{
	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06001990 RID: 6544 RVA: 0x00070B80 File Offset: 0x0006ED80
	// (set) Token: 0x06001991 RID: 6545 RVA: 0x00070B88 File Offset: 0x0006ED88
	[Obsolete("Use 'value' instead")]
	public float alpha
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

	// Token: 0x06001992 RID: 6546 RVA: 0x00070B94 File Offset: 0x0006ED94
	private void Cache()
	{
		this.mCached = true;
		this.mRect = base.GetComponent<UIRect>();
		this.mSr = base.GetComponent<SpriteRenderer>();
		if (this.mRect == null && this.mSr == null)
		{
			Renderer component = base.GetComponent<Renderer>();
			if (component != null)
			{
				this.mMat = component.material;
			}
			if (this.mMat == null)
			{
				this.mRect = base.GetComponentInChildren<UIRect>();
			}
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06001993 RID: 6547 RVA: 0x00070C20 File Offset: 0x0006EE20
	// (set) Token: 0x06001994 RID: 6548 RVA: 0x00070CB0 File Offset: 0x0006EEB0
	public float value
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mRect != null)
			{
				return this.mRect.alpha;
			}
			if (this.mSr != null)
			{
				return this.mSr.color.a;
			}
			return (!(this.mMat != null)) ? 1f : this.mMat.color.a;
		}
		set
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mRect != null)
			{
				this.mRect.alpha = value;
			}
			else if (this.mSr != null)
			{
				Color color = this.mSr.color;
				color.a = value;
				this.mSr.color = color;
			}
			else if (this.mMat != null)
			{
				Color color2 = this.mMat.color;
				color2.a = value;
				this.mMat.color = color2;
			}
		}
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x00070D58 File Offset: 0x0006EF58
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x00070D74 File Offset: 0x0006EF74
	public static TweenAlpha Begin(GameObject go, float duration, float alpha)
	{
		TweenAlpha tweenAlpha = UITweener.Begin<TweenAlpha>(go, duration);
		tweenAlpha.from = tweenAlpha.value;
		tweenAlpha.to = alpha;
		if (duration <= 0f)
		{
			tweenAlpha.Sample(1f, true);
			tweenAlpha.enabled = false;
		}
		return tweenAlpha;
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x00070DBC File Offset: 0x0006EFBC
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x00070DCC File Offset: 0x0006EFCC
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x040012BD RID: 4797
	[Range(0f, 1f)]
	public float from = 1f;

	// Token: 0x040012BE RID: 4798
	[Range(0f, 1f)]
	public float to = 1f;

	// Token: 0x040012BF RID: 4799
	private bool mCached;

	// Token: 0x040012C0 RID: 4800
	private UIRect mRect;

	// Token: 0x040012C1 RID: 4801
	private Material mMat;

	// Token: 0x040012C2 RID: 4802
	private SpriteRenderer mSr;
}
