using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082B RID: 2091
	[Tooltip("Sets the strength of the shadows cast by a Light.")]
	[ActionCategory(ActionCategory.Lights)]
	public class SetShadowStrength : ComponentAction<Light>
	{
		// Token: 0x06003CF6 RID: 15606 RVA: 0x00102E4C File Offset: 0x0010104C
		public override void Reset()
		{
			this.gameObject = null;
			this.shadowStrength = 0.8f;
			this.everyFrame = false;
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x00102E6C File Offset: 0x0010106C
		public override void OnEnter()
		{
			this.DoSetShadowStrength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x00102E88 File Offset: 0x00101088
		public override void OnUpdate()
		{
			this.DoSetShadowStrength();
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x00102E90 File Offset: 0x00101090
		private void DoSetShadowStrength()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.light.shadowStrength = this.shadowStrength.Value;
			}
		}

		// Token: 0x04002E8B RID: 11915
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E8C RID: 11916
		public FsmFloat shadowStrength;

		// Token: 0x04002E8D RID: 11917
		public bool everyFrame;
	}
}
