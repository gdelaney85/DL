using System;

namespace Facebook.Unity
{
	// Token: 0x0200008A RID: 138
	internal abstract class MethodCall<T> where T : IResult
	{
		// Token: 0x060005AA RID: 1450 RVA: 0x0001E2F8 File Offset: 0x0001C4F8
		public MethodCall(FacebookBase facebookImpl, string methodName)
		{
			this.Parameters = new MethodArguments();
			this.FacebookImpl = facebookImpl;
			this.MethodName = methodName;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001E324 File Offset: 0x0001C524
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0001E32C File Offset: 0x0001C52C
		public string MethodName { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001E338 File Offset: 0x0001C538
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0001E340 File Offset: 0x0001C540
		public FacebookDelegate<T> Callback { protected get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001E34C File Offset: 0x0001C54C
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0001E354 File Offset: 0x0001C554
		protected FacebookBase FacebookImpl { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001E360 File Offset: 0x0001C560
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0001E368 File Offset: 0x0001C568
		protected MethodArguments Parameters { get; set; }

		// Token: 0x060005B3 RID: 1459
		public abstract void Call(MethodArguments args = null);
	}
}
