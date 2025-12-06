using System;
using UnityEngine;

// Token: 0x02000297 RID: 663
[AddComponentMenu("NGUI/Examples/Lag Rotation")]
public class LagRotation : MonoBehaviour
{
	// Token: 0x0600153B RID: 5435 RVA: 0x0004DBD0 File Offset: 0x0004BDD0
	public void OnRepositionEnd()
	{
		this.Interpolate(1000f);
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x0004DBE0 File Offset: 0x0004BDE0
	private void Interpolate(float delta)
	{
		if (this.mTrans != null)
		{
			Transform parent = this.mTrans.parent;
			if (parent != null)
			{
				this.mAbsolute = Quaternion.Slerp(this.mAbsolute, parent.rotation * this.mRelative, delta * this.speed);
				this.mTrans.rotation = this.mAbsolute;
			}
		}
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x0004DC54 File Offset: 0x0004BE54
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localRotation;
		this.mAbsolute = this.mTrans.rotation;
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x0004DC90 File Offset: 0x0004BE90
	private void Update()
	{
		this.Interpolate((!this.ignoreTimeScale) ? Time.deltaTime : RealTime.deltaTime);
	}

	// Token: 0x04000F04 RID: 3844
	public float speed = 10f;

	// Token: 0x04000F05 RID: 3845
	public bool ignoreTimeScale;

	// Token: 0x04000F06 RID: 3846
	private Transform mTrans;

	// Token: 0x04000F07 RID: 3847
	private Quaternion mRelative;

	// Token: 0x04000F08 RID: 3848
	private Quaternion mAbsolute;
}
