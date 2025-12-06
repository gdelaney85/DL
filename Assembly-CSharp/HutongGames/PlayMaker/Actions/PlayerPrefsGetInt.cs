using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079C RID: 1948
	[ActionCategory("PlayerPrefs")]
	[Tooltip("Returns the value corresponding to key in the preference file if it exists.")]
	public class PlayerPrefsGetInt : FsmStateAction
	{
		// Token: 0x06003A67 RID: 14951 RVA: 0x000FAC68 File Offset: 0x000F8E68
		public override void Reset()
		{
			this.keys = new FsmString[1];
			this.variables = new FsmInt[1];
		}

		// Token: 0x06003A68 RID: 14952 RVA: 0x000FAC84 File Offset: 0x000F8E84
		public override void OnEnter()
		{
			for (int i = 0; i < this.keys.Length; i++)
			{
				if (!this.keys[i].IsNone || !this.keys[i].Value.Equals(string.Empty))
				{
					this.variables[i].Value = PlayerPrefs.GetInt(this.keys[i].Value, (!this.variables[i].IsNone) ? this.variables[i].Value : 0);
				}
			}
			base.Finish();
		}

		// Token: 0x04002C26 RID: 11302
		[Tooltip("Case sensitive key.")]
		[CompoundArray("Count", "Key", "Variable")]
		public FsmString[] keys;

		// Token: 0x04002C27 RID: 11303
		[UIHint(UIHint.Variable)]
		public FsmInt[] variables;
	}
}
