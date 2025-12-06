using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000603 RID: 1539
	[Tooltip("Controls culling of this Animator component.\nIf true, set to 'AlwaysAnimate': always animate the entire character. Object is animated even when offscreen.\nIf False, set to 'BasedOnRenderes' or CullUpdateTransforms ( On Unity 5) animation is disabled when renderers are not visible.")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorCullingMode : FsmStateAction
	{
		// Token: 0x060033C9 RID: 13257 RVA: 0x000E2BFC File Offset: 0x000E0DFC
		public override void Reset()
		{
			this.gameObject = null;
			this.alwaysAnimate = null;
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x000E2C0C File Offset: 0x000E0E0C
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
			this.SetCullingMode();
			base.Finish();
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x000E2C70 File Offset: 0x000E0E70
		private void SetCullingMode()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.cullingMode = ((!this.alwaysAnimate.Value) ? AnimatorCullingMode.CullUpdateTransforms : AnimatorCullingMode.AlwaysAnimate);
		}

		// Token: 0x040024C1 RID: 9409
		[Tooltip("The Target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024C2 RID: 9410
		[Tooltip("If true, always animate the entire character, else animation is disabled when renderers are not visible")]
		public FsmBool alwaysAnimate;

		// Token: 0x040024C3 RID: 9411
		private Animator _animator;
	}
}
