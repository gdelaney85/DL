using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000BD2 RID: 3026
public class FlameTrap : MonoBehaviour
{
	// Token: 0x06005B09 RID: 23305 RVA: 0x0019E588 File Offset: 0x0019C788
	private void Update()
	{
		this._durationCounter += Time.deltaTime;
		if (this._durationCounter >= this._duration)
		{
			this._emitting = false;
			base.GetComponent<ParticleEmitter>().emit = false;
			base.StartCoroutine(this.WaitAndDestroy(0.5f));
		}
	}

	// Token: 0x06005B0A RID: 23306 RVA: 0x0019E5E0 File Offset: 0x0019C7E0
	private void OnTriggerEnter(Collider other)
	{
		if (this._emitting && other.tag == "Player")
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, this.damage, "FlameTrap", false, null);
		}
	}

	// Token: 0x06005B0B RID: 23307 RVA: 0x0019E648 File Offset: 0x0019C848
	public void SetDuration(float duration)
	{
		this._duration = duration;
	}

	// Token: 0x06005B0C RID: 23308 RVA: 0x0019E654 File Offset: 0x0019C854
	private IEnumerator WaitAndDestroy(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x04004BB5 RID: 19381
	public int damage = 10;

	// Token: 0x04004BB6 RID: 19382
	private float _duration = 5f;

	// Token: 0x04004BB7 RID: 19383
	private float _durationCounter;

	// Token: 0x04004BB8 RID: 19384
	private bool _emitting = true;
}
