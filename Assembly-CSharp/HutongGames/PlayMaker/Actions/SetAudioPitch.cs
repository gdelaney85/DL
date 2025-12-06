using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E0 RID: 2016
	[ActionCategory(ActionCategory.Audio)]
	[Tooltip("Sets the Pitch of the Audio Clip played by the AudioSource component on a Game Object.")]
	public class SetAudioPitch : ComponentAction<AudioSource>
	{
		// Token: 0x06003BA9 RID: 15273 RVA: 0x000FF01C File Offset: 0x000FD21C
		public override void Reset()
		{
			this.gameObject = null;
			this.pitch = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003BAA RID: 15274 RVA: 0x000FF03C File Offset: 0x000FD23C
		public override void OnEnter()
		{
			this.DoSetAudioPitch();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BAB RID: 15275 RVA: 0x000FF058 File Offset: 0x000FD258
		public override void OnUpdate()
		{
			this.DoSetAudioPitch();
		}

		// Token: 0x06003BAC RID: 15276 RVA: 0x000FF060 File Offset: 0x000FD260
		private void DoSetAudioPitch()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget) && !this.pitch.IsNone)
			{
				base.audio.pitch = this.pitch.Value;
			}
		}

		// Token: 0x04002D4A RID: 11594
		[RequiredField]
		[CheckForComponent(typeof(AudioSource))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D4B RID: 11595
		public FsmFloat pitch;

		// Token: 0x04002D4C RID: 11596
		public bool everyFrame;
	}
}
