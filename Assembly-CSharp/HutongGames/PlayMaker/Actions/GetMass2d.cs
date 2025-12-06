using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000771 RID: 1905
	[Tooltip("Gets the Mass of a Game Object's Rigid Body 2D.")]
	[ActionCategory(ActionCategory.Physics2D)]
	public class GetMass2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x0600399B RID: 14747 RVA: 0x000F6A28 File Offset: 0x000F4C28
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
		}

		// Token: 0x0600399C RID: 14748 RVA: 0x000F6A38 File Offset: 0x000F4C38
		public override void OnEnter()
		{
			this.DoGetMass();
			base.Finish();
		}

		// Token: 0x0600399D RID: 14749 RVA: 0x000F6A48 File Offset: 0x000F4C48
		private void DoGetMass()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			this.storeResult.Value = base.rigidbody2d.mass;
		}

		// Token: 0x04002B00 RID: 11008
		[Tooltip("The GameObject with a Rigidbody2D attached.")]
		[CheckForComponent(typeof(Rigidbody2D))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002B01 RID: 11009
		[Tooltip("Store the mass of gameObject.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;
	}
}
