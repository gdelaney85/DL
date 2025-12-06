using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C6F RID: 3183
public class FireBall : MonoBehaviour
{
	// Token: 0x06005F1F RID: 24351 RVA: 0x001B6CB8 File Offset: 0x001B4EB8
	private void OnEnable()
	{
		this.m_particleSystems = base.GetComponentsInChildren<ParticleSystem>();
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Boxes");
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		for (int j = 0; j < array2.Length; j++)
		{
			list.Add(array2[j]);
		}
		this._deltaTimeFireball = 0f;
		this._targetEnemy = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
		this._ballcollider = base.GetComponent<SphereCollider>();
		if (this._ballcollider != null)
		{
			this._ballcollider.enabled = true;
		}
	}

	// Token: 0x06005F20 RID: 24352 RVA: 0x001B6D84 File Offset: 0x001B4F84
	private void FixedUpdate()
	{
		this._deltaTimeFireball += Time.fixedDeltaTime;
		if (this._deltaTimeFireball < this._maxTimeFireball && this._deltaTimeFireball != -1f)
		{
			Vector3 position = base.transform.GetComponent<Rigidbody>().position + base.transform.forward * 20f * Time.fixedDeltaTime;
			PrototypeHelper.RotationProjectile(this._targetEnemy, base.transform, 5f, 35f);
			PrototypeHelper.MovementProjectile(base.transform, position);
		}
		else if (this._deltaTimeFireball != -1f)
		{
			this._deltaTimeFireball = -1f;
			this.OnDesappearTimed();
		}
	}

	// Token: 0x06005F21 RID: 24353 RVA: 0x001B6E48 File Offset: 0x001B5048
	private void ThrowParticleAndHit(GameObject other, RaycastHit hit)
	{
		Vector3 position = Vector3.zero;
		if (other.tag == "Enemy")
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.Euler(new Vector3(-90f, 0f, 0f)), other.transform, -1);
			position = other.transform.position - Vector3.up * 0.5f;
			if (!other.GetComponent<BallLightning>())
			{
				GameObject gameObject = null;
				if (PrototypeHelper.IsEnemy(other))
				{
					gameObject = other.gameObject;
				}
				else if (other.transform.parent)
				{
					gameObject = other.transform.parent.gameObject;
				}
				if (gameObject)
				{
					IEnemy component = gameObject.GetComponent<IEnemy>();
					if (component != null && component.GetEnemyType() != EnemyType.KICKING_BOMB)
					{
						component.TakesDamage(IGameController.IGCInstance.PlayerControllerProxyRef, IEnemy.Hit.PROJECTILE, this.AttackPower);
						component.StunEnemy(1f);
					}
				}
			}
		}
		else
		{
			position = hit.point - Vector3.up * 0.5f;
		}
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_EXPLOSION, position, -1);
	}

	// Token: 0x06005F22 RID: 24354 RVA: 0x001B6F94 File Offset: 0x001B5194
	private void OnHitDragons(Collider other)
	{
		Vector3 forward = other.transform.position - base.transform.position;
		RaycastHit hit;
		if (PhysicsHelper.IsProjectileImpacted(forward, base.transform, out hit))
		{
			this.ThrowParticleAndHit(other.gameObject, hit);
		}
	}

	// Token: 0x06005F23 RID: 24355 RVA: 0x001B6FE0 File Offset: 0x001B51E0
	private void OnHitBoxes(Collider other)
	{
		other.GetComponentInChildren<Box>().OnHitPlayer(false);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_EXPLOSION, other.transform.position, -1);
	}

	// Token: 0x06005F24 RID: 24356 RVA: 0x001B7014 File Offset: 0x001B5214
	private void OnTriggerEnter(Collider other)
	{
		if (PhysicsHelper.IsProjectileCollisioning(other))
		{
			if (other.tag != "Boxes")
			{
				this.OnHitDragons(other);
			}
			else
			{
				this.OnHitBoxes(other);
			}
			this.DestroyFireball();
		}
		else if (PhysicsHelper.IsProjectileFireballCollisioning(other))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_EXPLOSION, base.transform.position, -1);
			this.DestroyFireball();
		}
		BreakableBlock component = other.GetComponent<BreakableBlock>();
		if (component)
		{
			component.Break();
		}
		DestroyableObject component2 = other.GetComponent<DestroyableObject>();
		if (component2)
		{
			component2.OnHit(base.gameObject);
			this.DestroyFireball();
		}
	}

	// Token: 0x06005F25 RID: 24357 RVA: 0x001B70C8 File Offset: 0x001B52C8
	private void DestroyFireball()
	{
		MasterAudio.PlaySoundAndForget("EFExplosion", 1f, null, 0f, null);
		this.OnDesappearTimed();
	}

	// Token: 0x06005F26 RID: 24358 RVA: 0x001B70FC File Offset: 0x001B52FC
	private void OnDesappearTimed()
	{
		if (this._ballcollider != null)
		{
			this._ballcollider.enabled = false;
		}
		ParticleManager.Instance.StopParticles(this.m_particleSystems, true);
	}

	// Token: 0x04004FD1 RID: 20433
	private const float kMaxDistanceVisiblity = 50f;

	// Token: 0x04004FD2 RID: 20434
	private const float kMaxHeight = 2f;

	// Token: 0x04004FD3 RID: 20435
	private const float kMaxAngle = 60f;

	// Token: 0x04004FD4 RID: 20436
	private const float kAngleRotate = 35f;

	// Token: 0x04004FD5 RID: 20437
	private const float kMinAngleToStartRotate = 5f;

	// Token: 0x04004FD6 RID: 20438
	private const float kDistanceBySecond = 20f;

	// Token: 0x04004FD7 RID: 20439
	public int AttackPower = 10;

	// Token: 0x04004FD8 RID: 20440
	private SphereCollider _ballcollider;

	// Token: 0x04004FD9 RID: 20441
	private ParticleSystem[] m_particleSystems;

	// Token: 0x04004FDA RID: 20442
	private GameObject _targetEnemy;

	// Token: 0x04004FDB RID: 20443
	private float _deltaTimeFireball;

	// Token: 0x04004FDC RID: 20444
	private float _maxTimeFireball = 2f;
}
