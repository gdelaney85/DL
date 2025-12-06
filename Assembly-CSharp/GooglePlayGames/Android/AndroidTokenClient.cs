using System;
using System.Threading;
using Com.Google.Android.Gms.Common.Api;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x0200011A RID: 282
	internal class AndroidTokenClient : TokenClient
	{
		// Token: 0x060009A6 RID: 2470 RVA: 0x00025508 File Offset: 0x00023708
		public static AndroidJavaObject GetActivity()
		{
			AndroidJavaObject @static;
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				@static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			}
			return @static;
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00025560 File Offset: 0x00023760
		public void SetRationale(string rationale)
		{
			this.rationale = rationale;
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002556C File Offset: 0x0002376C
		public AndroidJavaObject GetApiClient(bool getServerAuthCode = false, string serverClientID = null)
		{
			Debug.Log("Calling GetApiClient....");
			AndroidJavaObject result;
			using (AndroidJavaObject activity = AndroidTokenClient.GetActivity())
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.android.gms.plus.Plus"))
				{
					using (AndroidJavaObject androidJavaObject = new AndroidJavaObject("com.google.android.gms.common.api.GoogleApiClient$Builder", new object[]
					{
						activity
					}))
					{
						androidJavaObject.Call<AndroidJavaObject>("addApi", new object[]
						{
							androidJavaClass.GetStatic<AndroidJavaObject>("API")
						});
						androidJavaObject.Call<AndroidJavaObject>("addScope", new object[]
						{
							androidJavaClass.GetStatic<AndroidJavaObject>("SCOPE_PLUS_LOGIN")
						});
						if (getServerAuthCode)
						{
							androidJavaObject.Call<AndroidJavaObject>("requestServerAuthCode", new object[]
							{
								serverClientID,
								androidJavaObject
							});
						}
						AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("build", new object[0]);
						androidJavaObject2.Call("connect", new object[0]);
						int num = 100;
						while (!androidJavaObject2.Call<bool>("isConnected", new object[0]) && num-- != 0)
						{
							Thread.Sleep(100);
						}
						Debug.Log("Done GetApiClient is " + androidJavaObject2);
						result = androidJavaObject2;
					}
				}
			}
			return result;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x000256FC File Offset: 0x000238FC
		internal void Fetch(string scope, string rationale, bool fetchEmail, bool fetchAccessToken, bool fetchIdToken, Action<bool> doneCallback)
		{
			PlayGamesHelperObject.RunOnGameThread(delegate
			{
				AndroidTokenClient.FetchToken(scope, rationale, fetchEmail, fetchAccessToken, fetchIdToken, delegate(int rc, string access, string id, string email)
				{
					if (rc != 0)
					{
						GooglePlayGames.OurUtils.Logger.w("Non-success returned from fetch: " + rc);
						doneCallback(false);
					}
					if (fetchAccessToken)
					{
						GooglePlayGames.OurUtils.Logger.d("a = " + access);
					}
					if (fetchEmail)
					{
						GooglePlayGames.OurUtils.Logger.d("email = " + email);
					}
					if (fetchIdToken)
					{
						GooglePlayGames.OurUtils.Logger.d("idt = " + id);
					}
					if (fetchAccessToken && !string.IsNullOrEmpty(access))
					{
						this.accessToken = access;
					}
					if (fetchIdToken && !string.IsNullOrEmpty(id))
					{
						this.idToken = id;
					}
					if (fetchEmail && !string.IsNullOrEmpty(email))
					{
						this.accountName = email;
					}
					doneCallback(true);
				});
			});
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00025754 File Offset: 0x00023954
		internal static void FetchToken(string scope, string rationale, bool fetchEmail, bool fetchAccessToken, bool fetchIdToken, Action<int, string, string, string> callback)
		{
			object[] args = new object[6];
			jvalue[] array = AndroidJNIHelper.CreateJNIArgArray(args);
			try
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.games.bridge.TokenFragment"))
				{
					using (AndroidJavaObject activity = AndroidTokenClient.GetActivity())
					{
						IntPtr staticMethodID = AndroidJNI.GetStaticMethodID(androidJavaClass.GetRawClass(), "fetchToken", "(Landroid/app/Activity;Ljava/lang/String;ZZZLjava/lang/String;)Lcom/google/android/gms/common/api/PendingResult;");
						array[0].l = activity.GetRawObject();
						array[1].l = AndroidJNI.NewStringUTF(rationale);
						array[2].z = fetchEmail;
						array[3].z = fetchAccessToken;
						array[4].z = fetchIdToken;
						array[5].l = AndroidJNI.NewStringUTF(scope);
						IntPtr ptr = AndroidJNI.CallStaticObjectMethod(androidJavaClass.GetRawClass(), staticMethodID, array);
						PendingResult<TokenResult> pendingResult = new PendingResult<TokenResult>(ptr);
						pendingResult.setResultCallback(new TokenResultCallback(callback));
					}
				}
			}
			catch (Exception ex)
			{
				GooglePlayGames.OurUtils.Logger.e("Exception launching token request: " + ex.Message);
				GooglePlayGames.OurUtils.Logger.e(ex.ToString());
			}
			finally
			{
				AndroidJNIHelper.DeleteJNIArgArray(args, array);
			}
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x000258DC File Offset: 0x00023ADC
		private string GetAccountName()
		{
			if (string.IsNullOrEmpty(this.accountName) && !this.fetchingEmail)
			{
				this.fetchingEmail = true;
				this.Fetch(this.idTokenScope, this.rationale, true, false, false, delegate(bool ok)
				{
					this.fetchingEmail = false;
				});
			}
			return this.accountName;
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00025934 File Offset: 0x00023B34
		public string GetEmail()
		{
			return this.GetAccountName();
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0002593C File Offset: 0x00023B3C
		public string GetAuthorizationCode(string serverClientID)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00025944 File Offset: 0x00023B44
		public string GetAccessToken()
		{
			if (string.IsNullOrEmpty(this.accessToken) && !this.fetchingAccessToken)
			{
				this.fetchingAccessToken = true;
				this.Fetch(this.idTokenScope, this.rationale, false, true, false, delegate(bool rc)
				{
					this.fetchingAccessToken = false;
				});
			}
			return this.accessToken;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002599C File Offset: 0x00023B9C
		public string GetIdToken(string serverClientID)
		{
			string a = "audience:server:client_id:" + serverClientID;
			if ((string.IsNullOrEmpty(this.idToken) || a != this.idTokenScope) && !this.fetchingIdToken)
			{
				this.fetchingIdToken = true;
				this.idTokenScope = a;
				this.Fetch(this.idTokenScope, this.rationale, false, false, true, delegate(bool ok)
				{
					this.fetchingIdToken = false;
				});
			}
			return this.idToken;
		}

		// Token: 0x040007D5 RID: 2005
		private const string TokenFragmentClass = "com.google.games.bridge.TokenFragment";

		// Token: 0x040007D6 RID: 2006
		private const string FetchTokenSignature = "(Landroid/app/Activity;Ljava/lang/String;ZZZLjava/lang/String;)Lcom/google/android/gms/common/api/PendingResult;";

		// Token: 0x040007D7 RID: 2007
		private const string FetchTokenMethod = "fetchToken";

		// Token: 0x040007D8 RID: 2008
		private bool fetchingEmail;

		// Token: 0x040007D9 RID: 2009
		private bool fetchingAccessToken;

		// Token: 0x040007DA RID: 2010
		private bool fetchingIdToken;

		// Token: 0x040007DB RID: 2011
		private string accountName;

		// Token: 0x040007DC RID: 2012
		private string accessToken;

		// Token: 0x040007DD RID: 2013
		private string idToken;

		// Token: 0x040007DE RID: 2014
		private string idTokenScope;

		// Token: 0x040007DF RID: 2015
		private string rationale;
	}
}
