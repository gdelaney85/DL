using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006C8 RID: 1736
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if a GameObject Variable has a null value. E.g., If the FindGameObject action failed to find an object.")]
	public class GameObjectIsNull : FsmStateAction
	{
		// Token: 0x060036D3 RID: 14035 RVA: 0x000EDB18 File Offset: 0x000EBD18
		public override void Reset()
		{
			this.gameObject = null;
			this.isNull = null;
			this.isNotNull = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060036D4 RID: 14036 RVA: 0x000EDB40 File Offset: 0x000EBD40
		public override void OnEnter()
		{
			this.DoIsGameObjectNull();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036D5 RID: 14037 RVA: 0x000EDB5C File Offset: 0x000EBD5C
		public override void OnUpdate()
		{
			this.DoIsGameObjectNull();
		}

		// Token: 0x060036D6 RID: 14038 RVA: 0x000EDB64 File Offset: 0x000EBD64
		private void DoIsGameObjectNull()
		{
			bool flag = this.gameObject.Value == null;
			if (this.storeResult != null)
			{
				this.storeResult.Value = flag;
			}
			base.Fsm.Event((!flag) ? this.isNotNull : this.isNull);
		}

		// Token: 0x040027F1 RID: 10225
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The GameObject variable to test.")]
		public FsmGameObject gameObject;

		// Token: 0x040027F2 RID: 10226
		[Tooltip("Event to send if the GamObject is null.")]
		public FsmEvent isNull;

		// Token: 0x040027F3 RID: 10227
		[Tooltip("Event to send if the GamObject is NOT null.")]
		public FsmEvent isNotNull;

		// Token: 0x040027F4 RID: 10228
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a bool variable.")]
		public FsmBool storeResult;

		// Token: 0x040027F5 RID: 10229
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
