using System;

// Token: 0x02000CB2 RID: 3250
public class ParticlePool
{
	// Token: 0x06006039 RID: 24633 RVA: 0x001BE70C File Offset: 0x001BC90C
	public ParticlePool(ParticleManager.ParticleType _particleType, int _number)
	{
		this.particleType = _particleType;
		this.number = _number;
	}

	// Token: 0x04005181 RID: 20865
	public ParticleManager.ParticleType particleType;

	// Token: 0x04005182 RID: 20866
	public int number;
}
