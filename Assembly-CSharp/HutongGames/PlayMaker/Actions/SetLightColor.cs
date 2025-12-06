using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000812 RID: 2066
	[Tooltip("Sets the Color of a Light.")]
	[ActionCategory(ActionCategory.Lights)]
	public class SetLightColor : ComponentAction<Light>
	{
		// Token: 0x06003C88 RID: 15496 RVA: 0x0010181C File Offset: 0x000FFA1C
		public override void Reset()
		{
			this.gameObject = null;
			this.lightColor = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x06003C89 RID: 15497 RVA: 0x0010183C File Offset: 0x000FFA3C
		public override void OnEnter()
		{
			this.DoSetLightColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C8A RID: 15498 RVA: 0x00101858 File Offset: 0x000FFA58
		public override void OnUpdate()
		{
			this.DoSetLightColor();
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x00101860 File Offset: 0x000FFA60
		private void DoSetLightColor()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.light.color = this.lightColor.Value;
			}
		}

		// Token: 0x04002E2C RID: 11820
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E2D RID: 11821
		[RequiredField]
		public FsmColor lightColor;

		// Token: 0x04002E2E RID: 11822
		public bool everyFrame;
	}
}
