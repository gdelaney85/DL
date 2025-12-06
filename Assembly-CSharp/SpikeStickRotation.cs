using System;
using UnityEngine;

// Token: 0x02000C93 RID: 3219
public class SpikeStickRotation : MonoBehaviour
{
	// Token: 0x06005FC6 RID: 24518 RVA: 0x001BB5F4 File Offset: 0x001B97F4
	private void Update()
	{
		base.transform.Rotate(this._signRotation * Vector3.right * 360f / this.TimeRotation * Time.deltaTime);
	}

	// Token: 0x040050CE RID: 20686
	[HideInInspector]
	public float TimeRotation = 3f;

	// Token: 0x040050CF RID: 20687
	[HideInInspector]
	public float _signRotation = 1f;
}
