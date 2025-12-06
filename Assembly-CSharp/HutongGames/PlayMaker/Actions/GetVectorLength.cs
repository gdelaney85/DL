using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071F RID: 1823
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Get Vector3 Length.")]
	public class GetVectorLength : FsmStateAction
	{
		// Token: 0x0600384A RID: 14410 RVA: 0x000F2270 File Offset: 0x000F0470
		public override void Reset()
		{
			this.vector3 = null;
			this.storeLength = null;
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x000F2280 File Offset: 0x000F0480
		public override void OnEnter()
		{
			this.DoVectorLength();
			base.Finish();
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x000F2290 File Offset: 0x000F0490
		private void DoVectorLength()
		{
			if (this.vector3 == null)
			{
				return;
			}
			if (this.storeLength == null)
			{
				return;
			}
			this.storeLength.Value = this.vector3.Value.magnitude;
		}

		// Token: 0x0400298B RID: 10635
		public FsmVector3 vector3;

		// Token: 0x0400298C RID: 10636
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeLength;
	}
}
