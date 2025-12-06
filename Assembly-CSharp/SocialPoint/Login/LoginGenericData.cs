using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Login
{
	// Token: 0x0200051C RID: 1308
	public class LoginGenericData
	{
		// Token: 0x06002BC2 RID: 11202 RVA: 0x000C7B6C File Offset: 0x000C5D6C
		public LoginGenericData(Attr data)
		{
			AttrDic asDic = data.AsDic;
			DateTime dateTime = TimeUtils.GetDateTime(asDic.Get("ts").AsValue.ToLong());
			this.DeltaTime = dateTime - DateTime.UtcNow;
			this.AssetsUrl = asDic.Get("assets_url").AsValue.ToString();
			this.StoreUrl = asDic.GetValue("store").ToString();
			if (asDic.ContainsKey("forced_upgrade"))
			{
				this.Upgrade = new LoginUpgradeData(UpgradeType.Forced, asDic.Get("forced_upgrade"));
			}
			else if (asDic.ContainsKey("suggested_upgrade"))
			{
				this.Upgrade = new LoginUpgradeData(UpgradeType.Suggested, asDic.Get("suggested_upgrade"));
			}
			else
			{
				this.Upgrade = new LoginUpgradeData(UpgradeType.None, null);
			}
			if (asDic.ContainsKey("user_importance"))
			{
				this.UserImportance = asDic.GetValue("user_importance").ToString();
			}
			if (asDic.ContainsKey("rewards_progress"))
			{
				AttrDic asDic2 = asDic.Get("rewards_progress").AsDic;
				if (asDic2.ContainsKey("claimed"))
				{
					this.ClaimedFriends = asDic2.Get("claimed").AsValue.ToInt();
				}
			}
			this.WelcomeBackRewards = new List<ResourceData>();
			if (asDic.ContainsKey("welcome_back"))
			{
				AttrDic asDic3 = asDic.Get("welcome_back").AsDic;
				if (asDic3.ContainsKey("last_date_connected"))
				{
					this.LastConnection = asDic3.GetValue("last_date_connected").ToString();
				}
				if (asDic3.ContainsKey("rewards"))
				{
					AttrList asList = asDic3.Get("rewards").AsList;
					for (int i = 0; i < asList.Count; i++)
					{
						ResourceData item = new ResourceData(asList[i].AsDic);
						this.WelcomeBackRewards.Add(item);
					}
				}
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x000C7D6C File Offset: 0x000C5F6C
		public DateTime CurrentTime
		{
			get
			{
				return DateTime.Now + this.DeltaTime;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x000C7D80 File Offset: 0x000C5F80
		public long CurrentTimestamp
		{
			get
			{
				return TimeUtils.GetTimestamp(this.CurrentTime);
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x000C7D90 File Offset: 0x000C5F90
		[Obsolete("Use Upgrade.Type")]
		public bool ForcedUpgradeRequired
		{
			get
			{
				return this.Upgrade.Type == UpgradeType.Forced;
			}
		}

		// Token: 0x04001EF3 RID: 7923
		private const string AttrKeyTimestamp = "ts";

		// Token: 0x04001EF4 RID: 7924
		private const string AttrKeyAssetsUrl = "assets_url";

		// Token: 0x04001EF5 RID: 7925
		private const string AttrKeyStoreUrl = "store";

		// Token: 0x04001EF6 RID: 7926
		private const string AttrKeyUpgradeSuggested = "suggested_upgrade";

		// Token: 0x04001EF7 RID: 7927
		private const string AttrKeyUpgradeForced = "forced_upgrade";

		// Token: 0x04001EF8 RID: 7928
		private const string AttrKeyWelcomeBackBase = "welcome_back";

		// Token: 0x04001EF9 RID: 7929
		private const string AttrKeyWelcomeBackLastConnection = "last_date_connected";

		// Token: 0x04001EFA RID: 7930
		private const string AttrKeyWelcomeBackRewards = "last_date_connected";

		// Token: 0x04001EFB RID: 7931
		private const string AttrKeyWelcomeBackRewardsList = "rewards";

		// Token: 0x04001EFC RID: 7932
		public const string AttrKeyUserImportance = "user_importance";

		// Token: 0x04001EFD RID: 7933
		public const string AttrKeyRewardProgress = "rewards_progress";

		// Token: 0x04001EFE RID: 7934
		public const string AttrKeyClaimed = "claimed";

		// Token: 0x04001EFF RID: 7935
		public TimeSpan DeltaTime;

		// Token: 0x04001F00 RID: 7936
		public string AssetsUrl;

		// Token: 0x04001F01 RID: 7937
		public string StoreUrl;

		// Token: 0x04001F02 RID: 7938
		public string Maintenance;

		// Token: 0x04001F03 RID: 7939
		public LoginUpgradeData Upgrade;

		// Token: 0x04001F04 RID: 7940
		public string UserImportance;

		// Token: 0x04001F05 RID: 7941
		public string LastConnection;

		// Token: 0x04001F06 RID: 7942
		public List<ResourceData> WelcomeBackRewards;

		// Token: 0x04001F07 RID: 7943
		public readonly int ClaimedFriends;
	}
}
