using System;

namespace GooglePlayGames.BasicApi.Events
{
	// Token: 0x020000DD RID: 221
	public interface IEvent
	{
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060007C3 RID: 1987
		string Id { get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060007C4 RID: 1988
		string Name { get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060007C5 RID: 1989
		string Description { get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060007C6 RID: 1990
		string ImageUrl { get; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060007C7 RID: 1991
		ulong CurrentCount { get; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060007C8 RID: 1992
		EventVisibility Visibility { get; }
	}
}
