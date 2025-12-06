using System;
using UnityEngine;

// Token: 0x020009E7 RID: 2535
public class EnemyShooterPhantom : EnemyShooter
{
	// Token: 0x06004ADA RID: 19162 RVA: 0x0014E820 File Offset: 0x0014CA20
	public override void TakesDamage(ProxyPlayer damager, IEnemy.Hit hitType, int damage)
	{
		this.Death();
	}

	// Token: 0x06004ADB RID: 19163 RVA: 0x0014E828 File Offset: 0x0014CA28
	public override void TakesDamage(int damage)
	{
		this.Death();
	}

	// Token: 0x06004ADC RID: 19164 RVA: 0x0014E830 File Offset: 0x0014CA30
	protected override void Death()
	{
		if (this._player != null)
		{
			this._player.GetDragon().DragonMovementController.RemoveMagnet(this.MagnetCollider);
		}
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn_dark"), base.transform.position + Vector3.up * 0.5f, base.transform.rotation), 3f);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06004ADD RID: 19165 RVA: 0x0014E8B4 File Offset: 0x0014CAB4
	public override bool ShouldJumpAfterHit()
	{
		return false;
	}
}
