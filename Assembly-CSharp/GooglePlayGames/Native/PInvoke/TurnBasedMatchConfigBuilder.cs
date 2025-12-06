using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001EE RID: 494
	internal class TurnBasedMatchConfigBuilder : BaseReferenceHolder
	{
		// Token: 0x06001037 RID: 4151 RVA: 0x00031C6C File Offset: 0x0002FE6C
		private TurnBasedMatchConfigBuilder(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x00031C78 File Offset: 0x0002FE78
		internal TurnBasedMatchConfigBuilder PopulateFromUIResponse(PlayerSelectUIResponse response)
		{
			TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_PopulateFromPlayerSelectUIResponse(base.SelfPtr(), response.AsPointer());
			return this;
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x00031C8C File Offset: 0x0002FE8C
		internal TurnBasedMatchConfigBuilder SetVariant(uint variant)
		{
			TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_SetVariant(base.SelfPtr(), variant);
			return this;
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x00031C9C File Offset: 0x0002FE9C
		internal TurnBasedMatchConfigBuilder AddInvitedPlayer(string playerId)
		{
			TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_AddPlayerToInvite(base.SelfPtr(), playerId);
			return this;
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x00031CAC File Offset: 0x0002FEAC
		internal TurnBasedMatchConfigBuilder SetExclusiveBitMask(ulong bitmask)
		{
			TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_SetExclusiveBitMask(base.SelfPtr(), bitmask);
			return this;
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x00031CBC File Offset: 0x0002FEBC
		internal TurnBasedMatchConfigBuilder SetMinimumAutomatchingPlayers(uint minimum)
		{
			TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_SetMinimumAutomatchingPlayers(base.SelfPtr(), minimum);
			return this;
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x00031CCC File Offset: 0x0002FECC
		internal TurnBasedMatchConfigBuilder SetMaximumAutomatchingPlayers(uint maximum)
		{
			TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_SetMaximumAutomatchingPlayers(base.SelfPtr(), maximum);
			return this;
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x00031CDC File Offset: 0x0002FEDC
		internal TurnBasedMatchConfig Build()
		{
			return new TurnBasedMatchConfig(TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_Create(base.SelfPtr()));
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00031CF0 File Offset: 0x0002FEF0
		protected override void CallDispose(HandleRef selfPointer)
		{
			TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_Dispose(selfPointer);
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00031CF8 File Offset: 0x0002FEF8
		internal static TurnBasedMatchConfigBuilder Create()
		{
			return new TurnBasedMatchConfigBuilder(TurnBasedMatchConfigBuilder.TurnBasedMatchConfig_Builder_Construct());
		}
	}
}
