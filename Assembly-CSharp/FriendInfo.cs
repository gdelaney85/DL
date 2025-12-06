using System;

// Token: 0x02000359 RID: 857
public class FriendInfo
{
	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x06001C6D RID: 7277 RVA: 0x00085660 File Offset: 0x00083860
	// (set) Token: 0x06001C6E RID: 7278 RVA: 0x00085668 File Offset: 0x00083868
	public string Name { get; protected internal set; }

	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x06001C6F RID: 7279 RVA: 0x00085674 File Offset: 0x00083874
	// (set) Token: 0x06001C70 RID: 7280 RVA: 0x0008567C File Offset: 0x0008387C
	public bool IsOnline { get; protected internal set; }

	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x06001C71 RID: 7281 RVA: 0x00085688 File Offset: 0x00083888
	// (set) Token: 0x06001C72 RID: 7282 RVA: 0x00085690 File Offset: 0x00083890
	public string Room { get; protected internal set; }

	// Token: 0x17000405 RID: 1029
	// (get) Token: 0x06001C73 RID: 7283 RVA: 0x0008569C File Offset: 0x0008389C
	public bool IsInRoom
	{
		get
		{
			return this.IsOnline && !string.IsNullOrEmpty(this.Room);
		}
	}

	// Token: 0x06001C74 RID: 7284 RVA: 0x000856BC File Offset: 0x000838BC
	public override string ToString()
	{
		return string.Format("{0}\t is: {1}", this.Name, this.IsOnline ? ((!this.IsInRoom) ? "on master" : "playing") : "offline");
	}
}
