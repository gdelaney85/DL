using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EC RID: 2028
	[Tooltip("Sets the intensity of all Flares in the scene.")]
	[ActionCategory(ActionCategory.RenderSettings)]
	public class SetFlareStrength : FsmStateAction
	{
		// Token: 0x06003BE0 RID: 15328 RVA: 0x000FF8A0 File Offset: 0x000FDAA0
		public override void Reset()
		{
			this.flareStrength = 0.2f;
			this.everyFrame = false;
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x000FF8BC File Offset: 0x000FDABC
		public override void OnEnter()
		{
			this.DoSetFlareStrength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x000FF8D8 File Offset: 0x000FDAD8
		public override void OnUpdate()
		{
			this.DoSetFlareStrength();
		}

		// Token: 0x06003BE3 RID: 15331 RVA: 0x000FF8E0 File Offset: 0x000FDAE0
		private void DoSetFlareStrength()
		{
			RenderSettings.flareStrength = this.flareStrength.Value;
		}

		// Token: 0x04002D7A RID: 11642
		[RequiredField]
		public FsmFloat flareStrength;

		// Token: 0x04002D7B RID: 11643
		public bool everyFrame;
	}
}
