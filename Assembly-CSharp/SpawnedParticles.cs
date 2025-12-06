using System;
using UnityEngine;

// Token: 0x02000CB1 RID: 3249
internal struct SpawnedParticles
{
	// Token: 0x06006038 RID: 24632 RVA: 0x001BE6F4 File Offset: 0x001BC8F4
	public SpawnedParticles(GameObject go)
	{
		this.gameObject = go;
		this.particleSystems = go.GetComponentsInChildren<ParticleSystem>();
	}

	// Token: 0x0400517F RID: 20863
	public GameObject gameObject;

	// Token: 0x04005180 RID: 20864
	public ParticleSystem[] particleSystems;
}
