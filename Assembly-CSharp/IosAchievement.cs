using System;

// Token: 0x020008AF RID: 2223
public class IosAchievement : ISendAchievement
{
	// Token: 0x06003F2E RID: 16174 RVA: 0x0010E770 File Offset: 0x0010C970
	public override void DoAchievement(Achievement type, string id)
	{
		double percent = 100.0;
		HttpConnectionManager.Instance.DoAchievement(id, percent, null);
	}
}
