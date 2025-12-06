using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000800 RID: 2048
	[Tooltip("Sets the Tinting Color for all background elements rendered by the GUI. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	[ActionCategory(ActionCategory.GUI)]
	public class SetGUIBackgroundColor : FsmStateAction
	{
		// Token: 0x06003C41 RID: 15425 RVA: 0x00100FF0 File Offset: 0x000FF1F0
		public override void Reset()
		{
			this.backgroundColor = Color.white;
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x00101004 File Offset: 0x000FF204
		public override void OnGUI()
		{
			GUI.backgroundColor = this.backgroundColor.Value;
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIBackgroundColor = GUI.backgroundColor;
			}
		}

		// Token: 0x04002E00 RID: 11776
		[RequiredField]
		public FsmColor backgroundColor;

		// Token: 0x04002E01 RID: 11777
		public FsmBool applyGlobally;
	}
}
