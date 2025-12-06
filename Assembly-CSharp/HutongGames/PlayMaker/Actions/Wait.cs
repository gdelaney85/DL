using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000883 RID: 2179
	[ActionCategory(ActionCategory.Time)]
	[Tooltip("Delays a State from finishing by the specified time. NOTE: Other actions continue, but FINISHED can't happen before Time.")]
	public class Wait : FsmStateAction
	{
		// Token: 0x06003E6A RID: 15978 RVA: 0x001083AC File Offset: 0x001065AC
		public override void Reset()
		{
			this.time = 1f;
			this.finishEvent = null;
			this.realTime = false;
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x001083CC File Offset: 0x001065CC
		public override void OnEnter()
		{
			if (this.time.Value <= 0f)
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
				return;
			}
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.timer = 0f;
		}

		// Token: 0x06003E6C RID: 15980 RVA: 0x0010841C File Offset: 0x0010661C
		public override void OnUpdate()
		{
			if (this.realTime)
			{
				this.timer = FsmTime.RealtimeSinceStartup - this.startTime;
			}
			else
			{
				this.timer += Time.deltaTime;
			}
			if (this.timer >= this.time.Value)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
		}

		// Token: 0x04003028 RID: 12328
		[RequiredField]
		public FsmFloat time;

		// Token: 0x04003029 RID: 12329
		public FsmEvent finishEvent;

		// Token: 0x0400302A RID: 12330
		public bool realTime;

		// Token: 0x0400302B RID: 12331
		private float startTime;

		// Token: 0x0400302C RID: 12332
		private float timer;
	}
}
