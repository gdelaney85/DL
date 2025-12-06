using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005FA RID: 1530
	[ActionCategory(ActionCategory.Animator)]
	[Tooltip("Gets the playback position in the recording buffer. When in playback mode (use  AnimatorStartPlayback), this value is used for controlling the current playback position in the buffer (in seconds). The value can range between recordingStartTime and recordingStopTime See Also: StartPlayback, StopPlayback.")]
	public class GetAnimatorPlayBackTime : FsmStateAction
	{
		// Token: 0x0600339C RID: 13212 RVA: 0x000E2258 File Offset: 0x000E0458
		public override void Reset()
		{
			this.gameObject = null;
			this.playBackTime = null;
			this.everyFrame = false;
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x000E2270 File Offset: 0x000E0470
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
			this.GetPlayBackTime();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x000E22E0 File Offset: 0x000E04E0
		public override void OnUpdate()
		{
			this.GetPlayBackTime();
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x000E22E8 File Offset: 0x000E04E8
		private void GetPlayBackTime()
		{
			if (this._animator != null)
			{
				this.playBackTime.Value = this._animator.playbackTime;
			}
		}

		// Token: 0x04002497 RID: 9367
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The Target. An Animator component is required")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002498 RID: 9368
		[RequiredField]
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		[Tooltip("The playBack time of the animator.")]
		public FsmFloat playBackTime;

		// Token: 0x04002499 RID: 9369
		[Tooltip("Repeat every frame. Useful when value is subject to change over time.")]
		public bool everyFrame;

		// Token: 0x0400249A RID: 9370
		private Animator _animator;
	}
}
