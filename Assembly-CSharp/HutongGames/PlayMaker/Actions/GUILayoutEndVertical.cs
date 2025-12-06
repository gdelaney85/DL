using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B1 RID: 1713
	[Tooltip("Close a group started with BeginVertical.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutEndVertical : FsmStateAction
	{
		// Token: 0x06003682 RID: 13954 RVA: 0x000EC7EC File Offset: 0x000EA9EC
		public override void Reset()
		{
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x000EC7F0 File Offset: 0x000EA9F0
		public override void OnGUI()
		{
			GUILayout.EndVertical();
		}
	}
}
