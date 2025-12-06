using System;
using UnityEngine;

// Token: 0x02000203 RID: 515
public class MA_DestroyFinishedParticle : MonoBehaviour
{
	// Token: 0x060010B1 RID: 4273 RVA: 0x00034504 File Offset: 0x00032704
	private void Awake()
	{
		base.useGUILayout = false;
		this.particles = base.GetComponent<ParticleSystem>();
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x0003451C File Offset: 0x0003271C
	private void Update()
	{
		if (!this.particles.IsAlive())
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x040009B8 RID: 2488
	private ParticleSystem particles;
}
