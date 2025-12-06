using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x0200005E RID: 94
	internal class LogView : ConsoleBase
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x0001AAE8 File Offset: 0x00018CE8
		public static void AddLog(string log)
		{
			LogView.events.Insert(0, string.Format("{0}\n{1}\n", DateTime.Now.ToString(LogView.datePatt), log));
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001AB20 File Offset: 0x00018D20
		protected void OnGUI()
		{
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			if (base.Button("Back"))
			{
				base.GoBack();
			}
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
			GUILayout.TextArea(string.Join("\n", LogView.events.ToArray<string>()), base.TextStyle, new GUILayoutOption[]
			{
				GUILayout.ExpandHeight(true),
				GUILayout.MaxWidth((float)ConsoleBase.MainWindowWidth)
			});
			GUILayout.EndScrollView();
			GUILayout.EndVertical();
		}

		// Token: 0x04000554 RID: 1364
		private static string datePatt = "M/d/yyyy hh:mm:ss tt";

		// Token: 0x04000555 RID: 1365
		private static IList<string> events = new List<string>();
	}
}
