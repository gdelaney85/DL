using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001E2 RID: 482
	internal class RealtimeRoomConfigBuilder : BaseReferenceHolder
	{
		// Token: 0x06000FC4 RID: 4036 RVA: 0x00030F0C File Offset: 0x0002F10C
		internal RealtimeRoomConfigBuilder(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x00030F18 File Offset: 0x0002F118
		internal RealtimeRoomConfigBuilder PopulateFromUIResponse(PlayerSelectUIResponse response)
		{
			RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_PopulateFromPlayerSelectUIResponse(base.SelfPtr(), response.AsPointer());
			return this;
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x00030F2C File Offset: 0x0002F12C
		internal RealtimeRoomConfigBuilder SetVariant(uint variantValue)
		{
			uint variant = (variantValue != 0U) ? variantValue : uint.MaxValue;
			RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_SetVariant(base.SelfPtr(), variant);
			return this;
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x00030F54 File Offset: 0x0002F154
		internal RealtimeRoomConfigBuilder AddInvitedPlayer(string playerId)
		{
			RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_AddPlayerToInvite(base.SelfPtr(), playerId);
			return this;
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00030F64 File Offset: 0x0002F164
		internal RealtimeRoomConfigBuilder SetExclusiveBitMask(ulong bitmask)
		{
			RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_SetExclusiveBitMask(base.SelfPtr(), bitmask);
			return this;
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x00030F74 File Offset: 0x0002F174
		internal RealtimeRoomConfigBuilder SetMinimumAutomatchingPlayers(uint minimum)
		{
			RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_SetMinimumAutomatchingPlayers(base.SelfPtr(), minimum);
			return this;
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x00030F84 File Offset: 0x0002F184
		internal RealtimeRoomConfigBuilder SetMaximumAutomatchingPlayers(uint maximum)
		{
			RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_SetMaximumAutomatchingPlayers(base.SelfPtr(), maximum);
			return this;
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x00030F94 File Offset: 0x0002F194
		internal RealtimeRoomConfig Build()
		{
			return new RealtimeRoomConfig(RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_Create(base.SelfPtr()));
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00030FA8 File Offset: 0x0002F1A8
		protected override void CallDispose(HandleRef selfPointer)
		{
			RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_Dispose(selfPointer);
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00030FB0 File Offset: 0x0002F1B0
		internal static RealtimeRoomConfigBuilder Create()
		{
			return new RealtimeRoomConfigBuilder(RealTimeRoomConfigBuilder.RealTimeRoomConfig_Builder_Construct());
		}
	}
}
