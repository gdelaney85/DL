using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079E RID: 1950
	[ActionCategory("PlayerPrefs")]
	[Tooltip("Returns true if key exists in the preferences.")]
	public class PlayerPrefsHasKey : FsmStateAction
	{
		// Token: 0x06003A6D RID: 14957 RVA: 0x000FADF4 File Offset: 0x000F8FF4
		public override void Reset()
		{
			this.key = string.Empty;
		}

		// Token: 0x06003A6E RID: 14958 RVA: 0x000FAE08 File Offset: 0x000F9008
		public override void OnEnter()
		{
			base.Finish();
			if (!this.key.IsNone && !this.key.Value.Equals(string.Empty))
			{
				this.variable.Value = PlayerPrefs.HasKey(this.key.Value);
			}
			base.Fsm.Event((!this.variable.Value) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x04002C2A RID: 11306
		[RequiredField]
		public FsmString key;

		// Token: 0x04002C2B RID: 11307
		[UIHint(UIHint.Variable)]
		[Title("Store Result")]
		public FsmBool variable;

		// Token: 0x04002C2C RID: 11308
		[Tooltip("Event to send if key exists.")]
		public FsmEvent trueEvent;

		// Token: 0x04002C2D RID: 11309
		[Tooltip("Event to send if key does not exist.")]
		public FsmEvent falseEvent;
	}
}
