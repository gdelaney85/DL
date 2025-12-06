using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C79 RID: 3193
public class MetalBall : MonoBehaviour
{
	// Token: 0x06005F4A RID: 24394 RVA: 0x001B7D0C File Offset: 0x001B5F0C
	private void OnEnable()
	{
		this.m_particleSystems = base.GetComponentsInChildren<ParticleSystem>();
		base.GetComponent<Rigidbody>().freezeRotation = true;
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
		this._target = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
		this._deltaTimeFireball = 0f;
		this.ballcollider = base.GetComponent<SphereCollider>();
		if (this.ballcollider != null)
		{
			this.ballcollider.enabled = true;
		}
	}

	// Token: 0x06005F4B RID: 24395 RVA: 0x001B7DE4 File Offset: 0x001B5FE4
	private void FixedUpdate()
	{
		this._deltaTimeFireball += Time.deltaTime;
		if (this._deltaTimeFireball < this._maxTimeFireball && !this._exploded)
		{
			Vector3 position = base.transform.position + base.transform.forward * 15f * Time.fixedDeltaTime;
			PrototypeHelper.RotationProjectile(this._target, base.transform, 5f, 35f);
			PrototypeHelper.MovementProjectile(base.transform, position);
		}
		else if (this._deltaTimeFireball != -1f)
		{
			this._deltaTimeFireball = -1f;
			this.CustomDestroyTimed();
		}
	}

	// Token: 0x06005F4C RID: 24396 RVA: 0x001B7E9C File Offset: 0x001B609C
	private void LookingForTarget()
	{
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
		this._target = PrototypeHelper.ChooseEnemy(list, base.transform, 60f, 2f, 50f);
	}

	// Token: 0x06005F4D RID: 24397 RVA: 0x001B7F28 File Offset: 0x001B6128
	private void OnTriggerEnter(Collider other)
	{
		if (PhysicsHelper.IsProjectileCollisioning(other))
		{
			Vector3 forward = other.transform.position - base.transform.position;
			RaycastHit raycastHit;
			if (PhysicsHelper.IsProjectileImpacted(forward, base.transform, out raycastHit))
			{
				if (other.tag == "Enemy")
				{
					GameObject gameObject = other.transform.gameObject;
					IEnemy component = gameObject.GetComponent<IEnemy>();
					if (component != null && component.GetEnemyType() != EnemyType.KICKING_BOMB)
					{
						component.TakesDamage(this.AttackPower);
						component.StunEnemy(2f);
						if (component.IsStackEnemy())
						{
							component.RemoveFromStackableFormation();
						}
						if (!component.InmuneToForces)
						{
							Vector3 direction = gameObject.transform.position - base.transform.position;
							direction.y = 0f;
							direction = direction.normalized * 10f;
							direction.y = 10f;
							BouncingEffect bouncingEffect = gameObject.gameObject.AddComponent<BouncingEffect>();
							bouncingEffect.Init(direction, -25f, 0.4f, 1f);
						}
						this.LookingForTarget();
					}
				}
				else if (other.tag == "Boxes")
				{
					other.GetComponentInChildren<Box>().OnHitPlayer(false);
					this.LookingForTarget();
				}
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

	// Token: 0x06005F4E RID: 24398 RVA: 0x001B80C4 File Offset: 0x001B62C4
	private void CustomDestroyTimed()
	{
		if (this.ballcollider != null)
		{
			this.ballcollider.enabled = false;
		}
		ParticleManager.Instance.StopParticles(this.m_particleSystems, true);
	}

	// Token: 0x04004FF9 RID: 20473
	private const float _horizontalSpeed = 15f;

	// Token: 0x04004FFA RID: 20474
	private const float kMaxDistanceVisiblity = 50f;

	// Token: 0x04004FFB RID: 20475
	private const float kMaxHeight = 2f;

	// Token: 0x04004FFC RID: 20476
	private const float kMaxAngle = 60f;

	// Token: 0x04004FFD RID: 20477
	private const float kAngleRotate = 35f;

	// Token: 0x04004FFE RID: 20478
	private const float kMinAngleToStartRotate = 5f;

	// Token: 0x04004FFF RID: 20479
	private const float kDistanceBySecond = 20f;

	// Token: 0x04005000 RID: 20480
	public int AttackPower = 10;

	// Token: 0x04005001 RID: 20481
	private ParticleSystem[] m_particleSystems;

	// Token: 0x04005002 RID: 20482
	private SphereCollider ballcollider;

	// Token: 0x04005003 RID: 20483
	private float _deltaTimeFireball;

	// Token: 0x04005004 RID: 20484
	private float _maxTimeFireball = 3f;

	// Token: 0x04005005 RID: 20485
	private bool _exploded;

	// Token: 0x04005006 RID: 20486
	private GameObject _target;
}
