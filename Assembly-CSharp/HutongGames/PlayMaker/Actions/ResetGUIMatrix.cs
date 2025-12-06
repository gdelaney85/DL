using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C1 RID: 1985
	[Tooltip("Resets the GUI matrix. Useful if you've rotated or scaled the GUI and now want to reset it.")]
	[ActionCategory(ActionCategory.GUI)]
	public class ResetGUIMatrix : FsmStateAction
	{
		// Token: 0x06003B1E RID: 15134 RVA: 0x000FD028 File Offset: 0x000FB228
		public override void OnGUI()
		{
			Matrix4x4 identity = Matrix4x4.identity;
			GUI.matrix = identity;
			PlayMakerGUI.GUIMatrix = identity;
		}
	}
}
