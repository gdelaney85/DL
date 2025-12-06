using System;
using UnityEngine;

// Token: 0x02000BD3 RID: 3027
public class FlameTrapSpawner : MonoBehaviour
{
	// Token: 0x06005B0E RID: 23310 RVA: 0x0019E6A0 File Offset: 0x0019C8A0
	private void Update()
	{
		if (!this._emitting)
		{
			this._intervalCounter += Time.deltaTime;
			if (this._intervalCounter >= this.FlameInterval)
			{
				this.SpawnFlame();
				this._intervalCounter = 0f;
				this._emitting = true;
			}
		}
		else
		{
			this._emitCounter += Time.deltaTime;
			if (this._emitCounter >= this.FlameDuration)
			{
				this._emitCounter = 0f;
				this._emitting = false;
			}
		}
	}

	// Token: 0x06005B0F RID: 23311 RVA: 0x0019E730 File Offset: 0x0019C930
	private void SpawnFlame()
	{
		this._flameParticleEmitter = UnityEngine.Object.Instantiate<GameObject>(this.FlamePrefab);
		this._flameParticleEmitter.transform.position = this.FlameAnchor.transform.position;
		this._flameParticleEmitter.transform.rotation = this.FlameAnchor.transform.rotation;
		this._flameParticleEmitter.GetComponent<FlameTrap>().SetDuration(this.FlameDuration);
	}

	// Token: 0x04004BB9 RID: 19385
	public GameObject FlamePrefab;

	// Token: 0x04004BBA RID: 19386
	public GameObject FlameAnchor;

	// Token: 0x04004BBB RID: 19387
	public float FlameInterval;

	// Token: 0x04004BBC RID: 19388
	public float FlameDuration;

	// Token: 0x04004BBD RID: 19389
	private GameObject _flameParticleEmitter;

	// Token: 0x04004BBE RID: 19390
	private bool _emitting;

	// Token: 0x04004BBF RID: 19391
	private float _intervalCounter = 3f;

	// Token: 0x04004BC0 RID: 19392
	private float _emitCounter = 3f;
}
