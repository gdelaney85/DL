using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020005D7 RID: 1495
	[Tooltip("Sets the animator in recording mode, and allocates a circular buffer of size frameCount. After this call, the recorder starts collecting up to frameCount frames in the buffer. Note it is not possible to start playback until a call to StopRecording is made")]
	[ActionCategory(ActionCategory.Animator)]
	public class AnimatorStartRecording : FsmStateAction
	{
		// Token: 0x06003300 RID: 13056 RVA: 0x000DFDF8 File Offset: 0x000DDFF8
		public override void Reset()
		{
			this.gameObject = null;
			this.frameCount = 0;
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x000DFE10 File Offset: 0x000DE010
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
				component.StartRecording(this.frameCount.Value);
			}
			base.Finish();
		}

		// Token: 0x040023DF RID: 9183
		[RequiredField]
		[CheckForComponent(typeof(Animator))]
		[Tooltip("The target. An Animator component is required")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040023E0 RID: 9184
		[Tooltip("The number of frames (updates) that will be recorded. If frameCount is 0, the recording will continue until the user calls StopRecording. The maximum value for frameCount is 10000.")]
		[RequiredField]
		public FsmInt frameCount;
	}
}
