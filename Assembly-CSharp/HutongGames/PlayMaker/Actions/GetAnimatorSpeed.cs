using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005FD RID: 1533
	[Tooltip("Gets the playback speed of the Animator. 1 is normal playback speed")]
	[ActionCategory(ActionCategory.Animator)]
	public class GetAnimatorSpeed : FsmStateActionAnimatorBase
	{
		// Token: 0x060033AB RID: 13227 RVA: 0x000E2544 File Offset: 0x000E0744
		public override void Reset()
		{
			base.Reset();
			this.gameObject = null;
			this.speed = null;
			this.everyFrame = false;
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x000E2564 File Offset: 0x000E0764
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
			this.GetPlaybackSpeed();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x000E25D4 File Offset: 0x000E07D4
		public override void OnActionUpdate()
		{
			this.GetPlaybackSpeed();
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x000E25DC File Offset: 0x000E07DC
		private void GetPlaybackSpeed()
		{
			if (this._animator != null)
			{
				this.speed.Value = this._animator.speed;
			}
		}

		// Token: 0x040024A5 RID: 9381
		[Tooltip("The Target. An Animator component is required")]
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024A6 RID: 9382
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The playBack speed of the animator. 1 is normal playback speed")]
		public FsmFloat speed;

		// Token: 0x040024A7 RID: 9383
		private Animator _animator;
	}
}
