using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000701 RID: 1793
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Each time this action is called it gets the next child of a GameObject. This lets you quickly loop through all the children of an object to perform actions on them. NOTE: To find a specific child use Find Child.")]
	public class GetNextChild : FsmStateAction
	{
		// Token: 0x060037CB RID: 14283 RVA: 0x000F0CFC File Offset: 0x000EEEFC
		public override void Reset()
		{
			this.gameObject = null;
			this.storeNextChild = null;
			this.loopEvent = null;
			this.finishedEvent = null;
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x000F0D1C File Offset: 0x000EEF1C
		public override void OnEnter()
		{
			this.DoGetNextChild(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x000F0D3C File Offset: 0x000EEF3C
		private void DoGetNextChild(GameObject parent)
		{
			if (parent == null)
			{
				return;
			}
			if (this.go != parent)
			{
				this.go = parent;
				this.nextChildIndex = 0;
			}
			if (this.nextChildIndex >= this.go.transform.childCount)
			{
				this.nextChildIndex = 0;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			this.storeNextChild.Value = parent.transform.GetChild(this.nextChildIndex).gameObject;
			if (this.nextChildIndex >= this.go.transform.childCount)
			{
				this.nextChildIndex = 0;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			this.nextChildIndex++;
			if (this.loopEvent != null)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x04002915 RID: 10517
		[Tooltip("The parent GameObject. Note, if GameObject changes, this action will reset and start again at the first child.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002916 RID: 10518
		[RequiredField]
		[Tooltip("Store the next child in a GameObject variable.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeNextChild;

		// Token: 0x04002917 RID: 10519
		[Tooltip("Event to send to get the next child.")]
		public FsmEvent loopEvent;

		// Token: 0x04002918 RID: 10520
		[Tooltip("Event to send when there are no more children.")]
		public FsmEvent finishedEvent;

		// Token: 0x04002919 RID: 10521
		private GameObject go;

		// Token: 0x0400291A RID: 10522
		private int nextChildIndex;
	}
}
