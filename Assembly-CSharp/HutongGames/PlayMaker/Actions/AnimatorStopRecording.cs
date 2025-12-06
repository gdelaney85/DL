using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005D9 RID: 1497
	[Tooltip("Stops the animator record mode. It will lock the recording buffer's contents in its current state. The data get saved for subsequent playback with StartPlayback.")]
	[ActionCategory(ActionCategory.Animator)]
	public class AnimatorStopRecording : FsmStateAction
	{
		// Token: 0x06003306 RID: 13062 RVA: 0x000DFEDC File Offset: 0x000DE0DC
		public override void Reset()
		{
			this.gameObject = null;
			this.recorderStartTime = null;
			this.recorderStopTime = null;
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000DFEF4 File Offset: 0x000DE0F4
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				base.Finish();
				return;
			}
			Animator component = ownerDefaultTarget.GetComponent<Animator>();
			if (component != null)
			{
				component.StopRecording();
				this.recorderStartTime.Value = component.recorderStartTime;
				this.recorderStopTime.Value = component.recorderStopTime;
			}
			base.Finish();
		}

		// Token: 0x040023E2 RID: 9186
		[CheckForComponent(typeof(Animator))]
		[RequiredField]
		[Tooltip("The target. An Animator component and a PlayMakerAnimatorProxy component are required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023E3 RID: 9187
		[UIHint(UIHint.Variable)]
		[ActionSection("Results")]
		[Tooltip("The recorder StartTime")]
		public FsmFloat recorderStartTime;

		// Token: 0x040023E4 RID: 9188
		[UIHint(UIHint.Variable)]
		[Tooltip("The recorder StopTime")]
		public FsmFloat recorderStopTime;
	}
}
