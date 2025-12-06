using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006C1 RID: 1729
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Gets the Tooltip of the control the mouse is currently over and store it in a String Variable.")]
	public class GUITooltip : FsmStateAction
	{
		// Token: 0x060036B6 RID: 14006 RVA: 0x000ED5D4 File Offset: 0x000EB7D4
		public override void Reset()
		{
			this.storeTooltip = null;
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x000ED5E0 File Offset: 0x000EB7E0
		public override void OnGUI()
		{
			this.storeTooltip.Value = GUI.tooltip;
		}

		// Token: 0x040027D1 RID: 10193
		[UIHint(UIHint.Variable)]
		public FsmString storeTooltip;
	}
}
