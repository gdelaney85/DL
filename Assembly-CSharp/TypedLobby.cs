using System;

// Token: 0x0200036C RID: 876
public class TypedLobby
{
	// Token: 0x06001C94 RID: 7316 RVA: 0x000863DC File Offset: 0x000845DC
	public TypedLobby()
	{
		this.Name = string.Empty;
		this.Type = LobbyType.Default;
	}

	// Token: 0x06001C95 RID: 7317 RVA: 0x000863F8 File Offset: 0x000845F8
	public TypedLobby(string name, LobbyType type)
	{
		this.Name = name;
		this.Type = type;
	}

	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x06001C97 RID: 7319 RVA: 0x0008641C File Offset: 0x0008461C
	public bool IsDefault
	{
		get
		{
			return this.Type == LobbyType.Default && string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x06001C98 RID: 7320 RVA: 0x00086438 File Offset: 0x00084638
	public override string ToString()
	{
		return string.Format("lobby '{0}'[{1}]", this.Name, this.Type);
	}

	// Token: 0x0400163E RID: 5694
	public string Name;

	// Token: 0x0400163F RID: 5695
	public LobbyType Type;

	// Token: 0x04001640 RID: 5696
	public static readonly TypedLobby Default = new TypedLobby();
}
