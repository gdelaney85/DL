using System;
using System.Collections.Generic;

namespace Facebook.Unity
{
	// Token: 0x0200006D RID: 109
	internal class CallbackManager
	{
		// Token: 0x0600049D RID: 1181 RVA: 0x0001C460 File Offset: 0x0001A660
		public string AddFacebookDelegate<T>(FacebookDelegate<T> callback) where T : IResult
		{
			if (callback == null)
			{
				return null;
			}
			this.nextAsyncId++;
			this.facebookDelegates.Add(this.nextAsyncId.ToString(), callback);
			return this.nextAsyncId.ToString();
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001C4A8 File Offset: 0x0001A6A8
		public void OnFacebookResponse(IInternalResult result)
		{
			if (result == null || result.CallbackId == null)
			{
				return;
			}
			object callback;
			if (this.facebookDelegates.TryGetValue(result.CallbackId, out callback))
			{
				CallbackManager.CallCallback(callback, result);
				this.facebookDelegates.Remove(result.CallbackId);
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001C4F8 File Offset: 0x0001A6F8
		private static void CallCallback(object callback, IResult result)
		{
			if (callback == null || result == null)
			{
				return;
			}
			if (CallbackManager.TryCallCallback<IAppRequestResult>(callback, result) || CallbackManager.TryCallCallback<IShareResult>(callback, result) || CallbackManager.TryCallCallback<IGroupCreateResult>(callback, result) || CallbackManager.TryCallCallback<IGroupJoinResult>(callback, result) || CallbackManager.TryCallCallback<IPayResult>(callback, result) || CallbackManager.TryCallCallback<IAppInviteResult>(callback, result) || CallbackManager.TryCallCallback<IAppLinkResult>(callback, result) || CallbackManager.TryCallCallback<ILoginResult>(callback, result) || CallbackManager.TryCallCallback<IAccessTokenRefreshResult>(callback, result))
			{
				return;
			}
			throw new NotSupportedException("Unexpected result type: " + callback.GetType().FullName);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001C59C File Offset: 0x0001A79C
		private static bool TryCallCallback<T>(object callback, IResult result) where T : IResult
		{
			FacebookDelegate<T> facebookDelegate = callback as FacebookDelegate<T>;
			if (facebookDelegate != null)
			{
				facebookDelegate((T)((object)result));
				return true;
			}
			return false;
		}

		// Token: 0x04000592 RID: 1426
		private IDictionary<string, object> facebookDelegates = new Dictionary<string, object>();

		// Token: 0x04000593 RID: 1427
		private int nextAsyncId;
	}
}
