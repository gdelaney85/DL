using System;
using UnityEngine;

namespace FyberPlugin
{
	// Token: 0x020000CB RID: 203
	public class FyberSettings : ScriptableObject
	{
		// Token: 0x06000777 RID: 1911 RVA: 0x00022120 File Offset: 0x00020320
		private void OnEnable()
		{
			FyberSettings.GetInstance();
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00022128 File Offset: 0x00020328
		private static FyberSettings GetInstance()
		{
			if (FyberSettings.instance == null)
			{
				PluginBridge.bridge = new PluginBridgeComponent();
				FyberSettings.instance = (Resources.Load("FyberSettings") as FyberSettings);
				if (FyberSettings.instance == null)
				{
					FyberSettings.instance = ScriptableObject.CreateInstance<FyberSettings>();
				}
			}
			return FyberSettings.instance;
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x00022184 File Offset: 0x00020384
		public static FyberSettings Instance
		{
			get
			{
				return FyberSettings.GetInstance();
			}
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0002218C File Offset: 0x0002038C
		internal string BundlesInfoJson()
		{
			return this.bundlesJson;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00022194 File Offset: 0x00020394
		internal string BundlesConfigJson()
		{
			return this.configJson;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0002219C File Offset: 0x0002039C
		internal int BundlesCount()
		{
			return this.bundlesCount;
		}

		// Token: 0x0400065C RID: 1628
		private const string fyberSettingsAssetName = "FyberSettings";

		// Token: 0x0400065D RID: 1629
		private const string fyberSettingsPath = "Fyber/Resources";

		// Token: 0x0400065E RID: 1630
		private const string fyberSettingsAssetExtension = ".asset";

		// Token: 0x0400065F RID: 1631
		private static FyberSettings instance;

		// Token: 0x04000660 RID: 1632
		[HideInInspector]
		[SerializeField]
		private string bundlesJson;

		// Token: 0x04000661 RID: 1633
		[SerializeField]
		[HideInInspector]
		private string configJson;

		// Token: 0x04000662 RID: 1634
		[HideInInspector]
		[SerializeField]
		private int bundlesCount;
	}
}
