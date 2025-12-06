using System;

// Token: 0x02000B69 RID: 2921
public class UpdateNodesNextVersionData
{
	// Token: 0x06005855 RID: 22613 RVA: 0x00191A7C File Offset: 0x0018FC7C
	public UpdateNodesNextVersionData(string episodeId, int levelToRemove, int levelNew, string action, string gameType)
	{
		this.EpisodeId = episodeId;
		this.LevelToRemove = levelToRemove;
		this.LevelNew = levelNew;
		if (string.IsNullOrEmpty(action))
		{
			this.Action = UpdateNodesNextVersionData.ACTION.NONE;
		}
		else if (Enum.IsDefined(typeof(UpdateNodesNextVersionData.ACTION), action.ToUpper()))
		{
			this.Action = (UpdateNodesNextVersionData.ACTION)((int)Enum.Parse(typeof(UpdateNodesNextVersionData.ACTION), action.ToUpper()));
		}
		else
		{
			this.Action = UpdateNodesNextVersionData.ACTION.NONE;
		}
		if (string.IsNullOrEmpty(gameType))
		{
			this.GameType = LevelData.GameType.NONE;
		}
		else if (Enum.IsDefined(typeof(LevelData.GameType), gameType.ToUpper()))
		{
			this.GameType = (LevelData.GameType)((int)Enum.Parse(typeof(LevelData.GameType), gameType.ToUpper()));
		}
		else
		{
			this.GameType = LevelData.GameType.NONE;
		}
	}

	// Token: 0x17000AD0 RID: 2768
	// (get) Token: 0x06005857 RID: 22615 RVA: 0x00191B74 File Offset: 0x0018FD74
	// (set) Token: 0x06005856 RID: 22614 RVA: 0x00191B68 File Offset: 0x0018FD68
	public string EpisodeId { get; private set; }

	// Token: 0x17000AD1 RID: 2769
	// (get) Token: 0x06005859 RID: 22617 RVA: 0x00191B88 File Offset: 0x0018FD88
	// (set) Token: 0x06005858 RID: 22616 RVA: 0x00191B7C File Offset: 0x0018FD7C
	public int LevelToRemove { get; private set; }

	// Token: 0x17000AD2 RID: 2770
	// (get) Token: 0x0600585B RID: 22619 RVA: 0x00191B9C File Offset: 0x0018FD9C
	// (set) Token: 0x0600585A RID: 22618 RVA: 0x00191B90 File Offset: 0x0018FD90
	public int LevelNew { get; private set; }

	// Token: 0x17000AD3 RID: 2771
	// (get) Token: 0x0600585D RID: 22621 RVA: 0x00191BB0 File Offset: 0x0018FDB0
	// (set) Token: 0x0600585C RID: 22620 RVA: 0x00191BA4 File Offset: 0x0018FDA4
	public UpdateNodesNextVersionData.ACTION Action { get; private set; }

	// Token: 0x17000AD4 RID: 2772
	// (get) Token: 0x0600585F RID: 22623 RVA: 0x00191BC4 File Offset: 0x0018FDC4
	// (set) Token: 0x0600585E RID: 22622 RVA: 0x00191BB8 File Offset: 0x0018FDB8
	public LevelData.GameType GameType { get; private set; }

	// Token: 0x02000B6A RID: 2922
	public enum ACTION
	{
		// Token: 0x040049B1 RID: 18865
		NONE,
		// Token: 0x040049B2 RID: 18866
		REMOVE,
		// Token: 0x040049B3 RID: 18867
		UPDATE
	}
}
