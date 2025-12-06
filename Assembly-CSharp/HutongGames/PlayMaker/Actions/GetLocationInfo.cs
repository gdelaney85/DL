using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F6 RID: 1782
	[Tooltip("Gets Location Info from a mobile device. NOTE: Use StartLocationService before trying to get location info.")]
	[ActionCategory(ActionCategory.Device)]
	public class GetLocationInfo : FsmStateAction
	{
		// Token: 0x0600379B RID: 14235 RVA: 0x000F05B0 File Offset: 0x000EE7B0
		public override void Reset()
		{
			this.longitude = null;
			this.latitude = null;
			this.altitude = null;
			this.horizontalAccuracy = null;
			this.verticalAccuracy = null;
			this.errorEvent = null;
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x000F05E8 File Offset: 0x000EE7E8
		public override void OnEnter()
		{
			this.DoGetLocationInfo();
			base.Finish();
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x000F05F8 File Offset: 0x000EE7F8
		private void DoGetLocationInfo()
		{
		}

		// Token: 0x040028F1 RID: 10481
		[UIHint(UIHint.Variable)]
		public FsmVector3 vectorPosition;

		// Token: 0x040028F2 RID: 10482
		[UIHint(UIHint.Variable)]
		public FsmFloat longitude;

		// Token: 0x040028F3 RID: 10483
		[UIHint(UIHint.Variable)]
		public FsmFloat latitude;

		// Token: 0x040028F4 RID: 10484
		[UIHint(UIHint.Variable)]
		public FsmFloat altitude;

		// Token: 0x040028F5 RID: 10485
		[UIHint(UIHint.Variable)]
		public FsmFloat horizontalAccuracy;

		// Token: 0x040028F6 RID: 10486
		[UIHint(UIHint.Variable)]
		public FsmFloat verticalAccuracy;

		// Token: 0x040028F7 RID: 10487
		[Tooltip("Event to send if the location cannot be queried.")]
		public FsmEvent errorEvent;
	}
}
