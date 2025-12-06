using System;

namespace GooglePlayGames.BasicApi.SavedGame
{
	// Token: 0x02000105 RID: 261
	public enum SavedGameRequestStatus
	{
		// Token: 0x04000770 RID: 1904
		Success = 1,
		// Token: 0x04000771 RID: 1905
		TimeoutError = -1,
		// Token: 0x04000772 RID: 1906
		InternalError = -2,
		// Token: 0x04000773 RID: 1907
		AuthenticationError = -3,
		// Token: 0x04000774 RID: 1908
		BadInputError = -4
	}
}
