using System;
using UnityEngine;

// Token: 0x02000DD0 RID: 3536
public class ItemTemplate : MonoBehaviour
{
	// Token: 0x06006C14 RID: 27668 RVA: 0x001FC0AC File Offset: 0x001FA2AC
	protected void PlaceItem(GameObject goParent, Vector3 v3)
	{
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(this.goItem, v3, this.goItem.transform.rotation);
		gameObject.transform.parent = goParent.transform;
	}

	// Token: 0x06006C15 RID: 27669 RVA: 0x001FC0EC File Offset: 0x001FA2EC
	protected void PlaceGizmo(GameObject goParent, Vector3 v3)
	{
		Vector3 size;
		if (this.goItem != null)
		{
			size = this.goItem.GetComponent<Renderer>().bounds.size;
		}
		else
		{
			size = new Vector3(1f, 1f, 1f);
		}
		Gizmos.DrawCube(v3, size);
	}

	// Token: 0x04005B02 RID: 23298
	public GameObject goItem;

	// Token: 0x02000EAC RID: 3756
	// (Invoke) Token: 0x0600706E RID: 28782
	protected delegate void PlaceElement(GameObject goParent, Vector3 v3);
}
