using System;
using UnityEngine;

// Token: 0x020009D0 RID: 2512
public class DragonIce : MonoBehaviour
{
	// Token: 0x06004A55 RID: 19029 RVA: 0x0014AEAC File Offset: 0x001490AC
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

	// Token: 0x06004A56 RID: 19030 RVA: 0x0014AF14 File Offset: 0x00149114
	private void Update()
	{
		if (this._isEnd)
		{
			return;
		}
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > 1.6f && !this._isEnd)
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

	// Token: 0x040039FA RID: 14842
	private const float kFireCollisions = 1.6f;

	// Token: 0x040039FB RID: 14843
	private const float kFireTime = 5f;

	// Token: 0x040039FC RID: 14844
	private ParticleSystem[] _particleSystems;

	// Token: 0x040039FD RID: 14845
	private float _timeCounter;

	// Token: 0x040039FE RID: 14846
	private bool _isEnd;

	// Token: 0x040039FF RID: 14847
	private Transform _containerTriggers;
}
