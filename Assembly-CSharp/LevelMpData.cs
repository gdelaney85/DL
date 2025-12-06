using System;

// Token: 0x02000B40 RID: 2880
public class LevelMpData
{
	// Token: 0x0600566A RID: 22122 RVA: 0x001878F0 File Offset: 0x00185AF0
	public LevelMpData(int id, string sceneName, string thumbnail, int minLevelReq, int maxLevelReq, int downloadPriority, bool available, bool alwaysDownload, MPCategory[] categories)
	{
		this._id = id;
		this._sceneName = sceneName;
		this._thumbnail = thumbnail;
		this.MinLevelRequirement = minLevelReq;
		this.MaxLevelRequirement = maxLevelReq;
		this.DownloadPriority = downloadPriority;
		this.Available = available;
		this.Categories = categories;
		this.AlwaysDownload = alwaysDownload;
	}

	// Token: 0x17000A4B RID: 2635
	// (get) Token: 0x0600566B RID: 22123 RVA: 0x00187948 File Offset: 0x00185B48
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x17000A4C RID: 2636
	// (get) Token: 0x0600566C RID: 22124 RVA: 0x00187950 File Offset: 0x00185B50
	public string SceneName
	{
		get
		{
			return this._sceneName;
		}
	}

	// Token: 0x17000A4D RID: 2637
	// (get) Token: 0x0600566D RID: 22125 RVA: 0x00187958 File Offset: 0x00185B58
	public string Thumbnail
	{
		get
		{
			return this._thumbnail;
		}
	}

	// Token: 0x17000A4E RID: 2638
	// (get) Token: 0x0600566E RID: 22126 RVA: 0x00187960 File Offset: 0x00185B60
	// (set) Token: 0x0600566F RID: 22127 RVA: 0x00187968 File Offset: 0x00185B68
	public int MinLevelRequirement { get; private set; }

	// Token: 0x17000A4F RID: 2639
	// (get) Token: 0x06005670 RID: 22128 RVA: 0x00187974 File Offset: 0x00185B74
	// (set) Token: 0x06005671 RID: 22129 RVA: 0x0018797C File Offset: 0x00185B7C
	public int MaxLevelRequirement { get; private set; }

	// Token: 0x17000A50 RID: 2640
	// (get) Token: 0x06005672 RID: 22130 RVA: 0x00187988 File Offset: 0x00185B88
	// (set) Token: 0x06005673 RID: 22131 RVA: 0x00187990 File Offset: 0x00185B90
	public int DownloadPriority { get; private set; }

	// Token: 0x17000A51 RID: 2641
	// (get) Token: 0x06005674 RID: 22132 RVA: 0x0018799C File Offset: 0x00185B9C
	// (set) Token: 0x06005675 RID: 22133 RVA: 0x001879A4 File Offset: 0x00185BA4
	public bool Available { get; private set; }

	// Token: 0x17000A52 RID: 2642
	// (get) Token: 0x06005676 RID: 22134 RVA: 0x001879B0 File Offset: 0x00185BB0
	// (set) Token: 0x06005677 RID: 22135 RVA: 0x001879B8 File Offset: 0x00185BB8
	public bool AlwaysDownload { get; private set; }

	// Token: 0x17000A53 RID: 2643
	// (get) Token: 0x06005678 RID: 22136 RVA: 0x001879C4 File Offset: 0x00185BC4
	// (set) Token: 0x06005679 RID: 22137 RVA: 0x001879CC File Offset: 0x00185BCC
	public MPCategory[] Categories { get; private set; }

	// Token: 0x040046E7 RID: 18151
	private int _id;

	// Token: 0x040046E8 RID: 18152
	private string _sceneName;

	// Token: 0x040046E9 RID: 18153
	private string _thumbnail;
}
