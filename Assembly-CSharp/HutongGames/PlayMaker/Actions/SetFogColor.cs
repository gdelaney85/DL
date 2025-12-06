using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EE RID: 2030
	[ActionCategory(ActionCategory.RenderSettings)]
	[Tooltip("Sets the color of the Fog in the scene.")]
	public class SetFogColor : FsmStateAction
	{
		// Token: 0x06003BE9 RID: 15337 RVA: 0x000FF960 File Offset: 0x000FDB60
		public override void Reset()
		{
			this.fogColor = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x000FF97C File Offset: 0x000FDB7C
		public override void OnEnter()
		{
			this.DoSetFogColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x000FF998 File Offset: 0x000FDB98
		public override void OnUpdate()
		{
			this.DoSetFogColor();
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x000FF9A0 File Offset: 0x000FDBA0
		private void DoSetFogColor()
		{
			RenderSettings.fogColor = this.fogColor.Value;
		}

		// Token: 0x04002D7F RID: 11647
		[RequiredField]
		public FsmColor fogColor;

		// Token: 0x04002D80 RID: 11648
		public bool everyFrame;
	}
}
