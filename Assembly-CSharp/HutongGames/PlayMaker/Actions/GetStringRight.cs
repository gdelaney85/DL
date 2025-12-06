using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000713 RID: 1811
	[ActionCategory(ActionCategory.String)]
	[Tooltip("Gets the Right n characters from a String.")]
	public class GetStringRight : FsmStateAction
	{
		// Token: 0x06003817 RID: 14359 RVA: 0x000F1920 File Offset: 0x000EFB20
		public override void Reset()
		{
			this.stringVariable = null;
			this.charCount = 0;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x000F1944 File Offset: 0x000EFB44
		public override void OnEnter()
		{
			this.DoGetStringRight();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003819 RID: 14361 RVA: 0x000F1960 File Offset: 0x000EFB60
		public override void OnUpdate()
		{
			this.DoGetStringRight();
		}

		// Token: 0x0600381A RID: 14362 RVA: 0x000F1968 File Offset: 0x000EFB68
		private void DoGetStringRight()
		{
			if (this.stringVariable.IsNone)
			{
				return;
			}
			if (this.storeResult.IsNone)
			{
				return;
			}
			string value = this.stringVariable.Value;
			int num = Mathf.Clamp(this.charCount.Value, 0, value.Length);
			this.storeResult.Value = value.Substring(value.Length - num, num);
		}

		// Token: 0x04002955 RID: 10581
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x04002956 RID: 10582
		[Tooltip("Number of characters to get.")]
		public FsmInt charCount;

		// Token: 0x04002957 RID: 10583
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x04002958 RID: 10584
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
