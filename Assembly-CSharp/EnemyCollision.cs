using System;
using UnityEngine;

// Token: 0x020009F0 RID: 2544
public class EnemyCollision : MonoBehaviour
{
	// Token: 0x06004B57 RID: 19287 RVA: 0x00151578 File Offset: 0x0014F778
	private void Awake()
	{
		base.gameObject.layer = LayerMask.NameToLayer("PlayerTrigger");
		this._sphere = base.GetComponent<Collider>();
	}

	// Token: 0x06004B58 RID: 19288 RVA: 0x001515A8 File Offset: 0x0014F7A8
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("PlayerBot"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (!component.DragonPhotonView || component.DragonPhotonView.isMine)
			{
				IEnemy component2 = base.transform.parent.gameObject.GetComponent<IEnemy>();
				if (component2 && component2.Tier == IEnemy.EnemyTier.TBOSS && this._needsOverrideImpactForce)
				{
					component.DragonCollisionController.CollidedWithBoss(base.transform.parent.gameObject, this.CanHit, this.CanBeHit, this.ActivateStateAngry);
				}
				else
				{
					component.DragonCollisionController.CollidedWithEnemy(base.transform.parent.gameObject, this.CanHit, this.CanBeHit, this.ActivateStateAngry);
				}
				if (this._needsOverrideImpactForce && !component.GetLifePlayer().Dead)
				{
					Vector3 vector = component.transform.position - base.transform.position;
					if (this._getDirection != null)
					{
						bool flag = false;
						Vector3 vector2 = this._getDirection(ref flag);
						if (flag)
						{
							vector = vector2;
						}
					}
					vector.y = 0f;
					vector.Normalize();
					vector *= this._overrideImpactForce;
					vector.y = 1f;
					component.DragonMovementController.OverrideImpactForce(vector);
				}
			}
		}
	}

	// Token: 0x06004B59 RID: 19289 RVA: 0x0015172C File Offset: 0x0014F92C
	public void SetGetDirectionCallback(EnemyCollision.GetDirection directionCallback)
	{
		this._getDirection = directionCallback;
	}

	// Token: 0x06004B5A RID: 19290 RVA: 0x00151738 File Offset: 0x0014F938
	public void ReleaseGetDirectionCallback()
	{
		this._getDirection = null;
	}

	// Token: 0x06004B5B RID: 19291 RVA: 0x00151744 File Offset: 0x0014F944
	public void SetOverrideImpactForce(float overrideImpactForce)
	{
		this._needsOverrideImpactForce = true;
		this._overrideImpactForce = overrideImpactForce;
	}

	// Token: 0x06004B5C RID: 19292 RVA: 0x00151754 File Offset: 0x0014F954
	public void EnableHit(bool enable)
	{
		this.CanHit = enable;
		this._sphere.enabled = enable;
	}

	// Token: 0x06004B5D RID: 19293 RVA: 0x0015176C File Offset: 0x0014F96C
	public void EnableBeHit(bool enable)
	{
		this.CanBeHit = enable;
		this._sphere.enabled = enable;
	}

	// Token: 0x06004B5E RID: 19294 RVA: 0x00151784 File Offset: 0x0014F984
	private void OnDrawGizmosSelected()
	{
	}

	// Token: 0x04003AE6 RID: 15078
	public bool CanHit = true;

	// Token: 0x04003AE7 RID: 15079
	public bool CanBeHit = true;

	// Token: 0x04003AE8 RID: 15080
	public bool ActivateStateAngry;

	// Token: 0x04003AE9 RID: 15081
	private Collider _sphere;

	// Token: 0x04003AEA RID: 15082
	private bool _needsOverrideImpactForce;

	// Token: 0x04003AEB RID: 15083
	private float _overrideImpactForce = 5f;

	// Token: 0x04003AEC RID: 15084
	private EnemyCollision.GetDirection _getDirection;

	// Token: 0x02000E8B RID: 3723
	// (Invoke) Token: 0x06006FEA RID: 28650
	public delegate Vector3 GetDirection(ref bool updatedDirection);
}
