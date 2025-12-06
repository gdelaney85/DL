using System;

namespace ExitGames.Client.Photon
{
	// Token: 0x02000368 RID: 872
	public enum EventCaching : byte
	{
		// Token: 0x04001621 RID: 5665
		DoNotCache,
		// Token: 0x04001622 RID: 5666
		[Obsolete]
		MergeCache,
		// Token: 0x04001623 RID: 5667
		[Obsolete]
		ReplaceCache,
		// Token: 0x04001624 RID: 5668
		[Obsolete]
		RemoveCache,
		// Token: 0x04001625 RID: 5669
		AddToRoomCache,
		// Token: 0x04001626 RID: 5670
		AddToRoomCacheGlobal,
		// Token: 0x04001627 RID: 5671
		RemoveFromRoomCache,
		// Token: 0x04001628 RID: 5672
		RemoveFromRoomCacheForActorsLeft,
		// Token: 0x04001629 RID: 5673
		SliceIncreaseIndex = 10,
		// Token: 0x0400162A RID: 5674
		SliceSetIndex,
		// Token: 0x0400162B RID: 5675
		SlicePurgeIndex,
		// Token: 0x0400162C RID: 5676
		SlicePurgeUpToIndex
	}
}
