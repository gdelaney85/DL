using System;
using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	// Token: 0x0200051B RID: 1307
	public class LoginUpgradeData
	{
		// Token: 0x06002BC1 RID: 11201 RVA: 0x000C7AFC File Offset: 0x000C5CFC
		public LoginUpgradeData(UpgradeType type, Attr data = null)
		{
			this.Type = type;
			if (data != null && data.AttrType == AttrType.DICTIONARY)
			{
				AttrDic asDic = data.AsDic;
				this.Message = asDic.Get("message").AsValue.ToString();
				this.Version = asDic.GetValue("version").AsValue.ToString();
			}
		}

		// Token: 0x04001EEE RID: 7918
		private const string AttrKeyUpgradeMessage = "message";

		// Token: 0x04001EEF RID: 7919
		private const string AttrKeyUpgradeVersion = "version";

		// Token: 0x04001EF0 RID: 7920
		public UpgradeType Type;

		// Token: 0x04001EF1 RID: 7921
		public string Message;

		// Token: 0x04001EF2 RID: 7922
		public string Version;
	}
}
