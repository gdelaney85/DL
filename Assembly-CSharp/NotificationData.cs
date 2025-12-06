using System;

// Token: 0x02000B4D RID: 2893
public class NotificationData
{
	// Token: 0x060056F6 RID: 22262 RVA: 0x001891AC File Offset: 0x001873AC
	public NotificationData(string id, string textId, string titleTextId, double extraTime, bool enabled)
	{
		this.Id = id;
		this.TextId = textId;
		this.ExtraTime = extraTime;
		this.TitleTextId = titleTextId;
		this.Enabled = enabled;
	}

	// Token: 0x17000A7C RID: 2684
	// (get) Token: 0x060056F7 RID: 22263 RVA: 0x001891E4 File Offset: 0x001873E4
	// (set) Token: 0x060056F8 RID: 22264 RVA: 0x001891EC File Offset: 0x001873EC
	public string Id { get; private set; }

	// Token: 0x17000A7D RID: 2685
	// (get) Token: 0x060056F9 RID: 22265 RVA: 0x001891F8 File Offset: 0x001873F8
	// (set) Token: 0x060056FA RID: 22266 RVA: 0x00189200 File Offset: 0x00187400
	public string TextId { get; private set; }

	// Token: 0x17000A7E RID: 2686
	// (get) Token: 0x060056FB RID: 22267 RVA: 0x0018920C File Offset: 0x0018740C
	// (set) Token: 0x060056FC RID: 22268 RVA: 0x00189214 File Offset: 0x00187414
	public double ExtraTime { get; private set; }

	// Token: 0x17000A7F RID: 2687
	// (get) Token: 0x060056FD RID: 22269 RVA: 0x00189220 File Offset: 0x00187420
	// (set) Token: 0x060056FE RID: 22270 RVA: 0x00189228 File Offset: 0x00187428
	public string TitleTextId { get; private set; }

	// Token: 0x17000A80 RID: 2688
	// (get) Token: 0x060056FF RID: 22271 RVA: 0x00189234 File Offset: 0x00187434
	// (set) Token: 0x06005700 RID: 22272 RVA: 0x0018923C File Offset: 0x0018743C
	public bool Enabled { get; private set; }
}
