using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F5 RID: 1781
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets a Game Object's Layer and stores it in an Int Variable.")]
	public class GetLayer : FsmStateAction
	{
		// Token: 0x06003796 RID: 14230 RVA: 0x000F052C File Offset: 0x000EE72C
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x000F0544 File Offset: 0x000EE744
		public override void OnEnter()
		{
			this.DoGetLayer();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x000F0560 File Offset: 0x000EE760
		public override void OnUpdate()
		{
			this.DoGetLayer();
		}

		// Token: 0x06003799 RID: 14233 RVA: 0x000F0568 File Offset: 0x000EE768
		private void DoGetLayer()
		{
			if (this.gameObject.Value == null)
			{
				return;
			}
			this.storeResult.Value = this.gameObject.Value.layer;
		}

		// Token: 0x040028EE RID: 10478
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x040028EF RID: 10479
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeResult;

		// Token: 0x040028F0 RID: 10480
		public bool everyFrame;
	}
}
