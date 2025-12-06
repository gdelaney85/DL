using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082C RID: 2092
	[ActionCategory(ActionCategory.RenderSettings)]
	[Tooltip("Sets the global Skybox.")]
	public class SetSkybox : FsmStateAction
	{
		// Token: 0x06003CFB RID: 15611 RVA: 0x00102EDC File Offset: 0x001010DC
		public override void Reset()
		{
			this.skybox = null;
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x00102EE8 File Offset: 0x001010E8
		public override void OnEnter()
		{
			RenderSettings.skybox = this.skybox.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x00102F0C File Offset: 0x0010110C
		public override void OnUpdate()
		{
			RenderSettings.skybox = this.skybox.Value;
		}

		// Token: 0x04002E8E RID: 11918
		public FsmMaterial skybox;

		// Token: 0x04002E8F RID: 11919
		[Tooltip("Repeat every frame. Useful if the Skybox is changing.")]
		public bool everyFrame;
	}
}
