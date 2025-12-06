using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000822 RID: 2082
	[Tooltip("Sets the Parent of a Game Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SetParent : FsmStateAction
	{
		// Token: 0x06003CCC RID: 15564 RVA: 0x00102374 File Offset: 0x00100574
		public override void Reset()
		{
			this.gameObject = null;
			this.parent = null;
			this.resetLocalPosition = null;
			this.resetLocalRotation = null;
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x00102394 File Offset: 0x00100594
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null)
			{
				ownerDefaultTarget.transform.parent = ((!(this.parent.Value == null)) ? this.parent.Value.transform : null);
				if (this.resetLocalPosition.Value)
				{
					ownerDefaultTarget.transform.localPosition = Vector3.zero;
				}
				if (this.resetLocalRotation.Value)
				{
					ownerDefaultTarget.transform.localRotation = Quaternion.identity;
				}
			}
			base.Finish();
		}

		// Token: 0x04002E5D RID: 11869
		[Tooltip("The Game Object to parent.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E5E RID: 11870
		[Tooltip("The new parent for the Game Object.")]
		public FsmGameObject parent;

		// Token: 0x04002E5F RID: 11871
		[Tooltip("Set the local position to 0,0,0 after parenting.")]
		public FsmBool resetLocalPosition;

		// Token: 0x04002E60 RID: 11872
		[Tooltip("Set the local rotation to 0,0,0 after parenting.")]
		public FsmBool resetLocalRotation;
	}
}
