using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C2 RID: 1986
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Resets all Input. After ResetInputAxes all axes return to 0 and all buttons return to 0 for one frame")]
	public class ResetInputAxes : FsmStateAction
	{
		// Token: 0x06003B20 RID: 15136 RVA: 0x000FD050 File Offset: 0x000FB250
		public override void Reset()
		{
		}

		// Token: 0x06003B21 RID: 15137 RVA: 0x000FD054 File Offset: 0x000FB254
		public override void OnEnter()
		{
			Input.ResetInputAxes();
			base.Finish();
		}
	}
}
