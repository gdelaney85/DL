using System;
using UnityEngine;

// Token: 0x020009B6 RID: 2486
public class DragonClaw : MonoBehaviour
{
	// Token: 0x060048CC RID: 18636 RVA: 0x00141D78 File Offset: 0x0013FF78
	private void FixedUpdate()
	{
		this._timeAlive += Time.fixedDeltaTime;
		if (this._timeAlive > 0.2f)
		{
			UnityEngine.Object.Destroy(base.GetComponent<Collider>());
		}
	}

	// Token: 0x060048CD RID: 18637 RVA: 0x00141DA8 File Offset: 0x0013FFA8
	public void SetDragon(DragonCharacterController dragon)
	{
		this._dragon = dragon;
	}

	// Token: 0x060048CE RID: 18638 RVA: 0x00141DB4 File Offset: 0x0013FFB4
	private void OnTriggerEnter(Collider other)
	{
		IEnemy component = other.GetComponent<IEnemy>();
		if (component && !component.IsDead())
		{
			component.TakesDamage(this.ClawDamage);
			component.StunEnemy((float)this.StunTime);
			if (component.IsStackEnemy())
			{
				component.RemoveFromStackableFormation();
			}
			if (!component.InmuneToForces)
			{
				Vector3 vector = component.transform.position - this._dragon.transform.position;
				vector.y = 0f;
				vector.Normalize();
				vector *= 7f;
				vector.y = 5f;
				BouncingEffect bouncingEffect = component.gameObject.AddComponent<BouncingEffect>();
				bouncingEffect.Init(vector, -20f, 0.4f, 3f);
			}
		}
		Box component2 = other.GetComponent<Box>();
		if (component2)
		{
			component2.OnHitInBox(true);
		}
		EnemyCollision component3 = other.GetComponent<EnemyCollision>();
		if (component3 && component3.CanHit)
		{
			component = component3.transform.parent.GetComponent<IEnemy>();
			if (component && !component.IsDead())
			{
				component.TakesDamage(this.ClawDamage);
				component.StunEnemy((float)this.StunTime);
				if (component.IsStackEnemy())
				{
					component.RemoveFromStackableFormation();
				}
				if (!component.InmuneToForces)
				{
					Vector3 vector2 = component.transform.position - this._dragon.transform.position;
					vector2.y = 0f;
					vector2.Normalize();
					vector2 *= 7f;
					vector2.y = 5f;
					BouncingEffect bouncingEffect2 = component.gameObject.AddComponent<BouncingEffect>();
					bouncingEffect2.Init(vector2, -20f, 0.4f, 3f);
				}
			}
		}
		BreakableBlock component4 = other.GetComponent<BreakableBlock>();
		if (component4)
		{
			component4.Break();
		}
		if (this._dragon != null)
		{
			Egg component5 = other.GetComponent<Egg>();
			if (component5)
			{
				component5.OnHit(this._dragon.gameObject);
			}
		}
	}

	// Token: 0x0400391C RID: 14620
	private const float kHitTime = 0.2f;

	// Token: 0x0400391D RID: 14621
	private float _timeAlive;

	// Token: 0x0400391E RID: 14622
	public int ClawDamage = 10;

	// Token: 0x0400391F RID: 14623
	public int StunTime = 1;

	// Token: 0x04003920 RID: 14624
	private DragonCharacterController _dragon;
}
