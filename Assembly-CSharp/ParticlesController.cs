using System;
using UnityEngine;

// Token: 0x02000A35 RID: 2613
public class ParticlesController : MonoBehaviour
{
	// Token: 0x06004D47 RID: 19783 RVA: 0x0015B604 File Offset: 0x00159804
	private void Attack01()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK1, base.transform.position, base.transform.rotation, -1);
	}

	// Token: 0x06004D48 RID: 19784 RVA: 0x0015B638 File Offset: 0x00159838
	private void Attack01Attached()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK1, Vector3.zero, Quaternion.identity, base.transform, -1);
	}

	// Token: 0x06004D49 RID: 19785 RVA: 0x0015B664 File Offset: 0x00159864
	private void Attack02()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK2, base.transform.position, base.transform.rotation, -1);
	}

	// Token: 0x06004D4A RID: 19786 RVA: 0x0015B698 File Offset: 0x00159898
	private void Attack02Attached()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK2, Vector3.zero, Quaternion.identity, base.transform, -1);
	}

	// Token: 0x06004D4B RID: 19787 RVA: 0x0015B6C4 File Offset: 0x001598C4
	private void Glide()
	{
	}
}
