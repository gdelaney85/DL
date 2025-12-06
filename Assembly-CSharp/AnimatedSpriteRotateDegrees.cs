using System;
using UnityEngine;

// Token: 0x02000A4F RID: 2639
public class AnimatedSpriteRotateDegrees : MonoBehaviour
{
	// Token: 0x06004DCA RID: 19914 RVA: 0x0015D594 File Offset: 0x0015B794
	private void OnEnable()
	{
		this._animatedSprite = base.GetComponent<UIWidget>();
		this._frameTime = 0f;
		if (this._animatedSprite != null)
		{
			this._animationStarted = true;
		}
	}

	// Token: 0x06004DCB RID: 19915 RVA: 0x0015D5C8 File Offset: 0x0015B7C8
	private void Update()
	{
		if (this._animationStarted)
		{
			this._frameTime += Time.deltaTime;
			if (this._frameTime > this.TimePerFrame)
			{
				this._animatedSprite.transform.Rotate(Vector3.forward, -this.DegreesToRotate);
				this._frameTime = 0f;
			}
		}
	}

	// Token: 0x04003D00 RID: 15616
	private float TimePerFrame = 0.05f;

	// Token: 0x04003D01 RID: 15617
	private float DegreesToRotate = 22.5f;

	// Token: 0x04003D02 RID: 15618
	private float _frameTime;

	// Token: 0x04003D03 RID: 15619
	private bool _animationStarted;

	// Token: 0x04003D04 RID: 15620
	private UIWidget _animatedSprite;
}
