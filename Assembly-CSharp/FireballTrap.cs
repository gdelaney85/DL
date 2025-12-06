using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000BD1 RID: 3025
public class FireballTrap : DamageObject
{
	// Token: 0x06005B02 RID: 23298 RVA: 0x0019E2D8 File Offset: 0x0019C4D8
	private void OnEnable()
	{
		this._readyToDestroy = false;
		this._canExplosion = false;
		this._timeAliveCounter = 0f;
		this._deltaTimeToEnableExplosion = 0f;
		this._rigidbody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06005B03 RID: 23299 RVA: 0x0019E318 File Offset: 0x0019C518
	private void Update()
	{
		if (!this._canExplosion)
		{
			this._deltaTimeToEnableExplosion += Time.deltaTime;
			if (this._deltaTimeToEnableExplosion >= 0.5f)
			{
				this._canExplosion = true;
			}
		}
	}

	// Token: 0x06005B04 RID: 23300 RVA: 0x0019E35C File Offset: 0x0019C55C
	private void FixedUpdate()
	{
		if (!this._readyToDestroy)
		{
			this._timeAliveCounter += Time.deltaTime;
			if (this._timeAliveCounter >= this.AliveTime)
			{
				this.DestroyFireball(Vector3.up);
			}
			else
			{
				this._rigidbody.MovePosition(this._rigidbody.position + this.Direction * this.Speed * Time.fixedDeltaTime);
			}
		}
	}

	// Token: 0x06005B05 RID: 23301 RVA: 0x0019E3E0 File Offset: 0x0019C5E0
	private void OnTriggerEnter(Collider other)
	{
		if (!this._readyToDestroy && !other.isTrigger)
		{
			if (other.CompareTag("Player"))
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, this.AttackPower, "FireballTrap", false, null);
				this.DestroyFireball(base.transform.position - other.transform.position);
			}
			else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>())
			{
				other.GetComponent<IEnemy>().InstantDeath();
			}
			if (!other.CompareTag("Traps") && this._canExplosion)
			{
				this.DestroyFireball(base.transform.position - other.transform.position);
			}
		}
	}

	// Token: 0x06005B06 RID: 23302 RVA: 0x0019E4DC File Offset: 0x0019C6DC
	public override void OnTriggerStay(Collider other)
	{
	}

	// Token: 0x06005B07 RID: 23303 RVA: 0x0019E4E0 File Offset: 0x0019C6E0
	private void DestroyFireball(Vector3 collisionNormal)
	{
		this._readyToDestroy = true;
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position, 1f, null, 0f, null);
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(collisionNormal), -1);
		}
		base.gameObject.Recycle();
	}

	// Token: 0x04004BAB RID: 19371
	private const float kTimeToEnableExplosion = 0.5f;

	// Token: 0x04004BAC RID: 19372
	[HideInInspector]
	public Vector3 Direction;

	// Token: 0x04004BAD RID: 19373
	public float Speed = 5f;

	// Token: 0x04004BAE RID: 19374
	public float RotateSpeed = 10f;

	// Token: 0x04004BAF RID: 19375
	public float AliveTime = 5f;

	// Token: 0x04004BB0 RID: 19376
	private Rigidbody _rigidbody;

	// Token: 0x04004BB1 RID: 19377
	private float _timeAliveCounter;

	// Token: 0x04004BB2 RID: 19378
	private bool _readyToDestroy;

	// Token: 0x04004BB3 RID: 19379
	private bool _canExplosion;

	// Token: 0x04004BB4 RID: 19380
	private float _deltaTimeToEnableExplosion;
}
