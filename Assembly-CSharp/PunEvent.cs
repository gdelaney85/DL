using System;

// Token: 0x02000378 RID: 888
internal class PunEvent
{
	// Token: 0x04001692 RID: 5778
	public const byte RPC = 200;

	// Token: 0x04001693 RID: 5779
	public const byte SendSerialize = 201;

	// Token: 0x04001694 RID: 5780
	public const byte Instantiation = 202;

	// Token: 0x04001695 RID: 5781
	public const byte CloseConnection = 203;

	// Token: 0x04001696 RID: 5782
	public const byte Destroy = 204;

	// Token: 0x04001697 RID: 5783
	public const byte RemoveCachedRPCs = 205;

	// Token: 0x04001698 RID: 5784
	public const byte SendSerializeReliable = 206;

	// Token: 0x04001699 RID: 5785
	public const byte DestroyPlayer = 207;

	// Token: 0x0400169A RID: 5786
	public const byte AssignMaster = 208;

	// Token: 0x0400169B RID: 5787
	public const byte OwnershipRequest = 209;

	// Token: 0x0400169C RID: 5788
	public const byte OwnershipTransfer = 210;

	// Token: 0x0400169D RID: 5789
	public const byte VacantViewIds = 211;
}
