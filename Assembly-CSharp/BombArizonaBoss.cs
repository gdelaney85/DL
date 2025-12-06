using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BCE RID: 3022
public class BombArizonaBoss : DamageObject
{
	// Token: 0x06005AF4 RID: 23284 RVA: 0x0019DDF4 File Offset: 0x0019BFF4
	private void FixedUpdate()
	{
		if (this._psr == null)
		{
			this._psr = MasterAudio.PlaySound("GPBombFall", 1f, null, 0f, null, false, false);
		}
		this.Speed += this.Accel * Time.deltaTime;
		base.GetComponent<Rigidbody>().MovePosition(base.GetComponent<Rigidbody>().position + Vector3.down * this.Speed * Time.deltaTime);
	}

	// Token: 0x06005AF5 RID: 23285 RVA: 0x0019DE80 File Offset: 0x0019C080
	public override void OnTriggerStay(Collider other)
	{
		if (!other.isTrigger && !this._destroyed)
		{
			if (other.CompareTag("Player"))
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, this.AttackPower, "BombArizonaBoss", false, null);
				this.DestroyBomb(base.transform.position - other.transform.position);
			}
			if (!other.CompareTag("Traps"))
			{
				this.DestroyBomb(base.transform.position - other.transform.position);
			}
		}
	}

	// Token: 0x06005AF6 RID: 23286 RVA: 0x0019DF40 File Offset: 0x0019C140
	private void DestroyBomb(Vector3 collisionNormal)
	{
		if (this._psr != null)
		{
			this._psr.ActingVariation.Stop(false);
			this._psr = null;
		}
		this._destroyed = true;
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position, 1f, null, 0f, null);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(collisionNormal), -1);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04004BA0 RID: 19360
	public float Speed = 5f;

	// Token: 0x04004BA1 RID: 19361
	public float Accel = 5f;

	// Token: 0x04004BA2 RID: 19362
	private PlaySoundResult _psr;

	// Token: 0x04004BA3 RID: 19363
	private bool _destroyed;
}
