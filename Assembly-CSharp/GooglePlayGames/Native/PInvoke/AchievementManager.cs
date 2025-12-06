using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001A0 RID: 416
	internal class AchievementManager
	{
		// Token: 0x06000D75 RID: 3445 RVA: 0x0002C470 File Offset: 0x0002A670
		internal AchievementManager(GameServices services)
		{
			this.mServices = Misc.CheckNotNull<GameServices>(services);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0002C484 File Offset: 0x0002A684
		internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback)
		{
			Misc.CheckNotNull<Action<CommonErrorStatus.UIStatus>>(callback);
			AchievementManager.AchievementManager_ShowAllUI(this.mServices.AsHandle(), new AchievementManager.ShowAllUICallback(Callbacks.InternalShowUICallback), Callbacks.ToIntPtr(callback));
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0002C4B0 File Offset: 0x0002A6B0
		internal void FetchAll(Action<AchievementManager.FetchAllResponse> callback)
		{
			Misc.CheckNotNull<Action<AchievementManager.FetchAllResponse>>(callback);
			AchievementManager.AchievementManager_FetchAll(this.mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, new AchievementManager.FetchAllCallback(AchievementManager.InternalFetchAllCallback), Callbacks.ToIntPtr<AchievementManager.FetchAllResponse>(callback, new Func<IntPtr, AchievementManager.FetchAllResponse>(AchievementManager.FetchAllResponse.FromPointer)));
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0002C4F4 File Offset: 0x0002A6F4
		[MonoPInvokeCallback(typeof(AchievementManager.FetchAllCallback))]
		private static void InternalFetchAllCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("AchievementManager#InternalFetchAllCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0002C504 File Offset: 0x0002A704
		internal void Fetch(string achId, Action<AchievementManager.FetchResponse> callback)
		{
			Misc.CheckNotNull<string>(achId);
			Misc.CheckNotNull<Action<AchievementManager.FetchResponse>>(callback);
			AchievementManager.AchievementManager_Fetch(this.mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, achId, new AchievementManager.FetchCallback(AchievementManager.InternalFetchCallback), Callbacks.ToIntPtr<AchievementManager.FetchResponse>(callback, new Func<IntPtr, AchievementManager.FetchResponse>(AchievementManager.FetchResponse.FromPointer)));
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0002C550 File Offset: 0x0002A750
		[MonoPInvokeCallback(typeof(AchievementManager.FetchCallback))]
		private static void InternalFetchCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("AchievementManager#InternalFetchCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0002C560 File Offset: 0x0002A760
		internal void Increment(string achievementId, uint numSteps)
		{
			Misc.CheckNotNull<string>(achievementId);
			AchievementManager.AchievementManager_Increment(this.mServices.AsHandle(), achievementId, numSteps);
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0002C57C File Offset: 0x0002A77C
		internal void SetStepsAtLeast(string achivementId, uint numSteps)
		{
			Misc.CheckNotNull<string>(achivementId);
			AchievementManager.AchievementManager_SetStepsAtLeast(this.mServices.AsHandle(), achivementId, numSteps);
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0002C598 File Offset: 0x0002A798
		internal void Reveal(string achievementId)
		{
			Misc.CheckNotNull<string>(achievementId);
			AchievementManager.AchievementManager_Reveal(this.mServices.AsHandle(), achievementId);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0002C5B4 File Offset: 0x0002A7B4
		internal void Unlock(string achievementId)
		{
			Misc.CheckNotNull<string>(achievementId);
			AchievementManager.AchievementManager_Unlock(this.mServices.AsHandle(), achievementId);
		}

		// Token: 0x04000932 RID: 2354
		private readonly GameServices mServices;

		// Token: 0x020001A1 RID: 417
		internal class FetchResponse : BaseReferenceHolder
		{
			// Token: 0x06000D7F RID: 3455 RVA: 0x0002C5D0 File Offset: 0x0002A7D0
			internal FetchResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000D80 RID: 3456 RVA: 0x0002C5DC File Offset: 0x0002A7DC
			internal CommonErrorStatus.ResponseStatus Status()
			{
				return AchievementManager.AchievementManager_FetchResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000D81 RID: 3457 RVA: 0x0002C5EC File Offset: 0x0002A7EC
			internal NativeAchievement Achievement()
			{
				IntPtr selfPointer = AchievementManager.AchievementManager_FetchResponse_GetData(base.SelfPtr());
				return new NativeAchievement(selfPointer);
			}

			// Token: 0x06000D82 RID: 3458 RVA: 0x0002C60C File Offset: 0x0002A80C
			protected override void CallDispose(HandleRef selfPointer)
			{
				AchievementManager.AchievementManager_FetchResponse_Dispose(selfPointer);
			}

			// Token: 0x06000D83 RID: 3459 RVA: 0x0002C614 File Offset: 0x0002A814
			internal static AchievementManager.FetchResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new AchievementManager.FetchResponse(pointer);
			}
		}

		// Token: 0x020001A2 RID: 418
		internal class FetchAllResponse : BaseReferenceHolder, IEnumerable, IEnumerable<NativeAchievement>
		{
			// Token: 0x06000D84 RID: 3460 RVA: 0x0002C634 File Offset: 0x0002A834
			internal FetchAllResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000D85 RID: 3461 RVA: 0x0002C640 File Offset: 0x0002A840
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000D86 RID: 3462 RVA: 0x0002C648 File Offset: 0x0002A848
			internal CommonErrorStatus.ResponseStatus Status()
			{
				return AchievementManager.AchievementManager_FetchAllResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000D87 RID: 3463 RVA: 0x0002C658 File Offset: 0x0002A858
			private UIntPtr Length()
			{
				return AchievementManager.AchievementManager_FetchAllResponse_GetData_Length(base.SelfPtr());
			}

			// Token: 0x06000D88 RID: 3464 RVA: 0x0002C668 File Offset: 0x0002A868
			private NativeAchievement GetElement(UIntPtr index)
			{
				if (index.ToUInt64() >= this.Length().ToUInt64())
				{
					throw new ArgumentOutOfRangeException();
				}
				return new NativeAchievement(AchievementManager.AchievementManager_FetchAllResponse_GetData_GetElement(base.SelfPtr(), index));
			}

			// Token: 0x06000D89 RID: 3465 RVA: 0x0002C6A8 File Offset: 0x0002A8A8
			public IEnumerator<NativeAchievement> GetEnumerator()
			{
				return PInvokeUtilities.ToEnumerator<NativeAchievement>(AchievementManager.AchievementManager_FetchAllResponse_GetData_Length(base.SelfPtr()), (UIntPtr index) => this.GetElement(index));
			}

			// Token: 0x06000D8A RID: 3466 RVA: 0x0002C6C8 File Offset: 0x0002A8C8
			protected override void CallDispose(HandleRef selfPointer)
			{
				AchievementManager.AchievementManager_FetchAllResponse_Dispose(selfPointer);
			}

			// Token: 0x06000D8B RID: 3467 RVA: 0x0002C6D0 File Offset: 0x0002A8D0
			internal static AchievementManager.FetchAllResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new AchievementManager.FetchAllResponse(pointer);
			}
		}
	}
}
