using System;
using UnityEngine;

// Token: 0x02000C6D RID: 3181
public class EnemyShooterProjectileBOSS : MonoBehaviour
{
	// Token: 0x17000B2D RID: 2861
	// (get) Token: 0x06005F0F RID: 24335 RVA: 0x001B635C File Offset: 0x001B455C
	// (set) Token: 0x06005F10 RID: 24336 RVA: 0x001B6364 File Offset: 0x001B4564
	public IEnemy Owner { get; set; }

	// Token: 0x06005F11 RID: 24337 RVA: 0x001B6370 File Offset: 0x001B4570
	private void FixedUpdate()
	{
		this._timeCounter += Time.fixedDeltaTime;
		if (!this._grounded)
		{
			base.GetComponent<Rigidbody>().MovePosition(base.transform.position + base.transform.forward * this.ProjectileSpeed * Time.fixedDeltaTime);
			if (this._timeCounter > this.LifeTime)
			{
				this.DestroyProjectile();
			}
		}
		else if (this._timeCounter > 4f)
		{
			this.DestroyProjectile();
		}
	}

	// Token: 0x06005F12 RID: 24338 RVA: 0x001B6408 File Offset: 0x001B4608
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			if (this._grounded)
			{
				this.AddBouncingEffect(other.gameObject);
			}
			else
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, this.Owner.gameObject, 10);
				this.DestroyProjectile();
			}
		}
		else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
		{
			if (!this._grounded)
			{
				this._grounded = true;
				this._timeCounter = 0f;
			}
		}
		else if (other.GetComponent<IEnemy>() && this._grounded)
		{
			other.GetComponent<IEnemy>().TakesDamage(10);
			this.DestroyProjectile();
		}
		else if (!other.isTrigger && (!this.Owner || other.gameObject != this.Owner.gameObject) && other.tag != "Enemy")
		{
			this.DestroyProjectile();
		}
	}

	// Token: 0x06005F13 RID: 24339 RVA: 0x001B654C File Offset: 0x001B474C
	private void AddBouncingEffect(GameObject source)
	{
		Vector3 vector = base.transform.position - source.transform.position;
		vector.y = 0f;
		vector.Normalize();
		vector *= 25f;
		vector.y = 12f;
		BouncingEffect bouncingEffect = base.gameObject.AddComponent<BouncingEffect>();
		bouncingEffect.Init(vector, -20f, 0.4f, 0.7f);
	}

	// Token: 0x06005F14 RID: 24340 RVA: 0x001B65C4 File Offset: 0x001B47C4
	private void DestroyProjectile()
	{
		if (this.DestroyParticle != null && this.DestroyParticle != string.Empty)
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load(this.DestroyParticle), base.transform.position, Quaternion.LookRotation(Vector3.up)) as GameObject, 2f);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04004FC0 RID: 20416
	public float ProjectileSpeed = 1f;

	// Token: 0x04004FC1 RID: 20417
	public float LifeTime = 10f;

	// Token: 0x04004FC2 RID: 20418
	public string DestroyParticle;

	// Token: 0x04004FC3 RID: 20419
	private float _timeCounter;

	// Token: 0x04004FC4 RID: 20420
	private bool _grounded;
}
