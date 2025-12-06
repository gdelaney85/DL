using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079A RID: 1946
	[Tooltip("Removes key and its corresponding value from the preferences.")]
	[ActionCategory("PlayerPrefs")]
	public class PlayerPrefsDeleteKey : FsmStateAction
	{
		// Token: 0x06003A61 RID: 14945 RVA: 0x000FAB34 File Offset: 0x000F8D34
		public override void Reset()
		{
			this.key = string.Empty;
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x000FAB48 File Offset: 0x000F8D48
		public override void OnEnter()
		{
			if (!this.key.IsNone && !this.key.Value.Equals(string.Empty))
			{
				PlayerPrefs.DeleteKey(this.key.Value);
			}
			base.Finish();
		}

		// Token: 0x04002C23 RID: 11299
		public FsmString key;
	}
}
