using System;

// Token: 0x02000B1E RID: 2846
public class GameModeData
{
	// Token: 0x06005533 RID: 21811 RVA: 0x00184E78 File Offset: 0x00183078
	public GameModeData(int id, string type, bool showInLobby, bool comingSoon, int orderInLobby, string card, bool hasGameState)
	{
		this.Id = id;
		if (Enum.IsDefined(typeof(GAMEMODE), type))
		{
			this.Type = (GAMEMODE)((int)Enum.Parse(typeof(GAMEMODE), type));
		}
		else
		{
			this.Type = GAMEMODE.NONE;
		}
		this.ShowInLobby = showInLobby;
		this.ComingSoon = comingSoon;
		this.OrderInLobby = orderInLobby;
		this.Card = card;
		this.HasGameState = hasGameState;
	}

	// Token: 0x170009CC RID: 2508
	// (get) Token: 0x06005534 RID: 21812 RVA: 0x00184EF8 File Offset: 0x001830F8
	// (set) Token: 0x06005535 RID: 21813 RVA: 0x00184F00 File Offset: 0x00183100
	public int Id { get; private set; }

	// Token: 0x170009CD RID: 2509
	// (get) Token: 0x06005536 RID: 21814 RVA: 0x00184F0C File Offset: 0x0018310C
	// (set) Token: 0x06005537 RID: 21815 RVA: 0x00184F14 File Offset: 0x00183114
	public GAMEMODE Type { get; set; }

	// Token: 0x170009CE RID: 2510
	// (get) Token: 0x06005538 RID: 21816 RVA: 0x00184F20 File Offset: 0x00183120
	// (set) Token: 0x06005539 RID: 21817 RVA: 0x00184F28 File Offset: 0x00183128
	public bool ShowInLobby { get; private set; }

	// Token: 0x170009CF RID: 2511
	// (get) Token: 0x0600553A RID: 21818 RVA: 0x00184F34 File Offset: 0x00183134
	// (set) Token: 0x0600553B RID: 21819 RVA: 0x00184F3C File Offset: 0x0018313C
	public bool ComingSoon { get; private set; }

	// Token: 0x170009D0 RID: 2512
	// (get) Token: 0x0600553C RID: 21820 RVA: 0x00184F48 File Offset: 0x00183148
	// (set) Token: 0x0600553D RID: 21821 RVA: 0x00184F50 File Offset: 0x00183150
	public int OrderInLobby { get; private set; }

	// Token: 0x170009D1 RID: 2513
	// (get) Token: 0x0600553E RID: 21822 RVA: 0x00184F5C File Offset: 0x0018315C
	// (set) Token: 0x0600553F RID: 21823 RVA: 0x00184F64 File Offset: 0x00183164
	public string Card { get; private set; }

	// Token: 0x170009D2 RID: 2514
	// (get) Token: 0x06005540 RID: 21824 RVA: 0x00184F70 File Offset: 0x00183170
	// (set) Token: 0x06005541 RID: 21825 RVA: 0x00184F78 File Offset: 0x00183178
	public bool HasGameState { get; private set; }
}
