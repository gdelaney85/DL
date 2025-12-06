using System;
using System.Collections.Generic;
using Facebook.MiniJSON;

namespace Facebook.Unity
{
	// Token: 0x020000BB RID: 187
	internal abstract class ResultBase : IInternalResult, IResult
	{
		// Token: 0x060006D3 RID: 1747 RVA: 0x000203B4 File Offset: 0x0001E5B4
		internal ResultBase(string result)
		{
			string error = null;
			bool cancelled = false;
			string callbackId = null;
			if (!string.IsNullOrEmpty(result))
			{
				Dictionary<string, object> dictionary = Json.Deserialize(result) as Dictionary<string, object>;
				if (dictionary != null)
				{
					this.ResultDictionary = dictionary;
					error = ResultBase.GetErrorValue(dictionary);
					cancelled = ResultBase.GetCancelledValue(dictionary);
					callbackId = ResultBase.GetCallbackId(dictionary);
				}
			}
			this.Init(result, error, cancelled, callbackId);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00020410 File Offset: 0x0001E610
		internal ResultBase(string result, string error, bool cancelled)
		{
			this.Init(result, error, cancelled, null);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00020424 File Offset: 0x0001E624
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x0002042C File Offset: 0x0001E62C
		public virtual string Error { get; protected set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00020438 File Offset: 0x0001E638
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00020440 File Offset: 0x0001E640
		public virtual IDictionary<string, object> ResultDictionary { get; protected set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0002044C File Offset: 0x0001E64C
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x00020454 File Offset: 0x0001E654
		public virtual string RawResult { get; protected set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00020460 File Offset: 0x0001E660
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x00020468 File Offset: 0x0001E668
		public virtual bool Cancelled { get; protected set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00020474 File Offset: 0x0001E674
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x0002047C File Offset: 0x0001E67C
		public virtual string CallbackId { get; protected set; }

		// Token: 0x060006DF RID: 1759 RVA: 0x00020488 File Offset: 0x0001E688
		public override string ToString()
		{
			return string.Format("[BaseResult: Error={0}, Result={1}, RawResult={2}, Cancelled={3}]", new object[]
			{
				this.Error,
				this.ResultDictionary,
				this.RawResult,
				this.Cancelled
			});
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000204D0 File Offset: 0x0001E6D0
		protected void Init(string result, string error, bool cancelled, string callbackId)
		{
			this.RawResult = result;
			this.Cancelled = cancelled;
			this.Error = error;
			this.CallbackId = callbackId;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x000204FC File Offset: 0x0001E6FC
		private static string GetErrorValue(IDictionary<string, object> result)
		{
			if (result == null)
			{
				return null;
			}
			string result2;
			if (result.TryGetValue("error", out result2))
			{
				return result2;
			}
			return null;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00020528 File Offset: 0x0001E728
		private static bool GetCancelledValue(IDictionary<string, object> result)
		{
			if (result == null)
			{
				return false;
			}
			object obj;
			if (result.TryGetValue("cancelled", out obj))
			{
				bool? flag = obj as bool?;
				if (flag != null)
				{
					return flag != null && flag.Value;
				}
				string text = obj as string;
				if (text != null)
				{
					return Convert.ToBoolean(text);
				}
				int? num = obj as int?;
				if (num != null)
				{
					return num != null && num.Value != 0;
				}
			}
			return false;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000205C8 File Offset: 0x0001E7C8
		private static string GetCallbackId(IDictionary<string, object> result)
		{
			if (result == null)
			{
				return null;
			}
			string result2;
			if (result.TryGetValue("callback_id", out result2))
			{
				return result2;
			}
			return null;
		}
	}
}
