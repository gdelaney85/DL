using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C44 RID: 3140
public class BouncingFireball : MonoBehaviour
{
	// Token: 0x06005E48 RID: 24136 RVA: 0x001B08F4 File Offset: 0x001AEAF4
	private void OnEnable()
	{
		this.m_particleSystems = base.GetComponentsInChildren<ParticleSystem>();
		this.m_rendererers = base.GetComponentsInChildren<MeshRenderer>();
		ParticleManager.Instance.ShowRenderers(true, this.m_rendererers);
		this._exploded = false;
		this._currentVerticalAccel = 8f;
		this._deltaTimeFireball = 0f;
		base.GetComponent<Rigidbody>().freezeRotation = true;
		this.ParticleFireball.transform.localPosition = Vector3.zero;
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
		this._targetEnemy = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
	}

	// Token: 0x06005E49 RID: 24137 RVA: 0x001B09E4 File Offset: 0x001AEBE4
	private void FixedUpdate()
	{
		if (this._exploded)
		{
			return;
		}
		this._deltaTimeFireball += Time.deltaTime;
		if (this._deltaTimeFireball < this._maxTimeFireball && !this._exploded)
		{
			Vector3 vector = base.transform.position;
			vector += base.transform.forward * 10f * Time.deltaTime;
			vector.y += this._currentVerticalAccel * Time.deltaTime;
			PrototypeHelper.RotationProjectile(this._targetEnemy, base.transform, 5f, 35f);
			PrototypeHelper.MovementProjectile(base.transform, vector);
			this._currentVerticalAccel += -20f * Time.deltaTime;
			this.ParticleFireball.transform.Rotate(this.ParticleFireball.transform.right * 20f);
		}
		else if (this._deltaTimeFireball != -1f)
		{
			this._deltaTimeFireball = -1f;
			this.onDesappear(base.transform.position);
		}
	}

	// Token: 0x06005E4A RID: 24138 RVA: 0x001B0B14 File Offset: 0x001AED14
	private void OnTriggerEnter(Collider other)
	{
		if (PhysicsHelper.IsProjectileCollisioning(other))
		{
			Vector3 forward = other.transform.position - base.transform.position;
			RaycastHit raycastHit;
			if (PhysicsHelper.IsProjectileImpacted(forward, base.transform, out raycastHit))
			{
				Vector3 position = Vector3.zero;
				if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
				{
					ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BURNING_ENEMIES, other.transform.position, Quaternion.Euler(new Vector3(-90f, 0f, 0f)), other.transform, -1);
					position = other.transform.position - Vector3.up * 0.5f;
					GameObject gameObject;
					if (other.name.Contains("Magnet"))
					{
						gameObject = other.transform.parent.gameObject;
					}
					else
					{
						gameObject = other.transform.gameObject;
					}
					IEnemy component = gameObject.GetComponent<IEnemy>();
					if (component && component.GetEnemyType() != EnemyType.KICKING_BOMB)
					{
						component.TakesDamage(this.AttackPower);
						component.StunEnemy(1f);
					}
				}
				else if (other.CompareTag("Boxes"))
				{
					position = raycastHit.point - Vector3.up * 0.5f;
					this.OnHitBox(other);
				}
				else
				{
					position = raycastHit.point - Vector3.up * 0.5f;
				}
				this._exploded = true;
				this.onDesappear(position);
			}
		}
		BreakableBlock component2 = other.GetComponent<BreakableBlock>();
		if (component2)
		{
			component2.Break();
		}
		DestroyableObject component3 = other.GetComponent<DestroyableObject>();
		if (component3)
		{
			component3.OnHit(base.transform.gameObject);
		}
	}

	// Token: 0x06005E4B RID: 24139 RVA: 0x001B0CF0 File Offset: 0x001AEEF0
	private void OnHitBox(Collider other)
	{
		other.GetComponentInChildren<Box>().OnHitPlayer(false);
	}

	// Token: 0x06005E4C RID: 24140 RVA: 0x001B0D00 File Offset: 0x001AEF00
	private void OnCollisionEnter(Collision collision)
	{
		foreach (ContactPoint contactPoint in collision.contacts)
		{
			if (collision.collider.tag != "Player")
			{
				if (Vector3.Angle(contactPoint.normal, Vector3.up) < 5f)
				{
					this._currentVerticalAccel = Mathf.Abs(this._currentVerticalAccel) * 0.8f;
				}
				else
				{
					this._exploded = true;
					this.onDesappear(base.transform.position);
				}
			}
		}
	}

	// Token: 0x06005E4D RID: 24141 RVA: 0x001B0DA0 File Offset: 0x001AEFA0
	private void onDesappear(Vector3 position)
	{
		ParticleManager.Instance.ShowRenderers(false, this.m_rendererers);
		ParticleManager.Instance.StopParticles(this.m_particleSystems, true);
		MasterAudio.PlaySoundAndForget("EFExplosion", 1f, null, 0f, null);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOUNCING_FIREBALL_EXPLOSION, position, Quaternion.identity, -1);
	}

	// Token: 0x04004EAF RID: 20143
	private const float kMaxDistanceVisiblity = 50f;

	// Token: 0x04004EB0 RID: 20144
	private const float kMaxHeight = 2f;

	// Token: 0x04004EB1 RID: 20145
	private const float kMaxAngle = 60f;

	// Token: 0x04004EB2 RID: 20146
	private const float kAngleRotate = 35f;

	// Token: 0x04004EB3 RID: 20147
	private const float kMinAngleToStartRotate = 5f;

	// Token: 0x04004EB4 RID: 20148
	private const float kDistanceBySecond = 20f;

	// Token: 0x04004EB5 RID: 20149
	private const float kBounceSpeedLoss = 0.8f;

	// Token: 0x04004EB6 RID: 20150
	private const float _horizontalSpeed = 10f;

	// Token: 0x04004EB7 RID: 20151
	private const float CustomGravity = -20f;

	// Token: 0x04004EB8 RID: 20152
	public int AttackPower = 10;

	// Token: 0x04004EB9 RID: 20153
	private ParticleSystem[] m_particleSystems;

	// Token: 0x04004EBA RID: 20154
	private MeshRenderer[] m_rendererers;

	// Token: 0x04004EBB RID: 20155
	public GameObject ParticleFireball;

	// Token: 0x04004EBC RID: 20156
	private float _currentVerticalAccel = 8f;

	// Token: 0x04004EBD RID: 20157
	private float _deltaTimeFireball;

	// Token: 0x04004EBE RID: 20158
	private float _maxTimeFireball = 3f;

	// Token: 0x04004EBF RID: 20159
	private bool _exploded;

	// Token: 0x04004EC0 RID: 20160
	private GameObject _targetEnemy;
}
