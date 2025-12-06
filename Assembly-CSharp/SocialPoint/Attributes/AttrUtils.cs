using System;
using SocialPoint.Base;

namespace SocialPoint.Attributes
{
	// Token: 0x02000480 RID: 1152
	public static class AttrUtils
	{
		// Token: 0x06002606 RID: 9734 RVA: 0x000B2DB0 File Offset: 0x000B0FB0
		public static Error GetError(Attr data)
		{
			if (data == null)
			{
				return null;
			}
			AttrDic asDic = data.AsDic;
			if (!asDic.ContainsKey("error"))
			{
				return null;
			}
			AttrDic asDic2 = asDic.Get("error").AsDic;
			Error error = new Error();
			if (asDic2.ContainsKey("message"))
			{
				error.Msg = asDic2.GetValue("message").ToString();
			}
			if (asDic2.ContainsKey("code"))
			{
				error.Code = asDic2.GetValue("code").ToInt();
			}
			if (asDic2.ContainsKey("client_message"))
			{
				error.ClientMsg = asDic2.GetValue("client_message").ToString();
			}
			if (asDic2.ContainsKey("client_localize"))
			{
				error.ClientLocalize = asDic2.GetValue("client_localize").ToString();
			}
			return error;
		}

		// Token: 0x04001B8A RID: 7050
		private const string ErrorKey = "error";

		// Token: 0x04001B8B RID: 7051
		private const string ErrorCodeKey = "code";

		// Token: 0x04001B8C RID: 7052
		private const string ErrorMessageKey = "message";

		// Token: 0x04001B8D RID: 7053
		private const string ErrorClientMessageKey = "client_message";

		// Token: 0x04001B8E RID: 7054
		private const string ErrorClientLocalizeKey = "client_localize";
	}
}
