using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A5 RID: 1957
	[Tooltip("Set a named float property in a Substance material. NOTE: Use Rebuild Textures after setting Substance properties.")]
	[ActionCategory("Substance")]
	public class SetProceduralFloat : FsmStateAction
	{
		// Token: 0x06003A88 RID: 14984 RVA: 0x000FB1E4 File Offset: 0x000F93E4
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.floatProperty = string.Empty;
			this.floatValue = 0f;
			this.everyFrame = false;
		}

		// Token: 0x06003A89 RID: 14985 RVA: 0x000FB220 File Offset: 0x000F9420
		public override void OnEnter()
		{
			this.DoSetProceduralFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A8A RID: 14986 RVA: 0x000FB23C File Offset: 0x000F943C
		public override void OnUpdate()
		{
			this.DoSetProceduralFloat();
		}

		// Token: 0x06003A8B RID: 14987 RVA: 0x000FB244 File Offset: 0x000F9444
		private void DoSetProceduralFloat()
		{
		}

		// Token: 0x04002C3F RID: 11327
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x04002C40 RID: 11328
		[RequiredField]
		public FsmString floatProperty;

		// Token: 0x04002C41 RID: 11329
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x04002C42 RID: 11330
		[Tooltip("NOTE: Updating procedural materials every frame can be very slow!")]
		public bool everyFrame;
	}
}
