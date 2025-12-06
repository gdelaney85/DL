using System;
using UnityEngine;

// Token: 0x02000BBE RID: 3006
public class TutorialArrowToButton : MonoBehaviour
{
	// Token: 0x06005A4D RID: 23117 RVA: 0x0019B28C File Offset: 0x0019948C
	private void Start()
	{
		this._initialLocalScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
	}

	// Token: 0x06005A4E RID: 23118 RVA: 0x0019B2BC File Offset: 0x001994BC
	public void StartAnimations()
	{
		base.transform.localScale = this._initialLocalScale;
		this._startPosition = ((!this.Target) ? base.transform.position : this.Target.transform.position);
		UIRoot uiroot = PrototypeHelper.GetUIRoot(base.transform);
		this._endPosition = this._startPosition + (Vector3.up * (float)uiroot.manualHeight - Vector3.right * (float)uiroot.manualWidth) * 0.0002f;
		base.transform.position = this._startPosition;
		this.AnimationLoop();
		if (this.hold)
		{
			this.hold.gameObject.SetActive(true);
		}
	}

	// Token: 0x06005A4F RID: 23119 RVA: 0x0019B398 File Offset: 0x00199598
	public void StopHold()
	{
		if (this.hold)
		{
			this.hold.gameObject.SetActive(false);
		}
	}

	// Token: 0x06005A50 RID: 23120 RVA: 0x0019B3BC File Offset: 0x001995BC
	private void AnimationLoop()
	{
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._endPosition,
			"time",
			0.3f,
			"easetype",
			"easeOutQuad"
		}));
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition,
			"time",
			0.3f,
			"delay",
			0.3f,
			"easetype",
			"easeInQuad",
			"oncomplete",
			"AnimationLoop",
			"oncompletetarget",
			base.gameObject
		}));
	}

	// Token: 0x04004B3C RID: 19260
	private const float offsetValue = 0.0002f;

	// Token: 0x04004B3D RID: 19261
	private Vector3 _initialLocalScale;

	// Token: 0x04004B3E RID: 19262
	public UILabel hold;

	// Token: 0x04004B3F RID: 19263
	private Vector3 _startPosition;

	// Token: 0x04004B40 RID: 19264
	private Vector3 _endPosition;

	// Token: 0x04004B41 RID: 19265
	public GameObject Target;
}
