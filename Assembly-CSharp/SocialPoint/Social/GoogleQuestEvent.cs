using System;

namespace SocialPoint.Social
{
	// Token: 0x02000589 RID: 1417
	public class GoogleQuestEvent
	{
		// Token: 0x060030DB RID: 12507 RVA: 0x000D64DC File Offset: 0x000D46DC
		private GoogleQuestEvent()
		{
			this.Type = GoogleQuestEvent.EventType.None;
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x060030DD RID: 12509 RVA: 0x000D64F8 File Offset: 0x000D46F8
		// (set) Token: 0x060030DE RID: 12510 RVA: 0x000D6500 File Offset: 0x000D4700
		public string QuestId { get; private set; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x060030DF RID: 12511 RVA: 0x000D650C File Offset: 0x000D470C
		// (set) Token: 0x060030E0 RID: 12512 RVA: 0x000D6514 File Offset: 0x000D4714
		public string MilestoneId { get; private set; }

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x060030E1 RID: 12513 RVA: 0x000D6520 File Offset: 0x000D4720
		// (set) Token: 0x060030E2 RID: 12514 RVA: 0x000D6528 File Offset: 0x000D4728
		public GoogleQuestEvent.EventType Type { get; private set; }

		// Token: 0x060030E3 RID: 12515 RVA: 0x000D6534 File Offset: 0x000D4734
		public static GoogleQuestEvent CreateAcceptEvent(string questId)
		{
			return new GoogleQuestEvent
			{
				Type = GoogleQuestEvent.EventType.Accept,
				QuestId = questId
			};
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x000D6558 File Offset: 0x000D4758
		public static GoogleQuestEvent CreateMilestoneEvent(string questId, string milestoneId)
		{
			return new GoogleQuestEvent
			{
				Type = GoogleQuestEvent.EventType.ClaimMilestone,
				QuestId = questId,
				MilestoneId = milestoneId
			};
		}

		// Token: 0x04002241 RID: 8769
		public static GoogleQuestEvent Empty = new GoogleQuestEvent();

		// Token: 0x0200058A RID: 1418
		public enum EventType
		{
			// Token: 0x04002246 RID: 8774
			None,
			// Token: 0x04002247 RID: 8775
			Accept,
			// Token: 0x04002248 RID: 8776
			ClaimMilestone
		}
	}
}
