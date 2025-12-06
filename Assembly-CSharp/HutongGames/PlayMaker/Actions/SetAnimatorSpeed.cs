using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200060D RID: 1549
	[Tooltip("Sets the playback speed of the Animator. 1 is normal playback speed")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorSpeed : FsmStateAction
	{
		// Token: 0x060033F8 RID: 13304 RVA: 0x000E38A4 File Offset: 0x000E1AA4
		public override void Reset()
		{
			this.gameObject = null;
			this.speed = null;
			this.everyFrame = false;
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000E38BC File Offset: 0x000E1ABC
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
			this.DoPlaybackSpeed();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x000E392C File Offset: 0x000E1B2C
		public override void OnUpdate()
		{
			this.DoPlaybackSpeed();
		}

		// Token: 0x060033FB RID: 13307 RVA: 0x000E3934 File Offset: 0x000E1B34
		private void DoPlaybackSpeed()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.speed = this.speed.Value;
		}

		// Token: 0x040024F7 RID: 9463
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024F8 RID: 9464
		[Tooltip("The playBack speed")]
		public FsmFloat speed;

		// Token: 0x040024F9 RID: 9465
		[Tooltip("Repeat every frame. Useful for changing over time.")]
		public bool everyFrame;

		// Token: 0x040024FA RID: 9466
		private Animator _animator;
	}
}
