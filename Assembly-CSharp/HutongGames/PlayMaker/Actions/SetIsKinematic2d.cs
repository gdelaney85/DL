using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078A RID: 1930
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Controls whether 2D physics affects the Game Object.")]
	public class SetIsKinematic2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003A14 RID: 14868 RVA: 0x000F9638 File Offset: 0x000F7838
		public override void Reset()
		{
			this.gameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x000F9650 File Offset: 0x000F7850
		public override void OnEnter()
		{
			this.DoSetIsKinematic();
			base.Finish();
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x000F9660 File Offset: 0x000F7860
		private void DoSetIsKinematic()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			base.rigidbody2d.isKinematic = this.isKinematic.Value;
		}

		// Token: 0x04002BD6 RID: 11222
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody2D))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BD7 RID: 11223
		[RequiredField]
		[Tooltip("The isKinematic value")]
		public FsmBool isKinematic;
	}
}
