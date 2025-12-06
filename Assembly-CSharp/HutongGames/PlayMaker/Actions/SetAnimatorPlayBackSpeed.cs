using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200060B RID: 1547
	[Tooltip("Sets the playback speed of the Animator. 1 is normal playback speed")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorPlayBackSpeed : FsmStateAction
	{
		// Token: 0x060033EE RID: 13294 RVA: 0x000E3704 File Offset: 0x000E1904
		public override void Reset()
		{
			this.gameObject = null;
			this.playBackSpeed = null;
			this.everyFrame = false;
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000E371C File Offset: 0x000E191C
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
			this.DoPlayBackSpeed();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000E378C File Offset: 0x000E198C
		public override void OnUpdate()
		{
			this.DoPlayBackSpeed();
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000E3794 File Offset: 0x000E1994
		private void DoPlayBackSpeed()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.speed = this.playBackSpeed.Value;
		}

		// Token: 0x040024EF RID: 9455
		[RequiredField]
		[Tooltip("The Target. An Animator component is required")]
		[CheckForComponent(typeof(Animator))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024F0 RID: 9456
		[Tooltip("If true, automaticly stabilize feet during transition and blending")]
		public FsmFloat playBackSpeed;

		// Token: 0x040024F1 RID: 9457
		[Tooltip("Repeat every frame. Useful for changing over time.")]
		public bool everyFrame;

		// Token: 0x040024F2 RID: 9458
		private Animator _animator;
	}
}
