using System;
using UnityEngine;

// Token: 0x02000DCA RID: 3530
public class CurveTemplate : ItemTemplate
{
	// Token: 0x06006BEB RID: 27627 RVA: 0x001FB3BC File Offset: 0x001F95BC
	private void initValues()
	{
		this.goBegin = base.transform.FindChild("Begin");
		this.goBeginDirection = this.goBegin.FindChild("Direction");
		this.goEnd = base.transform.FindChild("End");
		this.goEndDirection = this.goEnd.FindChild("Direction");
	}

	// Token: 0x06006BEC RID: 27628 RVA: 0x001FB424 File Offset: 0x001F9624
	private void OnDrawGizmos()
	{
		if (this.goBegin == null || this.goEnd == null || this.goBeginDirection == null || this.goEndDirection == null)
		{
			this.initValues();
		}
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(this.goBegin.position, 0.5f);
		Gizmos.DrawSphere(this.goBeginDirection.position, 0.25f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this.goEnd.position, 0.5f);
		Gizmos.DrawSphere(this.goEndDirection.position, 0.25f);
		Gizmos.color = Color.yellow;
		this.DrawCurve();
		this.PlaceElements(new ItemTemplate.PlaceElement(base.PlaceGizmo));
	}

	// Token: 0x06006BED RID: 27629 RVA: 0x001FB508 File Offset: 0x001F9708
	public void BuildObject()
	{
		if (this.goItem != null)
		{
			this.goParent = new GameObject("Curve of items");
			this.goParent.transform.position = this.goBegin.position;
			this.PlaceElements(new ItemTemplate.PlaceElement(base.PlaceItem));
		}
	}

	// Token: 0x06006BEE RID: 27630 RVA: 0x001FB564 File Offset: 0x001F9764
	private void PlaceElements(ItemTemplate.PlaceElement fPlaceElement)
	{
		Vector3 v = this.goBegin.position;
		if (this.iNumObjects > 0)
		{
			float num = 0f;
			float num2 = 1f / (float)(this.iNumObjects - 1);
			for (int i = 0; i < this.iNumObjects; i++)
			{
				v = this.EvalBezier(this.goBegin.position, this.goBeginDirection.position, this.goEndDirection.position, this.goEnd.position, num);
				fPlaceElement(this.goParent, v);
				num += num2;
			}
		}
	}

	// Token: 0x06006BEF RID: 27631 RVA: 0x001FB5FC File Offset: 0x001F97FC
	private void DrawCurve()
	{
		Vector3 from = this.goBegin.position;
		for (float num = 0.05f; num < 1f; num += 0.05f)
		{
			Vector3 vector = this.EvalBezier(this.goBegin.position, this.goBeginDirection.position, this.goEndDirection.position, this.goEnd.position, num);
			Gizmos.DrawLine(from, vector);
			from = vector;
		}
		Gizmos.DrawLine(from, this.goEnd.position);
	}

	// Token: 0x06006BF0 RID: 27632 RVA: 0x001FB684 File Offset: 0x001F9884
	private Vector3 EvalBezier(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3, float t)
	{
		float num = Mathf.Pow(1f - t, 3f);
		float num2 = Mathf.Pow(1f - t, 2f);
		float num3 = Mathf.Pow(t, 2f);
		float num4 = Mathf.Pow(t, 3f);
		if (t < 0f)
		{
			t = 0f;
		}
		else if (t > 1f)
		{
			t = 1f;
		}
		Vector3 result = new Vector3(num * v0.x + 3f * num2 * t * v1.x + 3f * (1f - t) * num3 * v2.x + num4 * v3.x, num * v0.y + 3f * num2 * t * v1.y + 3f * (1f - t) * num3 * v2.y + num4 * v3.y, num * v0.z + 3f * num2 * t * v1.z + 3f * (1f - t) * num3 * v2.z + num4 * v3.z);
		return result;
	}

	// Token: 0x04005AE5 RID: 23269
	public int iNumObjects;

	// Token: 0x04005AE6 RID: 23270
	private GameObject goParent;

	// Token: 0x04005AE7 RID: 23271
	private Transform goBegin;

	// Token: 0x04005AE8 RID: 23272
	private Transform goBeginDirection;

	// Token: 0x04005AE9 RID: 23273
	private Transform goEnd;

	// Token: 0x04005AEA RID: 23274
	private Transform goEndDirection;
}
