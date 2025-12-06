using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079B RID: 1947
	[Tooltip("Returns the value corresponding to key in the preference file if it exists.")]
	[ActionCategory("PlayerPrefs")]
	public class PlayerPrefsGetFloat : FsmStateAction
	{
		// Token: 0x06003A64 RID: 14948 RVA: 0x000FABA0 File Offset: 0x000F8DA0
		public override void Reset()
		{
			this.keys = new FsmString[1];
			this.variables = new FsmFloat[1];
		}

		// Token: 0x06003A65 RID: 14949 RVA: 0x000FABBC File Offset: 0x000F8DBC
		public override void OnEnter()
		{
			for (int i = 0; i < this.keys.Length; i++)
			{
				if (!this.keys[i].IsNone || !this.keys[i].Value.Equals(string.Empty))
				{
					this.variables[i].Value = PlayerPrefs.GetFloat(this.keys[i].Value, (!this.variables[i].IsNone) ? this.variables[i].Value : 0f);
				}
			}
			base.Finish();
		}

		// Token: 0x04002C24 RID: 11300
		[Tooltip("Case sensitive key.")]
		[CompoundArray("Count", "Key", "Variable")]
		public FsmString[] keys;

		// Token: 0x04002C25 RID: 11301
		[UIHint(UIHint.Variable)]
		public FsmFloat[] variables;
	}
}
