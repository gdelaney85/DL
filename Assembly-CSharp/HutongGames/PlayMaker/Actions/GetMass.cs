using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F8 RID: 1784
	[Tooltip("Gets the Mass of a Game Object's Rigid Body.")]
	[ActionCategory(ActionCategory.Physics)]
	public class GetMass : ComponentAction<Rigidbody>
	{
		// Token: 0x060037A2 RID: 14242 RVA: 0x000F0658 File Offset: 0x000EE858
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x000F0668 File Offset: 0x000EE868
		public override void OnEnter()
		{
			this.DoGetMass();
			base.Finish();
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x000F0678 File Offset: 0x000EE878
		private void DoGetMass()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				this.storeResult.Value = base.rigidbody.mass;
			}
		}

		// Token: 0x040028F9 RID: 10489
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		[Tooltip("The GameObject that owns the Rigidbody")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040028FA RID: 10490
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("Store the mass in a float variable.")]
		public FsmFloat storeResult;
	}
}
