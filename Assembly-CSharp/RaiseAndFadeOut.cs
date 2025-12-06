using System;
using UnityEngine;

// Token: 0x02000BB4 RID: 2996
public class RaiseAndFadeOut : MonoBehaviour
{
	// Token: 0x06005A31 RID: 23089 RVA: 0x0019AB8C File Offset: 0x00198D8C
	private void Start()
	{
		this._startPosition = base.transform.position;
	}

	// Token: 0x06005A32 RID: 23090 RVA: 0x0019ABA0 File Offset: 0x00198DA0
	private void OnEnable()
	{
		if (this._label == null)
		{
			this._label = base.GetComponent<UILabel>();
		}
		this._label.alpha = 0f;
		base.Invoke("RaiseTextAndFadeOut", this.WaitTime);
	}

	// Token: 0x06005A33 RID: 23091 RVA: 0x0019ABEC File Offset: 0x00198DEC
	private void RaiseTextAndFadeOut()
	{
		base.transform.position = this._startPosition;
		iTween.MoveTo(base.gameObject, iTween.Hash(new object[]
		{
			"position",
			this._startPosition + Vector3.up * 0.00075f * (float)PrototypeHelper.GetUIRoot(base.transform).manualHeight,
			"time",
			2f,
			"easetype",
			"easeOutCubic",
			"oncomplete",
			"OnDisable",
			"oncompletetarget",
			base.gameObject
		}));
		TweenAlpha.Begin(base.gameObject, 2f, 0f).from = 1f;
	}

	// Token: 0x06005A34 RID: 23092 RVA: 0x0019ACC8 File Offset: 0x00198EC8
	private void OnDisable()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04004B10 RID: 19216
	private const float kAnimTime = 2f;

	// Token: 0x04004B11 RID: 19217
	public float WaitTime = 0.5f;

	// Token: 0x04004B12 RID: 19218
	private Vector3 _startPosition;

	// Token: 0x04004B13 RID: 19219
	private UILabel _label;
}
