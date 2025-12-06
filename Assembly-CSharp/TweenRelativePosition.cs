using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AEE RID: 2798
[RequireComponent(typeof(TweenPosition))]
public class TweenRelativePosition : MonoBehaviour
{
	// Token: 0x060052CC RID: 21196 RVA: 0x0017E0E8 File Offset: 0x0017C2E8
	private void Start()
	{
		this.SetInfo();
	}

	// Token: 0x060052CD RID: 21197 RVA: 0x0017E0F0 File Offset: 0x0017C2F0
	private void OnEnable()
	{
		this.SetInfo();
	}

	// Token: 0x060052CE RID: 21198 RVA: 0x0017E0F8 File Offset: 0x0017C2F8
	public void SetInfo()
	{
		this.twp = base.gameObject.GetComponent<TweenPosition>();
		if (this.from != null)
		{
			this.twp.from = this.from.transform.localPosition;
		}
		if (this.to != null)
		{
			this.twp.to = this.to.transform.localPosition;
		}
		this.twp.animationCurve = this.animationCurve;
		this.twp.style = this.style;
		this.twp.ignoreTimeScale = this.ignoreTimeScale;
		this.twp.tweenGroup = this.tweenGroup;
		this.twp.duration = this.duration;
		this.twp.delay = this.delay;
		this.twp.onFinished = this.onFinished;
	}

	// Token: 0x04004370 RID: 17264
	[HideInInspector]
	public UIWidget from;

	// Token: 0x04004371 RID: 17265
	[HideInInspector]
	public UIWidget to;

	// Token: 0x04004372 RID: 17266
	[HideInInspector]
	public UITweener.Style style;

	// Token: 0x04004373 RID: 17267
	[HideInInspector]
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 1f),
		new Keyframe(1f, 1f, 1f, 0f)
	});

	// Token: 0x04004374 RID: 17268
	[HideInInspector]
	public float duration = 0.2f;

	// Token: 0x04004375 RID: 17269
	[HideInInspector]
	public float delay;

	// Token: 0x04004376 RID: 17270
	[HideInInspector]
	public int tweenGroup;

	// Token: 0x04004377 RID: 17271
	[HideInInspector]
	public bool ignoreTimeScale = true;

	// Token: 0x04004378 RID: 17272
	[HideInInspector]
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	// Token: 0x04004379 RID: 17273
	private TweenPosition twp;
}
