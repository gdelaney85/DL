using System;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	// Token: 0x02000552 RID: 1362
	public class PlatformPuchaseSettings
	{
		// Token: 0x06002E71 RID: 11889 RVA: 0x000D0488 File Offset: 0x000CE688
		public static AttrDic GetDebugSettings()
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("AndroidUseDetailedLogKey", true);
			return attrDic;
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x000D04AC File Offset: 0x000CE6AC
		public static void SetBoolSetting(AttrDic settings, string key, PlatformPuchaseSettings.SetBoolSettingDelegate Setter)
		{
			if (settings.ContainsKey(key))
			{
				Setter(settings.GetValue(key).ToBool());
			}
		}

		// Token: 0x040020F8 RID: 8440
		public const string IOSUseAppReceiptKey = "IOSUseAppReceiptKey";

		// Token: 0x040020F9 RID: 8441
		public const string IOSUseDetailedLogKey = "IOSUseDetailedLogKey";

		// Token: 0x040020FA RID: 8442
		public const string IOSSendTransactionUpdateEventsKey = "IOSSendTransactionUpdateEventsKey";

		// Token: 0x040020FB RID: 8443
		public const string AndroidUseDetailedLogKey = "AndroidUseDetailedLogKey";

		// Token: 0x02000E64 RID: 3684
		// (Invoke) Token: 0x06006F4E RID: 28494
		public delegate void SetBoolSettingDelegate(bool settingValue);
	}
}
