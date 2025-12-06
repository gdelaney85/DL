using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A2 RID: 1954
	[Tooltip("Rebuilds all dirty textures. By default the rebuild is spread over multiple frames so it won't halt the game. Check Immediately to rebuild all textures in a single frame.")]
	[ActionCategory("Substance")]
	public class RebuildTextures : FsmStateAction
	{
		// Token: 0x06003A79 RID: 14969 RVA: 0x000FB0C4 File Offset: 0x000F92C4
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.immediately = false;
			this.everyFrame = false;
		}

		// Token: 0x06003A7A RID: 14970 RVA: 0x000FB0E0 File Offset: 0x000F92E0
		public override void OnEnter()
		{
			this.DoRebuildTextures();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A7B RID: 14971 RVA: 0x000FB0FC File Offset: 0x000F92FC
		public override void OnUpdate()
		{
			this.DoRebuildTextures();
		}

		// Token: 0x06003A7C RID: 14972 RVA: 0x000FB104 File Offset: 0x000F9304
		private void DoRebuildTextures()
		{
		}

		// Token: 0x04002C34 RID: 11316
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x04002C35 RID: 11317
		[RequiredField]
		public FsmBool immediately;

		// Token: 0x04002C36 RID: 11318
		public bool everyFrame;
	}
}
