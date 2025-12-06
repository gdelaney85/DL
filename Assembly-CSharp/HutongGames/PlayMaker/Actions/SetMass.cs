using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081A RID: 2074
	[Tooltip("Sets the Mass of a Game Object's Rigid Body.")]
	[ActionCategory(ActionCategory.Physics)]
	public class SetMass : ComponentAction<Rigidbody>
	{
		// Token: 0x06003CAB RID: 15531 RVA: 0x00101C20 File Offset: 0x000FFE20
		public override void Reset()
		{
			this.gameObject = null;
			this.mass = 1f;
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x00101C3C File Offset: 0x000FFE3C
		public override void OnEnter()
		{
			this.DoSetMass();
			base.Finish();
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x00101C4C File Offset: 0x000FFE4C
		private void DoSetMass()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.rigidbody.mass = this.mass.Value;
			}
		}

		// Token: 0x04002E3F RID: 11839
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E40 RID: 11840
		[RequiredField]
		[HasFloatSlider(0.1f, 10f)]
		public FsmFloat mass;
	}
}
