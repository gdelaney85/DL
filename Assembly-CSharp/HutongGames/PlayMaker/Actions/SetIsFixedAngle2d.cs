using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000789 RID: 1929
	[ActionCategory(ActionCategory.Physics2D)]
	[Tooltip("Controls whether the rigidbody 2D should be prevented from rotating")]
	[Obsolete("This action is obsolete; use Constraints instead.")]
	public class SetIsFixedAngle2d : ComponentAction<Rigidbody2D>
	{
		// Token: 0x06003A10 RID: 14864 RVA: 0x000F95C4 File Offset: 0x000F77C4
		public override void Reset()
		{
			this.gameObject = null;
			this.isFixedAngle = false;
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x000F95DC File Offset: 0x000F77DC
		public override void OnEnter()
		{
			this.DoSetIsFixedAngle();
			base.Finish();
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x000F95EC File Offset: 0x000F77EC
		private void DoSetIsFixedAngle()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (!base.UpdateCache(ownerDefaultTarget))
			{
				return;
			}
			base.rigidbody2d.fixedAngle = this.isFixedAngle.Value;
		}

		// Token: 0x04002BD4 RID: 11220
		[CheckForComponent(typeof(Rigidbody2D))]
		[RequiredField]
		[Tooltip("The GameObject with the Rigidbody2D attached")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002BD5 RID: 11221
		[RequiredField]
		[Tooltip("The flag value")]
		public FsmBool isFixedAngle;
	}
}
