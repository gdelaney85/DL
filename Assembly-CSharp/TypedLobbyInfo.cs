using System;

// Token: 0x0200036D RID: 877
public class TypedLobbyInfo : TypedLobby
{
	// Token: 0x06001C9A RID: 7322 RVA: 0x00086460 File Offset: 0x00084660
	public override string ToString()
	{
		return string.Format("TypedLobbyInfo '{0}'[{1}] rooms: {2} players: {3}", new object[]
		{
			this.Name,
			this.Type,
			this.RoomCount,
			this.PlayerCount
		});
	}

	// Token: 0x04001641 RID: 5697
	public int PlayerCount;

	// Token: 0x04001642 RID: 5698
	public int RoomCount;
}
