using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000796 RID: 1942
	[ActionCategory(ActionCategory.Audio)]
	[Tooltip("Plays a Random Audio Clip at a position defined by a Game Object or a Vector3. If a position is defined, it takes priority over the game object. You can set the relative weight of the clips to control how often they are selected.")]
	public class PlayRandomSound : FsmStateAction
	{
		// Token: 0x06003A53 RID: 14931 RVA: 0x000FA87C File Offset: 0x000F8A7C
		public override void Reset()
		{
			this.gameObject = null;
			this.position = new FsmVector3
			{
				UseVariable = true
			};
			this.audioClips = new AudioClip[3];
			this.weights = new FsmFloat[]
			{
				1f,
				1f,
				1f
			};
			this.volume = 1f;
		}

		// Token: 0x06003A54 RID: 14932 RVA: 0x000FA8F4 File Offset: 0x000F8AF4
		public override void OnEnter()
		{
			this.DoPlayRandomClip();
			base.Finish();
		}

		// Token: 0x06003A55 RID: 14933 RVA: 0x000FA904 File Offset: 0x000F8B04
		private void DoPlayRandomClip()
		{
			if (this.audioClips.Length == 0)
			{
				return;
			}
			int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
			if (randomWeightedIndex != -1)
			{
				AudioClip audioClip = this.audioClips[randomWeightedIndex];
				if (audioClip != null)
				{
					if (!this.position.IsNone)
					{
						AudioSource.PlayClipAtPoint(audioClip, this.position.Value, this.volume.Value);
					}
					else
					{
						GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
						if (ownerDefaultTarget == null)
						{
							return;
						}
						AudioSource.PlayClipAtPoint(audioClip, ownerDefaultTarget.transform.position, this.volume.Value);
					}
				}
			}
		}

		// Token: 0x04002C19 RID: 11289
		public FsmOwnerDefault gameObject;

		// Token: 0x04002C1A RID: 11290
		public FsmVector3 position;

		// Token: 0x04002C1B RID: 11291
		[CompoundArray("Audio Clips", "Audio Clip", "Weight")]
		public AudioClip[] audioClips;

		// Token: 0x04002C1C RID: 11292
		[HasFloatSlider(0f, 1f)]
		public FsmFloat[] weights;

		// Token: 0x04002C1D RID: 11293
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume = 1f;
	}
}
