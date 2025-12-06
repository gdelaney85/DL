using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using AOT;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001E3 RID: 483
	internal class SnapshotManager
	{
		// Token: 0x06000FCE RID: 4046 RVA: 0x00030FBC File Offset: 0x0002F1BC
		internal SnapshotManager(GameServices services)
		{
			this.mServices = Misc.CheckNotNull<GameServices>(services);
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00030FD0 File Offset: 0x0002F1D0
		internal void FetchAll(Types.DataSource source, Action<SnapshotManager.FetchAllResponse> callback)
		{
			SnapshotManager.SnapshotManager_FetchAll(this.mServices.AsHandle(), source, new SnapshotManager.FetchAllCallback(SnapshotManager.InternalFetchAllCallback), Callbacks.ToIntPtr<SnapshotManager.FetchAllResponse>(callback, new Func<IntPtr, SnapshotManager.FetchAllResponse>(SnapshotManager.FetchAllResponse.FromPointer)));
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0003100C File Offset: 0x0002F20C
		[MonoPInvokeCallback(typeof(SnapshotManager.FetchAllCallback))]
		internal static void InternalFetchAllCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("SnapshotManager#FetchAllCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0003101C File Offset: 0x0002F21C
		internal void SnapshotSelectUI(bool allowCreate, bool allowDelete, uint maxSnapshots, string uiTitle, Action<SnapshotManager.SnapshotSelectUIResponse> callback)
		{
			SnapshotManager.SnapshotManager_ShowSelectUIOperation(this.mServices.AsHandle(), allowCreate, allowDelete, maxSnapshots, uiTitle, new SnapshotManager.SnapshotSelectUICallback(SnapshotManager.InternalSnapshotSelectUICallback), Callbacks.ToIntPtr<SnapshotManager.SnapshotSelectUIResponse>(callback, new Func<IntPtr, SnapshotManager.SnapshotSelectUIResponse>(SnapshotManager.SnapshotSelectUIResponse.FromPointer)));
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00031060 File Offset: 0x0002F260
		[MonoPInvokeCallback(typeof(SnapshotManager.SnapshotSelectUICallback))]
		internal static void InternalSnapshotSelectUICallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("SnapshotManager#SnapshotSelectUICallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00031070 File Offset: 0x0002F270
		internal void Open(string fileName, Types.DataSource source, Types.SnapshotConflictPolicy conflictPolicy, Action<SnapshotManager.OpenResponse> callback)
		{
			Misc.CheckNotNull<string>(fileName);
			Misc.CheckNotNull<Action<SnapshotManager.OpenResponse>>(callback);
			SnapshotManager.SnapshotManager_Open(this.mServices.AsHandle(), source, fileName, conflictPolicy, new SnapshotManager.OpenCallback(SnapshotManager.InternalOpenCallback), Callbacks.ToIntPtr<SnapshotManager.OpenResponse>(callback, new Func<IntPtr, SnapshotManager.OpenResponse>(SnapshotManager.OpenResponse.FromPointer)));
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x000310C0 File Offset: 0x0002F2C0
		[MonoPInvokeCallback(typeof(SnapshotManager.OpenCallback))]
		internal static void InternalOpenCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("SnapshotManager#OpenCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x000310D0 File Offset: 0x0002F2D0
		internal void Commit(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, byte[] updatedData, Action<SnapshotManager.CommitResponse> callback)
		{
			Misc.CheckNotNull<NativeSnapshotMetadata>(metadata);
			Misc.CheckNotNull<NativeSnapshotMetadataChange>(metadataChange);
			SnapshotManager.SnapshotManager_Commit(this.mServices.AsHandle(), metadata.AsPointer(), metadataChange.AsPointer(), updatedData, new UIntPtr((ulong)((long)updatedData.Length)), new SnapshotManager.CommitCallback(SnapshotManager.InternalCommitCallback), Callbacks.ToIntPtr<SnapshotManager.CommitResponse>(callback, new Func<IntPtr, SnapshotManager.CommitResponse>(SnapshotManager.CommitResponse.FromPointer)));
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00031130 File Offset: 0x0002F330
		internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, Action<SnapshotManager.CommitResponse> callback)
		{
			Misc.CheckNotNull<NativeSnapshotMetadata>(metadata);
			Misc.CheckNotNull<NativeSnapshotMetadataChange>(metadataChange);
			Misc.CheckNotNull<string>(conflictId);
			SnapshotManager.SnapshotManager_ResolveConflict(this.mServices.AsHandle(), metadata.AsPointer(), metadataChange.AsPointer(), conflictId, new SnapshotManager.CommitCallback(SnapshotManager.InternalCommitCallback), Callbacks.ToIntPtr<SnapshotManager.CommitResponse>(callback, new Func<IntPtr, SnapshotManager.CommitResponse>(SnapshotManager.CommitResponse.FromPointer)));
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00031190 File Offset: 0x0002F390
		[MonoPInvokeCallback(typeof(SnapshotManager.CommitCallback))]
		internal static void InternalCommitCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("SnapshotManager#CommitCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x000311A0 File Offset: 0x0002F3A0
		internal void Delete(NativeSnapshotMetadata metadata)
		{
			Misc.CheckNotNull<NativeSnapshotMetadata>(metadata);
			SnapshotManager.SnapshotManager_Delete(this.mServices.AsHandle(), metadata.AsPointer());
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x000311C0 File Offset: 0x0002F3C0
		internal void Read(NativeSnapshotMetadata metadata, Action<SnapshotManager.ReadResponse> callback)
		{
			Misc.CheckNotNull<NativeSnapshotMetadata>(metadata);
			Misc.CheckNotNull<Action<SnapshotManager.ReadResponse>>(callback);
			SnapshotManager.SnapshotManager_Read(this.mServices.AsHandle(), metadata.AsPointer(), new SnapshotManager.ReadCallback(SnapshotManager.InternalReadCallback), Callbacks.ToIntPtr<SnapshotManager.ReadResponse>(callback, new Func<IntPtr, SnapshotManager.ReadResponse>(SnapshotManager.ReadResponse.FromPointer)));
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x00031210 File Offset: 0x0002F410
		[MonoPInvokeCallback(typeof(SnapshotManager.ReadCallback))]
		internal static void InternalReadCallback(IntPtr response, IntPtr data)
		{
			Callbacks.PerformInternalCallback("SnapshotManager#ReadCallback", Callbacks.Type.Temporary, response, data);
		}

		// Token: 0x0400094C RID: 2380
		private readonly GameServices mServices;

		// Token: 0x020001E4 RID: 484
		internal class OpenResponse : BaseReferenceHolder
		{
			// Token: 0x06000FDB RID: 4059 RVA: 0x00031220 File Offset: 0x0002F420
			internal OpenResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FDC RID: 4060 RVA: 0x0003122C File Offset: 0x0002F42C
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.SnapshotOpenStatus)0;
			}

			// Token: 0x06000FDD RID: 4061 RVA: 0x00031238 File Offset: 0x0002F438
			internal CommonErrorStatus.SnapshotOpenStatus ResponseStatus()
			{
				return SnapshotManager.SnapshotManager_OpenResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FDE RID: 4062 RVA: 0x00031248 File Offset: 0x0002F448
			internal string ConflictId()
			{
				if (this.ResponseStatus() != CommonErrorStatus.SnapshotOpenStatus.VALID_WITH_CONFLICT)
				{
					throw new InvalidOperationException("OpenResponse did not have a conflict");
				}
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => SnapshotManager.SnapshotManager_OpenResponse_GetConflictId(base.SelfPtr(), out_string, out_size));
			}

			// Token: 0x06000FDF RID: 4063 RVA: 0x00031280 File Offset: 0x0002F480
			internal NativeSnapshotMetadata Data()
			{
				if (this.ResponseStatus() != CommonErrorStatus.SnapshotOpenStatus.VALID)
				{
					throw new InvalidOperationException("OpenResponse had a conflict");
				}
				return new NativeSnapshotMetadata(SnapshotManager.SnapshotManager_OpenResponse_GetData(base.SelfPtr()));
			}

			// Token: 0x06000FE0 RID: 4064 RVA: 0x000312AC File Offset: 0x0002F4AC
			internal NativeSnapshotMetadata ConflictOriginal()
			{
				if (this.ResponseStatus() != CommonErrorStatus.SnapshotOpenStatus.VALID_WITH_CONFLICT)
				{
					throw new InvalidOperationException("OpenResponse did not have a conflict");
				}
				return new NativeSnapshotMetadata(SnapshotManager.SnapshotManager_OpenResponse_GetConflictOriginal(base.SelfPtr()));
			}

			// Token: 0x06000FE1 RID: 4065 RVA: 0x000312D8 File Offset: 0x0002F4D8
			internal NativeSnapshotMetadata ConflictUnmerged()
			{
				if (this.ResponseStatus() != CommonErrorStatus.SnapshotOpenStatus.VALID_WITH_CONFLICT)
				{
					throw new InvalidOperationException("OpenResponse did not have a conflict");
				}
				return new NativeSnapshotMetadata(SnapshotManager.SnapshotManager_OpenResponse_GetConflictUnmerged(base.SelfPtr()));
			}

			// Token: 0x06000FE2 RID: 4066 RVA: 0x00031304 File Offset: 0x0002F504
			protected override void CallDispose(HandleRef selfPointer)
			{
				SnapshotManager.SnapshotManager_OpenResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FE3 RID: 4067 RVA: 0x0003130C File Offset: 0x0002F50C
			internal static SnapshotManager.OpenResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new SnapshotManager.OpenResponse(pointer);
			}
		}

		// Token: 0x020001E5 RID: 485
		internal class FetchAllResponse : BaseReferenceHolder
		{
			// Token: 0x06000FE5 RID: 4069 RVA: 0x0003133C File Offset: 0x0002F53C
			internal FetchAllResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FE6 RID: 4070 RVA: 0x00031348 File Offset: 0x0002F548
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return SnapshotManager.SnapshotManager_FetchAllResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FE7 RID: 4071 RVA: 0x00031358 File Offset: 0x0002F558
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000FE8 RID: 4072 RVA: 0x00031364 File Offset: 0x0002F564
			internal IEnumerable<NativeSnapshotMetadata> Data()
			{
				return PInvokeUtilities.ToEnumerable<NativeSnapshotMetadata>(SnapshotManager.SnapshotManager_FetchAllResponse_GetData_Length(base.SelfPtr()), (UIntPtr index) => new NativeSnapshotMetadata(SnapshotManager.SnapshotManager_FetchAllResponse_GetData_GetElement(base.SelfPtr(), index)));
			}

			// Token: 0x06000FE9 RID: 4073 RVA: 0x00031384 File Offset: 0x0002F584
			protected override void CallDispose(HandleRef selfPointer)
			{
				SnapshotManager.SnapshotManager_FetchAllResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FEA RID: 4074 RVA: 0x0003138C File Offset: 0x0002F58C
			internal static SnapshotManager.FetchAllResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new SnapshotManager.FetchAllResponse(pointer);
			}
		}

		// Token: 0x020001E6 RID: 486
		internal class CommitResponse : BaseReferenceHolder
		{
			// Token: 0x06000FEC RID: 4076 RVA: 0x000313C0 File Offset: 0x0002F5C0
			internal CommitResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FED RID: 4077 RVA: 0x000313CC File Offset: 0x0002F5CC
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return SnapshotManager.SnapshotManager_CommitResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FEE RID: 4078 RVA: 0x000313DC File Offset: 0x0002F5DC
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000FEF RID: 4079 RVA: 0x000313E8 File Offset: 0x0002F5E8
			internal NativeSnapshotMetadata Data()
			{
				if (!this.RequestSucceeded())
				{
					throw new InvalidOperationException("Request did not succeed");
				}
				return new NativeSnapshotMetadata(SnapshotManager.SnapshotManager_CommitResponse_GetData(base.SelfPtr()));
			}

			// Token: 0x06000FF0 RID: 4080 RVA: 0x0003141C File Offset: 0x0002F61C
			protected override void CallDispose(HandleRef selfPointer)
			{
				SnapshotManager.SnapshotManager_CommitResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FF1 RID: 4081 RVA: 0x00031424 File Offset: 0x0002F624
			internal static SnapshotManager.CommitResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new SnapshotManager.CommitResponse(pointer);
			}
		}

		// Token: 0x020001E7 RID: 487
		internal class ReadResponse : BaseReferenceHolder
		{
			// Token: 0x06000FF2 RID: 4082 RVA: 0x00031444 File Offset: 0x0002F644
			internal ReadResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FF3 RID: 4083 RVA: 0x00031450 File Offset: 0x0002F650
			internal CommonErrorStatus.ResponseStatus ResponseStatus()
			{
				return SnapshotManager.SnapshotManager_CommitResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FF4 RID: 4084 RVA: 0x00031460 File Offset: 0x0002F660
			internal bool RequestSucceeded()
			{
				return this.ResponseStatus() > (CommonErrorStatus.ResponseStatus)0;
			}

			// Token: 0x06000FF5 RID: 4085 RVA: 0x0003146C File Offset: 0x0002F66C
			internal byte[] Data()
			{
				if (!this.RequestSucceeded())
				{
					throw new InvalidOperationException("Request did not succeed");
				}
				return PInvokeUtilities.OutParamsToArray<byte>((byte[] out_bytes, UIntPtr out_size) => SnapshotManager.SnapshotManager_ReadResponse_GetData(base.SelfPtr(), out_bytes, out_size));
			}

			// Token: 0x06000FF6 RID: 4086 RVA: 0x00031498 File Offset: 0x0002F698
			protected override void CallDispose(HandleRef selfPointer)
			{
				SnapshotManager.SnapshotManager_ReadResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FF7 RID: 4087 RVA: 0x000314A0 File Offset: 0x0002F6A0
			internal static SnapshotManager.ReadResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new SnapshotManager.ReadResponse(pointer);
			}
		}

		// Token: 0x020001E8 RID: 488
		internal class SnapshotSelectUIResponse : BaseReferenceHolder
		{
			// Token: 0x06000FF9 RID: 4089 RVA: 0x000314D0 File Offset: 0x0002F6D0
			internal SnapshotSelectUIResponse(IntPtr selfPointer) : base(selfPointer)
			{
			}

			// Token: 0x06000FFA RID: 4090 RVA: 0x000314DC File Offset: 0x0002F6DC
			internal CommonErrorStatus.UIStatus RequestStatus()
			{
				return SnapshotManager.SnapshotManager_SnapshotSelectUIResponse_GetStatus(base.SelfPtr());
			}

			// Token: 0x06000FFB RID: 4091 RVA: 0x000314EC File Offset: 0x0002F6EC
			internal bool RequestSucceeded()
			{
				return this.RequestStatus() > (CommonErrorStatus.UIStatus)0;
			}

			// Token: 0x06000FFC RID: 4092 RVA: 0x000314F8 File Offset: 0x0002F6F8
			internal NativeSnapshotMetadata Data()
			{
				if (!this.RequestSucceeded())
				{
					throw new InvalidOperationException("Request did not succeed");
				}
				return new NativeSnapshotMetadata(SnapshotManager.SnapshotManager_SnapshotSelectUIResponse_GetData(base.SelfPtr()));
			}

			// Token: 0x06000FFD RID: 4093 RVA: 0x0003152C File Offset: 0x0002F72C
			protected override void CallDispose(HandleRef selfPointer)
			{
				SnapshotManager.SnapshotManager_SnapshotSelectUIResponse_Dispose(selfPointer);
			}

			// Token: 0x06000FFE RID: 4094 RVA: 0x00031534 File Offset: 0x0002F734
			internal static SnapshotManager.SnapshotSelectUIResponse FromPointer(IntPtr pointer)
			{
				if (pointer.Equals(IntPtr.Zero))
				{
					return null;
				}
				return new SnapshotManager.SnapshotSelectUIResponse(pointer);
			}
		}
	}
}
