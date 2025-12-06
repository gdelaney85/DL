using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005DE RID: 1502
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the GameObject mapped to this human bone id")]
	public class GetAnimatorBoneGameObject : FsmStateAction
	{
		// Token: 0x06003319 RID: 13081 RVA: 0x000E029C File Offset: 0x000DE49C
		public override void Reset()
		{
			this.gameObject = null;
			this.bone = HumanBodyBones.Hips;
			this.boneGameObject = null;
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x000E02C0 File Offset: 0x000DE4C0
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			this._animator = ownerDefaultTarget.GetComponent<Animator>();
			if (this._animator == null)
			{
				base.Finish();
				return;
			}
			this.GetBoneTransform();
			base.Finish();
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x000E0324 File Offset: 0x000DE524
		private void GetBoneTransform()
		{
			this.boneGameObject.Value = this._animator.GetBoneTransform((HumanBodyBones)this.bone.Value).gameObject;
		}

		// Token: 0x040023F8 RID: 9208
		[Tooltip("The target. An Animator component is required")]
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023F9 RID: 9209
		[Tooltip("The bone reference")]
		[ObjectType(typeof(HumanBodyBones))]
		public FsmEnum bone;

		// Token: 0x040023FA RID: 9210
		[ActionSection("Results")]
		[Tooltip("The Bone's GameObject")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject boneGameObject;

		// Token: 0x040023FB RID: 9211
		private Animator _animator;
	}
}
