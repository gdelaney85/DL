using System;
using UnityEngine;

// Token: 0x020009D8 RID: 2520
public class DragonLight : MonoBehaviour
{
	// Token: 0x06004A77 RID: 19063 RVA: 0x0014BD74 File Offset: 0x00149F74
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

	// Token: 0x06004A78 RID: 19064 RVA: 0x0014BDDC File Offset: 0x00149FDC
	private void Update()
	{
		if (this._isEnd)
		{
			return;
		}
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > 0.8f && !this._isEnd)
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

	// Token: 0x04003A2A RID: 14890
	private const float kFireCollisions = 0.8f;

	// Token: 0x04003A2B RID: 14891
	private const float kFireTime = 1.5f;

	// Token: 0x04003A2C RID: 14892
	private ParticleSystem[] _particleSystems;

	// Token: 0x04003A2D RID: 14893
	private float _timeCounter;

	// Token: 0x04003A2E RID: 14894
	private bool _isEnd;

	// Token: 0x04003A2F RID: 14895
	private Transform _containerTriggers;
}
