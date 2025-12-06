using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000702 RID: 1794
	[Tooltip("Gets the Game Object that owns the FSM and stores it in a game object variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetOwner : FsmStateAction
	{
		// Token: 0x060037CF RID: 14287 RVA: 0x000F0E30 File Offset: 0x000EF030
		public override void Reset()
		{
			this.storeGameObject = null;
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x000F0E3C File Offset: 0x000EF03C
		public override void OnEnter()
		{
			this.storeGameObject.Value = base.Owner;
			base.Finish();
		}

		// Token: 0x0400291B RID: 10523
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeGameObject;
	}
}
