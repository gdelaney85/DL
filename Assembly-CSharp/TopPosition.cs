using System;
using UnityEngine;

// Token: 0x020009A8 RID: 2472
public class TopPosition : MonoBehaviour
{
	// Token: 0x06004856 RID: 18518 RVA: 0x0013EE2C File Offset: 0x0013D02C
	public Vector3 GetTopPosition()
	{
		return base.transform.position + base.transform.forward * this.FrontOffset * 0.5f + base.transform.up * this.TopOffset + base.transform.forward * this.BackOffset * 0.5f;
	}

	// Token: 0x06004857 RID: 18519 RVA: 0x0013EEAC File Offset: 0x0013D0AC
	public Vector3 GetBottomPosition()
	{
		return base.transform.position + base.transform.forward * this.FrontOffset * 0.5f + base.transform.up * this.BottomOffset + base.transform.forward * this.BackOffset * 0.5f;
	}

	// Token: 0x06004858 RID: 18520 RVA: 0x0013EF2C File Offset: 0x0013D12C
	public Vector3 GetFrontPosition()
	{
		return base.transform.position + base.transform.up * this.TopOffset * 0.5f + base.transform.up * this.BottomOffset * 0.5f + base.transform.forward * this.FrontOffset;
	}

	// Token: 0x06004859 RID: 18521 RVA: 0x0013EFAC File Offset: 0x0013D1AC
	public Vector3 GetBackPosition()
	{
		return base.transform.position + base.transform.up * this.TopOffset * 0.5f + base.transform.up * this.BottomOffset * 0.5f + base.transform.forward * this.BackOffset;
	}

	// Token: 0x0600485A RID: 18522 RVA: 0x0013F02C File Offset: 0x0013D22C
	public Vector3 GetMiddlePosition()
	{
		return base.transform.position + base.transform.up * this.TopOffset * 0.5f + base.transform.up * this.BottomOffset * 0.5f + base.transform.forward * this.FrontOffset * 0.5f + base.transform.forward * this.BackOffset * 0.5f;
	}

	// Token: 0x0600485B RID: 18523 RVA: 0x0013F0D8 File Offset: 0x0013D2D8
	public Vector3 GetFrontOffset()
	{
		return base.transform.position - this.GetBottomPosition();
	}

	// Token: 0x0600485C RID: 18524 RVA: 0x0013F0FC File Offset: 0x0013D2FC
	public Vector3 GetBottomOffset()
	{
		return base.transform.position - this.GetFrontPosition();
	}

	// Token: 0x0600485D RID: 18525 RVA: 0x0013F120 File Offset: 0x0013D320
	private void OnDrawGizmos()
	{
		if (this.showGizmos)
		{
			Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
			Gizmos.DrawSphere(this.GetTopPosition(), 0.15f);
			Gizmos.color = new Color(0f, 0f, 1f, 0.5f);
			Gizmos.DrawSphere(this.GetBottomPosition(), 0.15f);
			Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
			Gizmos.DrawSphere(this.GetFrontPosition(), 0.15f);
			Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			Gizmos.DrawSphere(this.GetBackPosition(), 0.15f);
			Gizmos.color = new Color(0f, 0.5f, 0.5f, 1f);
			Gizmos.DrawSphere(this.GetMiddlePosition(), 0.15f);
		}
	}

	// Token: 0x0400387C RID: 14460
	public float FrontOffset;

	// Token: 0x0400387D RID: 14461
	public float BackOffset;

	// Token: 0x0400387E RID: 14462
	public float TopOffset;

	// Token: 0x0400387F RID: 14463
	public float BottomOffset;

	// Token: 0x04003880 RID: 14464
	public bool showGizmos = true;
}
