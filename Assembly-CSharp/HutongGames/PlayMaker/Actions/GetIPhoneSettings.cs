using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F0 RID: 1776
	[Tooltip("Get various iPhone settings.")]
	[ActionCategory(ActionCategory.Device)]
	public class GetIPhoneSettings : FsmStateAction
	{
		// Token: 0x06003785 RID: 14213 RVA: 0x000F0374 File Offset: 0x000EE574
		public override void Reset()
		{
			this.getScreenCanDarken = null;
			this.getUniqueIdentifier = null;
			this.getName = null;
			this.getModel = null;
			this.getSystemName = null;
			this.getGeneration = null;
		}

		// Token: 0x06003786 RID: 14214 RVA: 0x000F03AC File Offset: 0x000EE5AC
		public override void OnEnter()
		{
			base.Finish();
		}

		// Token: 0x040028DE RID: 10462
		[Tooltip("Allows device to fall into 'sleep' state with screen being dim if no touches occurred. Default value is true.")]
		[UIHint(UIHint.Variable)]
		public FsmBool getScreenCanDarken;

		// Token: 0x040028DF RID: 10463
		[Tooltip("A unique device identifier string. It is guaranteed to be unique for every device (Read Only).")]
		[UIHint(UIHint.Variable)]
		public FsmString getUniqueIdentifier;

		// Token: 0x040028E0 RID: 10464
		[Tooltip("The user defined name of the device (Read Only).")]
		[UIHint(UIHint.Variable)]
		public FsmString getName;

		// Token: 0x040028E1 RID: 10465
		[UIHint(UIHint.Variable)]
		[Tooltip("The model of the device (Read Only).")]
		public FsmString getModel;

		// Token: 0x040028E2 RID: 10466
		[Tooltip("The name of the operating system running on the device (Read Only).")]
		[UIHint(UIHint.Variable)]
		public FsmString getSystemName;

		// Token: 0x040028E3 RID: 10467
		[Tooltip("The generation of the device (Read Only).")]
		[UIHint(UIHint.Variable)]
		public FsmString getGeneration;
	}
}
