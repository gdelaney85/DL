using System;
using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

// Token: 0x02000BCC RID: 3020
public class Asteroid : DamageObject
{
	// Token: 0x06005AD9 RID: 23257 RVA: 0x0019D98C File Offset: 0x0019BB8C
	public void Init(Vector3 initPoint, Vector3 direction, float speed, bool canDestroyGround, bool addShadow, GameObject shadowObject, CoreographyMoonBoss.ReleaseGroundCallback releaseGroundBoss, GameObject groundToDestroy)
	{
		this.MyRigidBody.MovePosition(initPoint);
		this._direction = direction;
		this._speed = speed;
		this._canDestroyGround = canDestroyGround;
		this._addShadow = addShadow;
		this._releaseGroundBoss = releaseGroundBoss;
		this._shadowObject = shadowObject;
		this._releaseGroundBoss = releaseGroundBoss;
		this._groundToDestroy = groundToDestroy;
		Shadow component = base.GetComponent<Shadow>();
		if (this._addShadow && !component)
		{
			base.gameObject.AddComponent<Shadow>();
		}
		else if (this._addShadow && component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x06005ADA RID: 23258 RVA: 0x0019DA30 File Offset: 0x0019BC30
	private void FixedUpdate()
	{
		if (this.MyRigidBody != null)
		{
			this.MyRigidBody.MovePosition(base.transform.position + this._direction * this._speed * Time.deltaTime);
		}
	}

	// Token: 0x06005ADB RID: 23259 RVA: 0x0019DA84 File Offset: 0x0019BC84
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			this.ThrowParticle();
			this.ReleaseGround();
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, this.AttackPower, "FireballTrap", false, null);
			this.Recycle();
		}
		else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
		{
			this.ReleaseGround();
			BreakableGround component = other.GetComponent<BreakableGround>();
			if (component && this._canDestroyGround)
			{
				component.DestroyGround();
			}
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (Vector3.SqrMagnitude(dragon.transform.position - base.transform.position) < 9f)
			{
				dragon.GetCollisionController().HitByTrap(dragon.transform.position - base.transform.position, this.AttackPower, "FireballTrap", false, null);
			}
			this.ThrowParticle();
			this.Recycle();
		}
	}

	// Token: 0x06005ADC RID: 23260 RVA: 0x0019DBB4 File Offset: 0x0019BDB4
	private void ReleaseGround()
	{
		if (this._releaseGroundBoss != null && this._groundToDestroy != null)
		{
			this._releaseGroundBoss(this._groundToDestroy);
		}
	}

	// Token: 0x06005ADD RID: 23261 RVA: 0x0019DBE4 File Offset: 0x0019BDE4
	private void Recycle()
	{
		base.gameObject.SetActive(false);
		base.gameObject.Recycle();
		this._shadowObject.SetActive(false);
		this._shadowObject.Recycle();
	}

	// Token: 0x06005ADE RID: 23262 RVA: 0x0019DC20 File Offset: 0x0019BE20
	private void ThrowParticle()
	{
		MasterAudio.PlaySoundAndForget("EFExplosion", 1f, null, 0f, null);
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(-base.transform.forward), -1);
		}
	}

	// Token: 0x04004B96 RID: 19350
	private const float kRadiusDistanceToHitPlayer = 3f;

	// Token: 0x04004B97 RID: 19351
	private Vector3 _direction = Vector3.down;

	// Token: 0x04004B98 RID: 19352
	private float _speed = 0.5f;

	// Token: 0x04004B99 RID: 19353
	private bool _canDestroyGround = true;

	// Token: 0x04004B9A RID: 19354
	private bool _addShadow = true;

	// Token: 0x04004B9B RID: 19355
	private GameObject _shadowObject;

	// Token: 0x04004B9C RID: 19356
	private GameObject _groundToDestroy;

	// Token: 0x04004B9D RID: 19357
	private CoreographyMoonBoss.ReleaseGroundCallback _releaseGroundBoss;

	// Token: 0x04004B9E RID: 19358
	public Rigidbody MyRigidBody;
}
