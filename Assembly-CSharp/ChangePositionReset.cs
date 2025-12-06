using System;
using UnityEngine;

// Token: 0x02000A43 RID: 2627
public class ChangePositionReset : MonoBehaviour
{
	// Token: 0x06004D91 RID: 19857 RVA: 0x0015C85C File Offset: 0x0015AA5C
	private void OnTriggerEnter(Collider other)
	{
	}

	// Token: 0x06004D92 RID: 19858 RVA: 0x0015C860 File Offset: 0x0015AA60
	public void CreateMeshRespawnPoints()
	{
		if (!this._mesh)
		{
			this._mesh = (UnityEngine.Object.Instantiate(Resources.Load("SphereRespawnPoint")) as GameObject);
			this._mesh.transform.parent = base.transform;
			this._mesh.transform.localScale = base.transform.GetComponent<SphereCollider>().radius * 2f * Vector3.one;
			this._mesh.transform.localPosition = Vector3.zero;
		}
		else
		{
			UnityEngine.Object.Destroy(this._mesh);
			this._mesh = null;
		}
	}

	// Token: 0x04003CDC RID: 15580
	public int indexReset;

	// Token: 0x04003CDD RID: 15581
	private GameObject _mesh;
}
