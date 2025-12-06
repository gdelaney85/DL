using System;
using UnityEngine;

// Token: 0x02000314 RID: 788
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Tween/Tween Field of View")]
public class TweenFOV : UITweener
{
	// Token: 0x17000336 RID: 822
	// (get) Token: 0x060019A6 RID: 6566 RVA: 0x000710D4 File Offset: 0x0006F2D4
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = base.GetComponent<Camera>();
			}
			return this.mCam;
		}
	}

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x060019A7 RID: 6567 RVA: 0x000710FC File Offset: 0x0006F2FC
	// (set) Token: 0x060019A8 RID: 6568 RVA: 0x00071104 File Offset: 0x0006F304
	[Obsolete("Use 'value' instead")]
	public float fov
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

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x060019A9 RID: 6569 RVA: 0x00071110 File Offset: 0x0006F310
	// (set) Token: 0x060019AA RID: 6570 RVA: 0x00071120 File Offset: 0x0006F320
	public float value
	{
		get
		{
			return this.cachedCamera.fieldOfView;
		}
		set
		{
			this.cachedCamera.fieldOfView = value;
		}
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x00071130 File Offset: 0x0006F330
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x00071150 File Offset: 0x0006F350
	public static TweenFOV Begin(GameObject go, float duration, float to)
	{
		TweenFOV tweenFOV = UITweener.Begin<TweenFOV>(go, duration);
		tweenFOV.from = tweenFOV.value;
		tweenFOV.to = to;
		if (duration <= 0f)
		{
			tweenFOV.Sample(1f, true);
			tweenFOV.enabled = false;
		}
		return tweenFOV;
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x00071198 File Offset: 0x0006F398
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x000711A8 File Offset: 0x0006F3A8
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x000711B8 File Offset: 0x0006F3B8
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x000711C8 File Offset: 0x0006F3C8
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040012CA RID: 4810
	public float from = 45f;

	// Token: 0x040012CB RID: 4811
	public float to = 45f;

	// Token: 0x040012CC RID: 4812
	private Camera mCam;
}
