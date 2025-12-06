using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006C5 RID: 1733
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if a Game Object has a tag.")]
	public class GameObjectCompareTag : FsmStateAction
	{
		// Token: 0x060036C5 RID: 14021 RVA: 0x000ED8C4 File Offset: 0x000EBAC4
		public override void Reset()
		{
			this.gameObject = null;
			this.tag = "Untagged";
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x000ED8FC File Offset: 0x000EBAFC
		public override void OnEnter()
		{
			this.DoCompareTag();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x000ED918 File Offset: 0x000EBB18
		public override void OnUpdate()
		{
			this.DoCompareTag();
		}

		// Token: 0x060036C8 RID: 14024 RVA: 0x000ED920 File Offset: 0x000EBB20
		private void DoCompareTag()
		{
			bool flag = false;
			if (this.gameObject.Value != null)
			{
				flag = this.gameObject.Value.CompareTag(this.tag.Value);
			}
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x040027E1 RID: 10209
		[RequiredField]
		[Tooltip("The GameObject to test.")]
		public FsmGameObject gameObject;

		// Token: 0x040027E2 RID: 10210
		[Tooltip("The Tag to check for.")]
		[RequiredField]
		[UIHint(UIHint.Tag)]
		public FsmString tag;

		// Token: 0x040027E3 RID: 10211
		[Tooltip("Event to send if the GameObject has the Tag.")]
		public FsmEvent trueEvent;

		// Token: 0x040027E4 RID: 10212
		[Tooltip("Event to send if the GameObject does not have the Tag.")]
		public FsmEvent falseEvent;

		// Token: 0x040027E5 RID: 10213
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a Bool variable.")]
		public FsmBool storeResult;

		// Token: 0x040027E6 RID: 10214
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
