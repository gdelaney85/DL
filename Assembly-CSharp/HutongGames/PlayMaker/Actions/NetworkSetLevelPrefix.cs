using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000761 RID: 1889
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Set the level prefix which will then be prefixed to all network ViewID numbers.\n\nThis prevents old network updates from straying into a new level from the previous level.\n\nThis can be set to any number and then incremented with each new level load. This doesn't add overhead to network traffic but just diminishes the pool of network ViewID numbers a little bit.")]
	public class NetworkSetLevelPrefix : FsmStateAction
	{
		// Token: 0x06003955 RID: 14677 RVA: 0x000F5E50 File Offset: 0x000F4050
		public override void Reset()
		{
			this.levelPrefix = null;
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x000F5E5C File Offset: 0x000F405C
		public override void OnEnter()
		{
			if (this.levelPrefix.IsNone)
			{
				this.LogError("Network LevelPrefix not set");
				return;
			}
			Network.SetLevelPrefix(this.levelPrefix.Value);
			base.Finish();
		}

		// Token: 0x04002ACA RID: 10954
		[Tooltip("The level prefix which will then be prefixed to all network ViewID numbers.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt levelPrefix;
	}
}
