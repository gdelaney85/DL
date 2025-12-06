using System;

namespace GooglePlayGames.BasicApi.SavedGame
{
	// Token: 0x02000EB4 RID: 3764
	// (Invoke) Token: 0x0600708E RID: 28814
	public delegate void ConflictCallback(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData);
}
