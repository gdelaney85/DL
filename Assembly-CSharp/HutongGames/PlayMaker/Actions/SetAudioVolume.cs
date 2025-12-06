using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E1 RID: 2017
	[Tooltip("Sets the Volume of the Audio Clip played by the AudioSource component on a Game Object.")]
	[ActionCategory(ActionCategory.Audio)]
	public class SetAudioVolume : ComponentAction<AudioSource>
	{
		// Token: 0x06003BAE RID: 15278 RVA: 0x000FF0BC File Offset: 0x000FD2BC
		public override void Reset()
		{
			this.gameObject = null;
			this.volume = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x000FF0DC File Offset: 0x000FD2DC
		public override void OnEnter()
		{
			this.DoSetAudioVolume();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x000FF0F8 File Offset: 0x000FD2F8
		public override void OnUpdate()
		{
			this.DoSetAudioVolume();
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x000FF100 File Offset: 0x000FD300
		private void DoSetAudioVolume()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget) && !this.volume.IsNone)
			{
				base.audio.volume = this.volume.Value;
			}
		}

		// Token: 0x04002D4D RID: 11597
		[CheckForComponent(typeof(AudioSource))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002D4E RID: 11598
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume;

		// Token: 0x04002D4F RID: 11599
		public bool everyFrame;
	}
}
