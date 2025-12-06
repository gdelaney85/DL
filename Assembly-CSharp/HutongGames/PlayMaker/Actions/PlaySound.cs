using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000797 RID: 1943
	[ActionCategory(ActionCategory.Audio)]
	[Tooltip("Plays an Audio Clip at a position defined by a Game Object or Vector3. If a position is defined, it takes priority over the game object. This action doesn't require an Audio Source component, but offers less control than Audio actions.")]
	public class PlaySound : FsmStateAction
	{
		// Token: 0x06003A57 RID: 14935 RVA: 0x000FA9CC File Offset: 0x000F8BCC
		public override void Reset()
		{
			this.gameObject = null;
			this.position = new FsmVector3
			{
				UseVariable = true
			};
			this.clip = null;
			this.volume = 1f;
		}

		// Token: 0x06003A58 RID: 14936 RVA: 0x000FAA0C File Offset: 0x000F8C0C
		public override void OnEnter()
		{
			this.DoPlaySound();
			base.Finish();
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x000FAA1C File Offset: 0x000F8C1C
		private void DoPlaySound()
		{
			AudioClip x = this.clip.Value as AudioClip;
			if (x == null)
			{
				this.LogWarning("Missing Audio Clip!");
				return;
			}
			if (!this.position.IsNone)
			{
				AudioSource.PlayClipAtPoint(x, this.position.Value, this.volume.Value);
			}
			else
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				AudioSource.PlayClipAtPoint(x, ownerDefaultTarget.transform.position, this.volume.Value);
			}
		}

		// Token: 0x04002C1E RID: 11294
		public FsmOwnerDefault gameObject;

		// Token: 0x04002C1F RID: 11295
		public FsmVector3 position;

		// Token: 0x04002C20 RID: 11296
		[Title("Audio Clip")]
		[RequiredField]
		[ObjectType(typeof(AudioClip))]
		public FsmObject clip;

		// Token: 0x04002C21 RID: 11297
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume = 1f;
	}
}
