using System;
using UnityEngine;

// Token: 0x020003AD RID: 941
public class OnJoinedInstantiate : MonoBehaviour
{
	// Token: 0x06001F28 RID: 7976 RVA: 0x000940E8 File Offset: 0x000922E8
	public void OnJoinedRoom()
	{
		if (this.PrefabsToInstantiate != null)
		{
			foreach (GameObject gameObject in this.PrefabsToInstantiate)
			{
				Debug.Log("Instantiating: " + gameObject.name);
				Vector3 a = Vector3.up;
				if (this.SpawnPosition != null)
				{
					a = this.SpawnPosition.position;
				}
				Vector3 a2 = UnityEngine.Random.insideUnitSphere;
				a2.y = 0f;
				a2 = a2.normalized;
				Vector3 position = a + this.PositionOffset * a2;
				PhotonNetwork.Instantiate(gameObject.name, position, Quaternion.identity, 0);
			}
		}
	}

	// Token: 0x040017C7 RID: 6087
	public Transform SpawnPosition;

	// Token: 0x040017C8 RID: 6088
	public float PositionOffset = 2f;

	// Token: 0x040017C9 RID: 6089
	public GameObject[] PrefabsToInstantiate;
}
