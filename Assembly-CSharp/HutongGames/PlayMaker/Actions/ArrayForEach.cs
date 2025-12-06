using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200061A RID: 1562
	[Tooltip("Iterate through the items in an Array and run an FSM on each item. NOTE: The FSM has to Finish before being run on the next item.")]
	[ActionCategory(ActionCategory.Array)]
	public class ArrayForEach : RunFSMAction
	{
		// Token: 0x0600342A RID: 13354 RVA: 0x000E4040 File Offset: 0x000E2240
		public override void Reset()
		{
			this.array = null;
			this.fsmTemplateControl = new FsmTemplateControl();
			this.runFsm = null;
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x000E405C File Offset: 0x000E225C
		public override void Awake()
		{
			if (this.array != null && this.fsmTemplateControl.fsmTemplate != null && Application.isPlaying)
			{
				this.runFsm = base.Fsm.CreateSubFsm(this.fsmTemplateControl);
			}
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x000E40AC File Offset: 0x000E22AC
		public override void OnEnter()
		{
			if (this.array == null || this.runFsm == null)
			{
				base.Finish();
				return;
			}
			this.currentIndex = 0;
			this.StartFsm();
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x000E40E4 File Offset: 0x000E22E4
		public override void OnUpdate()
		{
			this.runFsm.Update();
			if (!this.runFsm.Finished)
			{
				return;
			}
			this.StartNextFsm();
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x000E4114 File Offset: 0x000E2314
		public override void OnFixedUpdate()
		{
			this.runFsm.LateUpdate();
			if (!this.runFsm.Finished)
			{
				return;
			}
			this.StartNextFsm();
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x000E4144 File Offset: 0x000E2344
		public override void OnLateUpdate()
		{
			this.runFsm.LateUpdate();
			if (!this.runFsm.Finished)
			{
				return;
			}
			this.StartNextFsm();
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x000E4174 File Offset: 0x000E2374
		private void StartNextFsm()
		{
			this.currentIndex++;
			this.StartFsm();
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x000E418C File Offset: 0x000E238C
		private void StartFsm()
		{
			while (this.currentIndex < this.array.Length)
			{
				this.DoStartFsm();
				if (!this.runFsm.Finished)
				{
					return;
				}
				this.currentIndex++;
			}
			base.Fsm.Event(this.finishEvent);
			base.Finish();
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x000E41F0 File Offset: 0x000E23F0
		private void DoStartFsm()
		{
			this.storeItem.SetValue(this.array.Values[this.currentIndex]);
			this.fsmTemplateControl.UpdateValues();
			this.fsmTemplateControl.ApplyOverrides(this.runFsm);
			this.runFsm.OnEnable();
			if (!this.runFsm.Started)
			{
				this.runFsm.Start();
			}
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x000E425C File Offset: 0x000E245C
		protected override void CheckIfFinished()
		{
		}

		// Token: 0x0400251D RID: 9501
		[Tooltip("Array to iterate through.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmArray array;

		// Token: 0x0400251E RID: 9502
		[HideTypeFilter]
		[MatchElementType("array")]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the item in a variable")]
		public FsmVar storeItem;

		// Token: 0x0400251F RID: 9503
		[ActionSection("Run FSM")]
		public FsmTemplateControl fsmTemplateControl = new FsmTemplateControl();

		// Token: 0x04002520 RID: 9504
		[Tooltip("Event to send after iterating through all items in the Array.")]
		public FsmEvent finishEvent;

		// Token: 0x04002521 RID: 9505
		private int currentIndex;
	}
}
