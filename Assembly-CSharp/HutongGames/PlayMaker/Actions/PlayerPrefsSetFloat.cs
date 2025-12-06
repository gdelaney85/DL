using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079F RID: 1951
	[ActionCategory("PlayerPrefs")]
	[Tooltip("Sets the value of the preference identified by key.")]
	public class PlayerPrefsSetFloat : FsmStateAction
	{
		// Token: 0x06003A70 RID: 14960 RVA: 0x000FAE94 File Offset: 0x000F9094
		public override void Reset()
		{
			this.keys = new FsmString[1];
			this.values = new FsmFloat[1];
		}

		// Token: 0x06003A71 RID: 14961 RVA: 0x000FAEB0 File Offset: 0x000F90B0
		public override void OnEnter()
		{
			for (int i = 0; i < this.keys.Length; i++)
			{
				if (!this.keys[i].IsNone || !this.keys[i].Value.Equals(string.Empty))
				{
					PlayerPrefs.SetFloat(this.keys[i].Value, (!this.values[i].IsNone) ? this.values[i].Value : 0f);
				}
			}
			base.Finish();
		}

		// Token: 0x04002C2E RID: 11310
		[CompoundArray("Count", "Key", "Value")]
		[Tooltip("Case sensitive key.")]
		public FsmString[] keys;

		// Token: 0x04002C2F RID: 11311
		public FsmFloat[] values;
	}
}
