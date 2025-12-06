using System;

namespace GooglePlayGames.BasicApi.SavedGame
{
	// Token: 0x02000109 RID: 265
	public interface ISavedGameMetadata
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060008CB RID: 2251
		bool IsOpen { get; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060008CC RID: 2252
		string Filename { get; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060008CD RID: 2253
		string Description { get; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060008CE RID: 2254
		string CoverImageURL { get; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060008CF RID: 2255
		TimeSpan TotalTimePlayed { get; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060008D0 RID: 2256
		DateTime LastModifiedTimestamp { get; }
	}
}
