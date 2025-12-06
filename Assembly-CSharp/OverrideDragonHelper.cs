using System;

// Token: 0x02000C37 RID: 3127
public class OverrideDragonHelper
{
	// Token: 0x06005DF3 RID: 24051 RVA: 0x001AEC6C File Offset: 0x001ACE6C
	public static bool NeedOverrideDragon(int levelId, ref int idDragon)
	{
		return GameData.Instance.GetDragonOverrideInLevel(levelId, ref idDragon);
	}
}
