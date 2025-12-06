using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FF RID: 2047
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Sets the global Alpha for the GUI. Useful for fading GUI up/down. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	public class SetGUIAlpha : FsmStateAction
	{
		// Token: 0x06003C3E RID: 15422 RVA: 0x00100F70 File Offset: 0x000FF170
		public override void Reset()
		{
			this.alpha = 1f;
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x00100F84 File Offset: 0x000FF184
		public override void OnGUI()
		{
			GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, this.alpha.Value);
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIColor = GUI.color;
			}
		}

		// Token: 0x04002DFE RID: 11774
		[RequiredField]
		public FsmFloat alpha;

		// Token: 0x04002DFF RID: 11775
		public FsmBool applyGlobally;
	}
}
