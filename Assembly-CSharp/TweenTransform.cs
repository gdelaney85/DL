using System;
using UnityEngine;

// Token: 0x0200031A RID: 794
[AddComponentMenu("NGUI/Tween/Tween Transform")]
public class TweenTransform : UITweener
{
	// Token: 0x060019EE RID: 6638 RVA: 0x000719E0 File Offset: 0x0006FBE0
	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (this.to != null)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
				this.mPos = this.mTrans.position;
				this.mRot = this.mTrans.rotation;
				this.mScale = this.mTrans.localScale;
			}
			if (this.from != null)
			{
				this.mTrans.position = this.from.position * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.from.localScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.from.rotation, this.to.rotation, factor);
			}
			else
			{
				this.mTrans.position = this.mPos * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.mScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.mRot, this.to.rotation, factor);
			}
			if (this.parentWhenFinished && isFinished)
			{
				this.mTrans.parent = this.to;
			}
		}
	}

	// Token: 0x060019EF RID: 6639 RVA: 0x00071BA8 File Offset: 0x0006FDA8
	public static TweenTransform Begin(GameObject go, float duration, Transform to)
	{
		return TweenTransform.Begin(go, duration, null, to);
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x00071BB4 File Offset: 0x0006FDB4
	public static TweenTransform Begin(GameObject go, float duration, Transform from, Transform to)
	{
		TweenTransform tweenTransform = UITweener.Begin<TweenTransform>(go, duration);
		tweenTransform.from = from;
		tweenTransform.to = to;
		if (duration <= 0f)
		{
			tweenTransform.Sample(1f, true);
			tweenTransform.enabled = false;
		}
		return tweenTransform;
	}

	// Token: 0x040012E3 RID: 4835
	public Transform from;

	// Token: 0x040012E4 RID: 4836
	public Transform to;

	// Token: 0x040012E5 RID: 4837
	public bool parentWhenFinished;

	// Token: 0x040012E6 RID: 4838
	private Transform mTrans;

	// Token: 0x040012E7 RID: 4839
	private Vector3 mPos;

	// Token: 0x040012E8 RID: 4840
	private Quaternion mRot;

	// Token: 0x040012E9 RID: 4841
	private Vector3 mScale;
}
