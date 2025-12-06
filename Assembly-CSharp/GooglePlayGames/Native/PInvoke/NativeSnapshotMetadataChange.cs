using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C6 RID: 454
	internal class NativeSnapshotMetadataChange : BaseReferenceHolder
	{
		// Token: 0x06000ED4 RID: 3796 RVA: 0x0002EF68 File Offset: 0x0002D168
		internal NativeSnapshotMetadataChange(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0002EF74 File Offset: 0x0002D174
		protected override void CallDispose(HandleRef selfPointer)
		{
			SnapshotMetadataChange.SnapshotMetadataChange_Dispose(selfPointer);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0002EF7C File Offset: 0x0002D17C
		internal static NativeSnapshotMetadataChange FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeSnapshotMetadataChange(pointer);
		}

		// Token: 0x020001C7 RID: 455
		internal class Builder : BaseReferenceHolder
		{
			// Token: 0x06000ED7 RID: 3799 RVA: 0x0002EF9C File Offset: 0x0002D19C
			internal Builder() : base(SnapshotMetadataChangeBuilder.SnapshotMetadataChange_Builder_Construct())
			{
			}

			// Token: 0x06000ED8 RID: 3800 RVA: 0x0002EFAC File Offset: 0x0002D1AC
			protected override void CallDispose(HandleRef selfPointer)
			{
				SnapshotMetadataChangeBuilder.SnapshotMetadataChange_Builder_Dispose(selfPointer);
			}

			// Token: 0x06000ED9 RID: 3801 RVA: 0x0002EFB4 File Offset: 0x0002D1B4
			internal NativeSnapshotMetadataChange.Builder SetDescription(string description)
			{
				SnapshotMetadataChangeBuilder.SnapshotMetadataChange_Builder_SetDescription(base.SelfPtr(), description);
				return this;
			}

			// Token: 0x06000EDA RID: 3802 RVA: 0x0002EFC4 File Offset: 0x0002D1C4
			internal NativeSnapshotMetadataChange.Builder SetPlayedTime(ulong playedTime)
			{
				SnapshotMetadataChangeBuilder.SnapshotMetadataChange_Builder_SetPlayedTime(base.SelfPtr(), playedTime);
				return this;
			}

			// Token: 0x06000EDB RID: 3803 RVA: 0x0002EFD4 File Offset: 0x0002D1D4
			internal NativeSnapshotMetadataChange.Builder SetCoverImageFromPngData(byte[] pngData)
			{
				Misc.CheckNotNull<byte[]>(pngData);
				SnapshotMetadataChangeBuilder.SnapshotMetadataChange_Builder_SetCoverImageFromPngData(base.SelfPtr(), pngData, new UIntPtr((ulong)pngData.LongLength));
				return this;
			}

			// Token: 0x06000EDC RID: 3804 RVA: 0x0002F000 File Offset: 0x0002D200
			internal NativeSnapshotMetadataChange Build()
			{
				return NativeSnapshotMetadataChange.FromPointer(SnapshotMetadataChangeBuilder.SnapshotMetadataChange_Builder_Create(base.SelfPtr()));
			}
		}
	}
}
