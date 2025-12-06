using System;

// Token: 0x020008AD RID: 2221
public class AndroidAchievement : ISendAchievement
{
	// Token: 0x06003F2A RID: 16170 RVA: 0x0010E738 File Offset: 0x0010C938
	public override void DoAchievement(Achievement type, string id)
	{
		double percent = 100.0;
		HttpConnectionManager.Instance.DoAchievementGooglePlay(id, percent, null);
	}
}
