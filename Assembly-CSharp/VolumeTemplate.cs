using System;
using UnityEngine;

// Token: 0x02000DD2 RID: 3538
public class VolumeTemplate : ItemTemplate
{
	// Token: 0x06006C1C RID: 27676 RVA: 0x001FC4F8 File Offset: 0x001FA6F8
	private void initValues()
	{
		this.goEnd = base.transform.FindChild("End");
	}

	// Token: 0x06006C1D RID: 27677 RVA: 0x001FC510 File Offset: 0x001FA710
	private void OnDrawGizmos()
	{
		if (this.goEnd == null)
		{
			this.initValues();
		}
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(base.transform.position, 0.5f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this.goEnd.position, 0.5f);
		Gizmos.color = Color.yellow;
		Vector3 center = (base.transform.position + this.goEnd.position) / 2f;
		Vector3 size = new Vector3(Mathf.Abs(this.goEnd.position.x - base.transform.position.x), Mathf.Abs(this.goEnd.position.y - base.transform.position.y), Mathf.Abs(this.goEnd.position.z - base.transform.position.z));
		Gizmos.DrawWireCube(center, size);
		this.PlaceElements(new ItemTemplate.PlaceElement(base.PlaceGizmo));
	}

	// Token: 0x06006C1E RID: 27678 RVA: 0x001FC64C File Offset: 0x001FA84C
	public void BuildObject()
	{
		if (this.goItem != null)
		{
			this.goParent = new GameObject("Volume of items");
			this.goParent.transform.position = base.transform.position;
			this.PlaceElements(new ItemTemplate.PlaceElement(base.PlaceItem));
		}
	}

	// Token: 0x06006C1F RID: 27679 RVA: 0x001FC6A8 File Offset: 0x001FA8A8
	private void PlaceElements(ItemTemplate.PlaceElement fPlaceElement)
	{
		Vector3 vector = new Vector3(Mathf.Min(this.goEnd.position.x, base.transform.position.x), Mathf.Min(this.goEnd.position.y, base.transform.position.y), Mathf.Min(this.goEnd.position.z, base.transform.position.z));
		Vector3 vector2 = new Vector3(Mathf.Max(this.goEnd.position.x, base.transform.position.x), Mathf.Max(this.goEnd.position.y, base.transform.position.y), Mathf.Max(this.goEnd.position.z, base.transform.position.z));
		int num = 1000;
		int num2 = 0;
		if (this.fSeparation > 0f)
		{
			Vector3 v;
			v.x = vector.x;
			while (v.x <= vector2.x)
			{
				v.y = vector.y;
				while (v.y <= vector2.y)
				{
					v.z = vector.z;
					while (v.z <= vector2.z)
					{
						fPlaceElement(this.goParent, v);
						num2++;
						if (num2 > num)
						{
							Debug.Log("Broken, too many");
							break;
						}
						v.z += this.fSeparation;
					}
					v.y += this.fSeparation;
				}
				v.x += this.fSeparation;
			}
		}
	}

	// Token: 0x04005B07 RID: 23303
	public float fSeparation;

	// Token: 0x04005B08 RID: 23304
	private GameObject goParent;

	// Token: 0x04005B09 RID: 23305
	private Transform goEnd;
}
