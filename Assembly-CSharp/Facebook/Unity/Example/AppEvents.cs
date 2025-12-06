using System;
using System.Collections.Generic;

namespace Facebook.Unity.Example
{
	// Token: 0x02000061 RID: 97
	internal class AppEvents : MenuBase
	{
		// Token: 0x0600046B RID: 1131 RVA: 0x0001B030 File Offset: 0x00019230
		protected override void GetGui()
		{
			if (base.Button("Log FB App Event"))
			{
				base.Status = "Logged FB.AppEvent";
				FB.LogAppEvent("fb_mobile_achievement_unlocked", null, new Dictionary<string, object>
				{
					{
						"fb_description",
						"Clicked 'Log AppEvent' button"
					}
				});
				LogView.AddLog("You may see results showing up at https://www.facebook.com/analytics/" + FB.AppId);
			}
		}
	}
}
