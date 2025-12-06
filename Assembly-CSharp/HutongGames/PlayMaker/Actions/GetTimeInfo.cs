using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000718 RID: 1816
	[Tooltip("Gets various useful Time measurements.")]
	[ActionCategory(ActionCategory.Time)]
	public class GetTimeInfo : FsmStateAction
	{
		// Token: 0x0600382D RID: 14381 RVA: 0x000F1C20 File Offset: 0x000EFE20
		public override void Reset()
		{
			this.getInfo = GetTimeInfo.TimeInfo.TimeSinceLevelLoad;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x000F1C38 File Offset: 0x000EFE38
		public override void OnEnter()
		{
			this.DoGetTimeInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x000F1C54 File Offset: 0x000EFE54
		public override void OnUpdate()
		{
			this.DoGetTimeInfo();
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x000F1C5C File Offset: 0x000EFE5C
		private void DoGetTimeInfo()
		{
			switch (this.getInfo)
			{
			case GetTimeInfo.TimeInfo.DeltaTime:
				this.storeValue.Value = Time.deltaTime;
				break;
			case GetTimeInfo.TimeInfo.TimeScale:
				this.storeValue.Value = Time.timeScale;
				break;
			case GetTimeInfo.TimeInfo.SmoothDeltaTime:
				this.storeValue.Value = Time.smoothDeltaTime;
				break;
			case GetTimeInfo.TimeInfo.TimeInCurrentState:
				this.storeValue.Value = base.State.StateTime;
				break;
			case GetTimeInfo.TimeInfo.TimeSinceStartup:
				this.storeValue.Value = Time.time;
				break;
			case GetTimeInfo.TimeInfo.TimeSinceLevelLoad:
				this.storeValue.Value = Time.timeSinceLevelLoad;
				break;
			case GetTimeInfo.TimeInfo.RealTimeSinceStartup:
				this.storeValue.Value = FsmTime.RealtimeSinceStartup;
				break;
			case GetTimeInfo.TimeInfo.RealTimeInCurrentState:
				this.storeValue.Value = FsmTime.RealtimeSinceStartup - base.State.RealStartTime;
				break;
			default:
				this.storeValue.Value = 0f;
				break;
			}
		}

		// Token: 0x04002966 RID: 10598
		public GetTimeInfo.TimeInfo getInfo;

		// Token: 0x04002967 RID: 10599
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeValue;

		// Token: 0x04002968 RID: 10600
		public bool everyFrame;

		// Token: 0x02000719 RID: 1817
		public enum TimeInfo
		{
			// Token: 0x0400296A RID: 10602
			DeltaTime,
			// Token: 0x0400296B RID: 10603
			TimeScale,
			// Token: 0x0400296C RID: 10604
			SmoothDeltaTime,
			// Token: 0x0400296D RID: 10605
			TimeInCurrentState,
			// Token: 0x0400296E RID: 10606
			TimeSinceStartup,
			// Token: 0x0400296F RID: 10607
			TimeSinceLevelLoad,
			// Token: 0x04002970 RID: 10608
			RealTimeSinceStartup,
			// Token: 0x04002971 RID: 10609
			RealTimeInCurrentState
		}
	}
}
