using System;
using System.Runtime.InteropServices;
using System.Text;

namespace GooglePlayGames.Native.Cwrapper
{
	// Token: 0x0200015E RID: 350
	internal static class SnapshotManager
	{
		// Token: 0x06000BCE RID: 3022
		[DllImport("gpg")]
		internal static extern void SnapshotManager_FetchAll(HandleRef self, Types.DataSource data_source, SnapshotManager.FetchAllCallback callback, IntPtr callback_arg);

		// Token: 0x06000BCF RID: 3023
		[DllImport("gpg")]
		internal static extern void SnapshotManager_ShowSelectUIOperation(HandleRef self, [MarshalAs(UnmanagedType.I1)] bool allow_create, [MarshalAs(UnmanagedType.I1)] bool allow_delete, uint max_snapshots, string title, SnapshotManager.SnapshotSelectUICallback callback, IntPtr callback_arg);

		// Token: 0x06000BD0 RID: 3024
		[DllImport("gpg")]
		internal static extern void SnapshotManager_Read(HandleRef self, IntPtr snapshot_metadata, SnapshotManager.ReadCallback callback, IntPtr callback_arg);

		// Token: 0x06000BD1 RID: 3025
		[DllImport("gpg")]
		internal static extern void SnapshotManager_Commit(HandleRef self, IntPtr snapshot_metadata, IntPtr metadata_change, byte[] data, UIntPtr data_size, SnapshotManager.CommitCallback callback, IntPtr callback_arg);

		// Token: 0x06000BD2 RID: 3026
		[DllImport("gpg")]
		internal static extern void SnapshotManager_Open(HandleRef self, Types.DataSource data_source, string file_name, Types.SnapshotConflictPolicy conflict_policy, SnapshotManager.OpenCallback callback, IntPtr callback_arg);

		// Token: 0x06000BD3 RID: 3027
		[DllImport("gpg")]
		internal static extern void SnapshotManager_ResolveConflict(HandleRef self, IntPtr snapshot_metadata, IntPtr metadata_change, string conflict_id, SnapshotManager.CommitCallback callback, IntPtr callback_arg);

		// Token: 0x06000BD4 RID: 3028
		[DllImport("gpg")]
		internal static extern void SnapshotManager_Delete(HandleRef self, IntPtr snapshot_metadata);

		// Token: 0x06000BD5 RID: 3029
		[DllImport("gpg")]
		internal static extern void SnapshotManager_FetchAllResponse_Dispose(HandleRef self);

		// Token: 0x06000BD6 RID: 3030
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_FetchAllResponse_GetStatus(HandleRef self);

		// Token: 0x06000BD7 RID: 3031
		[DllImport("gpg")]
		internal static extern UIntPtr SnapshotManager_FetchAllResponse_GetData_Length(HandleRef self);

		// Token: 0x06000BD8 RID: 3032
		[DllImport("gpg")]
		internal static extern IntPtr SnapshotManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index);

		// Token: 0x06000BD9 RID: 3033
		[DllImport("gpg")]
		internal static extern void SnapshotManager_OpenResponse_Dispose(HandleRef self);

		// Token: 0x06000BDA RID: 3034
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.SnapshotOpenStatus SnapshotManager_OpenResponse_GetStatus(HandleRef self);

		// Token: 0x06000BDB RID: 3035
		[DllImport("gpg")]
		internal static extern IntPtr SnapshotManager_OpenResponse_GetData(HandleRef self);

		// Token: 0x06000BDC RID: 3036
		[DllImport("gpg")]
		internal static extern UIntPtr SnapshotManager_OpenResponse_GetConflictId(HandleRef self, StringBuilder out_arg, UIntPtr out_size);

		// Token: 0x06000BDD RID: 3037
		[DllImport("gpg")]
		internal static extern IntPtr SnapshotManager_OpenResponse_GetConflictOriginal(HandleRef self);

		// Token: 0x06000BDE RID: 3038
		[DllImport("gpg")]
		internal static extern IntPtr SnapshotManager_OpenResponse_GetConflictUnmerged(HandleRef self);

		// Token: 0x06000BDF RID: 3039
		[DllImport("gpg")]
		internal static extern void SnapshotManager_CommitResponse_Dispose(HandleRef self);

		// Token: 0x06000BE0 RID: 3040
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_CommitResponse_GetStatus(HandleRef self);

		// Token: 0x06000BE1 RID: 3041
		[DllImport("gpg")]
		internal static extern IntPtr SnapshotManager_CommitResponse_GetData(HandleRef self);

		// Token: 0x06000BE2 RID: 3042
		[DllImport("gpg")]
		internal static extern void SnapshotManager_ReadResponse_Dispose(HandleRef self);

		// Token: 0x06000BE3 RID: 3043
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.ResponseStatus SnapshotManager_ReadResponse_GetStatus(HandleRef self);

		// Token: 0x06000BE4 RID: 3044
		[DllImport("gpg")]
		internal static extern UIntPtr SnapshotManager_ReadResponse_GetData(HandleRef self, [In] [Out] byte[] out_arg, UIntPtr out_size);

		// Token: 0x06000BE5 RID: 3045
		[DllImport("gpg")]
		internal static extern void SnapshotManager_SnapshotSelectUIResponse_Dispose(HandleRef self);

		// Token: 0x06000BE6 RID: 3046
		[DllImport("gpg")]
		internal static extern CommonErrorStatus.UIStatus SnapshotManager_SnapshotSelectUIResponse_GetStatus(HandleRef self);

		// Token: 0x06000BE7 RID: 3047
		[DllImport("gpg")]
		internal static extern IntPtr SnapshotManager_SnapshotSelectUIResponse_GetData(HandleRef self);

		// Token: 0x02000E0F RID: 3599
		// (Invoke) Token: 0x06006DFA RID: 28154
		internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E10 RID: 3600
		// (Invoke) Token: 0x06006DFE RID: 28158
		internal delegate void OpenCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E11 RID: 3601
		// (Invoke) Token: 0x06006E02 RID: 28162
		internal delegate void CommitCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E12 RID: 3602
		// (Invoke) Token: 0x06006E06 RID: 28166
		internal delegate void ReadCallback(IntPtr arg0, IntPtr arg1);

		// Token: 0x02000E13 RID: 3603
		// (Invoke) Token: 0x06006E0A RID: 28170
		internal delegate void SnapshotSelectUICallback(IntPtr arg0, IntPtr arg1);
	}
}
