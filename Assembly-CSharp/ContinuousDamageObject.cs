using System;
using UnityEngine;

// Token: 0x02000CB7 RID: 3255
public class ContinuousDamageObject : DamageObject
{
	// Token: 0x06006054 RID: 24660 RVA: 0x001BF3FC File Offset: 0x001BD5FC
	private void Update()
	{
		if (!this._canHit)
		{
			this._timeCounter += Time.deltaTime;
			if (this._timeCounter > this.TimeBetweenHits)
			{
				this._canHit = true;
				this._timeCounter = 0f;
			}
		}
	}

	// Token: 0x06006055 RID: 24661 RVA: 0x001BF44C File Offset: 0x001BD64C
	public override void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (this._canHit)
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, this.AttackPower, this.Type.ToString(), true, string.Empty);
				other.GetComponent<LifePlayer>().ActiveAlphaDamage(0.3f);
				this._canHit = false;
			}
		}
		else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	// Token: 0x06006056 RID: 24662 RVA: 0x001BF504 File Offset: 0x001BD704
	public void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			this._particles = (UnityEngine.Object.Instantiate(ResourcesEx.Load(this.DamageParticlePrefabName), other.transform.position + Vector3.up * 0.5f, Quaternion.identity) as GameObject);
			this._particles.transform.parent = other.transform;
		}
	}

	// Token: 0x06006057 RID: 24663 RVA: 0x001BF578 File Offset: 0x001BD778
	public void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			UnityEngine.Object.Destroy(this._particles);
		}
	}

	// Token: 0x040051CF RID: 20943
	public float TimeBetweenHits = 1f;

	// Token: 0x040051D0 RID: 20944
	public string DamageParticlePrefabName;

	// Token: 0x040051D1 RID: 20945
	private bool _canHit = true;

	// Token: 0x040051D2 RID: 20946
	private float _timeCounter;

	// Token: 0x040051D3 RID: 20947
	private GameObject _particles;
}
