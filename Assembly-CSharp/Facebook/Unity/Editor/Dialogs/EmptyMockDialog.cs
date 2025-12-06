using System;
using System.Collections.Generic;
using Facebook.MiniJSON;

namespace Facebook.Unity.Editor.Dialogs
{
	// Token: 0x020000A3 RID: 163
	internal class EmptyMockDialog : EditorFacebookMockDialog
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0001FBC4 File Offset: 0x0001DDC4
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0001FBCC File Offset: 0x0001DDCC
		public string EmptyDialogTitle { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x0001FBD8 File Offset: 0x0001DDD8
		protected override string DialogTitle
		{
			get
			{
				return this.EmptyDialogTitle;
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001FBE0 File Offset: 0x0001DDE0
		protected override void DoGui()
		{
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001FBE4 File Offset: 0x0001DDE4
		protected override void SendSuccessResult()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["did_complete"] = true;
			if (!string.IsNullOrEmpty(base.CallbackID))
			{
				dictionary["callback_id"] = base.CallbackID;
			}
			if (base.Callback != null)
			{
				base.Callback(Json.Serialize(dictionary));
			}
		}
	}
}
