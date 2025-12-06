using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x020000E3 RID: 227
	public class Invitation
	{
		// Token: 0x06000826 RID: 2086 RVA: 0x00022758 File Offset: 0x00020958
		internal Invitation(Invitation.InvType invType, string invId, Participant inviter, int variant)
		{
			this.mInvitationType = invType;
			this.mInvitationId = invId;
			this.mInviter = inviter;
			this.mVariant = variant;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00022780 File Offset: 0x00020980
		public Invitation.InvType InvitationType
		{
			get
			{
				return this.mInvitationType;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00022788 File Offset: 0x00020988
		public string InvitationId
		{
			get
			{
				return this.mInvitationId;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00022790 File Offset: 0x00020990
		public Participant Inviter
		{
			get
			{
				return this.mInviter;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00022798 File Offset: 0x00020998
		public int Variant
		{
			get
			{
				return this.mVariant;
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000227A0 File Offset: 0x000209A0
		public override string ToString()
		{
			return string.Format("[Invitation: InvitationType={0}, InvitationId={1}, Inviter={2}, Variant={3}]", new object[]
			{
				this.InvitationType,
				this.InvitationId,
				this.Inviter,
				this.Variant
			});
		}

		// Token: 0x040006DA RID: 1754
		private Invitation.InvType mInvitationType;

		// Token: 0x040006DB RID: 1755
		private string mInvitationId;

		// Token: 0x040006DC RID: 1756
		private Participant mInviter;

		// Token: 0x040006DD RID: 1757
		private int mVariant;

		// Token: 0x020000E4 RID: 228
		public enum InvType
		{
			// Token: 0x040006DF RID: 1759
			RealTime,
			// Token: 0x040006E0 RID: 1760
			TurnBased,
			// Token: 0x040006E1 RID: 1761
			Unknown
		}
	}
}
