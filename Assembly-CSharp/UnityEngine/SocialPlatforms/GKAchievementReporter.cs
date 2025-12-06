using System;
using System.Runtime.InteropServices;
using UnityEngine.SocialPlatforms.GameCenter;

namespace UnityEngine.SocialPlatforms
{
	// Token: 0x02000578 RID: 1400
	public class GKAchievementReporter
	{
		// Token: 0x06003036 RID: 12342 RVA: 0x000D5544 File Offset: 0x000D3744
		public static void ReportAchievement(string achievementID, float progress, bool showsCompletionBanner)
		{
			if (Social.Active is GameCenterPlatform && Application.platform == RuntimePlatform.IPhonePlayer)
			{
				GKAchievementReporter._ReportAchievement(achievementID, progress, showsCompletionBanner);
			}
			else
			{
				Social.ReportProgress(achievementID, (double)progress, null);
			}
		}

		// Token: 0x06003037 RID: 12343
		[DllImport("__Internal")]
		private static extern void _ReportAchievement(string achievementID, float progress, bool showsCompletionBanner);
	}
}
