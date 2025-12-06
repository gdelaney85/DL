using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x02000083 RID: 131
	public class FacebookSettings : ScriptableObject
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001DDF8 File Offset: 0x0001BFF8
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0001DE04 File Offset: 0x0001C004
		public static int SelectedAppIndex
		{
			get
			{
				return FacebookSettings.Instance.selectedAppIndex;
			}
			set
			{
				if (FacebookSettings.Instance.selectedAppIndex != value)
				{
					FacebookSettings.Instance.selectedAppIndex = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0001DE34 File Offset: 0x0001C034
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0001DE40 File Offset: 0x0001C040
		public static List<string> AppIds
		{
			get
			{
				return FacebookSettings.Instance.appIds;
			}
			set
			{
				if (FacebookSettings.Instance.appIds != value)
				{
					FacebookSettings.Instance.appIds = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001DE70 File Offset: 0x0001C070
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x0001DE7C File Offset: 0x0001C07C
		public static List<string> AppLabels
		{
			get
			{
				return FacebookSettings.Instance.appLabels;
			}
			set
			{
				if (FacebookSettings.Instance.appLabels != value)
				{
					FacebookSettings.Instance.appLabels = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001DEAC File Offset: 0x0001C0AC
		public static string AppId
		{
			get
			{
				return FacebookSettings.AppIds[FacebookSettings.SelectedAppIndex];
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001DEC0 File Offset: 0x0001C0C0
		public static bool IsValidAppId
		{
			get
			{
				return FacebookSettings.AppId != null && FacebookSettings.AppId.Length > 0 && !FacebookSettings.AppId.Equals("0");
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0001DEFC File Offset: 0x0001C0FC
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x0001DF08 File Offset: 0x0001C108
		public static bool Cookie
		{
			get
			{
				return FacebookSettings.Instance.cookie;
			}
			set
			{
				if (FacebookSettings.Instance.cookie != value)
				{
					FacebookSettings.Instance.cookie = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0001DF38 File Offset: 0x0001C138
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x0001DF44 File Offset: 0x0001C144
		public static bool Logging
		{
			get
			{
				return FacebookSettings.Instance.logging;
			}
			set
			{
				if (FacebookSettings.Instance.logging != value)
				{
					FacebookSettings.Instance.logging = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001DF74 File Offset: 0x0001C174
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0001DF80 File Offset: 0x0001C180
		public static bool Status
		{
			get
			{
				return FacebookSettings.Instance.status;
			}
			set
			{
				if (FacebookSettings.Instance.status != value)
				{
					FacebookSettings.Instance.status = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001DFB0 File Offset: 0x0001C1B0
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0001DFBC File Offset: 0x0001C1BC
		public static bool Xfbml
		{
			get
			{
				return FacebookSettings.Instance.xfbml;
			}
			set
			{
				if (FacebookSettings.Instance.xfbml != value)
				{
					FacebookSettings.Instance.xfbml = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0001DFEC File Offset: 0x0001C1EC
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x0001DFF8 File Offset: 0x0001C1F8
		public static string IosURLSuffix
		{
			get
			{
				return FacebookSettings.Instance.iosURLSuffix;
			}
			set
			{
				if (FacebookSettings.Instance.iosURLSuffix != value)
				{
					FacebookSettings.Instance.iosURLSuffix = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0001E020 File Offset: 0x0001C220
		public static string ChannelUrl
		{
			get
			{
				return "/channel.html";
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0001E028 File Offset: 0x0001C228
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001E034 File Offset: 0x0001C234
		public static bool FrictionlessRequests
		{
			get
			{
				return FacebookSettings.Instance.frictionlessRequests;
			}
			set
			{
				if (FacebookSettings.Instance.frictionlessRequests != value)
				{
					FacebookSettings.Instance.frictionlessRequests = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0001E064 File Offset: 0x0001C264
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x0001E070 File Offset: 0x0001C270
		public static List<FacebookSettings.UrlSchemes> AppLinkSchemes
		{
			get
			{
				return FacebookSettings.Instance.appLinkSchemes;
			}
			set
			{
				if (FacebookSettings.Instance.appLinkSchemes != value)
				{
					FacebookSettings.Instance.appLinkSchemes = value;
					FacebookSettings.DirtyEditor();
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0001E0A0 File Offset: 0x0001C2A0
		private static FacebookSettings Instance
		{
			get
			{
				if (FacebookSettings.instance == null)
				{
					FacebookSettings.instance = (Resources.Load("FacebookSettings") as FacebookSettings);
					if (FacebookSettings.instance == null)
					{
						FacebookSettings.instance = ScriptableObject.CreateInstance<FacebookSettings>();
					}
				}
				return FacebookSettings.instance;
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001E0F0 File Offset: 0x0001C2F0
		public static void SettingsChanged()
		{
			FacebookSettings.DirtyEditor();
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001E0F8 File Offset: 0x0001C2F8
		private static void DirtyEditor()
		{
		}

		// Token: 0x040005CA RID: 1482
		private const string FacebookSettingsAssetName = "FacebookSettings";

		// Token: 0x040005CB RID: 1483
		private const string FacebookSettingsPath = "FacebookSDK/SDK/Resources";

		// Token: 0x040005CC RID: 1484
		private const string FacebookSettingsAssetExtension = ".asset";

		// Token: 0x040005CD RID: 1485
		private static FacebookSettings instance;

		// Token: 0x040005CE RID: 1486
		[SerializeField]
		private int selectedAppIndex;

		// Token: 0x040005CF RID: 1487
		[SerializeField]
		private List<string> appIds = new List<string>
		{
			"0"
		};

		// Token: 0x040005D0 RID: 1488
		[SerializeField]
		private List<string> appLabels = new List<string>
		{
			"App Name"
		};

		// Token: 0x040005D1 RID: 1489
		[SerializeField]
		private bool cookie = true;

		// Token: 0x040005D2 RID: 1490
		[SerializeField]
		private bool logging = true;

		// Token: 0x040005D3 RID: 1491
		[SerializeField]
		private bool status = true;

		// Token: 0x040005D4 RID: 1492
		[SerializeField]
		private bool xfbml;

		// Token: 0x040005D5 RID: 1493
		[SerializeField]
		private bool frictionlessRequests = true;

		// Token: 0x040005D6 RID: 1494
		[SerializeField]
		private string iosURLSuffix = string.Empty;

		// Token: 0x040005D7 RID: 1495
		[SerializeField]
		private List<FacebookSettings.UrlSchemes> appLinkSchemes = new List<FacebookSettings.UrlSchemes>
		{
			new FacebookSettings.UrlSchemes(null)
		};

		// Token: 0x02000084 RID: 132
		[Serializable]
		public class UrlSchemes
		{
			// Token: 0x0600057D RID: 1405 RVA: 0x0001E0FC File Offset: 0x0001C2FC
			public UrlSchemes(List<string> schemes = null)
			{
				this.list = ((schemes != null) ? schemes : new List<string>());
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001E11C File Offset: 0x0001C31C
			// (set) Token: 0x0600057F RID: 1407 RVA: 0x0001E124 File Offset: 0x0001C324
			public List<string> Schemes
			{
				get
				{
					return this.list;
				}
				set
				{
					this.list = value;
				}
			}

			// Token: 0x040005D8 RID: 1496
			[SerializeField]
			private List<string> list;
		}
	}
}
