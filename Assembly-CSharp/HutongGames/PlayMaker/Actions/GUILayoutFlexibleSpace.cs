using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006B2 RID: 1714
	[Tooltip("Inserts a flexible space element.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutFlexibleSpace : FsmStateAction
	{
		// Token: 0x06003685 RID: 13957 RVA: 0x000EC800 File Offset: 0x000EAA00
		public override void Reset()
		{
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x000EC804 File Offset: 0x000EAA04
		public override void OnGUI()
		{
			GUILayout.FlexibleSpace();
		}
	}
}
