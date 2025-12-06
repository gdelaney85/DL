using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000801 RID: 2049
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Sets the Tinting Color for the GUI. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	public class SetGUIColor : FsmStateAction
	{
		// Token: 0x06003C44 RID: 15428 RVA: 0x00101044 File Offset: 0x000FF244
		public override void Reset()
		{
			this.color = Color.white;
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x00101058 File Offset: 0x000FF258
		public override void OnGUI()
		{
			GUI.color = this.color.Value;
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIColor = GUI.color;
			}
		}

		// Token: 0x04002E02 RID: 11778
		[RequiredField]
		public FsmColor color;

		// Token: 0x04002E03 RID: 11779
		public FsmBool applyGlobally;
	}
}
