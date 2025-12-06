using System;
using UnityEngine;

// Token: 0x020008D4 RID: 2260
public class AnalyticsAutomaticHelper : MonoBehaviour
{
	// Token: 0x06003FC0 RID: 16320 RVA: 0x001122A0 File Offset: 0x001104A0
	private void OnDrawGizmos()
	{
		Vector3 a = base.transform.position;
		for (int i = 0; i < 100; i++)
		{
			a += (float)UnityEngine.Random.Range(-20, 20) * base.transform.right;
			a += (float)UnityEngine.Random.Range(-20, 20) * base.transform.forward;
			Debug.Log(string.Concat(new object[]
			{
				"La posicion es S5X",
				Mathf.RoundToInt(a.x / 5f),
				"Y",
				Mathf.RoundToInt(a.y / 5f),
				"Z",
				Mathf.RoundToInt(a.z / 5f)
			}));
		}
	}
}
