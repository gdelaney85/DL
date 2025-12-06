using System;
using UnityEngine;

// Token: 0x0200029B RID: 667
[AddComponentMenu("NGUI/Examples/Pan With Mouse")]
public class PanWithMouse : MonoBehaviour
{
	// Token: 0x06001547 RID: 5447 RVA: 0x0004DE0C File Offset: 0x0004C00C
	private void Start()
	{
		this.mTrans = base.transform;
		this.mStart = this.mTrans.localRotation;
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x0004DE2C File Offset: 0x0004C02C
	private void Update()
	{
		float deltaTime = RealTime.deltaTime;
		Vector3 mousePosition = Input.mousePosition;
		float num = (float)Screen.width * 0.5f;
		float num2 = (float)Screen.height * 0.5f;
		if (this.range < 0.1f)
		{
			this.range = 0.1f;
		}
		float x = Mathf.Clamp((mousePosition.x - num) / num / this.range, -1f, 1f);
		float y = Mathf.Clamp((mousePosition.y - num2) / num2 / this.range, -1f, 1f);
		this.mRot = Vector2.Lerp(this.mRot, new Vector2(x, y), deltaTime * 5f);
		this.mTrans.localRotation = this.mStart * Quaternion.Euler(-this.mRot.y * this.degrees.y, this.mRot.x * this.degrees.x, 0f);
	}

	// Token: 0x04000F0E RID: 3854
	public Vector2 degrees = new Vector2(5f, 3f);

	// Token: 0x04000F0F RID: 3855
	public float range = 1f;

	// Token: 0x04000F10 RID: 3856
	private Transform mTrans;

	// Token: 0x04000F11 RID: 3857
	private Quaternion mStart;

	// Token: 0x04000F12 RID: 3858
	private Vector2 mRot = Vector2.zero;
}
