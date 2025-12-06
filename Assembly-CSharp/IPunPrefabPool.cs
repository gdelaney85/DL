using System;
using UnityEngine;

// Token: 0x02000373 RID: 883
public interface IPunPrefabPool
{
	// Token: 0x06001D49 RID: 7497
	GameObject Instantiate(string prefabId, Vector3 position, Quaternion rotation);

	// Token: 0x06001D4A RID: 7498
	void Destroy(GameObject gameObject);
}
