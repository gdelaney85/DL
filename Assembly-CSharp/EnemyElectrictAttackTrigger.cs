using System;
using System.Collections;
using UnityEngine;

// Token: 0x020009F1 RID: 2545
public class EnemyElectrictAttackTrigger : MonoBehaviour
{
	// Token: 0x170008C9 RID: 2249
	// (get) Token: 0x06004B60 RID: 19296 RVA: 0x001517A0 File Offset: 0x0014F9A0
	// (set) Token: 0x06004B61 RID: 19297 RVA: 0x001517A8 File Offset: 0x0014F9A8
	public bool Dead
	{
		get
		{
			return this._dead;
		}
		set
		{
			this._dead = value;
		}
	}

	// Token: 0x06004B62 RID: 19298 RVA: 0x001517B4 File Offset: 0x0014F9B4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !this._dead)
		{
			this.onDeathByJumpOver(other);
		}
	}

	// Token: 0x06004B63 RID: 19299 RVA: 0x001517E0 File Offset: 0x0014F9E0
	private void onHitSomething(Collider other)
	{
		if (!this._dead && other.gameObject.tag == "Player")
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByEnemyProjectile(other.transform.position - base.transform.position, other.gameObject, this.damage);
		}
	}

	// Token: 0x06004B64 RID: 19300 RVA: 0x0015184C File Offset: 0x0014FA4C
	public void onFireBallHit()
	{
		if (this.life == 0)
		{
			this._dead = true;
			base.StartCoroutine(this.deathTrigger(true));
		}
		else
		{
			base.StartCoroutine(this.deathTrigger(false));
		}
	}

	// Token: 0x06004B65 RID: 19301 RVA: 0x0015188C File Offset: 0x0014FA8C
	public void onDeathByJumpOver(Collider other)
	{
		if (!this._dead && other.gameObject.tag == "Player")
		{
			Vector3 normalized = (other.transform.position - base.transform.parent.transform.position).normalized;
			float num = Vector2.Angle(new Vector2(normalized.y, normalized.z), new Vector2(base.transform.parent.transform.forward.y, base.transform.parent.transform.forward.z));
			if (num > 90f)
			{
				num = Vector2.Angle(new Vector2(normalized.y, normalized.z), new Vector2(-base.transform.parent.transform.forward.y, -base.transform.parent.transform.forward.z));
			}
			float num2 = other.transform.position.y - base.transform.parent.transform.position.y;
			if (num < 35f && num2 < 0.5f)
			{
				this.onHitSomething(other);
			}
			else
			{
				this.life--;
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitEnemy(null);
				if (this.life == 0)
				{
					this._dead = true;
					base.StartCoroutine(this.deathTrigger(true));
				}
				else
				{
					base.StartCoroutine(this.deathTrigger(false));
				}
			}
		}
	}

	// Token: 0x06004B66 RID: 19302 RVA: 0x00151A58 File Offset: 0x0014FC58
	private IEnumerator deathTrigger(bool isDeath)
	{
		if (isDeath)
		{
			base.transform.parent.GetComponent<Animator>().SetTrigger("Death");
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, -1);
			yield return new WaitForSeconds(1f);
			GameObject parti = ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("dust", ResourcesFolderPathHelper.ENEMY_PARTICLES)) as GameObject;
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(parti, base.transform.position, parti.transform.rotation), 3f);
			GameObject coin = CherryPrefab.Spawn(base.transform.parent.position + Vector3.up / 3f, false, null, null);
			ChestItemThrowPhysics citp = coin.gameObject.AddComponent<ChestItemThrowPhysics>();
			citp.RewardRadius = 1f;
			UnityEngine.Object.Destroy(base.transform.parent.gameObject);
		}
		else
		{
			base.transform.parent.GetComponent<Animator>().SetTrigger("Hurt");
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, -1);
		}
		yield return new WaitForSeconds(0f);
		yield break;
	}

	// Token: 0x04003AED RID: 15085
	private bool _dead;

	// Token: 0x04003AEE RID: 15086
	public int life = 2;

	// Token: 0x04003AEF RID: 15087
	public int damage = 10;
}
