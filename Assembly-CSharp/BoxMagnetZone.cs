using System;

// Token: 0x02000B73 RID: 2931
public class BoxMagnetZone : MagnetBehavior
{
	// Token: 0x060058A2 RID: 22690 RVA: 0x00192758 File Offset: 0x00190958
	private void Start()
	{
		this.MagnetRadius = 3.5f;
		this.MagnetForce = GameData.Instance.GetGlobalSettingsByKey("box_magnet_force", 1f);
		this.EffectAirUp = true;
	}
}
