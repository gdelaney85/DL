using System;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Hardware
{
	// Token: 0x020004E9 RID: 1257
	public class AndroidNetworkInfo : INetworkInfo
	{
		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060029BE RID: 10686 RVA: 0x000C2D90 File Offset: 0x000C0F90
		public AndroidJavaObject SocketAddress
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060029BF RID: 10687 RVA: 0x000C2D94 File Offset: 0x000C0F94
		public Uri Proxy
		{
			get
			{
				if (!this._proxyLoaded)
				{
					try
					{
						AndroidJavaObject contentResolver = AndroidContext.ContentResolver;
						AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.provider.Settings$Secure");
						string text = "http_proxy";
						string text2 = androidJavaClass.CallStatic<string>("getString", new object[]
						{
							contentResolver,
							text
						});
						if (string.IsNullOrEmpty(text2))
						{
							try
							{
								androidJavaClass = new AndroidJavaClass("android.provider.Settings$Global");
								text2 = androidJavaClass.CallStatic<string>("getString", new object[]
								{
									contentResolver,
									text
								});
							}
							catch (Exception)
							{
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("java.lang.System");
							string text3 = androidJavaClass2.CallStatic<string>("getProperty", new object[]
							{
								"http.proxyHost"
							});
							if (!string.IsNullOrEmpty(text3))
							{
								text2 = text3;
								string text4 = androidJavaClass2.CallStatic<string>("getProperty", new object[]
								{
									"http.proxyPort"
								});
								if (!string.IsNullOrEmpty(text4))
								{
									text2 = text2 + ":" + text4;
								}
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							AndroidJavaClass androidJavaClass3 = new AndroidJavaClass("android.net.Proxy");
							string text5 = androidJavaClass3.CallStatic<string>("getHost", new object[]
							{
								AndroidContext.CurrentActivity
							});
							if (!string.IsNullOrEmpty(text5))
							{
								text2 = text5;
								string text6 = androidJavaClass3.CallStatic<string>("getPort", new object[]
								{
									AndroidContext.CurrentActivity
								});
								if (!string.IsNullOrEmpty(text6))
								{
									text2 = text2 + ":" + text6;
								}
							}
						}
						if (!string.IsNullOrEmpty(text2))
						{
							this._proxy = new Uri("http://" + text2);
						}
						this._proxyLoaded = true;
					}
					catch (Exception ex)
					{
						Debug.LogError("Device proxy could not be retrieved. " + ex.Message);
					}
				}
				return this._proxy;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060029C0 RID: 10688 RVA: 0x000C2F8C File Offset: 0x000C118C
		public INetworkInfoStatus Connectivity
		{
			get
			{
				return new UnityNetworkInfo().Connectivity;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060029C1 RID: 10689 RVA: 0x000C2F98 File Offset: 0x000C1198
		public string IpAddress
		{
			get
			{
				return new UnityNetworkInfo().IpAddress;
			}
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x000C2FA4 File Offset: 0x000C11A4
		public override string ToString()
		{
			return this.ToString();
		}

		// Token: 0x04001DDD RID: 7645
		private Uri _proxy;

		// Token: 0x04001DDE RID: 7646
		private bool _proxyLoaded;
	}
}
