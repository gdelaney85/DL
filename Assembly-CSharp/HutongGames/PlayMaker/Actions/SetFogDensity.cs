using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EF RID: 2031
	[Tooltip("Sets the density of the Fog in the scene.")]
	[ActionCategory(ActionCategory.RenderSettings)]
	public class SetFogDensity : FsmStateAction
	{
		// Token: 0x06003BEE RID: 15342 RVA: 0x000FF9BC File Offset: 0x000FDBBC
		public override void Reset()
		{
			this.fogDensity = 0.5f;
			this.everyFrame = false;
		}

		// Token: 0x06003BEF RID: 15343 RVA: 0x000FF9D8 File Offset: 0x000FDBD8
		public override void OnEnter()
		{
			this.DoSetFogDensity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BF0 RID: 15344 RVA: 0x000FF9F4 File Offset: 0x000FDBF4
		public override void OnUpdate()
		{
			this.DoSetFogDensity();
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x000FF9FC File Offset: 0x000FDBFC
		private void DoSetFogDensity()
		{
			RenderSettings.fogDensity = this.fogDensity.Value;
		}

		// Token: 0x04002D81 RID: 11649
		[RequiredField]
		public FsmFloat fogDensity;

		// Token: 0x04002D82 RID: 11650
		public bool everyFrame;
	}
}
