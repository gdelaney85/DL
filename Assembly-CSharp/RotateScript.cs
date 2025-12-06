using System;
using UnityEngine;

// Token: 0x02000CCF RID: 3279
public class RotateScript : MonoBehaviour
{
	// Token: 0x060060DC RID: 24796 RVA: 0x001C22BC File Offset: 0x001C04BC
	private void FixedUpdate()
	{
		base.transform.Rotate(new Vector3(0f, this.DegreesPerSecond * Time.fixedDeltaTime, 0f));
	}

	// Token: 0x0400527D RID: 21117
	public float DegreesPerSecond = 360f;
}
