using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000732 RID: 1842
	[Tooltip("Tests if a Game Object's Rigid Body is sleeping.")]
	[ActionCategory(ActionCategory.Physics)]
	public class IsSleeping : ComponentAction<Rigidbody>
	{
		// Token: 0x0600389D RID: 14493 RVA: 0x000F3070 File Offset: 0x000F1270
		public override void Reset()
		{
			this.gameObject = null;
			this.trueEvent = null;
			this.falseEvent = null;
			this.store = null;
			this.everyFrame = false;
		}

		// Token: 0x0600389E RID: 14494 RVA: 0x000F3098 File Offset: 0x000F1298
		public override void OnEnter()
		{
			this.DoIsSleeping();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x000F30B4 File Offset: 0x000F12B4
		public override void OnUpdate()
		{
			this.DoIsSleeping();
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x000F30BC File Offset: 0x000F12BC
		private void DoIsSleeping()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (base.UpdateCache(ownerDefaultTarget))
			{
				bool flag = base.rigidbody.IsSleeping();
				this.store.Value = flag;
				base.Fsm.Event((!flag) ? this.falseEvent : this.trueEvent);
			}
		}

		// Token: 0x040029DC RID: 10716
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029DD RID: 10717
		public FsmEvent trueEvent;

		// Token: 0x040029DE RID: 10718
		public FsmEvent falseEvent;

		// Token: 0x040029DF RID: 10719
		[UIHint(UIHint.Variable)]
		public FsmBool store;

		// Token: 0x040029E0 RID: 10720
		public bool everyFrame;
	}
}
