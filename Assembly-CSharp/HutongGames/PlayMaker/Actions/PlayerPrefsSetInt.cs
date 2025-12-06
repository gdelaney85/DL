using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A0 RID: 1952
	[ActionCategory("PlayerPrefs")]
	[Tooltip("Sets the value of the preference identified by key.")]
	public class PlayerPrefsSetInt : FsmStateAction
	{
		// Token: 0x06003A73 RID: 14963 RVA: 0x000FAF50 File Offset: 0x000F9150
		public override void Reset()
		{
			this.keys = new FsmString[1];
			this.values = new FsmInt[1];
		}

		// Token: 0x06003A74 RID: 14964 RVA: 0x000FAF6C File Offset: 0x000F916C
		public override void OnEnter()
		{
			for (int i = 0; i < this.keys.Length; i++)
			{
				if (!this.keys[i].IsNone || !this.keys[i].Value.Equals(string.Empty))
				{
					PlayerPrefs.SetInt(this.keys[i].Value, (!this.values[i].IsNone) ? this.values[i].Value : 0);
				}
			}
			base.Finish();
		}

		// Token: 0x04002C30 RID: 11312
		[CompoundArray("Count", "Key", "Value")]
		[Tooltip("Case sensitive key.")]
		public FsmString[] keys;

		// Token: 0x04002C31 RID: 11313
		public FsmInt[] values;
	}
}
