using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000818 RID: 2072
	[Tooltip("Set Spot, Directional, or Point Light type.")]
	[ActionCategory(ActionCategory.Lights)]
	public class SetLightType : ComponentAction<Light>
	{
		// Token: 0x06003CA4 RID: 15524 RVA: 0x00101B2C File Offset: 0x000FFD2C
		public override void Reset()
		{
			this.gameObject = null;
			this.lightType = LightType.Point;
		}

		// Token: 0x06003CA5 RID: 15525 RVA: 0x00101B48 File Offset: 0x000FFD48
		public override void OnEnter()
		{
			this.DoSetLightType();
			base.Finish();
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x00101B58 File Offset: 0x000FFD58
		private void DoSetLightType()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.light.type = (LightType)this.lightType.Value;
			}
		}

		// Token: 0x04002E3C RID: 11836
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E3D RID: 11837
		[ObjectType(typeof(LightType))]
		public FsmEnum lightType;
	}
}
