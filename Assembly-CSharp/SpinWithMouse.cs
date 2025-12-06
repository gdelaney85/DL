using System;
using UnityEngine;

// Token: 0x0200029F RID: 671
[AddComponentMenu("NGUI/Examples/Spin With Mouse")]
public class SpinWithMouse : MonoBehaviour
{
	// Token: 0x06001554 RID: 5460 RVA: 0x0004E42C File Offset: 0x0004C62C
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x0004E43C File Offset: 0x0004C63C
	private void OnDrag(Vector2 delta)
	{
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
		if (this.target != null)
		{
			this.target.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.target.localRotation;
		}
		else
		{
			this.mTrans.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.mTrans.localRotation;
		}
	}

	// Token: 0x04000F1E RID: 3870
	public Transform target;

	// Token: 0x04000F1F RID: 3871
	public float speed = 1f;

	// Token: 0x04000F20 RID: 3872
	private Transform mTrans;
}
