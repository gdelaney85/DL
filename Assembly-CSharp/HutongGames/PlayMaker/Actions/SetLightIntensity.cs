using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000815 RID: 2069
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Intensity of a Light.")]
	public class SetLightIntensity : ComponentAction<Light>
	{
		// Token: 0x06003C95 RID: 15509 RVA: 0x0010197C File Offset: 0x000FFB7C
		public override void Reset()
		{
			this.gameObject = null;
			this.lightIntensity = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x0010199C File Offset: 0x000FFB9C
		public override void OnEnter()
		{
			this.DoSetLightIntensity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x001019B8 File Offset: 0x000FFBB8
		public override void OnUpdate()
		{
			this.DoSetLightIntensity();
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x001019C0 File Offset: 0x000FFBC0
		private void DoSetLightIntensity()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.light.intensity = this.lightIntensity.Value;
			}
		}

		// Token: 0x04002E33 RID: 11827
		[RequiredField]
		[CheckForComponent(typeof(Light))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E34 RID: 11828
		public FsmFloat lightIntensity;

		// Token: 0x04002E35 RID: 11829
		public bool everyFrame;
	}
}
