using System;
using UnityEngine;

// Token: 0x02000BF6 RID: 3062
public class SpawnPlayer : MonoBehaviour
{
	// Token: 0x06005BD6 RID: 23510 RVA: 0x001A19EC File Offset: 0x0019FBEC
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.magenta;
		Gizmos.DrawCube(base.transform.position, Vector3.one);
	}
}
