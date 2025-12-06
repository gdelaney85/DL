using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C6C RID: 3180
public class EnemyShooterProjectile : MonoBehaviour
{
	// Token: 0x17000B2C RID: 2860
	// (get) Token: 0x06005F09 RID: 24329 RVA: 0x001B6150 File Offset: 0x001B4350
	// (set) Token: 0x06005F0A RID: 24330 RVA: 0x001B6158 File Offset: 0x001B4358
	public IEnemy Owner { get; set; }

	// Token: 0x06005F0B RID: 24331 RVA: 0x001B6164 File Offset: 0x001B4364
	private void FixedUpdate()
	{
		this._timeCounter += Time.fixedDeltaTime;
		base.GetComponent<Rigidbody>().MovePosition(base.transform.position + base.transform.forward * this.ProjectileSpeed * Time.fixedDeltaTime);
		if (this._timeCounter > this.LifeTime)
		{
			this.DestroyProjectile();
		}
	}

	// Token: 0x06005F0C RID: 24332 RVA: 0x001B61D8 File Offset: 0x001B43D8
	private void OnTriggerEnter(Collider other)
	{
		if (!other.isTrigger)
		{
			if (other.tag == "Player" && this.Owner != null)
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, this.Owner.gameObject, this.AttackDamage);
				this.DestroyProjectile();
			}
			if ((!this.Owner || other.gameObject != this.Owner.gameObject) && other.tag != "Enemy")
			{
				this.DestroyProjectile();
			}
		}
	}

	// Token: 0x06005F0D RID: 24333 RVA: 0x001B62A0 File Offset: 0x001B44A0
	private void DestroyProjectile()
	{
		if (this.DestroyParticle != null && this.DestroyParticle != string.Empty)
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load(this.DestroyParticle), base.transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject, 2f);
		}
		if (!string.IsNullOrEmpty(this.SoundOnExplode))
		{
			MasterAudio.PlaySoundAndForget(this.SoundOnExplode, 1f, null, 0f, null);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04004FB9 RID: 20409
	public float ProjectileSpeed = 1f;

	// Token: 0x04004FBA RID: 20410
	public float LifeTime = 10f;

	// Token: 0x04004FBB RID: 20411
	public string SoundOnExplode = string.Empty;

	// Token: 0x04004FBC RID: 20412
	public string DestroyParticle;

	// Token: 0x04004FBD RID: 20413
	public int AttackDamage = 10;

	// Token: 0x04004FBE RID: 20414
	private float _timeCounter;
}
