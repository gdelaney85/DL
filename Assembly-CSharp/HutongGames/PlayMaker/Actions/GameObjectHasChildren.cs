using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006C6 RID: 1734
	[Tooltip("Tests if a GameObject has children.")]
	[ActionCategory(ActionCategory.Logic)]
	public class GameObjectHasChildren : FsmStateAction
	{
		// Token: 0x060036CA RID: 14026 RVA: 0x000ED998 File Offset: 0x000EBB98
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000ED9C0 File Offset: 0x000EBBC0
		public override void OnEnter()
		{
			this.DoHasChildren();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x000ED9DC File Offset: 0x000EBBDC
		public override void OnUpdate()
		{
			this.DoHasChildren();
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x000ED9E4 File Offset: 0x000EBBE4
		private void DoHasChildren()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			bool flag = ownerDefaultTarget.transform.childCount > 0;
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x040027E7 RID: 10215
		[RequiredField]
		[Tooltip("The GameObject to test.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027E8 RID: 10216
		[Tooltip("Event to send if the GameObject has children.")]
		public FsmEvent trueEvent;

		// Token: 0x040027E9 RID: 10217
		[Tooltip("Event to send if the GameObject does not have children.")]
		public FsmEvent falseEvent;

		// Token: 0x040027EA RID: 10218
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a bool variable.")]
		public FsmBool storeResult;

		// Token: 0x040027EB RID: 10219
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
