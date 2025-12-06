using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080C RID: 2060
	[ActionCategory(ActionCategory.RenderSettings)]
	[Tooltip("Sets the size of light halos.")]
	public class SetHaloStrength : FsmStateAction
	{
		// Token: 0x06003C70 RID: 15472 RVA: 0x00101584 File Offset: 0x000FF784
		public override void Reset()
		{
			this.haloStrength = 0.5f;
			this.everyFrame = false;
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x001015A0 File Offset: 0x000FF7A0
		public override void OnEnter()
		{
			this.DoSetHaloStrength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x001015BC File Offset: 0x000FF7BC
		public override void OnUpdate()
		{
			this.DoSetHaloStrength();
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x001015C4 File Offset: 0x000FF7C4
		private void DoSetHaloStrength()
		{
			RenderSettings.haloStrength = this.haloStrength.Value;
		}

		// Token: 0x04002E1E RID: 11806
		[RequiredField]
		public FsmFloat haloStrength;

		// Token: 0x04002E1F RID: 11807
		public bool everyFrame;
	}
}
