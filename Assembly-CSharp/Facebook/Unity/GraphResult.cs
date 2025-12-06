using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook.Unity
{
	// Token: 0x020000AA RID: 170
	internal class GraphResult : ResultBase, IGraphResult, IResult
	{
		// Token: 0x060006B3 RID: 1715 RVA: 0x000201A8 File Offset: 0x0001E3A8
		internal GraphResult(WWW result) : base(result.text, result.error, false)
		{
			this.Init(this.RawResult);
			if (result.error == null)
			{
				this.Texture = result.texture;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x000201EC File Offset: 0x0001E3EC
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x000201F4 File Offset: 0x0001E3F4
		public IList<object> ResultList { get; private set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00020200 File Offset: 0x0001E400
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00020208 File Offset: 0x0001E408
		public Texture2D Texture { get; private set; }

		// Token: 0x060006B8 RID: 1720 RVA: 0x00020214 File Offset: 0x0001E414
		private void Init(string rawResult)
		{
			if (string.IsNullOrEmpty(rawResult))
			{
				return;
			}
			object obj = Json.Deserialize(this.RawResult);
			IDictionary<string, object> dictionary = obj as IDictionary<string, object>;
			if (dictionary != null)
			{
				this.ResultDictionary = dictionary;
				return;
			}
			IList<object> list = obj as IList<object>;
			if (list != null)
			{
				this.ResultList = list;
				return;
			}
		}
	}
}
