using System;
using System.Collections.Generic;
using System.Text;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook.Unity.Editor.Dialogs
{
	// Token: 0x020000A5 RID: 165
	internal class MockShareDialog : EditorFacebookMockDialog
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0001FDD0 File Offset: 0x0001DFD0
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0001FDD8 File Offset: 0x0001DFD8
		public string SubTitle { private get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
		protected override string DialogTitle
		{
			get
			{
				return "Mock " + this.SubTitle + " Dialog";
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001FDFC File Offset: 0x0001DFFC
		protected override void DoGui()
		{
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001FE00 File Offset: 0x0001E000
		protected override void SendSuccessResult()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (FB.IsLoggedIn)
			{
				dictionary["postId"] = this.GenerateFakePostID();
			}
			else
			{
				dictionary["did_complete"] = true;
			}
			if (!string.IsNullOrEmpty(base.CallbackID))
			{
				dictionary["callback_id"] = base.CallbackID;
			}
			if (base.Callback != null)
			{
				base.Callback(Json.Serialize(dictionary));
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0001FE84 File Offset: 0x0001E084
		protected override void SendCancelResult()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["cancelled"] = "true";
			if (!string.IsNullOrEmpty(base.CallbackID))
			{
				dictionary["callback_id"] = base.CallbackID;
			}
			base.Callback(Json.Serialize(dictionary));
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001FEDC File Offset: 0x0001E0DC
		private string GenerateFakePostID()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AccessToken.CurrentAccessToken.UserId);
			stringBuilder.Append('_');
			for (int i = 0; i < 17; i++)
			{
				stringBuilder.Append(UnityEngine.Random.Range(0, 10));
			}
			return stringBuilder.ToString();
		}
	}
}
