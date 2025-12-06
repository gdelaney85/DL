using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000700 RID: 1792
	[Tooltip("Gets the name of a Game Object and stores it in a String Variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetName : FsmStateAction
	{
		// Token: 0x060037C6 RID: 14278 RVA: 0x000F0C60 File Offset: 0x000EEE60
		public override void Reset()
		{
			this.gameObject = new FsmGameObject
			{
				UseVariable = true
			};
			this.storeName = null;
			this.everyFrame = false;
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x000F0C90 File Offset: 0x000EEE90
		public override void OnEnter()
		{
			this.DoGetGameObjectName();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x000F0CAC File Offset: 0x000EEEAC
		public override void OnUpdate()
		{
			this.DoGetGameObjectName();
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x000F0CB4 File Offset: 0x000EEEB4
		private void DoGetGameObjectName()
		{
			GameObject value = this.gameObject.Value;
			this.storeName.Value = ((!(value != null)) ? string.Empty : value.name);
		}

		// Token: 0x04002912 RID: 10514
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002913 RID: 10515
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString storeName;

		// Token: 0x04002914 RID: 10516
		public bool everyFrame;
	}
}
