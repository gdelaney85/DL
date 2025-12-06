using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DA RID: 2010
	[Tooltip("Sets the Ambient Light Color for the scene.")]
	[ActionCategory(ActionCategory.RenderSettings)]
	public class SetAmbientLight : FsmStateAction
	{
		// Token: 0x06003B8F RID: 15247 RVA: 0x000FEB04 File Offset: 0x000FCD04
		public override void Reset()
		{
			this.ambientColor = Color.gray;
			this.everyFrame = false;
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x000FEB20 File Offset: 0x000FCD20
		public override void OnEnter()
		{
			this.DoSetAmbientColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x000FEB3C File Offset: 0x000FCD3C
		public override void OnUpdate()
		{
			this.DoSetAmbientColor();
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x000FEB44 File Offset: 0x000FCD44
		private void DoSetAmbientColor()
		{
			RenderSettings.ambientLight = this.ambientColor.Value;
		}

		// Token: 0x04002D37 RID: 11575
		[RequiredField]
		public FsmColor ambientColor;

		// Token: 0x04002D38 RID: 11576
		public bool everyFrame;
	}
}
