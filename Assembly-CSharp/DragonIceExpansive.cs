using System;
using UnityEngine;

// Token: 0x020009D2 RID: 2514
public class DragonIceExpansive : MonoBehaviour
{
	// Token: 0x06004A5D RID: 19037 RVA: 0x0014B124 File Offset: 0x00149324
	private void OnEnable()
	{
		this._particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		this._containerTriggers = base.transform.FindChild("ContainerTriggers");
		if (this._containerTriggers != null)
		{
			this._containerTriggers.gameObject.SetActive(true);
		}
		this._isEnd = false;
		this._timeCounter = 0f;
	}

	// Token: 0x06004A5E RID: 19038 RVA: 0x0014B18C File Offset: 0x0014938C
	private void Update()
	{
		if (this._isEnd)
		{
			return;
		}
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > this.TimeDisappearParticle && !this._isEnd)
		{
			if (this._containerTriggers != null)
			{
				this._containerTriggers.gameObject.SetActive(false);
			}
			if (this._particleSystems.Length > 0)
			{
				ParticleManager.Instance.StopParticles(this._particleSystems, true);
			}
			this._isEnd = true;
		}
	}

	// Token: 0x04003A02 RID: 14850
	private ParticleSystem[] _particleSystems;

	// Token: 0x04003A03 RID: 14851
	public float TimeFreeze = 3f;

	// Token: 0x04003A04 RID: 14852
	public float DistanceToDeath = 5f;

	// Token: 0x04003A05 RID: 14853
	public float TimeDisappearParticle = 2f;

	// Token: 0x04003A06 RID: 14854
	private float _timeCounter;

	// Token: 0x04003A07 RID: 14855
	private bool _isEnd;

	// Token: 0x04003A08 RID: 14856
	private Transform _containerTriggers;
}
