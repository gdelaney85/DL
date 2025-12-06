using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000803 RID: 2051
	[Tooltip("Sets the sorting depth of subsequent GUI elements.")]
	[ActionCategory(ActionCategory.GUI)]
	public class SetGUIDepth : FsmStateAction
	{
		// Token: 0x06003C4A RID: 15434 RVA: 0x001010EC File Offset: 0x000FF2EC
		public override void Reset()
		{
			this.depth = 0;
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x001010FC File Offset: 0x000FF2FC
		public override void OnPreprocess()
		{
			base.Fsm.HandleOnGUI = true;
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x0010110C File Offset: 0x000FF30C
		public override void OnGUI()
		{
			GUI.depth = this.depth.Value;
		}

		// Token: 0x04002E06 RID: 11782
		[RequiredField]
		public FsmInt depth;
	}
}
