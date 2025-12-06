using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook.Unity.Editor.Dialogs
{
	// Token: 0x020000A4 RID: 164
	internal class MockLoginDialog : EditorFacebookMockDialog
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0001FC5C File Offset: 0x0001DE5C
		protected override string DialogTitle
		{
			get
			{
				return "Mock Login Dialog";
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001FC64 File Offset: 0x0001DE64
		protected override void DoGui()
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.Label("User Access Token:", new GUILayoutOption[0]);
			this.accessToken = GUILayout.TextField(this.accessToken, GUI.skin.textArea, new GUILayoutOption[]
			{
				GUILayout.MinWidth(400f)
			});
			GUILayout.EndHorizontal();
			GUILayout.Space(10f);
			if (GUILayout.Button("Find Access Token", new GUILayoutOption[0]))
			{
				Application.OpenURL(string.Format("https://developers.facebook.com/tools/accesstoken/?app_id={0}", FB.AppId));
			}
			GUILayout.Space(20f);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001FCFC File Offset: 0x0001DEFC
		protected override void SendSuccessResult()
		{
			if (string.IsNullOrEmpty(this.accessToken))
			{
				this.SendErrorResult("Empty Access token string");
				return;
			}
			FB.API("/me?fields=id&access_token=" + this.accessToken, HttpMethod.GET, delegate(IGraphResult graphResult)
			{
				if (!string.IsNullOrEmpty(graphResult.Error))
				{
					this.SendErrorResult("Graph API error: " + graphResult.Error);
					return;
				}
				string facebookID = graphResult.ResultDictionary["id"] as string;
				FB.API("/me/permissions?access_token=" + this.accessToken, HttpMethod.GET, delegate(IGraphResult permResult)
				{
					if (!string.IsNullOrEmpty(permResult.Error))
					{
						this.SendErrorResult("Graph API error: " + permResult.Error);
						return;
					}
					List<string> list = new List<string>();
					List<string> list2 = new List<string>();
					List<object> list3 = permResult.ResultDictionary["data"] as List<object>;
					foreach (object obj in list3)
					{
						Dictionary<string, object> dictionary = (Dictionary<string, object>)obj;
						if (dictionary["status"] as string == "granted")
						{
							list.Add(dictionary["permission"] as string);
						}
						else
						{
							list2.Add(dictionary["permission"] as string);
						}
					}
					AccessToken accessToken = new AccessToken(this.accessToken, facebookID, DateTime.Now.AddDays(60.0), list, new DateTime?(DateTime.Now));
					IDictionary<string, object> dictionary2 = (IDictionary<string, object>)Json.Deserialize(accessToken.ToJson());
					dictionary2.Add("granted_permissions", list);
					dictionary2.Add("declined_permissions", list2);
					if (!string.IsNullOrEmpty(this.CallbackID))
					{
						dictionary2["callback_id"] = this.CallbackID;
					}
					if (this.Callback != null)
					{
						this.Callback(Json.Serialize(dictionary2));
					}
				}, null);
			}, null);
		}

		// Token: 0x04000608 RID: 1544
		private string accessToken = string.Empty;
	}
}
