using System;

// Token: 0x02000AF2 RID: 2802
public class AchievementData
{
	// Token: 0x060052DA RID: 21210 RVA: 0x0017E6AC File Offset: 0x0017C8AC
	public AchievementData(string idAchievement, string typeAchivement, string idAchievementIOS, string idAchievementAndroid)
	{
		this._idAchievement = idAchievement;
		this.IdAchievementIOS = idAchievementIOS;
		this.IdAchievementAndroid = idAchievementAndroid;
		try
		{
			object obj = Enum.Parse(typeof(Achievement), typeAchivement.ToUpper());
			if (obj != null)
			{
				this._typeAchievement = (Achievement)((int)obj);
			}
			else
			{
				this._typeAchievement = Achievement.ACHIVEMENT_NONE;
			}
		}
		catch
		{
		}
	}

	// Token: 0x17000916 RID: 2326
	// (get) Token: 0x060052DB RID: 21211 RVA: 0x0017E73C File Offset: 0x0017C93C
	public Achievement AchievementType
	{
		get
		{
			return this._typeAchievement;
		}
	}

	// Token: 0x17000917 RID: 2327
	// (get) Token: 0x060052DC RID: 21212 RVA: 0x0017E744 File Offset: 0x0017C944
	public string IdAchievement
	{
		get
		{
			return this._idAchievement;
		}
	}

	// Token: 0x17000918 RID: 2328
	// (get) Token: 0x060052DD RID: 21213 RVA: 0x0017E74C File Offset: 0x0017C94C
	// (set) Token: 0x060052DE RID: 21214 RVA: 0x0017E754 File Offset: 0x0017C954
	public string IdAchievementIOS { get; private set; }

	// Token: 0x17000919 RID: 2329
	// (get) Token: 0x060052DF RID: 21215 RVA: 0x0017E760 File Offset: 0x0017C960
	// (set) Token: 0x060052E0 RID: 21216 RVA: 0x0017E768 File Offset: 0x0017C968
	public string IdAchievementAndroid { get; private set; }

	// Token: 0x0400438B RID: 17291
	private string _idAchievement = string.Empty;

	// Token: 0x0400438C RID: 17292
	private Achievement _typeAchievement;
}
