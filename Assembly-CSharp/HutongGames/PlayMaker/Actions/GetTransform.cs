using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071C RID: 1820
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets a Game Object's Transform and stores it in an Object Variable.")]
	public class GetTransform : FsmStateAction
	{
		// Token: 0x0600383C RID: 14396 RVA: 0x000F2068 File Offset: 0x000F0268
		public override void Reset()
		{
			this.gameObject = new FsmGameObject
			{
				UseVariable = true
			};
			this.storeTransform = null;
			this.everyFrame = false;
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x000F2098 File Offset: 0x000F0298
		public override void OnEnter()
		{
			this.DoGetGameObjectName();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x000F20B4 File Offset: 0x000F02B4
		public override void OnUpdate()
		{
			this.DoGetGameObjectName();
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x000F20BC File Offset: 0x000F02BC
		private void DoGetGameObjectName()
		{
			GameObject value = this.gameObject.Value;
			this.storeTransform.Value = ((!(value != null)) ? null : value.transform);
		}

		// Token: 0x04002981 RID: 10625
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002982 RID: 10626
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[ObjectType(typeof(Transform))]
		public FsmObject storeTransform;

		// Token: 0x04002983 RID: 10627
		public bool everyFrame;
	}
}
