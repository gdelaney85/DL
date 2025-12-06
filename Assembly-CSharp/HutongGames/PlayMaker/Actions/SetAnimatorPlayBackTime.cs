using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200060C RID: 1548
	[Tooltip("Sets the playback position in the recording buffer. When in playback mode (use AnimatorStartPlayback), this value is used for controlling the current playback position in the buffer (in seconds). The value can range between recordingStartTime and recordingStopTime ")]
	[ActionCategory(ActionCategory.Animator)]
	public class SetAnimatorPlayBackTime : FsmStateAction
	{
		// Token: 0x060033F3 RID: 13299 RVA: 0x000E37D4 File Offset: 0x000E19D4
		public override void Reset()
		{
			this.gameObject = null;
			this.playbackTime = null;
			this.everyFrame = false;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000E37EC File Offset: 0x000E19EC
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
			this.DoPlaybackTime();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000E385C File Offset: 0x000E1A5C
		public override void OnUpdate()
		{
			this.DoPlaybackTime();
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x000E3864 File Offset: 0x000E1A64
		private void DoPlaybackTime()
		{
			if (this._animator == null)
			{
				return;
			}
			this._animator.playbackTime = this.playbackTime.Value;
		}

		// Token: 0x040024F3 RID: 9459
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024F4 RID: 9460
		[Tooltip("The playBack time")]
		public FsmFloat playbackTime;

		// Token: 0x040024F5 RID: 9461
		[Tooltip("Repeat every frame. Useful for changing over time.")]
		public bool everyFrame;

		// Token: 0x040024F6 RID: 9462
		private Animator _animator;
	}
}
