using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000068 RID: 104
	internal sealed class MainMenu : MenuBase
	{
		// Token: 0x06000484 RID: 1156 RVA: 0x0001BE60 File Offset: 0x0001A060
		protected override bool ShowBackButton()
		{
			return false;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001BE64 File Offset: 0x0001A064
		protected override void GetGui()
		{
			bool enabled = GUI.enabled;
			if (base.Button("FB.Init"))
			{
				FB.Init(new InitDelegate(this.OnInitComplete), new HideUnityDelegate(this.OnHideUnity), null);
				base.Status = "FB.Init() called with " + FB.AppId;
			}
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUI.enabled = (enabled && FB.IsInitialized);
			if (base.Button("Login"))
			{
				this.CallFBLogin();
				base.Status = "Login called";
			}
			GUI.enabled = FB.IsLoggedIn;
			if (base.Button("Get publish_actions"))
			{
				this.CallFBLoginForPublish();
				base.Status = "Login (for publish_actions) called";
			}
			if (base.Button("Logout"))
			{
				this.CallFBLogout();
				base.Status = "Logout called";
			}
			GUILayout.Label(GUIContent.none, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MarginFix)
			});
			GUILayout.EndHorizontal();
			GUI.enabled = (enabled && FB.IsInitialized);
			if (base.Button("Share Dialog"))
			{
				base.SwitchMenu(typeof(DialogShare));
			}
			bool enabled2 = GUI.enabled;
			GUI.enabled = (enabled && AccessToken.CurrentAccessToken != null && AccessToken.CurrentAccessToken.Permissions.Contains("publish_actions"));
			if (base.Button("Game Groups"))
			{
				base.SwitchMenu(typeof(GameGroups));
			}
			GUI.enabled = enabled2;
			if (base.Button("App Requests"))
			{
				base.SwitchMenu(typeof(AppRequests));
			}
			if (base.Button("Graph Request"))
			{
				base.SwitchMenu(typeof(GraphRequest));
			}
			if (Constants.IsWeb && base.Button("Pay"))
			{
				base.SwitchMenu(typeof(Pay));
			}
			if (base.Button("App Events"))
			{
				base.SwitchMenu(typeof(AppEvents));
			}
			if (base.Button("App Links"))
			{
				base.SwitchMenu(typeof(AppLinks));
			}
			if (Constants.IsMobile && base.Button("App Invites"))
			{
				base.SwitchMenu(typeof(AppInvites));
			}
			if (Constants.IsMobile && base.Button("Access Token"))
			{
				base.SwitchMenu(typeof(AccessTokenMenu));
			}
			GUI.enabled = enabled;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		private void CallFBLogin()
		{
			FB.LogInWithReadPermissions(new List<string>
			{
				"public_profile",
				"email",
				"user_friends"
			}, new FacebookDelegate<ILoginResult>(base.HandleResult));
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001C140 File Offset: 0x0001A340
		private void CallFBLoginForPublish()
		{
			FB.LogInWithPublishPermissions(new List<string>
			{
				"publish_actions"
			}, new FacebookDelegate<ILoginResult>(base.HandleResult));
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001C170 File Offset: 0x0001A370
		private void CallFBLogout()
		{
			FB.LogOut();
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001C178 File Offset: 0x0001A378
		private void OnInitComplete()
		{
			base.Status = "Success - Check log for details";
			base.LastResponse = "Success Response: OnInitComplete Called\n";
			string log = string.Format("OnInitCompleteCalled IsLoggedIn='{0}' IsInitialized='{1}'", FB.IsLoggedIn, FB.IsInitialized);
			LogView.AddLog(log);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001C1C0 File Offset: 0x0001A3C0
		private void OnHideUnity(bool isGameShown)
		{
			base.Status = "Success - Check log for details";
			base.LastResponse = string.Format("Success Response: OnHideUnity Called {0}\n", isGameShown);
			LogView.AddLog("Is game shown: " + isGameShown);
		}
	}
}
