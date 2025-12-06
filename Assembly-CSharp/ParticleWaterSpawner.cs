using System;
using UnityEngine;

// Token: 0x02000A34 RID: 2612
public class ParticleWaterSpawner : MonoBehaviour
{
	// Token: 0x06004D42 RID: 19778 RVA: 0x0015B500 File Offset: 0x00159700
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.WATER_SPLASH);
	}

	// Token: 0x06004D43 RID: 19779 RVA: 0x0015B510 File Offset: 0x00159710
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.WATER_SPLASH_IN_OUT, other.transform.position, other.transform.rotation, -1);
		}
	}

	// Token: 0x06004D44 RID: 19780 RVA: 0x0015B554 File Offset: 0x00159754
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.WATER_SPLASH_IN_OUT, other.transform.position, other.transform.rotation, -1);
		}
	}

	// Token: 0x06004D45 RID: 19781 RVA: 0x0015B598 File Offset: 0x00159798
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && Time.time - this._lastSpawnTime > this.StaySpawnTime)
		{
			this._lastSpawnTime = Time.time;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.WATER_SPLASH_STAY, other.transform.position, other.transform.rotation, -1);
		}
	}

	// Token: 0x04003C8E RID: 15502
	public float StaySpawnTime = 0.25f;

	// Token: 0x04003C8F RID: 15503
	private float _lastSpawnTime;
}
