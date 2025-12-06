using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Social
{
	// Token: 0x02000570 RID: 1392
	public class FacebookWallPost : FacebookRequest
	{
		// Token: 0x06002FBF RID: 12223 RVA: 0x000D42F8 File Offset: 0x000D24F8
		public FacebookWallPost(string name = "", string message = "")
		{
			this.Actions = new List<FacebookWallPostAction>();
			this.Name = name;
			this.Message = message;
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002FC0 RID: 12224 RVA: 0x000D4324 File Offset: 0x000D2524
		// (set) Token: 0x06002FC1 RID: 12225 RVA: 0x000D432C File Offset: 0x000D252C
		public string To { get; set; }

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x000D4338 File Offset: 0x000D2538
		// (set) Token: 0x06002FC3 RID: 12227 RVA: 0x000D4340 File Offset: 0x000D2540
		public Uri Picture { get; set; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x000D434C File Offset: 0x000D254C
		// (set) Token: 0x06002FC5 RID: 12229 RVA: 0x000D4354 File Offset: 0x000D2554
		public Uri Link { get; set; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x000D4360 File Offset: 0x000D2560
		// (set) Token: 0x06002FC7 RID: 12231 RVA: 0x000D4368 File Offset: 0x000D2568
		public string Name { get; set; }

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x000D4374 File Offset: 0x000D2574
		// (set) Token: 0x06002FC9 RID: 12233 RVA: 0x000D437C File Offset: 0x000D257C
		public string Caption { get; set; }

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002FCA RID: 12234 RVA: 0x000D4388 File Offset: 0x000D2588
		// (set) Token: 0x06002FCB RID: 12235 RVA: 0x000D4390 File Offset: 0x000D2590
		public string Message { get; set; }

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002FCC RID: 12236 RVA: 0x000D439C File Offset: 0x000D259C
		// (set) Token: 0x06002FCD RID: 12237 RVA: 0x000D43A4 File Offset: 0x000D25A4
		public string Description { get; set; }

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002FCE RID: 12238 RVA: 0x000D43B0 File Offset: 0x000D25B0
		// (set) Token: 0x06002FCF RID: 12239 RVA: 0x000D43B8 File Offset: 0x000D25B8
		public string PostId { get; set; }

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06002FD0 RID: 12240 RVA: 0x000D43C4 File Offset: 0x000D25C4
		// (set) Token: 0x06002FD1 RID: 12241 RVA: 0x000D43CC File Offset: 0x000D25CC
		public List<FacebookWallPostAction> Actions { get; private set; }

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000D43D8 File Offset: 0x000D25D8
		public void AddAction(string name, string link)
		{
			this.Actions.Add(new FacebookWallPostAction(name, link));
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x000D43EC File Offset: 0x000D25EC
		public string GetActionsJson()
		{
			if (this.Actions.Count == 0)
			{
				return string.Empty;
			}
			AttrList attrList = new AttrList(null);
			for (int i = 0; i < this.Actions.Count; i++)
			{
				FacebookWallPostAction facebookWallPostAction = this.Actions[i];
				AttrDic attrDic = new AttrDic(null);
				attrDic.Set("name", new AttrString(facebookWallPostAction.Name));
				attrDic.Set("link", new AttrString(facebookWallPostAction.Link));
				attrList.Add(attrDic);
			}
			return attrList.ToString();
		}
	}
}
