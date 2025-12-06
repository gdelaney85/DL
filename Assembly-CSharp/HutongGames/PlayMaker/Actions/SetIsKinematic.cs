using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080F RID: 2063
	[Tooltip("Controls whether physics affects the Game Object.")]
	[ActionCategory(ActionCategory.Physics)]
	public class SetIsKinematic : ComponentAction<Rigidbody>
	{
		// Token: 0x06003C7D RID: 15485 RVA: 0x001016B8 File Offset: 0x000FF8B8
		public override void Reset()
		{
			this.gameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x001016D0 File Offset: 0x000FF8D0
		public override void OnEnter()
		{
			this.DoSetIsKinematic();
			base.Finish();
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x001016E0 File Offset: 0x000FF8E0
		private void DoSetIsKinematic()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				base.rigidbody.isKinematic = this.isKinematic.Value;
			}
		}

		// Token: 0x04002E26 RID: 11814
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002E27 RID: 11815
		[RequiredField]
		public FsmBool isKinematic;
	}
}
