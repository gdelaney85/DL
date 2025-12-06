using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B0 RID: 1712
	[Tooltip("Close a group started with GUILayout Begin ScrollView.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutEndScrollView : FsmStateAction
	{
		// Token: 0x06003680 RID: 13952 RVA: 0x000EC7DC File Offset: 0x000EA9DC
		public override void OnGUI()
		{
			GUILayout.EndScrollView();
		}
	}
}
