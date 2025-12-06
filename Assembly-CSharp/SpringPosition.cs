using System;
using UnityEngine;

// Token: 0x02000311 RID: 785
[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : MonoBehaviour
{
	// Token: 0x0600198B RID: 6539 RVA: 0x000708C0 File Offset: 0x0006EAC0
	private void Start()
	{
		this.mTrans = base.transform;
		if (this.updateScrollView)
		{
			this.mSv = NGUITools.FindInParents<UIScrollView>(base.gameObject);
		}
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x000708F8 File Offset: 0x0006EAF8
	private void Update()
	{
		float deltaTime = (!this.ignoreTimeScale) ? Time.deltaTime : RealTime.deltaTime;
		if (this.worldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).sqrMagnitude * 0.001f;
			}
			this.mTrans.position = NGUIMath.SpringLerp(this.mTrans.position, this.target, this.strength, deltaTime);
			if (this.mThreshold >= (this.target - this.mTrans.position).sqrMagnitude)
			{
				this.mTrans.position = this.target;
				this.NotifyListeners();
				base.enabled = false;
			}
		}
		else
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.localPosition).sqrMagnitude * 1E-05f;
			}
			this.mTrans.localPosition = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, deltaTime);
			if (this.mThreshold >= (this.target - this.mTrans.localPosition).sqrMagnitude)
			{
				this.mTrans.localPosition = this.target;
				this.NotifyListeners();
				base.enabled = false;
			}
		}
		if (this.mSv != null)
		{
			this.mSv.UpdateScrollbars(true);
		}
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x00070AA0 File Offset: 0x0006ECA0
	private void NotifyListeners()
	{
		SpringPosition.current = this;
		if (this.onFinished != null)
		{
			this.onFinished();
		}
		if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
		{
			this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
		}
		SpringPosition.current = null;
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x00070B04 File Offset: 0x0006ED04
	public static SpringPosition Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPosition springPosition = go.GetComponent<SpringPosition>();
		if (springPosition == null)
		{
			springPosition = go.AddComponent<SpringPosition>();
		}
		springPosition.target = pos;
		springPosition.strength = strength;
		springPosition.onFinished = null;
		if (!springPosition.enabled)
		{
			springPosition.mThreshold = 0f;
			springPosition.enabled = true;
		}
		return springPosition;
	}

	// Token: 0x040012B1 RID: 4785
	public static SpringPosition current;

	// Token: 0x040012B2 RID: 4786
	public Vector3 target = Vector3.zero;

	// Token: 0x040012B3 RID: 4787
	public float strength = 10f;

	// Token: 0x040012B4 RID: 4788
	public bool worldSpace;

	// Token: 0x040012B5 RID: 4789
	public bool ignoreTimeScale;

	// Token: 0x040012B6 RID: 4790
	public bool updateScrollView;

	// Token: 0x040012B7 RID: 4791
	public SpringPosition.OnFinished onFinished;

	// Token: 0x040012B8 RID: 4792
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x040012B9 RID: 4793
	[SerializeField]
	[HideInInspector]
	public string callWhenFinished;

	// Token: 0x040012BA RID: 4794
	private Transform mTrans;

	// Token: 0x040012BB RID: 4795
	private float mThreshold;

	// Token: 0x040012BC RID: 4796
	private UIScrollView mSv;

	// Token: 0x02000E3D RID: 3645
	// (Invoke) Token: 0x06006EB2 RID: 28338
	public delegate void OnFinished();
}
