using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000799 RID: 1945
	[Tooltip("Removes all keys and values from the preferences. Use with caution.")]
	[ActionCategory("PlayerPrefs")]
	public class PlayerPrefsDeleteAll : FsmStateAction
	{
		// Token: 0x06003A5E RID: 14942 RVA: 0x000FAB18 File Offset: 0x000F8D18
		public override void Reset()
		{
		}

		// Token: 0x06003A5F RID: 14943 RVA: 0x000FAB1C File Offset: 0x000F8D1C
		public override void OnEnter()
		{
			PlayerPrefs.DeleteAll();
			base.Finish();
		}
	}
}
