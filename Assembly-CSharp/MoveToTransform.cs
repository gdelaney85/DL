using System;
using UnityEngine;

// Token: 0x02000C80 RID: 3200
public class MoveToTransform : MonoBehaviour
{
	// Token: 0x06005F7A RID: 24442 RVA: 0x001B97E8 File Offset: 0x001B79E8
	private void Update()
	{
		if (this.destination != null)
		{
			base.transform.position = Vector3.Lerp(base.transform.position, this.destination.position, 4f * Time.deltaTime);
		}
	}

	// Token: 0x04005065 RID: 20581
	public Transform destination;
}
