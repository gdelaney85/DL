using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A4 RID: 1956
	[Tooltip("Set a named color property in a Substance material. NOTE: Use Rebuild Textures after setting Substance properties.")]
	[ActionCategory("Substance")]
	public class SetProceduralColor : FsmStateAction
	{
		// Token: 0x06003A83 RID: 14979 RVA: 0x000FB178 File Offset: 0x000F9378
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.colorProperty = string.Empty;
			this.colorValue = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x06003A84 RID: 14980 RVA: 0x000FB1B4 File Offset: 0x000F93B4
		public override void OnEnter()
		{
			this.DoSetProceduralFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A85 RID: 14981 RVA: 0x000FB1D0 File Offset: 0x000F93D0
		public override void OnUpdate()
		{
			this.DoSetProceduralFloat();
		}

		// Token: 0x06003A86 RID: 14982 RVA: 0x000FB1D8 File Offset: 0x000F93D8
		private void DoSetProceduralFloat()
		{
		}

		// Token: 0x04002C3B RID: 11323
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x04002C3C RID: 11324
		[RequiredField]
		public FsmString colorProperty;

		// Token: 0x04002C3D RID: 11325
		[RequiredField]
		public FsmColor colorValue;

		// Token: 0x04002C3E RID: 11326
		[Tooltip("NOTE: Updating procedural materials every frame can be very slow!")]
		public bool everyFrame;
	}
}
