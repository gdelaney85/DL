using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000816 RID: 2070
	[Tooltip("Sets the Range of a Light.")]
	[ActionCategory(ActionCategory.Lights)]
	public class SetLightRange : ComponentAction<Light>
	{
		// Token: 0x06003C9A RID: 15514 RVA: 0x00101A0C File Offset: 0x000FFC0C
		public override void Reset()
		{
			this.gameObject = null;
			this.lightRange = 20f;
			this.everyFrame = false;
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x00101A2C File Offset: 0x000FFC2C
		public override void OnEnter()
		{
			this.DoSetLightRange();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x00101A48 File Offset: 0x000FFC48
		public override void OnUpdate()
		{
			this.DoSetLightRange();
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x00101A50 File Offset: 0x000FFC50
		private void DoSetLightRange()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.light.range = this.lightRange.Value;
			}
		}

		// Token: 0x04002E36 RID: 11830
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E37 RID: 11831
		public FsmFloat lightRange;

		// Token: 0x04002E38 RID: 11832
		public bool everyFrame;
	}
}
