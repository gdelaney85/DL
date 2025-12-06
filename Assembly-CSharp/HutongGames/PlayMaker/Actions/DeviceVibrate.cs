using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000673 RID: 1651
	[Tooltip("Causes the device to vibrate for half a second.")]
	[ActionCategory(ActionCategory.Device)]
	public class DeviceVibrate : FsmStateAction
	{
		// Token: 0x06003598 RID: 13720 RVA: 0x000E9598 File Offset: 0x000E7798
		public override void Reset()
		{
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x000E959C File Offset: 0x000E779C
		public override void OnEnter()
		{
			Handheld.Vibrate();
			base.Finish();
		}
	}
}
