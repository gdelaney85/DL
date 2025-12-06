using System;
using UnityEngine;

// Token: 0x02000316 RID: 790
[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	// Token: 0x1700033C RID: 828
	// (get) Token: 0x060019BE RID: 6590 RVA: 0x0007137C File Offset: 0x0006F57C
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

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x060019BF RID: 6591 RVA: 0x000713A4 File Offset: 0x0006F5A4
	// (set) Token: 0x060019C0 RID: 6592 RVA: 0x000713AC File Offset: 0x0006F5AC
	[Obsolete("Use 'value' instead")]
	public float orthoSize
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

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000713B8 File Offset: 0x0006F5B8
	// (set) Token: 0x060019C2 RID: 6594 RVA: 0x000713C8 File Offset: 0x0006F5C8
	public float value
	{
		get
		{
			return this.cachedCamera.orthographicSize;
		}
		set
		{
			this.cachedCamera.orthographicSize = value;
		}
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x000713D8 File Offset: 0x0006F5D8
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x000713F8 File Offset: 0x0006F5F8
	public static TweenOrthoSize Begin(GameObject go, float duration, float to)
	{
		TweenOrthoSize tweenOrthoSize = UITweener.Begin<TweenOrthoSize>(go, duration);
		tweenOrthoSize.from = tweenOrthoSize.value;
		tweenOrthoSize.to = to;
		if (duration <= 0f)
		{
			tweenOrthoSize.Sample(1f, true);
			tweenOrthoSize.enabled = false;
		}
		return tweenOrthoSize;
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x00071440 File Offset: 0x0006F640
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x060019C6 RID: 6598 RVA: 0x00071450 File Offset: 0x0006F650
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x040012D2 RID: 4818
	public float from = 1f;

	// Token: 0x040012D3 RID: 4819
	public float to = 1f;

	// Token: 0x040012D4 RID: 4820
	private Camera mCam;
}
