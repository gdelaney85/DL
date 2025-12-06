using System;
using UnityEngine;

// Token: 0x020009F6 RID: 2550
public class EnemyMagnetZone : MagnetBehavior
{
	// Token: 0x06004B76 RID: 19318 RVA: 0x00151D88 File Offset: 0x0014FF88
	private void Start()
	{
		if (UserState.Instance.CurrentLevel <= (int)GameData.Instance.GetGlobalsEnemyByKey("enemy_tunning_max_level", 1f))
		{
			base.GetComponent<SphereCollider>().radius *= GameData.Instance.GetGlobalsEnemyByKey("enemy_magnet_multiplier", 1f);
		}
		this.MagnetRadius = base.GetComponent<SphereCollider>().radius;
		this.MagnetForce = GameData.Instance.GetGlobalsEnemyByKey("enemy_magnet_force", 1f);
		this.EffectAirDown = true;
		this.DisableJoystickAlways = (GameData.Instance.GetGlobalsEnemyByKey("always_disable_joystick", 1f) > 0f);
	}

	// Token: 0x06004B77 RID: 19319 RVA: 0x00151E34 File Offset: 0x00150034
	private void OnDrawGizmosSelected()
	{
	}
}
