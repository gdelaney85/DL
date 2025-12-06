using System;
using UnityEngine;

// Token: 0x02000B88 RID: 2952
public class SingleBreakableBlock : BreakableBlock
{
	// Token: 0x0600591E RID: 22814 RVA: 0x00195348 File Offset: 0x00193548
	public override void Break()
	{
		if (!this._broken)
		{
			this._broken = true;
			UnityEngine.Object.Destroy(base.GetComponent<Renderer>());
			UnityEngine.Object.Destroy(this._collider);
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load(this.ParticlesToSpawn), base.transform.position, base.transform.rotation), 5f);
			UnityEngine.Object.Destroy(base.gameObject, 2f);
		}
	}

	// Token: 0x04004A6C RID: 19052
	public string ParticlesToSpawn;
}
