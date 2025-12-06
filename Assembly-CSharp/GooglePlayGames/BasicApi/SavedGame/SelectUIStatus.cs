using System;

namespace GooglePlayGames.BasicApi.SavedGame
{
	// Token: 0x02000106 RID: 262
	public enum SelectUIStatus
	{
		// Token: 0x04000776 RID: 1910
		SavedGameSelected = 1,
		// Token: 0x04000777 RID: 1911
		UserClosedUI,
		// Token: 0x04000778 RID: 1912
		InternalError = -1,
		// Token: 0x04000779 RID: 1913
		TimeoutError = -2,
		// Token: 0x0400077A RID: 1914
		AuthenticationError = -3,
		// Token: 0x0400077B RID: 1915
		BadInputError = -4
	}
}
