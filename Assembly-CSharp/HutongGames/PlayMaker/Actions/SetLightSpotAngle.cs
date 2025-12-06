using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000817 RID: 2071
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Spot Angle of a Light.")]
	public class SetLightSpotAngle : ComponentAction<Light>
	{
		// Token: 0x06003C9F RID: 15519 RVA: 0x00101A9C File Offset: 0x000FFC9C
		public override void Reset()
		{
			this.gameObject = null;
			this.lightSpotAngle = 20f;
			this.everyFrame = false;
		}

		// Token: 0x06003CA0 RID: 15520 RVA: 0x00101ABC File Offset: 0x000FFCBC
		public override void OnEnter()
		{
			this.DoSetLightRange();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x00101AD8 File Offset: 0x000FFCD8
		public override void OnUpdate()
		{
			this.DoSetLightRange();
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x00101AE0 File Offset: 0x000FFCE0
		private void DoSetLightRange()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.light.spotAngle = this.lightSpotAngle.Value;
			}
		}

		// Token: 0x04002E39 RID: 11833
		[RequiredField]
		[CheckForComponent(typeof(Light))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E3A RID: 11834
		public FsmFloat lightSpotAngle;

		// Token: 0x04002E3B RID: 11835
		public bool everyFrame;
	}
}
