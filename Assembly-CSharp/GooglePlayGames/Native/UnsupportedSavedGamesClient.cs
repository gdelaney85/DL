using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native
{
	// Token: 0x020001EF RID: 495
	internal class UnsupportedSavedGamesClient : ISavedGameClient
	{
		// Token: 0x06001041 RID: 4161 RVA: 0x00031D04 File Offset: 0x0002FF04
		public UnsupportedSavedGamesClient(string message)
		{
			this.mMessage = Misc.CheckNotNull<string>(message);
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00031D18 File Offset: 0x0002FF18
		public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
		{
			throw new NotImplementedException(this.mMessage);
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x00031D28 File Offset: 0x0002FF28
		public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
			throw new NotImplementedException(this.mMessage);
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x00031D38 File Offset: 0x0002FF38
		public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback)
		{
			throw new NotImplementedException(this.mMessage);
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x00031D48 File Offset: 0x0002FF48
		public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback)
		{
			throw new NotImplementedException(this.mMessage);
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x00031D58 File Offset: 0x0002FF58
		public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
		{
			throw new NotImplementedException(this.mMessage);
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x00031D68 File Offset: 0x0002FF68
		public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback)
		{
			throw new NotImplementedException(this.mMessage);
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00031D78 File Offset: 0x0002FF78
		public void Delete(ISavedGameMetadata metadata)
		{
			throw new NotImplementedException(this.mMessage);
		}

		// Token: 0x0400094E RID: 2382
		private readonly string mMessage;
	}
}
