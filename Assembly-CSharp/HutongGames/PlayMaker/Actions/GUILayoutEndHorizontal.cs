using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006AF RID: 1711
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Close a group started with BeginHorizontal.")]
	public class GUILayoutEndHorizontal : FsmStateAction
	{
		// Token: 0x0600367D RID: 13949 RVA: 0x000EC7C8 File Offset: 0x000EA9C8
		public override void Reset()
		{
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x000EC7CC File Offset: 0x000EA9CC
		public override void OnGUI()
		{
			GUILayout.EndHorizontal();
		}
	}
}
