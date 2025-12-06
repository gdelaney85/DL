using System;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000216 RID: 534
	public class MechanimStateSounds : StateMachineBehaviour
	{
		// Token: 0x06001123 RID: 4387 RVA: 0x00037874 File Offset: 0x00035A74
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (this.SoundFollowsObject)
			{
				MasterAudio.PlaySound3DFollowTransformAndForget(this.enterSoundGroup, animator.transform, 1f, null, 0f, null);
			}
			else
			{
				MasterAudio.PlaySound3DAtTransformAndForget(this.enterSoundGroup, animator.transform, 1f, null, 0f, null);
			}
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x000378DC File Offset: 0x00035ADC
		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (this.SoundFollowsObject)
			{
				MasterAudio.PlaySound3DFollowTransformAndForget(this.exitSoundGroup, animator.transform, 1f, null, 0f, null);
			}
			else
			{
				MasterAudio.PlaySound3DAtTransformAndForget(this.exitSoundGroup, animator.transform, 1f, null, 0f, null);
			}
		}

		// Token: 0x04000A96 RID: 2710
		public bool SoundFollowsObject;

		// Token: 0x04000A97 RID: 2711
		[SoundGroup]
		public string enterSoundGroup;

		// Token: 0x04000A98 RID: 2712
		[SoundGroup]
		public string exitSoundGroup;
	}
}
