using System;
using UnityEngine;

// Token: 0x02000DD1 RID: 3537
public class TrajectoryTemplate : ItemTemplate
{
	// Token: 0x06006C17 RID: 27671 RVA: 0x001FC150 File Offset: 0x001FA350
	private void initValues()
	{
		this.goBegin = base.transform.FindChild("Begin");
		this.goEnd = base.transform.FindChild("End");
	}

	// Token: 0x06006C18 RID: 27672 RVA: 0x001FC18C File Offset: 0x001FA38C
	private void OnDrawGizmos()
	{
		if (this.goBegin == null || this.goEnd == null)
		{
			this.initValues();
		}
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(this.goBegin.position, 0.5f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this.goEnd.position, 0.5f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawLine(this.goBegin.position, this.goEnd.position);
		this.PlaceElements(new ItemTemplate.PlaceElement(base.PlaceGizmo));
	}

	// Token: 0x06006C19 RID: 27673 RVA: 0x001FC238 File Offset: 0x001FA438
	public void BuildObject()
	{
		if (this.goItem != null)
		{
			this.goParent = new GameObject("Line of items");
			this.goParent.transform.position = this.goBegin.position;
			this.PlaceElements(new ItemTemplate.PlaceElement(base.PlaceItem));
		}
	}

	// Token: 0x06006C1A RID: 27674 RVA: 0x001FC294 File Offset: 0x001FA494
	private void PlaceElements(ItemTemplate.PlaceElement fPlaceElement)
	{
		Vector3 position = this.goBegin.position;
		Vector3 vector = new Vector3(this.goEnd.position.x - this.goBegin.position.x, this.goEnd.position.y - this.goBegin.position.y, this.goEnd.position.z - this.goBegin.position.z);
		vector.Normalize();
		int num = 200;
		int num2 = 0;
		if (this.fSeparation > 0f)
		{
			while ((vector.x <= 0f || position.x <= this.goEnd.position.x) && (vector.x >= 0f || position.x >= this.goEnd.position.x) && (vector.y <= 0f || position.y <= this.goEnd.position.y) && (vector.y >= 0f || position.y >= this.goEnd.position.y) && (vector.z <= 0f || position.z <= this.goEnd.position.z) && (vector.z >= 0f || position.z >= this.goEnd.position.z))
			{
				fPlaceElement(this.goParent, position);
				position.Set(position.x + this.fSeparation * vector.x, position.y + this.fSeparation * vector.y, position.z + this.fSeparation * vector.z);
				num2++;
				if (num2 > num)
				{
					Debug.Log("Broken, too many");
					break;
				}
			}
		}
	}

	// Token: 0x04005B03 RID: 23299
	public float fSeparation;

	// Token: 0x04005B04 RID: 23300
	private GameObject goParent;

	// Token: 0x04005B05 RID: 23301
	private Transform goBegin;

	// Token: 0x04005B06 RID: 23302
	private Transform goEnd;
}
