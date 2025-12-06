using System;

// Token: 0x02000AFE RID: 2814
public class DLFriend
{
	// Token: 0x06005358 RID: 21336 RVA: 0x0017F330 File Offset: 0x0017D530
	public DLFriend(string aid, string aname, FRIEND_STATE astate, bool bot = false)
	{
		this.id = aid;
		this.name = aname;
		this.state = astate;
		this.isBot = bot;
	}

	// Token: 0x17000955 RID: 2389
	// (get) Token: 0x06005359 RID: 21337 RVA: 0x0017F358 File Offset: 0x0017D558
	public string ID
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x17000956 RID: 2390
	// (get) Token: 0x0600535A RID: 21338 RVA: 0x0017F360 File Offset: 0x0017D560
	public string Name
	{
		get
		{
			return this.name;
		}
	}

	// Token: 0x17000957 RID: 2391
	// (get) Token: 0x0600535B RID: 21339 RVA: 0x0017F368 File Offset: 0x0017D568
	public bool IsBot
	{
		get
		{
			return this.isBot;
		}
	}

	// Token: 0x17000958 RID: 2392
	// (get) Token: 0x0600535C RID: 21340 RVA: 0x0017F370 File Offset: 0x0017D570
	public FRIEND_STATE State
	{
		get
		{
			return this.state;
		}
	}

	// Token: 0x040043D7 RID: 17367
	private string id;

	// Token: 0x040043D8 RID: 17368
	private string name;

	// Token: 0x040043D9 RID: 17369
	private FRIEND_STATE state;

	// Token: 0x040043DA RID: 17370
	private bool isBot;
}
