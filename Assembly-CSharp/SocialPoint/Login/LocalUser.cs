using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Login
{
	// Token: 0x0200051A RID: 1306
	public class LocalUser : User
	{
		// Token: 0x06002BB0 RID: 11184 RVA: 0x000C792C File Offset: 0x000C5B2C
		public LocalUser()
		{
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000C7934 File Offset: 0x000C5B34
		public LocalUser(ulong userId, List<UserMapping> links, Attr data) : base(userId, links, null)
		{
			AttrDic asDic = data.AsDic;
			this.SessionId = asDic.GetValue("session_id").ToString();
			this.IsNewUser = asDic.GetValue("is_ngu").ToBool();
			this.setGDPRDataDic(asDic);
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000C7984 File Offset: 0x000C5B84
		public LocalUser(LocalUser other) : base(other)
		{
			this.SessionId = other.SessionId;
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06002BB3 RID: 11187 RVA: 0x000C799C File Offset: 0x000C5B9C
		// (set) Token: 0x06002BB4 RID: 11188 RVA: 0x000C79A4 File Offset: 0x000C5BA4
		public string SessionId { get; set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06002BB5 RID: 11189 RVA: 0x000C79B0 File Offset: 0x000C5BB0
		// (set) Token: 0x06002BB6 RID: 11190 RVA: 0x000C79B8 File Offset: 0x000C5BB8
		public bool IsNewUser { get; private set; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06002BB7 RID: 11191 RVA: 0x000C79C4 File Offset: 0x000C5BC4
		// (set) Token: 0x06002BB8 RID: 11192 RVA: 0x000C79CC File Offset: 0x000C5BCC
		public bool IsAnonymous { get; set; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x000C79D8 File Offset: 0x000C5BD8
		// (set) Token: 0x06002BBA RID: 11194 RVA: 0x000C79E0 File Offset: 0x000C5BE0
		public bool IsFacebookEnabled { get; set; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x000C79EC File Offset: 0x000C5BEC
		// (set) Token: 0x06002BBC RID: 11196 RVA: 0x000C79F4 File Offset: 0x000C5BF4
		public bool IsVideoAdsAnonymous { get; set; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000C7A00 File Offset: 0x000C5C00
		// (set) Token: 0x06002BBE RID: 11198 RVA: 0x000C7A08 File Offset: 0x000C5C08
		public string AttributionAnonymizeData { get; set; }

		// Token: 0x06002BBF RID: 11199 RVA: 0x000C7A14 File Offset: 0x000C5C14
		public void setGDPRDataDic(AttrDic dict)
		{
			this.IsAnonymous = dict.GetValue("is_anonymous").ToBool();
			this.IsFacebookEnabled = !this.IsAnonymous;
			if (dict.ContainsKey("enable_facebook"))
			{
				this.IsFacebookEnabled = dict.GetValue("enable_facebook").ToBool();
			}
			this.IsVideoAdsAnonymous = this.IsAnonymous;
			if (dict.ContainsKey("videoads_gdpr_consent"))
			{
				this.IsVideoAdsAnonymous = dict.GetValue("videoads_gdpr_consent").ToBool();
			}
			this.AttributionAnonymizeData = ((!this.IsAnonymous) ? "never" : "before_install");
			if (dict.ContainsKey("attribution_anonymize_data"))
			{
				this.AttributionAnonymizeData = dict.GetValue("attribution_anonymize_data").ToString();
			}
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000C7AE4 File Offset: 0x000C5CE4
		public override string ToString()
		{
			return string.Format("{0} // [LocalUser: SessionId={1}]", base.ToString(), this.SessionId);
		}

		// Token: 0x04001EE2 RID: 7906
		private const string kAttrKeySessionId = "session_id";

		// Token: 0x04001EE3 RID: 7907
		private const string kAttrKeyIsNewUser = "is_ngu";

		// Token: 0x04001EE4 RID: 7908
		private const string kAttrKeyIsAnonymous = "is_anonymous";

		// Token: 0x04001EE5 RID: 7909
		private const string kAttrKeyEnableFacebook = "enable_facebook";

		// Token: 0x04001EE6 RID: 7910
		private const string kAttrKeyVideoAdsGDPRConsent = "videoads_gdpr_consent";

		// Token: 0x04001EE7 RID: 7911
		private const string kAttrKeyAttributionAnonymizeData = "attribution_anonymize_data";
	}
}
