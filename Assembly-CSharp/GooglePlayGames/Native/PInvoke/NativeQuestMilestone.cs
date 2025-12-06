using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.Quests;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001BE RID: 446
	internal class NativeQuestMilestone : BaseReferenceHolder, IQuestMilestone
	{
		// Token: 0x06000E87 RID: 3719 RVA: 0x0002E834 File Offset: 0x0002CA34
		internal NativeQuestMilestone(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x0002E840 File Offset: 0x0002CA40
		public string Id
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => QuestMilestone.QuestMilestone_Id(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x0002E854 File Offset: 0x0002CA54
		public string EventId
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => QuestMilestone.QuestMilestone_EventId(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x0002E868 File Offset: 0x0002CA68
		public string QuestId
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => QuestMilestone.QuestMilestone_QuestId(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x0002E87C File Offset: 0x0002CA7C
		public ulong CurrentCount
		{
			get
			{
				return QuestMilestone.QuestMilestone_CurrentCount(base.SelfPtr());
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x0002E88C File Offset: 0x0002CA8C
		public ulong TargetCount
		{
			get
			{
				return QuestMilestone.QuestMilestone_TargetCount(base.SelfPtr());
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x0002E89C File Offset: 0x0002CA9C
		public byte[] CompletionRewardData
		{
			get
			{
				return PInvokeUtilities.OutParamsToArray<byte>((byte[] out_bytes, UIntPtr out_size) => QuestMilestone.QuestMilestone_CompletionRewardData(base.SelfPtr(), out_bytes, out_size));
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x0002E8B0 File Offset: 0x0002CAB0
		public MilestoneState State
		{
			get
			{
				Types.QuestMilestoneState questMilestoneState = QuestMilestone.QuestMilestone_State(base.SelfPtr());
				switch (questMilestoneState)
				{
				case Types.QuestMilestoneState.NOT_STARTED:
					return MilestoneState.NotStarted;
				case Types.QuestMilestoneState.NOT_COMPLETED:
					return MilestoneState.NotCompleted;
				case Types.QuestMilestoneState.COMPLETED_NOT_CLAIMED:
					return MilestoneState.CompletedNotClaimed;
				case Types.QuestMilestoneState.CLAIMED:
					return MilestoneState.Claimed;
				default:
					throw new InvalidOperationException("Unknown state: " + questMilestoneState);
				}
			}
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0002E908 File Offset: 0x0002CB08
		internal bool Valid()
		{
			return QuestMilestone.QuestMilestone_Valid(base.SelfPtr());
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0002E918 File Offset: 0x0002CB18
		protected override void CallDispose(HandleRef selfPointer)
		{
			QuestMilestone.QuestMilestone_Dispose(selfPointer);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x0002E920 File Offset: 0x0002CB20
		public override string ToString()
		{
			return string.Format("[NativeQuestMilestone: Id={0}, EventId={1}, QuestId={2}, CurrentCount={3}, TargetCount={4}, State={5}]", new object[]
			{
				this.Id,
				this.EventId,
				this.QuestId,
				this.CurrentCount,
				this.TargetCount,
				this.State
			});
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x0002E984 File Offset: 0x0002CB84
		internal static NativeQuestMilestone FromPointer(IntPtr pointer)
		{
			if (pointer == IntPtr.Zero)
			{
				return null;
			}
			return new NativeQuestMilestone(pointer);
		}
	}
}
