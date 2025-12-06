using System;
using UnityEngine;

// Token: 0x02000C9A RID: 3226
public class SpringCollision : MonoBehaviour
{
	// Token: 0x06005FDB RID: 24539 RVA: 0x001BC1F4 File Offset: 0x001BA3F4
	public void SetCallback(Action<Collider> callback)
	{
		this._callback = callback;
	}

	// Token: 0x06005FDC RID: 24540 RVA: 0x001BC200 File Offset: 0x001BA400
	private void OnTriggerEnter(Collider other)
	{
		if ((other.tag.Contains("Player") || other.tag == "Enemy") && this._callback != null)
		{
			this._callback(other);
		}
	}

	// Token: 0x040050E7 RID: 20711
	private Action<Collider> _callback;
}
