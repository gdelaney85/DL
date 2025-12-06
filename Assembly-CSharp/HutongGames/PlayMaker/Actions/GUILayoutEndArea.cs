using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006AD RID: 1709
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Close a GUILayout group started with BeginArea.")]
	public class GUILayoutEndArea : FsmStateAction
	{
		// Token: 0x06003677 RID: 13943 RVA: 0x000EC78C File Offset: 0x000EA98C
		public override void Reset()
		{
		}

		// Token: 0x06003678 RID: 13944 RVA: 0x000EC790 File Offset: 0x000EA990
		public override void OnGUI()
		{
			GUILayout.EndArea();
		}
	}
}
