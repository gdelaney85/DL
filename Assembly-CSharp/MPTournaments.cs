using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000B45 RID: 2885
public class MPTournaments
{
	// Token: 0x060056AD RID: 22189 RVA: 0x0018807C File Offset: 0x0018627C
	public MPTournaments(AttrList categoriesNode, AttrList tournamentNode, AttrList goalsNode)
	{
		foreach (Attr attr in categoriesNode)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				MPTournamentCategory mptournamentCategory = new MPTournamentCategory(asList[i].AsDic);
				this.categories.Add(mptournamentCategory.ID, mptournamentCategory);
			}
		}
		foreach (Attr attr2 in tournamentNode)
		{
			AttrList asList2 = attr2.AsList;
			for (int j = 0; j < asList2.Count; j++)
			{
				MPTournamentData mptournamentData = new MPTournamentData(asList2[j].AsDic);
				this.tournaments.Add(mptournamentData.ID, mptournamentData);
				mptournamentData.AddCategory(MPCategory.BRONZE, this.categories[mptournamentData.CategoriesID[0]]);
				mptournamentData.AddCategory(MPCategory.SILVER, this.categories[mptournamentData.CategoriesID[1]]);
				mptournamentData.AddCategory(MPCategory.GOLD, this.categories[mptournamentData.CategoriesID[2]]);
			}
		}
		this.Goals = new MPTournamentGoals(goalsNode);
	}

	// Token: 0x060056AE RID: 22190 RVA: 0x001881FC File Offset: 0x001863FC
	public MPTournamentData GetPreviousTournament()
	{
		MPTournamentData result = null;
		this.tournaments.TryGetValue(this._previousTournamentId, out result);
		return result;
	}

	// Token: 0x060056AF RID: 22191 RVA: 0x00188220 File Offset: 0x00186420
	public MPTournamentData GetCurrentTournament()
	{
		MPTournamentData result = null;
		this.tournaments.TryGetValue(this._currentTournamentId, out result);
		return result;
	}

	// Token: 0x060056B0 RID: 22192 RVA: 0x00188244 File Offset: 0x00186444
	public float GetNextTournamentTime()
	{
		DateTime actualTime = this.GetActualTime();
		int dayOfWeek = (int)actualTime.AddDays(-1.0).DayOfWeek;
		MPTournamentData mptournamentData = null;
		this.tournaments.TryGetValue(this._nextTournamentId, out mptournamentData);
		if (mptournamentData != null)
		{
			int num = (mptournamentData.StartDateWeekDay < dayOfWeek) ? (7 - dayOfWeek + mptournamentData.StartDateWeekDay) : (mptournamentData.StartDateWeekDay - dayOfWeek);
			DateTime value = actualTime;
			return (float)value.Subtract(value.TimeOfDay).AddDays((double)num).AddSeconds((double)mptournamentData.StartDateTime).Subtract(value).TotalSeconds;
		}
		return (float)actualTime.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
	}

	// Token: 0x060056B1 RID: 22193 RVA: 0x00188314 File Offset: 0x00186514
	public bool IsAnyTournamentActive()
	{
		return this.GetCurrentTournament() != null && this._today.Subtract(this.GetActualTime()).TotalSeconds > 0.0;
	}

	// Token: 0x060056B2 RID: 22194 RVA: 0x00188354 File Offset: 0x00186554
	private DateTime GetActualTime()
	{
		return DateTime.UtcNow.AddSeconds((double)HttpConnectionManager.Instance.GetServerDeltaTimestamp());
	}

	// Token: 0x060056B3 RID: 22195 RVA: 0x0018837C File Offset: 0x0018657C
	public float GetCurrentTournamentTimeRemainingFromLogin()
	{
		return this._timeRemaining;
	}

	// Token: 0x060056B4 RID: 22196 RVA: 0x00188384 File Offset: 0x00186584
	public float UpdateTournamentTimeRemainingFromLogin()
	{
		return (float)this._today.Subtract(this.GetActualTime()).TotalSeconds;
	}

	// Token: 0x060056B5 RID: 22197 RVA: 0x001883AC File Offset: 0x001865AC
	public void UpdateTournamentTimeRemainingFromLoginWithTime(float time)
	{
	}

	// Token: 0x060056B6 RID: 22198 RVA: 0x001883B0 File Offset: 0x001865B0
	public void SetCurrentTournament(string tournamentId, float timeRemaining)
	{
		this._currentTournamentId = tournamentId;
		this._timeRemaining = timeRemaining;
		this._today = this.GetActualTime().AddSeconds((double)timeRemaining);
	}

	// Token: 0x060056B7 RID: 22199 RVA: 0x001883E4 File Offset: 0x001865E4
	public void SetPreviousTournament(string tournamentId)
	{
		this._previousTournamentId = tournamentId;
	}

	// Token: 0x060056B8 RID: 22200 RVA: 0x001883F0 File Offset: 0x001865F0
	public void SetNextTournament(string tournamentId)
	{
		this._nextTournamentId = tournamentId;
	}

	// Token: 0x060056B9 RID: 22201 RVA: 0x001883FC File Offset: 0x001865FC
	public string GetCategoryStringGivenType(RankingType aType)
	{
		string result = string.Empty;
		MPTournamentData currentTournament = this.GetCurrentTournament();
		if (currentTournament == null && (aType == RankingType.MP_BRONZE || aType == RankingType.MP_SILVER || aType == RankingType.MP_GOLD || aType == RankingType.MP_GLOBAL))
		{
			return result;
		}
		if (currentTournament == null)
		{
			this.tournaments.TryGetValue(this._nextTournamentId, out currentTournament);
			if (currentTournament == null)
			{
				return result;
			}
		}
		switch (aType)
		{
		case RankingType.MP_BRONZE:
			result = currentTournament.Categories[MPCategory.BRONZE].ID;
			break;
		case RankingType.MP_SILVER:
			result = currentTournament.Categories[MPCategory.SILVER].ID;
			break;
		case RankingType.MP_GOLD:
			result = currentTournament.Categories[MPCategory.GOLD].ID;
			break;
		case RankingType.MP_PREVIOUS_BRONZE:
			result = "previous_" + currentTournament.Categories[MPCategory.BRONZE].ID;
			break;
		case RankingType.MP_PREVIOUS_SILVER:
			result = "previous_" + currentTournament.Categories[MPCategory.SILVER].ID;
			break;
		case RankingType.MP_PREVIOUS_GOLD:
			result = "previous_" + currentTournament.Categories[MPCategory.GOLD].ID;
			break;
		case RankingType.MP_GLOBAL:
			result = "global";
			break;
		}
		return result;
	}

	// Token: 0x0400472A RID: 18218
	private Dictionary<string, MPTournamentCategory> categories = new Dictionary<string, MPTournamentCategory>();

	// Token: 0x0400472B RID: 18219
	private Dictionary<string, MPTournamentData> tournaments = new Dictionary<string, MPTournamentData>();

	// Token: 0x0400472C RID: 18220
	public MPTournamentGoals Goals;

	// Token: 0x0400472D RID: 18221
	private string _previousTournamentId = string.Empty;

	// Token: 0x0400472E RID: 18222
	private string _currentTournamentId = string.Empty;

	// Token: 0x0400472F RID: 18223
	private string _nextTournamentId = string.Empty;

	// Token: 0x04004730 RID: 18224
	private DateTime _today;

	// Token: 0x04004731 RID: 18225
	private float _timeRemaining;
}
