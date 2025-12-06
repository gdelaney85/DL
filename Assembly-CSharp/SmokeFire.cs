using System;
using UnityEngine;

// Token: 0x02000C8F RID: 3215
public class SmokeFire : MonoBehaviour
{
	// Token: 0x06005FA9 RID: 24489 RVA: 0x001BA928 File Offset: 0x001B8B28
	private void Update()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= this._timeDesappear && this._firstEnter)
		{
			this._firstEnter = false;
			base.GetComponent<ParticleSystem>().Stop();
			UnityEngine.Object.Destroy(base.gameObject, 1f);
		}
	}

	// Token: 0x040050AC RID: 20652
	private float _timeDesappear = 3f;

	// Token: 0x040050AD RID: 20653
	private float _deltaTime;

	// Token: 0x040050AE RID: 20654
	private bool _firstEnter = true;
}
