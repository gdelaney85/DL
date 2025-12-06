using System;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000561 RID: 1377
	public enum CommandQueueErrorType
	{
		// Token: 0x0400214A RID: 8522
		HttpResponse,
		// Token: 0x0400214B RID: 8523
		InvalidJson,
		// Token: 0x0400214C RID: 8524
		ResponseJson,
		// Token: 0x0400214D RID: 8525
		SessionLost,
		// Token: 0x0400214E RID: 8526
		OutOfSync,
		// Token: 0x0400214F RID: 8527
		Exception,
		// Token: 0x04002150 RID: 8528
		ClockChange
	}
}
