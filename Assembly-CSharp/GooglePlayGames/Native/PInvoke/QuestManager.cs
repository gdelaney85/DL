using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001D5 RID: 469
	internal class QuestManager
	{
		// Token: 0x06000F57 RID: 3927 RVA: 0x00030104 File Offset: 0x0002E304
		internal QuestManager(GameServices services)
		{
			this.mServices = Misc.CheckNotNull<GameServices>(services);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00030118 File Offset: 0x0002E318
		internal void Fetch(Types.DataSource source, string questId, Action<QuestManager.FetchResponse> callback)
		{
			QuestManager.QuestManager_Fetch(this.mServices.AsHandle(), source, questId, new QuestManager.FetchCallback(QuestManager.InternalFetchCallback), Callbacks.ToIntPtr<QuestManager.FetchResponse>(callback, new Func<IntPtr, QuestManager.FetchResponse>(QuestManager.FetchResponse.FromPointer)));
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00030158 File Offset: 0x0002E358
		[MonoPInvokeCallback(typeof(QuestManager.FetchCallback))]
		internal static void InternalFetchCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("QuestManager#FetchCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00030168 File Offset: 0x0002E368
		internal void FetchList(Types.DataSource source, int fetchFlags, Action<QuestManager.FetchListResponse> callback)
		{
			QuestManager.QuestManager_FetchList(this.mServices.AsHandle(), source, fetchFlags, new QuestManager.FetchListCallback(QuestManager.InternalFetchListCallback), Callbacks.ToIntPtr<QuestManager.FetchListResponse>(callback, new Func<IntPtr, QuestManager.FetchListResponse>(QuestManager.FetchListResponse.FromPointer)));
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000301A8 File Offset: 0x0002E3A8
		[MonoPInvokeCallback(typeof(QuestManager.FetchListCallback))]
		internal static void InternalFetchListCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("QuestManager#FetchListCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x000301B8 File Offset: 0x0002E3B8
		internal void ShowAllQuestUI(Action<QuestManager.QuestUIResponse> callback)
		{
			QuestManager.QuestManager_ShowAllUI(this.mServices.AsHandle(), new QuestManager.QuestUICallback(QuestManager.InternalQuestUICallback), Callbacks.ToIntPtr<QuestManager.QuestUIResponse>(callback, new Func<IntPtr, QuestManager.QuestUIResponse>(QuestManager.QuestUIResponse.FromPointer)));
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000301F4 File Offset: 0x0002E3F4
		internal void ShowQuestUI(NativeQuest quest, Action<QuestManager.QuestUIResponse> callback)
		{
			QuestManager.QuestManager_ShowUI(this.mServices.AsHandle(), quest.AsPointer(), new QuestManager.QuestUICallback(QuestManager.InternalQuestUICallback), Callbacks.ToIntPtr<QuestManager.QuestUIResponse>(callback, new Func<IntPtr, QuestManager.QuestUIResponse>(QuestManager.QuestUIResponse.FromPointer)));
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00030238 File Offset: 0x0002E438
		[MonoPInvokeCallback(typeof(QuestManager.QuestUICallback))]
		internal static void InternalQuestUICallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("QuestManager#QuestUICallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00030248 File Offset: 0x0002E448
		internal void Accept(NativeQuest quest, Action<QuestManager.AcceptResponse> callback)
		{
			QuestManager.QuestManager_Accept(this.mServices.AsHandle(), quest.AsPointer(), new QuestManager.AcceptCallback(QuestManager.InternalAcceptCallback), Callbacks.ToIntPtr<QuestManager.AcceptResponse>(callback, new Func<IntPtr, QuestManager.AcceptResponse>(QuestManager.AcceptResponse.FromPointer)));
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0003028C File Offset: 0x0002E48C
		[MonoPInvokeCallback(typeof(QuestManager.AcceptCallback))]
		internal static void InternalAcceptCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("QuestManager#AcceptCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0003029C File Offset: 0x0002E49C
		internal void ClaimMilestone(NativeQuestMilestone milestone, Action<QuestManager.ClaimMilestoneResponse> callback)
		{
			QuestManager.QuestManager_ClaimMilestone(this.mServices.AsHandle(), milestone.AsPointer(), new QuestManager.ClaimMilestoneCallback(QuestManager.InternalClaimMilestoneCallback), Callbacks.ToIntPtr<QuestManager.ClaimMilestoneResponse>(callback, new Func<IntPtr, QuestManager.ClaimMilestoneResponse>(QuestManager.ClaimMilestoneResponse.FromPointer)));
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x000302E0 File Offset: 0x0002E4E0
		[MonoPInvokeCallback(typeof(QuestManager.ClaimMilestoneCallback))]
		internal static void InternalClaimMilestoneCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("QuestManager#ClaimMilestoneCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x04000949 RID: 2377
		private readonly GameServices mServices;

		// Token: 0x020001D6 RID: 470
		internal class FetchResponse : BaseReferenceHolder
		{
			// Token: 0x06000F63 RID: 3939 RVA: 0x000302F0 File Offset: 0x0002E4F0
			internal FetchResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F64 RID: 3940 RVA: 0x000302FC File Offset: 0x0002E4FC
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return QuestManager.QuestManager_FetchResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F65 RID: 3941 RVA: 0x0003030C File Offset: 0x0002E50C
			internal NativeQuest Data()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				return new NativeQuest(QuestManager.QuestManager_FetchResponse_GetData(base.SelfPtr()));
			}

			// Token: 0x06000F66 RID: 3942 RVA: 0x0003032C File Offset: 0x0002E52C
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000F67 RID: 3943 RVA: 0x00030338 File Offset: 0x0002E538
			protected override void CallDispose(HandleRef selfPointer)
			{
				QuestManager.QuestManager_FetchResponse_Dispose(selfPointer);
			}

			// Token: 0x06000F68 RID: 3944 RVA: 0x00030340 File Offset: 0x0002E540
			internal static QuestManager.FetchResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new QuestManager.FetchResponse(pointer);
			}
		}

		// Token: 0x020001D7 RID: 471
		internal class FetchListResponse : BaseReferenceHolder
		{
			// Token: 0x06000F69 RID: 3945 RVA: 0x00030360 File Offset: 0x0002E560
			internal FetchListResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F6A RID: 3946 RVA: 0x0003036C File Offset: 0x0002E56C
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return QuestManager.QuestManager_FetchListResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F6B RID: 3947 RVA: 0x0003037C File Offset: 0x0002E57C
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000F6C RID: 3948 RVA: 0x00030388 File Offset: 0x0002E588
			internal IEnumerable<NativeQuest> Data()
			{
				return PInvokeUtilities.ToEnumerable<NativeQuest>(QuestManager.QuestManager_FetchListResponse_GetData_Length(base.SelfPtr()), (UIntPtr index) => new NativeQuest(QuestManager.QuestManager_FetchListResponse_GetData_GetElement(base.SelfPtr(), index)));
			}

			// Token: 0x06000F6D RID: 3949 RVA: 0x000303A8 File Offset: 0x0002E5A8
			protected override void CallDispose(HandleRef selfPointer)
			{
				QuestManager.QuestManager_FetchListResponse_Dispose(selfPointer);
			}

			// Token: 0x06000F6E RID: 3950 RVA: 0x000303B0 File Offset: 0x0002E5B0
			internal static QuestManager.FetchListResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new QuestManager.FetchListResponse(pointer);
			}
		}

		// Token: 0x020001D8 RID: 472
		internal class ClaimMilestoneResponse : BaseReferenceHolder
		{
			// Token: 0x06000F70 RID: 3952 RVA: 0x000303E4 File Offset: 0x0002E5E4
			internal ClaimMilestoneResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F71 RID: 3953 RVA: 0x000303F0 File Offset: 0x0002E5F0
			internal CommonErrorStatus.QuestClaimMilestoneStatus ResponseStatus()
			{
				return QuestManager.QuestManager_ClaimMilestoneResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F72 RID: 3954 RVA: 0x00030400 File Offset: 0x0002E600
			internal NativeQuest Quest()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				NativeQuest nativeQuest = new NativeQuest(QuestManager.QuestManager_ClaimMilestoneResponse_GetQuest(base.SelfPtr()));
				if (nativeQuest.Valid())
				{
					return nativeQuest;
				}
				nativeQuest.Dispose();
				return null;
			}

			// Token: 0x06000F73 RID: 3955 RVA: 0x00030440 File Offset: 0x0002E640
			internal NativeQuestMilestone ClaimedMilestone()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				NativeQuestMilestone nativeQuestMilestone = new NativeQuestMilestone(QuestManager.QuestManager_ClaimMilestoneResponse_GetClaimedMilestone(base.SelfPtr()));
				if (nativeQuestMilestone.Valid())
				{
					return nativeQuestMilestone;
				}
				nativeQuestMilestone.Dispose();
				return null;
			}

			// Token: 0x06000F74 RID: 3956 RVA: 0x00030480 File Offset: 0x0002E680
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.QuestClaimMilestoneStatus)0;
			}

			// Token: 0x06000F75 RID: 3957 RVA: 0x0003048C File Offset: 0x0002E68C
			protected override void CallDispose(HandleRef selfPointer)
			{
				QuestManager.QuestManager_ClaimMilestoneResponse_Dispose(selfPointer);
			}

			// Token: 0x06000F76 RID: 3958 RVA: 0x00030494 File Offset: 0x0002E694
			internal static QuestManager.ClaimMilestoneResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new QuestManager.ClaimMilestoneResponse(pointer);
			}
		}

		// Token: 0x020001D9 RID: 473
		internal class AcceptResponse : BaseReferenceHolder
		{
			// Token: 0x06000F77 RID: 3959 RVA: 0x000304B4 File Offset: 0x0002E6B4
			internal AcceptResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F78 RID: 3960 RVA: 0x000304C0 File Offset: 0x0002E6C0
			internal CommonErrorStatus.QuestAcceptStatus ResponseStatus()
			{
				return QuestManager.QuestManager_AcceptResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F79 RID: 3961 RVA: 0x000304D0 File Offset: 0x0002E6D0
			internal NativeQuest AcceptedQuest()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				return new NativeQuest(QuestManager.QuestManager_AcceptResponse_GetAcceptedQuest(base.SelfPtr()));
			}

			// Token: 0x06000F7A RID: 3962 RVA: 0x000304F0 File Offset: 0x0002E6F0
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.QuestAcceptStatus)0;
			}

			// Token: 0x06000F7B RID: 3963 RVA: 0x000304FC File Offset: 0x0002E6FC
			protected override void CallDispose(HandleRef selfPointer)
			{
				QuestManager.QuestManager_AcceptResponse_Dispose(selfPointer);
			}

			// Token: 0x06000F7C RID: 3964 RVA: 0x00030504 File Offset: 0x0002E704
			internal static QuestManager.AcceptResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new QuestManager.AcceptResponse(pointer);
			}
		}

		// Token: 0x020001DA RID: 474
		internal class QuestUIResponse : BaseReferenceHolder
		{
			// Token: 0x06000F7D RID: 3965 RVA: 0x00030524 File Offset: 0x0002E724
			internal QuestUIResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000F7E RID: 3966 RVA: 0x00030530 File Offset: 0x0002E730
			internal CommonErrorStatus.UIStatus RequestStatus()
			{
				return QuestManager.QuestManager_QuestUIResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000F7F RID: 3967 RVA: 0x00030540 File Offset: 0x0002E740
			internal bool RequestSucceeded()
			{
				return this.RequestStatus() > (CommonErrorStatus.UIStatus)0;
			}

			// Token: 0x06000F80 RID: 3968 RVA: 0x0003054C File Offset: 0x0002E74C
			internal NativeQuest AcceptedQuest()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				NativeQuest nativeQuest = new NativeQuest(QuestManager.QuestManager_QuestUIResponse_GetAcceptedQuest(base.SelfPtr()));
				if (nativeQuest.Valid())
				{
					return nativeQuest;
				}
				nativeQuest.Dispose();
				return null;
			}

			// Token: 0x06000F81 RID: 3969 RVA: 0x0003058C File Offset: 0x0002E78C
			internal NativeQuestMilestone MilestoneToClaim()
			{
				if (!this.RequestSucceeded())
				{
					return null;
				}
				NativeQuestMilestone nativeQuestMilestone = new NativeQuestMilestone(QuestManager.QuestManager_QuestUIResponse_GetMilestoneToClaim(base.SelfPtr()));
				if (nativeQuestMilestone.Valid())
				{
					return nativeQuestMilestone;
				}
				nativeQuestMilestone.Dispose();
				return null;
			}

			// Token: 0x06000F82 RID: 3970 RVA: 0x000305CC File Offset: 0x0002E7CC
			protected override void CallDispose(HandleRef selfPointer)
			{
				QuestManager.QuestManager_QuestUIResponse_Dispose(selfPointer);
			}

			// Token: 0x06000F83 RID: 3971 RVA: 0x000305D4 File Offset: 0x0002E7D4
			internal static QuestManager.QuestUIResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new QuestManager.QuestUIResponse(pointer);
			}
		}
	}
}
