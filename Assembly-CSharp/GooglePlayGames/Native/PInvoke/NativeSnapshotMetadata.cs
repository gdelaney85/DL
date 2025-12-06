using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C5 RID: 453
	internal class NativeSnapshotMetadata : BaseReferenceHolder, ISavedGameMetadata
	{
		// Token: 0x06000EC8 RID: 3784 RVA: 0x0002EE10 File Offset: 0x0002D010
		internal NativeSnapshotMetadata(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0002EE1C File Offset: 0x0002D01C
		public bool IsOpen
		{
			get
			{
				return SnapshotMetadata.SnapshotMetadata_IsOpen(base.SelfPtr());
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x0002EE2C File Offset: 0x0002D02C
		public string Filename
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => SnapshotMetadata.SnapshotMetadata_FileName(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0002EE40 File Offset: 0x0002D040
		public string Description
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => SnapshotMetadata.SnapshotMetadata_Description(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0002EE54 File Offset: 0x0002D054
		public string CoverImageURL
		{
			get
			{
				return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => SnapshotMetadata.SnapshotMetadata_CoverImageURL(base.SelfPtr(), out_string, out_size));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0002EE68 File Offset: 0x0002D068
		public TimeSpan TotalTimePlayed
		{
			get
			{
				long num = SnapshotMetadata.SnapshotMetadata_PlayedTime(base.SelfPtr());
				if (num < 0L)
				{
					return TimeSpan.FromMilliseconds(0.0);
				}
				return TimeSpan.FromMilliseconds((double)num);
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x0002EEA0 File Offset: 0x0002D0A0
		public DateTime LastModifiedTimestamp
		{
			get
			{
				return PInvokeUtilities.FromMillisSinceUnixEpoch(SnapshotMetadata.SnapshotMetadata_LastModifiedTime(base.SelfPtr()));
			}
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x0002EEB4 File Offset: 0x0002D0B4
		public override string ToString()
		{
			if (base.IsDisposed())
			{
				return "[NativeSnapshotMetadata: DELETED]";
			}
			return string.Format("[NativeSnapshotMetadata: IsOpen={0}, Filename={1}, Description={2}, CoverImageUrl={3}, TotalTimePlayed={4}, LastModifiedTimestamp={5}]", new object[]
			{
				this.IsOpen,
				this.Filename,
				this.Description,
				this.CoverImageURL,
				this.TotalTimePlayed,
				this.LastModifiedTimestamp
			});
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x0002EF28 File Offset: 0x0002D128
		protected override void CallDispose(HandleRef selfPointer)
		{
			SnapshotMetadata.SnapshotMetadata_Dispose(base.SelfPtr());
		}
	}
}
