using System;
using UnityEngine;

// Token: 0x020009A9 RID: 2473
public class VirtualPosition : MonoBehaviour
{
	// Token: 0x0600485F RID: 18527 RVA: 0x0013F230 File Offset: 0x0013D430
	public Vector3 GetTopPosition()
	{
		return base.transform.position + base.transform.forward * this.FrontOffset * 0.5f + base.transform.up * this.TopOffset + base.transform.forward * this.BackOffset * 0.5f;
	}

	// Token: 0x06004860 RID: 18528 RVA: 0x0013F2B0 File Offset: 0x0013D4B0
	public Vector3 GetBottomPosition()
	{
		return base.transform.position + base.transform.forward * this.FrontOffset * 0.5f + base.transform.up * this.BottomOffset + base.transform.forward * this.BackOffset * 0.5f;
	}

	// Token: 0x06004861 RID: 18529 RVA: 0x0013F330 File Offset: 0x0013D530
	public Vector3 GetFrontPosition()
	{
		return base.transform.position + base.transform.up * this.TopOffset * 0.5f + base.transform.up * this.BottomOffset * 0.5f + base.transform.forward * this.FrontOffset;
	}

	// Token: 0x06004862 RID: 18530 RVA: 0x0013F3B0 File Offset: 0x0013D5B0
	public Vector3 GetBackPosition()
	{
		return base.transform.position + base.transform.up * this.TopOffset * 0.5f + base.transform.up * this.BottomOffset * 0.5f + base.transform.forward * this.BackOffset;
	}

	// Token: 0x06004863 RID: 18531 RVA: 0x0013F430 File Offset: 0x0013D630
	public Vector3 GetMiddlePosition()
	{
		return base.transform.position + base.transform.up * this.TopOffset * 0.5f + base.transform.up * this.BottomOffset * 0.5f + base.transform.forward * this.FrontOffset * 0.5f + base.transform.forward * this.BackOffset * 0.5f;
	}

	// Token: 0x06004864 RID: 18532 RVA: 0x0013F4DC File Offset: 0x0013D6DC
	public Vector3 GetFrontOffset()
	{
		Vector3 position = base.transform.position;
		position.y = 0f;
		Vector3 frontPosition = this.GetFrontPosition();
		frontPosition.y = 0f;
		return position - frontPosition;
	}

	// Token: 0x06004865 RID: 18533 RVA: 0x0013F51C File Offset: 0x0013D71C
	public Vector3 GetFrontMiddleOffset()
	{
		Vector3 position = base.transform.position;
		position.y = 0f;
		Vector3 middlePosition = this.GetMiddlePosition();
		middlePosition.y = 0f;
		return position - middlePosition;
	}

	// Token: 0x06004866 RID: 18534 RVA: 0x0013F55C File Offset: 0x0013D75C
	public Vector3 GetBottomOffset()
	{
		Vector3 position = base.transform.position;
		position.x = 0f;
		position.z = 0f;
		Vector3 bottomPosition = this.GetBottomPosition();
		bottomPosition.x = 0f;
		bottomPosition.z = 0f;
		return position - bottomPosition;
	}

	// Token: 0x06004867 RID: 18535 RVA: 0x0013F5B4 File Offset: 0x0013D7B4
	public Vector3 GetBottomMiddleOffset()
	{
		Vector3 position = base.transform.position;
		position.x = 0f;
		position.z = 0f;
		Vector3 middlePosition = this.GetMiddlePosition();
		middlePosition.x = 0f;
		middlePosition.z = 0f;
		return position - middlePosition;
	}

	// Token: 0x06004868 RID: 18536 RVA: 0x0013F60C File Offset: 0x0013D80C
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

	// Token: 0x04003881 RID: 14465
	public float FrontOffset;

	// Token: 0x04003882 RID: 14466
	public float BackOffset;

	// Token: 0x04003883 RID: 14467
	public float TopOffset;

	// Token: 0x04003884 RID: 14468
	public float BottomOffset;

	// Token: 0x04003885 RID: 14469
	public bool showGizmos = true;
}
