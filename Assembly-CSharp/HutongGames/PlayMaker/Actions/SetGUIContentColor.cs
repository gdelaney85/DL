using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000802 RID: 2050
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Sets the Tinting Color for all text rendered by the GUI. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	public class SetGUIContentColor : FsmStateAction
	{
		// Token: 0x06003C47 RID: 15431 RVA: 0x00101098 File Offset: 0x000FF298
		public override void Reset()
		{
			this.contentColor = Color.white;
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x001010AC File Offset: 0x000FF2AC
		public override void OnGUI()
		{
			GUI.contentColor = this.contentColor.Value;
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIContentColor = GUI.contentColor;
			}
		}

		// Token: 0x04002E04 RID: 11780
		[RequiredField]
		public FsmColor contentColor;

		// Token: 0x04002E05 RID: 11781
		public FsmBool applyGlobally;
	}
}
