using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083B RID: 2107
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Starts location service updates. Last location coordinates can be retrieved with GetLocationInfo.")]
	public class StartLocationServiceUpdates : FsmStateAction
	{
		// Token: 0x06003D42 RID: 15682 RVA: 0x001044FC File Offset: 0x001026FC
		public override void Reset()
		{
			this.maxWait = 20f;
			this.desiredAccuracy = 10f;
			this.updateDistance = 10f;
			this.successEvent = null;
			this.failedEvent = null;
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x00104548 File Offset: 0x00102748
		public override void OnEnter()
		{
			base.Finish();
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x00104550 File Offset: 0x00102750
		public override void OnUpdate()
		{
		}

		// Token: 0x04002EE3 RID: 12003
		[Tooltip("Maximum time to wait in seconds before failing.")]
		public FsmFloat maxWait;

		// Token: 0x04002EE4 RID: 12004
		public FsmFloat desiredAccuracy;

		// Token: 0x04002EE5 RID: 12005
		public FsmFloat updateDistance;

		// Token: 0x04002EE6 RID: 12006
		[Tooltip("Event to send when the location services have started.")]
		public FsmEvent successEvent;

		// Token: 0x04002EE7 RID: 12007
		[Tooltip("Event to send if the location services fail to start.")]
		public FsmEvent failedEvent;
	}
}
