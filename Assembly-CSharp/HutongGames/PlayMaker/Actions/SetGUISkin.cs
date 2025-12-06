using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000804 RID: 2052
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Sets the GUISkin used by GUI elements.")]
	public class SetGUISkin : FsmStateAction
	{
		// Token: 0x06003C4E RID: 15438 RVA: 0x00101128 File Offset: 0x000FF328
		public override void Reset()
		{
			this.skin = null;
			this.applyGlobally = true;
		}

		// Token: 0x06003C4F RID: 15439 RVA: 0x00101140 File Offset: 0x000FF340
		public override void OnGUI()
		{
			if (this.skin != null)
			{
				GUI.skin = this.skin;
			}
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUISkin = this.skin;
				base.Finish();
			}
		}

		// Token: 0x04002E07 RID: 11783
		[RequiredField]
		public GUISkin skin;

		// Token: 0x04002E08 RID: 11784
		public FsmBool applyGlobally;
	}
}
