using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BB RID: 1979
	[ActionCategory(ActionCategory.Time)]
	[Tooltip("Delays a State from finishing by a random time. NOTE: Other actions continue, but FINISHED can't happen before Time.")]
	public class RandomWait : FsmStateAction
	{
		// Token: 0x06003B00 RID: 15104 RVA: 0x000FC50C File Offset: 0x000FA70C
		public override void Reset()
		{
			this.min = 0f;
			this.max = 1f;
			this.finishEvent = null;
			this.realTime = false;
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x000FC548 File Offset: 0x000FA748
		public override void OnEnter()
		{
			this.time = UnityEngine.Random.Range(this.min.Value, this.max.Value);
			if (this.time <= 0f)
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
				return;
			}
			this.startTime = FsmTime.RealtimeSinceStartup;
			this.timer = 0f;
		}

		// Token: 0x06003B02 RID: 15106 RVA: 0x000FC5B4 File Offset: 0x000FA7B4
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
			if (this.timer >= this.time)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
		}

		// Token: 0x04002C92 RID: 11410
		[RequiredField]
		[Tooltip("Minimum amount of time to wait.")]
		public FsmFloat min;

		// Token: 0x04002C93 RID: 11411
		[RequiredField]
		[Tooltip("Maximum amount of time to wait.")]
		public FsmFloat max;

		// Token: 0x04002C94 RID: 11412
		[Tooltip("Event to send when timer is finished.")]
		public FsmEvent finishEvent;

		// Token: 0x04002C95 RID: 11413
		[Tooltip("Ignore time scale.")]
		public bool realTime;

		// Token: 0x04002C96 RID: 11414
		private float startTime;

		// Token: 0x04002C97 RID: 11415
		private float timer;

		// Token: 0x04002C98 RID: 11416
		private float time;
	}
}
