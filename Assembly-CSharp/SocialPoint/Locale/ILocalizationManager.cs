using System;

namespace SocialPoint.Locale
{
	// Token: 0x02000507 RID: 1287
	public interface ILocalizationManager : IDisposable
	{
		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06002AD9 RID: 10969
		// (remove) Token: 0x06002ADA RID: 10970
		event Action Loaded;

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002ADB RID: 10971
		// (set) Token: 0x06002ADC RID: 10972
		string[] SupportedLanguages { get; set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002ADD RID: 10973
		// (set) Token: 0x06002ADE RID: 10974
		string CurrentLanguage { get; set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06002ADF RID: 10975
		// (set) Token: 0x06002AE0 RID: 10976
		Localization Localization { get; set; }

		// Token: 0x06002AE1 RID: 10977
		void Load();
	}
}
