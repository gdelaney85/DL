using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080A RID: 2058
	[Tooltip("Sets the global sound volume.")]
	[ActionCategory(ActionCategory.Audio)]
	public class SetGameVolume : FsmStateAction
	{
		// Token: 0x06003C67 RID: 15463 RVA: 0x0010141C File Offset: 0x000FF61C
		public override void Reset()
		{
			this.volume = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x00101438 File Offset: 0x000FF638
		public override void OnEnter()
		{
			AudioListener.volume = this.volume.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x0010145C File Offset: 0x000FF65C
		public override void OnUpdate()
		{
			AudioListener.volume = this.volume.Value;
		}

		// Token: 0x04002E17 RID: 11799
		[RequiredField]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume;

		// Token: 0x04002E18 RID: 11800
		public bool everyFrame;
	}
}
