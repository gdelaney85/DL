using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A3 RID: 1955
	[ActionCategory("Substance")]
	[Tooltip("Set a named bool property in a Substance material. NOTE: Use Rebuild Textures after setting Substance properties.")]
	public class SetProceduralBoolean : FsmStateAction
	{
		// Token: 0x06003A7E RID: 14974 RVA: 0x000FB110 File Offset: 0x000F9310
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.boolProperty = string.Empty;
			this.boolValue = false;
			this.everyFrame = false;
		}

		// Token: 0x06003A7F RID: 14975 RVA: 0x000FB148 File Offset: 0x000F9348
		public override void OnEnter()
		{
			this.DoSetProceduralFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A80 RID: 14976 RVA: 0x000FB164 File Offset: 0x000F9364
		public override void OnUpdate()
		{
			this.DoSetProceduralFloat();
		}

		// Token: 0x06003A81 RID: 14977 RVA: 0x000FB16C File Offset: 0x000F936C
		private void DoSetProceduralFloat()
		{
		}

		// Token: 0x04002C37 RID: 11319
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x04002C38 RID: 11320
		[RequiredField]
		public FsmString boolProperty;

		// Token: 0x04002C39 RID: 11321
		[RequiredField]
		public FsmBool boolValue;

		// Token: 0x04002C3A RID: 11322
		[Tooltip("NOTE: Updating procedural materials every frame can be very slow!")]
		public bool everyFrame;
	}
}
