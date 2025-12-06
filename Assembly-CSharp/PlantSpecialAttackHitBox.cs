using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A0F RID: 2575
[RequireComponent(typeof(SphereCollider))]
public class PlantSpecialAttackHitBox : MonoBehaviour
{
	// Token: 0x06004C94 RID: 19604 RVA: 0x00157CC8 File Offset: 0x00155EC8
	private void OnEnable()
	{
		this._enemiesHit.Clear();
	}

	// Token: 0x06004C95 RID: 19605 RVA: 0x00157CD8 File Offset: 0x00155ED8
	private void FixedUpdate()
	{
		if (this._active)
		{
			this._counter += Time.fixedDeltaTime;
			if (this._counter >= this._duration)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06004C96 RID: 19606 RVA: 0x00157D14 File Offset: 0x00155F14
	public void SetProperties(float duration, float growTime, float startSize, float endSize)
	{
		this._endSize = endSize;
		this._duration = duration;
		this._counter = 0f;
		this._active = true;
		this.Collider.radius = this._endSize;
	}

	// Token: 0x06004C97 RID: 19607 RVA: 0x00157D54 File Offset: 0x00155F54
	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponent<EnemyCollision>() != null)
		{
			IEnemy component = other.transform.parent.GetComponent<IEnemy>();
			if (component != null && !this._enemiesHit.Contains(component) && component.GetEnemyType() != EnemyType.KICKING_BOMB)
			{
				component.TakesDamage(this.AttackPower);
				component.StunEnemy(2f);
				if (component.IsStackEnemy())
				{
					component.RemoveFromStackableFormation();
				}
				if (!component.InmuneToForces)
				{
					Vector3 direction = component.transform.position - base.transform.position;
					direction.y = 0f;
					direction = direction.normalized * 10f;
					direction.y = 10f;
					BouncingEffect bouncingEffect = component.gameObject.AddComponent<BouncingEffect>();
					bouncingEffect.Init(direction, -25f, 0.4f, 1f);
				}
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), -1);
				this._enemiesHit.Add(component);
			}
		}
		Box componentInChildren = other.GetComponentInChildren<Box>();
		if (componentInChildren)
		{
			componentInChildren.InstantlyDestroy();
		}
		DestroyableObject component2 = other.GetComponent<DestroyableObject>();
		if (component2)
		{
			component2.OnHit(base.transform.gameObject);
		}
	}

	// Token: 0x06004C98 RID: 19608 RVA: 0x00157EC8 File Offset: 0x001560C8
	private void OnDrawGizmos()
	{
		Color green = Color.green;
		green.a = 0.5f;
		Gizmos.color = green;
		Gizmos.DrawSphere(base.transform.position, this.Collider.radius);
	}

	// Token: 0x04003C09 RID: 15369
	public int AttackPower = 10;

	// Token: 0x04003C0A RID: 15370
	public SphereCollider Collider;

	// Token: 0x04003C0B RID: 15371
	private float _endSize;

	// Token: 0x04003C0C RID: 15372
	private float _duration;

	// Token: 0x04003C0D RID: 15373
	private float _counter;

	// Token: 0x04003C0E RID: 15374
	private bool _active;

	// Token: 0x04003C0F RID: 15375
	private List<IEnemy> _enemiesHit = new List<IEnemy>();
}
