using System;
using UnityEngine;

// Token: 0x020009C9 RID: 2505
public class DragonDark : MonoBehaviour
{
	// Token: 0x06004A3C RID: 19004 RVA: 0x0014A54C File Offset: 0x0014874C
	private void OnEnable()
	{
		this._particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		this._containerTriggers = base.transform.FindChild("ContainerTriggers");
		if (this._containerTriggers != null)
		{
			this._containerTriggers.gameObject.SetActive(true);
		}
		this._timeCounter = 0f;
	}

	// Token: 0x06004A3D RID: 19005 RVA: 0x0014A5B0 File Offset: 0x001487B0
	private void Update()
	{
		base.transform.position += base.transform.forward * 10f * Time.deltaTime;
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > 5f)
		{
			this.StopParticles();
		}
	}

	// Token: 0x06004A3E RID: 19006 RVA: 0x0014A61C File Offset: 0x0014881C
	private void StopParticles()
	{
		if (this._containerTriggers != null)
		{
			this._containerTriggers.gameObject.SetActive(false);
		}
		if (this._particleSystems.Length > 0)
		{
			ParticleManager.Instance.StopParticles(this._particleSystems, true);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040039EA RID: 14826
	private const float kDarkCollisions = 5f;

	// Token: 0x040039EB RID: 14827
	private const float kVelocityProjectile = 10f;

	// Token: 0x040039EC RID: 14828
	private ParticleSystem[] _particleSystems;

	// Token: 0x040039ED RID: 14829
	private float _timeCounter;

	// Token: 0x040039EE RID: 14830
	private Transform _containerTriggers;
}
