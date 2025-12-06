using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Quests;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001BD RID: 445
	internal class NativeQuest : BaseReferenceHolder, IQuest
	{
		// Token: 0x06000E73 RID: 3699 RVA: 0x0002E5B8 File Offset: 0x0002C7B8
		internal NativeQuest(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x0002E5C4 File Offset: 0x0002C7C4
		public string Id
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Quest.Quest_Id(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x0002E5D8 File Offset: 0x0002C7D8
		public string Name
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Quest.Quest_Name(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x0002E5EC File Offset: 0x0002C7EC
		public string Description
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Quest.Quest_Description(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x0002E600 File Offset: 0x0002C800
		public string BannerUrl
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Quest.Quest_BannerUrl(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x0002E614 File Offset: 0x0002C814
		public string IconUrl
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => Quest.Quest_IconUrl(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0002E628 File Offset: 0x0002C828
		public DateTime StartTime
		{
			get
			{
				return PInvokeUtilities.FromMillisSinceUnixEpoch(Quest.Quest_StartTime(base.SelfPtr()));
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x0002E63C File Offset: 0x0002C83C
		public DateTime ExpirationTime
		{
			get
			{
				return PInvokeUtilities.FromMillisSinceUnixEpoch(Quest.Quest_ExpirationTime(base.SelfPtr()));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x0002E650 File Offset: 0x0002C850
		public DateTime? AcceptedTime
		{
			get
			{
				long num = Quest.Quest_AcceptedTime(base.SelfPtr());
				if (num == 0L)
				{
					return null;
				}
				return new DateTime?(PInvokeUtilities.FromMillisSinceUnixEpoch(num));
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x0002E684 File Offset: 0x0002C884
		public IQuestMilestone Milestone
		{
			get
			{
				if (this.mCachedMilestone == null)
				{
					this.mCachedMilestone = NativeQuestMilestone.FromPointer(Quest.Quest_CurrentMilestone(base.SelfPtr()));
				}
				return this.mCachedMilestone;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x0002E6B4 File Offset: 0x0002C8B4
		public QuestState State
		{
			get
			{
				Types.QuestState questState = Quest.Quest_State(base.SelfPtr());
				switch (questState)
				{
				case Types.QuestState.UPCOMING:
					return QuestState.Upcoming;
				case Types.QuestState.OPEN:
					return QuestState.Open;
				case Types.QuestState.ACCEPTED:
					return QuestState.Accepted;
				case Types.QuestState.COMPLETED:
					return QuestState.Completed;
				case Types.QuestState.EXPIRED:
					return QuestState.Expired;
				case Types.QuestState.FAILED:
					return QuestState.Failed;
				default:
					throw new InvalidOperationException("Unknown state: " + questState);
				}
			}
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x0002E718 File Offset: 0x0002C918
		internal bool Valid()
		{
			return Quest.Quest_Valid(base.SelfPtr());
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0002E728 File Offset: 0x0002C928
		protected override void CallDispose(HandleRef selfPointer)
		{
			Quest.Quest_Dispose(selfPointer);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x0002E730 File Offset: 0x0002C930
		public override string ToString()
		{
			if (base.IsDisposed())
			{
				return "[NativeQuest: DELETED]";
			}
			return string.Format("[NativeQuest: Id={0}, Name={1}, Description={2}, BannerUrl={3}, IconUrl={4}, State={5}, StartTime={6}, ExpirationTime={7}, AcceptedTime={8}]", new object[]
			{
				this.Id,
				this.Name,
				this.Description,
				this.BannerUrl,
				this.IconUrl,
				this.State,
				this.StartTime,
				this.ExpirationTime,
				this.AcceptedTime
			});
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0002E7C4 File Offset: 0x0002C9C4
		internal static NativeQuest FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeQuest(pointer);
		}

		// Token: 0x0400093F RID: 2367
		private volatile NativeQuestMilestone mCachedMilestone;
	}
}
