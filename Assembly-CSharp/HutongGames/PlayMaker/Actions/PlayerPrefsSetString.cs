using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A1 RID: 1953
	[ActionCategory("PlayerPrefs")]
	[Tooltip("Sets the value of the preference identified by key.")]
	public class PlayerPrefsSetString : FsmStateAction
	{
		// Token: 0x06003A76 RID: 14966 RVA: 0x000FB008 File Offset: 0x000F9208
		public override void Reset()
		{
			this.keys = new FsmString[1];
			this.values = new FsmString[1];
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x000FB024 File Offset: 0x000F9224
		public override void OnEnter()
		{
			for (int i = 0; i < this.keys.Length; i++)
			{
				if (!this.keys[i].IsNone || !this.keys[i].Value.Equals(string.Empty))
				{
					PlayerPrefs.SetString(this.keys[i].Value, (!this.values[i].IsNone) ? this.values[i].Value : string.Empty);
				}
			}
			base.Finish();
		}

		// Token: 0x04002C32 RID: 11314
		[CompoundArray("Count", "Key", "Value")]
		[Tooltip("Case sensitive key.")]
		public FsmString[] keys;

		// Token: 0x04002C33 RID: 11315
		public FsmString[] values;
	}
}
