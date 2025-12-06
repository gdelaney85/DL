using System;
using System.Collections.Generic;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000066 RID: 102
	internal class GameGroups : MenuBase
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x0001B9E8 File Offset: 0x00019BE8
		protected override void GetGui()
		{
			if (base.Button("Game Group Create - Closed"))
			{
				FB.GameGroupCreate("Test game group", "Test description", "CLOSED", new FacebookDelegate<IGroupCreateResult>(base.HandleResult));
			}
			if (base.Button("Game Group Create - Open"))
			{
				FB.GameGroupCreate("Test game group", "Test description", "OPEN", new FacebookDelegate<IGroupCreateResult>(base.HandleResult));
			}
			base.LabelAndTextField("Group Name", ref this.gamerGroupName);
			base.LabelAndTextField("Group Description", ref this.gamerGroupDesc);
			base.LabelAndTextField("Group Privacy", ref this.gamerGroupPrivacy);
			if (base.Button("Call Create Group Dialog"))
			{
				this.CallCreateGroupDialog();
			}
			base.LabelAndTextField("Group To Join", ref this.gamerGroupCurrentGroup);
			bool enabled = GUI.enabled;
			GUI.enabled = (enabled && !string.IsNullOrEmpty(this.gamerGroupCurrentGroup));
			if (base.Button("Call Join Group Dialog"))
			{
				this.CallJoinGroupDialog();
			}
			GUI.enabled = (enabled && FB.IsLoggedIn);
			if (base.Button("Get All App Managed Groups"))
			{
				this.CallFbGetAllOwnedGroups();
			}
			if (base.Button("Get Gamer Groups Logged in User Belongs to"))
			{
				this.CallFbGetUserGroups();
			}
			if (base.Button("Make Group Post As User"))
			{
				this.CallFbPostToGamerGroup();
			}
			GUI.enabled = enabled;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001BB44 File Offset: 0x00019D44
		private void GroupCreateCB(IGroupCreateResult result)
		{
			base.HandleResult(result);
			if (result.GroupId != null)
			{
				this.gamerGroupCurrentGroup = result.GroupId;
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001BB64 File Offset: 0x00019D64
		private void GetAllGroupsCB(IGraphResult result)
		{
			if (!string.IsNullOrEmpty(result.RawResult))
			{
				base.LastResponse = result.RawResult;
				IDictionary<string, object> resultDictionary = result.ResultDictionary;
				if (resultDictionary.ContainsKey("data"))
				{
					List<object> list = (List<object>)resultDictionary["data"];
					if (list.Count > 0)
					{
						Dictionary<string, object> dictionary = (Dictionary<string, object>)list[0];
						this.gamerGroupCurrentGroup = (string)dictionary["id"];
					}
				}
			}
			if (!string.IsNullOrEmpty(result.Error))
			{
				base.LastResponse = result.Error;
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001BC00 File Offset: 0x00019E00
		private void CallFbGetAllOwnedGroups()
		{
			FB.API(FB.AppId + "/groups", HttpMethod.GET, new FacebookDelegate<IGraphResult>(this.GetAllGroupsCB), null);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001BC30 File Offset: 0x00019E30
		private void CallFbGetUserGroups()
		{
			FB.API("/me/groups?parent=" + FB.AppId, HttpMethod.GET, new FacebookDelegate<IGraphResult>(base.HandleResult), null);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001BC60 File Offset: 0x00019E60
		private void CallCreateGroupDialog()
		{
			FB.GameGroupCreate(this.gamerGroupName, this.gamerGroupDesc, this.gamerGroupPrivacy, new FacebookDelegate<IGroupCreateResult>(this.GroupCreateCB));
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001BC88 File Offset: 0x00019E88
		private void CallJoinGroupDialog()
		{
			FB.GameGroupJoin(this.gamerGroupCurrentGroup, new FacebookDelegate<IGroupJoinResult>(base.HandleResult));
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001BCA4 File Offset: 0x00019EA4
		private void CallFbPostToGamerGroup()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["message"] = "herp derp a post";
			FB.API(this.gamerGroupCurrentGroup + "/feed", HttpMethod.POST, new FacebookDelegate<IGraphResult>(base.HandleResult), dictionary);
		}

		// Token: 0x0400056C RID: 1388
		private string gamerGroupName = "Test group";

		// Token: 0x0400056D RID: 1389
		private string gamerGroupDesc = "Test group for testing.";

		// Token: 0x0400056E RID: 1390
		private string gamerGroupPrivacy = "closed";

		// Token: 0x0400056F RID: 1391
		private string gamerGroupCurrentGroup = string.Empty;
	}
}
