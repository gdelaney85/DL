using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000BD5 RID: 3029
public class GenericProjectile : DamageObject
{
	// Token: 0x06005B11 RID: 23313 RVA: 0x0019E7F8 File Offset: 0x0019C9F8
	private void OnEnable()
	{
		this._readyToDestroy = false;
		this._canExplosion = false;
		this._timeAliveCounter = 0f;
		this._deltaTimeToEnableExplosion = 0f;
		if (this._rigidbody == null)
		{
			this._rigidbody = base.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x06005B12 RID: 23314 RVA: 0x0019E848 File Offset: 0x0019CA48
	public void SetPosition(Quaternion rotation, Vector3 position)
	{
		if (!this._rigidbody)
		{
			this._rigidbody = base.GetComponent<Rigidbody>();
		}
		this._rigidbody.MovePosition(position);
		this._rigidbody.MoveRotation(rotation);
	}

	// Token: 0x06005B13 RID: 23315 RVA: 0x0019E88C File Offset: 0x0019CA8C
	private void Update()
	{
		if (!this._canExplosion)
		{
			this._deltaTimeToEnableExplosion += Time.deltaTime;
			if (this._deltaTimeToEnableExplosion >= this.TimeToExplosion)
			{
				this._canExplosion = true;
			}
		}
		if (this.MeshToRotate)
		{
			this.MeshToRotate.transform.Rotate(Time.deltaTime * this.EulerRotation);
		}
	}

	// Token: 0x06005B14 RID: 23316 RVA: 0x0019E900 File Offset: 0x0019CB00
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
				this._rigidbody.MovePosition(this._rigidbody.position + this.Direction * this.Speed * Time.deltaTime);
			}
		}
	}

	// Token: 0x06005B15 RID: 23317 RVA: 0x0019E984 File Offset: 0x0019CB84
	private void OnTriggerEnter(Collider other)
	{
		if (!this._readyToDestroy && !other.isTrigger && this._canExplosion)
		{
			if (other.CompareTag("Player"))
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, this.AttackPower, "FireballTrap", false, null);
			}
			else if (other.CompareTag("Enemy"))
			{
				IEnemy component = other.GetComponent<IEnemy>();
				if (component && component.Tier != IEnemy.EnemyTier.TBOSS)
				{
					component.InstantDeath();
				}
			}
			if (!other.CompareTag("Traps"))
			{
				this.DestroyFireball(base.transform.position - other.transform.position);
			}
		}
	}

	// Token: 0x06005B16 RID: 23318 RVA: 0x0019EA68 File Offset: 0x0019CC68
	public void SetCallbackFinish(GenericProjectile.RemoveProjectile callbackFinish)
	{
		this._callbackFinish = callbackFinish;
	}

	// Token: 0x06005B17 RID: 23319 RVA: 0x0019EA74 File Offset: 0x0019CC74
	public override void OnTriggerStay(Collider other)
	{
	}

	// Token: 0x06005B18 RID: 23320 RVA: 0x0019EA78 File Offset: 0x0019CC78
	private void SelectSoundExplosion()
	{
		TypeExplosion typeExplosion = this.typeExplosion;
		if (typeExplosion != TypeExplosion.CANNON)
		{
			if (typeExplosion == TypeExplosion.SHURIKEN)
			{
				MasterAudio.PlaySound3DAtVector3AndForget("GPEShuriknImpact", base.transform.position, 1f, null, 0f, null);
			}
		}
		else
		{
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position, 1f, null, 0f, null);
		}
	}

	// Token: 0x06005B19 RID: 23321 RVA: 0x0019EAFC File Offset: 0x0019CCFC
	private void DestroyFireball(Vector3 collisionNormal)
	{
		this._readyToDestroy = true;
		if (!ScreenResolution.Instance.IsLowResolution && this.Explosion)
		{
			this.ThrowParticleExplosion(collisionNormal);
		}
		this.SelectSoundExplosion();
		if (this._callbackFinish != null)
		{
			this._callbackFinish(this);
		}
		else
		{
			base.gameObject.Recycle();
		}
	}

	// Token: 0x06005B1A RID: 23322 RVA: 0x0019EB60 File Offset: 0x0019CD60
	private void ThrowParticleExplosion(Vector3 collisionNormal)
	{
		TypeExplosion typeExplosion = this.typeExplosion;
		if (typeExplosion != TypeExplosion.CANNON)
		{
			if (typeExplosion != TypeExplosion.SHURIKEN)
			{
			}
		}
		else
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(collisionNormal), -1);
		}
	}

	// Token: 0x04004BC4 RID: 19396
	[HideInInspector]
	public Vector3 Direction;

	// Token: 0x04004BC5 RID: 19397
	public float Speed = 5f;

	// Token: 0x04004BC6 RID: 19398
	public Vector3 EulerRotation = Vector3.up;

	// Token: 0x04004BC7 RID: 19399
	public float AliveTime = 5f;

	// Token: 0x04004BC8 RID: 19400
	public float TimeToExplosion = 0.5f;

	// Token: 0x04004BC9 RID: 19401
	public GameObject MeshToRotate;

	// Token: 0x04004BCA RID: 19402
	public float DelayToAppearShadow = 0.05f;

	// Token: 0x04004BCB RID: 19403
	public bool Explosion = true;

	// Token: 0x04004BCC RID: 19404
	public TypeExplosion typeExplosion;

	// Token: 0x04004BCD RID: 19405
	private Rigidbody _rigidbody;

	// Token: 0x04004BCE RID: 19406
	private GenericProjectile.RemoveProjectile _callbackFinish;

	// Token: 0x04004BCF RID: 19407
	private float _timeAliveCounter;

	// Token: 0x04004BD0 RID: 19408
	private bool _readyToDestroy;

	// Token: 0x04004BD1 RID: 19409
	private bool _canExplosion;

	// Token: 0x04004BD2 RID: 19410
	private float _deltaTimeToEnableExplosion;

	// Token: 0x02000E96 RID: 3734
	// (Invoke) Token: 0x06007016 RID: 28694
	public delegate void RemoveProjectile(GenericProjectile projectile);
}
