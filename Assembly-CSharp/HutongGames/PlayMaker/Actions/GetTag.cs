using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000716 RID: 1814
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets a Game Object's Tag and stores it in a String Variable.")]
	public class GetTag : FsmStateAction
	{
		// Token: 0x06003825 RID: 14373 RVA: 0x000F1B2C File Offset: 0x000EFD2C
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003826 RID: 14374 RVA: 0x000F1B44 File Offset: 0x000EFD44
		public override void OnEnter()
		{
			this.DoGetTag();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003827 RID: 14375 RVA: 0x000F1B60 File Offset: 0x000EFD60
		public override void OnUpdate()
		{
			this.DoGetTag();
		}

		// Token: 0x06003828 RID: 14376 RVA: 0x000F1B68 File Offset: 0x000EFD68
		private void DoGetTag()
		{
			if (this.gameObject.Value == null)
			{
				return;
			}
			this.storeResult.Value = this.gameObject.Value.tag;
		}

		// Token: 0x04002961 RID: 10593
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002962 RID: 10594
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x04002963 RID: 10595
		public bool everyFrame;
	}
}
