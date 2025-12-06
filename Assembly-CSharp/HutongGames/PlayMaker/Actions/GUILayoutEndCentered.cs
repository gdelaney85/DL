using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006AE RID: 1710
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("End a centered GUILayout block started with GUILayoutBeginCentered.")]
	public class GUILayoutEndCentered : FsmStateAction
	{
		// Token: 0x0600367A RID: 13946 RVA: 0x000EC7A0 File Offset: 0x000EA9A0
		public override void Reset()
		{
		}

		// Token: 0x0600367B RID: 13947 RVA: 0x000EC7A4 File Offset: 0x000EA9A4
		public override void OnGUI()
		{
			GUILayout.EndVertical();
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.EndVertical();
		}
	}
}
