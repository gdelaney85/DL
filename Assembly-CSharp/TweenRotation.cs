using System;
using UnityEngine;

// Token: 0x02000318 RID: 792
[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener
{
	// Token: 0x17000342 RID: 834
	// (get) Token: 0x060019D6 RID: 6614 RVA: 0x00071688 File Offset: 0x0006F888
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

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x060019D7 RID: 6615 RVA: 0x000716B0 File Offset: 0x0006F8B0
	// (set) Token: 0x060019D8 RID: 6616 RVA: 0x000716B8 File Offset: 0x0006F8B8
	[Obsolete("Use 'value' instead")]
	public Quaternion rotation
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

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x060019D9 RID: 6617 RVA: 0x000716C4 File Offset: 0x0006F8C4
	// (set) Token: 0x060019DA RID: 6618 RVA: 0x000716D4 File Offset: 0x0006F8D4
	public Quaternion value
	{
		get
		{
			return this.cachedTransform.localRotation;
		}
		set
		{
			this.cachedTransform.localRotation = value;
		}
	}

	// Token: 0x060019DB RID: 6619 RVA: 0x000716E4 File Offset: 0x0006F8E4
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = ((!this.quaternionLerp) ? Quaternion.Euler(new Vector3(Mathf.Lerp(this.from.x, this.to.x, factor), Mathf.Lerp(this.from.y, this.to.y, factor), Mathf.Lerp(this.from.z, this.to.z, factor))) : Quaternion.Slerp(Quaternion.Euler(this.from), Quaternion.Euler(this.to), factor));
	}

	// Token: 0x060019DC RID: 6620 RVA: 0x00071784 File Offset: 0x0006F984
	public static TweenRotation Begin(GameObject go, float duration, Quaternion rot)
	{
		TweenRotation tweenRotation = UITweener.Begin<TweenRotation>(go, duration);
		tweenRotation.from = tweenRotation.value.eulerAngles;
		tweenRotation.to = rot.eulerAngles;
		if (duration <= 0f)
		{
			tweenRotation.Sample(1f, true);
			tweenRotation.enabled = false;
		}
		return tweenRotation;
	}

	// Token: 0x060019DD RID: 6621 RVA: 0x000717DC File Offset: 0x0006F9DC
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value.eulerAngles;
	}

	// Token: 0x060019DE RID: 6622 RVA: 0x00071800 File Offset: 0x0006FA00
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value.eulerAngles;
	}

	// Token: 0x060019DF RID: 6623 RVA: 0x00071824 File Offset: 0x0006FA24
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = Quaternion.Euler(this.from);
	}

	// Token: 0x060019E0 RID: 6624 RVA: 0x00071838 File Offset: 0x0006FA38
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = Quaternion.Euler(this.to);
	}

	// Token: 0x040012DA RID: 4826
	public Vector3 from;

	// Token: 0x040012DB RID: 4827
	public Vector3 to;

	// Token: 0x040012DC RID: 4828
	public bool quaternionLerp;

	// Token: 0x040012DD RID: 4829
	private Transform mTrans;
}
