using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SocialPoint.Attributes;

namespace SocialPoint.Social
{
	// Token: 0x0200056E RID: 1390
	public class FacebookAppRequest : FacebookRequest
	{
		// Token: 0x06002F98 RID: 12184 RVA: 0x000D4000 File Offset: 0x000D2200
		public FacebookAppRequest()
		{
			this.FrictionLess = false;
			this.To = new List<string>();
			this.Processed = new List<string>();
			this.ExcludeIds = null;
			this.Filters = null;
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x000D4040 File Offset: 0x000D2240
		public FacebookAppRequest(string message) : this()
		{
			this.Message = message;
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x000D409C File Offset: 0x000D229C
		// (set) Token: 0x06002F9C RID: 12188 RVA: 0x000D40A4 File Offset: 0x000D22A4
		public string RequestId { get; set; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06002F9D RID: 12189 RVA: 0x000D40B0 File Offset: 0x000D22B0
		// (set) Token: 0x06002F9E RID: 12190 RVA: 0x000D40B8 File Offset: 0x000D22B8
		public bool RequestCancelled { get; set; }

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06002F9F RID: 12191 RVA: 0x000D40C4 File Offset: 0x000D22C4
		// (set) Token: 0x06002FA0 RID: 12192 RVA: 0x000D40CC File Offset: 0x000D22CC
		public List<string> To { get; set; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x000D40D8 File Offset: 0x000D22D8
		// (set) Token: 0x06002FA2 RID: 12194 RVA: 0x000D40E0 File Offset: 0x000D22E0
		public List<string> Processed { get; set; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x000D40EC File Offset: 0x000D22EC
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x000D40F4 File Offset: 0x000D22F4
		public string Message { get; set; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x000D4100 File Offset: 0x000D2300
		// (set) Token: 0x06002FA6 RID: 12198 RVA: 0x000D4108 File Offset: 0x000D2308
		public string Title { get; set; }

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x000D4114 File Offset: 0x000D2314
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x000D411C File Offset: 0x000D231C
		public AttrDic ResultParams { get; set; }

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x000D4128 File Offset: 0x000D2328
		// (set) Token: 0x06002FAA RID: 12202 RVA: 0x000D4130 File Offset: 0x000D2330
		public bool FrictionLess { get; set; }

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x000D413C File Offset: 0x000D233C
		// (set) Token: 0x06002FAC RID: 12204 RVA: 0x000D4144 File Offset: 0x000D2344
		public string ActionType { get; private set; }

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x000D4150 File Offset: 0x000D2350
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x000D4158 File Offset: 0x000D2358
		public string ObjectId { get; private set; }

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x000D4164 File Offset: 0x000D2364
		// (set) Token: 0x06002FB0 RID: 12208 RVA: 0x000D416C File Offset: 0x000D236C
		public string[] ExcludeIds { get; set; }

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x000D4178 File Offset: 0x000D2378
		// (set) Token: 0x06002FB2 RID: 12210 RVA: 0x000D4180 File Offset: 0x000D2380
		public List<object> Filters { get; set; }

		// Token: 0x06002FB3 RID: 12211 RVA: 0x000D418C File Offset: 0x000D238C
		public void SetTo(string to)
		{
			this.To.Clear();
			this.To.AddRange(to.Split(FacebookAppRequest.ToSeparator.ToArray<char>()));
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x000D41C0 File Offset: 0x000D23C0
		public string GetTo()
		{
			return string.Join(FacebookAppRequest.ToSeparator, this.To.ToArray());
		}

		// Token: 0x170007A7 RID: 1959
		// (set) Token: 0x06002FB5 RID: 12213 RVA: 0x000D41D8 File Offset: 0x000D23D8
		public string ResultUrl
		{
			set
			{
				this.Result = new JsonAttrParser().ParseString(value).AsDic;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (set) Token: 0x06002FB6 RID: 12214 RVA: 0x000D41F0 File Offset: 0x000D23F0
		public byte[] ResultData
		{
			set
			{
				this.ResultUrl = Encoding.UTF8.GetString(value);
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (set) Token: 0x06002FB7 RID: 12215 RVA: 0x000D4204 File Offset: 0x000D2404
		public AttrDic Result
		{
			set
			{
				this.RequestCancelled = false;
				this.ResultParams = value;
				if (this.ResultParams.Get(FacebookAppRequest.RequestIdResultParam) != null)
				{
					this.RequestId = this.ResultParams.GetValue(FacebookAppRequest.RequestIdResultParam).ToString();
				}
				this.RequestCancelled = (this.ResultParams.GetValue(FacebookAppRequest.RequestCancelledParam).ToBool() || this.ResultParams.GetValue(FacebookAppRequest.RequestErrorMesageParam).ToLong() == (long)IFacebook.ErrorDialogButtonCancelled);
			}
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x000D4298 File Offset: 0x000D2498
		public void SetSendObject(string objectId)
		{
			this.ActionType = FacebookAppRequest.ActionTypeSend;
			this.ObjectId = objectId;
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x000D42AC File Offset: 0x000D24AC
		public void SetAskForObject(string objectId)
		{
			this.ActionType = FacebookAppRequest.ActionTypeAskFor;
			this.ObjectId = objectId;
		}

		// Token: 0x040021B3 RID: 8627
		private static readonly string RequestIdResultParam = "request";

		// Token: 0x040021B4 RID: 8628
		private static readonly string RequestCancelledParam = "cancelled";

		// Token: 0x040021B5 RID: 8629
		private static readonly string RequestErrorMesageParam = "error_code";

		// Token: 0x040021B6 RID: 8630
		private static readonly string ToSeparator = ",";

		// Token: 0x040021B7 RID: 8631
		private static readonly string ActionTypeSend = "send";

		// Token: 0x040021B8 RID: 8632
		private static readonly string ActionTypeAskFor = "askfor";
	}
}
