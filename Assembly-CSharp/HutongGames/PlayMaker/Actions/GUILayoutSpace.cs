using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006BB RID: 1723
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Inserts a space in the current layout group.")]
	public class GUILayoutSpace : FsmStateAction
	{
		// Token: 0x060036A0 RID: 13984 RVA: 0x000ECF6C File Offset: 0x000EB16C
		public override void Reset()
		{
			this.space = 10f;
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x000ECF80 File Offset: 0x000EB180
		public override void OnGUI()
		{
			GUILayout.Space(this.space.Value);
		}

		// Token: 0x040027B7 RID: 10167
		public FsmFloat space;
	}
}
