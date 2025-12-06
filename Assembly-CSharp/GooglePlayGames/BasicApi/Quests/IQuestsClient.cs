using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Quests
{
	// Token: 0x02000103 RID: 259
	public interface IQuestsClient
	{
		// Token: 0x060008BD RID: 2237
		void Fetch(DataSource source, string questId, Action<ResponseStatus, IQuest> callback);

		// Token: 0x060008BE RID: 2238
		void FetchMatchingState(DataSource source, QuestFetchFlags flags, Action<ResponseStatus, List<IQuest>> callback);

		// Token: 0x060008BF RID: 2239
		void ShowAllQuestsUI(Action<QuestUiResult, IQuest, IQuestMilestone> callback);

		// Token: 0x060008C0 RID: 2240
		void ShowSpecificQuestUI(IQuest quest, Action<QuestUiResult, IQuest, IQuestMilestone> callback);

		// Token: 0x060008C1 RID: 2241
		void Accept(IQuest quest, Action<QuestAcceptStatus, IQuest> callback);

		// Token: 0x060008C2 RID: 2242
		void ClaimMilestone(IQuestMilestone milestone, Action<QuestClaimMilestoneStatus, IQuest, IQuestMilestone> callback);
	}
}
