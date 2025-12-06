using System;
using UnityEngine;

// Token: 0x02000296 RID: 662
public class LagPosition : MonoBehaviour
{
	// Token: 0x06001533 RID: 5427 RVA: 0x0004DA28 File Offset: 0x0004BC28
	public void OnRepositionEnd()
	{
		this.Interpolate(1000f);
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x0004DA38 File Offset: 0x0004BC38
	private void Interpolate(float delta)
	{
		Transform parent = this.mTrans.parent;
		if (parent != null)
		{
			Vector3 vector = parent.position + parent.rotation * this.mRelative;
			this.mAbsolute.x = Mathf.Lerp(this.mAbsolute.x, vector.x, Mathf.Clamp01(delta * this.speed.x));
			this.mAbsolute.y = Mathf.Lerp(this.mAbsolute.y, vector.y, Mathf.Clamp01(delta * this.speed.y));
			this.mAbsolute.z = Mathf.Lerp(this.mAbsolute.z, vector.z, Mathf.Clamp01(delta * this.speed.z));
			this.mTrans.position = this.mAbsolute;
		}
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x0004DB28 File Offset: 0x0004BD28
	private void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x0004DB38 File Offset: 0x0004BD38
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.ResetPosition();
		}
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x0004DB4C File Offset: 0x0004BD4C
	private void Start()
	{
		this.mStarted = true;
		this.ResetPosition();
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x0004DB5C File Offset: 0x0004BD5C
	public void ResetPosition()
	{
		this.mAbsolute = this.mTrans.position;
		this.mRelative = this.mTrans.localPosition;
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0004DB8C File Offset: 0x0004BD8C
	private void Update()
	{
		this.Interpolate((!this.ignoreTimeScale) ? Time.deltaTime : RealTime.deltaTime);
	}

	// Token: 0x04000EFE RID: 3838
	public Vector3 speed = new Vector3(10f, 10f, 10f);

	// Token: 0x04000EFF RID: 3839
	public bool ignoreTimeScale;

	// Token: 0x04000F00 RID: 3840
	private Transform mTrans;

	// Token: 0x04000F01 RID: 3841
	private Vector3 mRelative;

	// Token: 0x04000F02 RID: 3842
	private Vector3 mAbsolute;

	// Token: 0x04000F03 RID: 3843
	private bool mStarted;
}
