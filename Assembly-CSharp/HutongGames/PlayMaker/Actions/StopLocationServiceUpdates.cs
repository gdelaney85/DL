using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083D RID: 2109
	[Tooltip("Stops location service updates. This could be useful for saving battery life.")]
	[ActionCategory(ActionCategory.Device)]
	public class StopLocationServiceUpdates : FsmStateAction
	{
		// Token: 0x06003D4A RID: 15690 RVA: 0x001045E8 File Offset: 0x001027E8
		public override void Reset()
		{
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x001045EC File Offset: 0x001027EC
		public override void OnEnter()
		{
			base.Finish();
		}
	}
}
