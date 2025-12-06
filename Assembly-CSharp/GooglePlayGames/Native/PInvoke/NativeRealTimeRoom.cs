using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001BF RID: 447
	internal class NativeRealTimeRoom : BaseReferenceHolder
	{
		// Token: 0x06000E97 RID: 3735 RVA: 0x0002E9E0 File Offset: 0x0002CBE0
		internal NativeRealTimeRoom(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x0002E9EC File Offset: 0x0002CBEC
		internal string Id()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr size) => RealTimeRoom.RealTimeRoom_Id(base.SelfPtr(), out_string, size));
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0002EA00 File Offset: 0x0002CC00
		internal IEnumerable<MultiplayerParticipant> Participants()
		{
			return PInvokeUtilities.ToEnumerable<MultiplayerParticipant>(RealTimeRoom.RealTimeRoom_Participants_Length(base.SelfPtr()), (UIntPtr index) => new MultiplayerParticipant(RealTimeRoom.RealTimeRoom_Participants_GetElement(base.SelfPtr(), index)));
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x0002EA20 File Offset: 0x0002CC20
		internal uint ParticipantCount()
		{
			return RealTimeRoom.RealTimeRoom_Participants_Length(base.SelfPtr()).ToUInt32();
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x0002EA40 File Offset: 0x0002CC40
		internal Types.RealTimeRoomStatus Status()
		{
			return RealTimeRoom.RealTimeRoom_Status(base.SelfPtr());
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x0002EA50 File Offset: 0x0002CC50
		protected override void CallDispose(HandleRef selfPointer)
		{
			RealTimeRoom.RealTimeRoom_Dispose(selfPointer);
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x0002EA58 File Offset: 0x0002CC58
		internal static NativeRealTimeRoom FromPointer(IntPtr selfPointer)
		{
			if (selfPointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeRealTimeRoom(selfPointer);
		}
	}
}
