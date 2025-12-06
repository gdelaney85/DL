using System;
using System.Linq;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x0200005F RID: 95
	internal abstract class MenuBase : ConsoleBase
	{
		// Token: 0x0600045E RID: 1118
		protected abstract void GetGui();

		// Token: 0x0600045F RID: 1119 RVA: 0x0001AC14 File Offset: 0x00018E14
		protected virtual bool ShowDialogModeSelector()
		{
			return false;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001AC18 File Offset: 0x00018E18
		protected virtual bool ShowBackButton()
		{
			return true;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001AC1C File Offset: 0x00018E1C
		protected void HandleResult(IResult result)
		{
			if (result == null)
			{
				base.LastResponse = "Null Response\n";
				LogView.AddLog(base.LastResponse);
				return;
			}
			base.LastResponseTexture = null;
			if (!string.IsNullOrEmpty(result.Error))
			{
				base.Status = "Error - Check log for details";
				base.LastResponse = "Error Response:\n" + result.Error;
				LogView.AddLog(result.Error);
			}
			else if (result.Cancelled)
			{
				base.Status = "Cancelled - Check log for details";
				base.LastResponse = "Cancelled Response:\n" + result.RawResult;
				LogView.AddLog(result.RawResult);
			}
			else if (!string.IsNullOrEmpty(result.RawResult))
			{
				base.Status = "Success - Check log for details";
				base.LastResponse = "Success Response:\n" + result.RawResult;
				LogView.AddLog(result.RawResult);
			}
			else
			{
				base.LastResponse = "Empty Response\n";
				LogView.AddLog(base.LastResponse);
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001AD24 File Offset: 0x00018F24
		protected void OnGUI()
		{
			if (base.IsHorizontalLayout())
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.BeginVertical(new GUILayoutOption[0]);
			}
			GUILayout.Label(base.GetType().Name, base.LabelStyle, new GUILayoutOption[0]);
			this.AddStatus();
			if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
			{
				Vector2 scrollPosition = base.ScrollPosition;
				scrollPosition.y += Input.GetTouch(0).deltaPosition.y;
				base.ScrollPosition = scrollPosition;
			}
			base.ScrollPosition = GUILayout.BeginScrollView(base.ScrollPosition, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MainWindowFullWidth)
			});
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (this.ShowBackButton())
			{
				this.AddBackButton();
			}
			this.AddLogButton();
			if (this.ShowBackButton())
			{
				GUILayout.Label(GUIContent.none, new GUILayoutOption[]
				{
					GUILayout.MinWidth((float)ConsoleBase.MarginFix)
				});
			}
			GUILayout.EndHorizontal();
			if (this.ShowDialogModeSelector())
			{
				this.AddDialogModeButtons();
			}
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			this.GetGui();
			GUILayout.Space(10f);
			GUILayout.EndVertical();
			GUILayout.EndScrollView();
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001AE70 File Offset: 0x00019070
		private void AddStatus()
		{
			GUILayout.Space(5f);
			GUILayout.Box("Status: " + base.Status, base.TextStyle, new GUILayoutOption[]
			{
				GUILayout.MinWidth((float)ConsoleBase.MainWindowWidth)
			});
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001AEB8 File Offset: 0x000190B8
		private void AddBackButton()
		{
			GUI.enabled = ConsoleBase.MenuStack.Any<string>();
			if (base.Button("Back"))
			{
				base.GoBack();
			}
			GUI.enabled = true;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001AEF0 File Offset: 0x000190F0
		private void AddLogButton()
		{
			if (base.Button("Log"))
			{
				base.SwitchMenu(typeof(LogView));
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001AF20 File Offset: 0x00019120
		private void AddDialogModeButtons()
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			foreach (object obj in Enum.GetValues(typeof(ShareDialogMode)))
			{
				this.AddDialogModeButton((ShareDialogMode)((int)obj));
			}
			GUILayout.EndHorizontal();
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001AFA8 File Offset: 0x000191A8
		private void AddDialogModeButton(ShareDialogMode mode)
		{
			bool enabled = GUI.enabled;
			GUI.enabled = (enabled && mode != MenuBase.shareDialogMode);
			if (base.Button(mode.ToString()))
			{
				MenuBase.shareDialogMode = mode;
				FB.Mobile.ShareDialogMode = mode;
			}
			GUI.enabled = enabled;
		}

		// Token: 0x04000556 RID: 1366
		private static ShareDialogMode shareDialogMode;
	}
}
