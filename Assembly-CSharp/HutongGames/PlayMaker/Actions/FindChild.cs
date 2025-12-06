using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000682 RID: 1666
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Finds the Child of a GameObject by Name.\nNote, you can specify a path to the child, e.g., LeftShoulder/Arm/Hand/Finger. If you need to specify a tag, use GetChild.")]
	public class FindChild : FsmStateAction
	{
		// Token: 0x060035D5 RID: 13781 RVA: 0x000EA224 File Offset: 0x000E8424
		public override void Reset()
		{
			this.gameObject = null;
			this.childName = string.Empty;
			this.storeResult = null;
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x000EA244 File Offset: 0x000E8444
		public override void OnEnter()
		{
			this.DoFindChild();
			base.Finish();
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x000EA254 File Offset: 0x000E8454
		private void DoFindChild()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Transform transform = ownerDefaultTarget.transform.FindChild(this.childName.Value);
			this.storeResult.Value = ((!(transform != null)) ? null : transform.gameObject);
		}

		// Token: 0x040026D1 RID: 9937
		[RequiredField]
		[Tooltip("The GameObject to search.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026D2 RID: 9938
		[Tooltip("The name of the child. Note, you can specify a path to the child, e.g., LeftShoulder/Arm/Hand/Finger")]
		[RequiredField]
		public FsmString childName;

		// Token: 0x040026D3 RID: 9939
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the child in a GameObject variable.")]
		[RequiredField]
		public FsmGameObject storeResult;
	}
}
