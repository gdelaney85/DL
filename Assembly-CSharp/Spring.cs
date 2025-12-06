using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C98 RID: 3224
public class Spring : MonoBehaviour
{
	// Token: 0x06005FD4 RID: 24532 RVA: 0x001BBCAC File Offset: 0x001B9EAC
	private void Start()
	{
		SpringParameters componentInParent = base.transform.GetComponentInParent<SpringParameters>();
		if (componentInParent == null && base.transform.parent)
		{
			componentInParent = base.transform.parent.GetComponentInParent<SpringParameters>();
		}
		if (componentInParent == null && base.transform.parent && base.transform.parent.parent)
		{
			componentInParent = base.transform.parent.parent.GetComponentInParent<SpringParameters>();
		}
		if (componentInParent)
		{
			this.VType = componentInParent.VType;
			this.FactorJump = componentInParent.FactorJump;
			this.FactorForward = componentInParent.FactorForward;
			this.waitToActivateDoubleJump = componentInParent.WaitToActivateDoubleJump;
			this.ForceImpulseForwardEnemyDeath = componentInParent.ForceImpulseForwardEnemyDeath * 0.025f;
			this.ForceImpulseUpEnemyDeath = componentInParent.ForceImpulseUpEnemyDeath * 0.05f;
			this.DrawTrajectory = componentInParent.DrawTrajectory;
		}
	}

	// Token: 0x06005FD5 RID: 24533 RVA: 0x001BBDB4 File Offset: 0x001B9FB4
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			Vector3 vector = Vector3.up;
			if (base.transform.parent && base.transform.parent.parent && base.transform.parent.parent.parent)
			{
				vector = base.transform.parent.parent.parent.up;
				vector *= this.FactorJump;
				vector.x *= this.FactorForward * this.FactorJump;
				vector.z *= this.FactorForward * this.FactorJump;
			}
			component.DragonMovementController.ResetSpecialAbilities();
			component.GetGamePlayController().SpringJump(vector);
			component.GetInputController().IgnoreJump = true;
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			base.StartCoroutine(this.DisableForceSpring(proxyPlayer));
			Spring.VisualType vtype = this.VType;
			if (vtype != Spring.VisualType.Spring)
			{
				if (vtype != Spring.VisualType.Tornado)
				{
					MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position, 1f, null, 0f, null);
				}
				else
				{
					MasterAudio.PlaySound3DAtVector3AndForget("GPElementTwister", base.transform.position, 1f, null, 0f, null);
				}
			}
			else
			{
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position, 1f, null, 0f, null);
			}
		}
		else if (other.tag == "Enemy")
		{
			IEnemy component2 = other.GetComponent<IEnemy>();
			if (component2 && component2.Tier != IEnemy.EnemyTier.TBOSS)
			{
				base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
				component2.AddForceBySpring(base.transform.parent.parent.parent.up * this.ForceImpulseUpEnemyDeath + other.transform.forward * this.ForceImpulseForwardEnemyDeath);
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position, 1f, null, 0f, null);
			}
		}
	}

	// Token: 0x06005FD6 RID: 24534 RVA: 0x001BC054 File Offset: 0x001BA254
	private IEnumerator DieEnemy(IEnemy enemy)
	{
		yield return new WaitForSeconds(1f);
		enemy.InstantDeath();
		yield break;
	}

	// Token: 0x06005FD7 RID: 24535 RVA: 0x001BC078 File Offset: 0x001BA278
	private IEnumerator DisableForceSpring(ProxyPlayer player)
	{
		yield return new WaitForSeconds(this.waitToActivateDoubleJump);
		if (player != null && player.GetDragon() != null && player.GetDragon().GetInputController() != null)
		{
			player.GetDragon().GetInputController().IgnoreJump = false;
		}
		yield break;
	}

	// Token: 0x06005FD8 RID: 24536 RVA: 0x001BC0A4 File Offset: 0x001BA2A4
	public void DrawGizmo()
	{
		this.OnDrawGizmos();
	}

	// Token: 0x06005FD9 RID: 24537 RVA: 0x001BC0AC File Offset: 0x001BA2AC
	private void OnDrawGizmos()
	{
		if (this.DrawTrajectory)
		{
			Vector3 a = base.transform.position;
			Vector3 from = base.transform.position;
			float num = this.FactorJump * 1.75f;
			int num2 = 0;
			while (num >= 0f)
			{
				num += -4f * Time.fixedDeltaTime;
				Vector3 up = Vector3.up;
				if (base.transform.parent && base.transform.parent.parent && base.transform.parent.parent.parent)
				{
					up = base.transform.parent.parent.parent.up;
				}
				if (base.transform.childCount > 0)
				{
					up = base.transform.GetChild(0).up;
				}
				Vector3 vector = a + num * 7f * up * Time.fixedDeltaTime;
				if (num2 % 5 == 0 || vector.y <= 0f)
				{
					Gizmos.DrawLine(from, vector);
					from = vector;
				}
				a = vector;
				num2++;
			}
		}
	}

	// Token: 0x040050DB RID: 20699
	private const float kFactorImpulseUp = 0.05f;

	// Token: 0x040050DC RID: 20700
	private const float kFactorImpulseForward = 0.025f;

	// Token: 0x040050DD RID: 20701
	public Spring.VisualType VType;

	// Token: 0x040050DE RID: 20702
	public float FactorJump = 3f;

	// Token: 0x040050DF RID: 20703
	public float FactorForward = 4f;

	// Token: 0x040050E0 RID: 20704
	public float waitToActivateDoubleJump = 0.5f;

	// Token: 0x040050E1 RID: 20705
	public float ForceImpulseUpEnemyDeath = 50f;

	// Token: 0x040050E2 RID: 20706
	public float ForceImpulseForwardEnemyDeath = 50f;

	// Token: 0x040050E3 RID: 20707
	public bool DrawTrajectory = true;

	// Token: 0x02000C99 RID: 3225
	public enum VisualType
	{
		// Token: 0x040050E5 RID: 20709
		Spring,
		// Token: 0x040050E6 RID: 20710
		Tornado
	}
}
