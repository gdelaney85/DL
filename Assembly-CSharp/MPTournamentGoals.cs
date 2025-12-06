using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000B48 RID: 2888
public class MPTournamentGoals
{
	// Token: 0x060056D5 RID: 22229 RVA: 0x00188AD8 File Offset: 0x00186CD8
	public MPTournamentGoals(AttrList node)
	{
		this.Goals = new Dictionary<string, MPTournamentGoalData>();
		foreach (Attr attr in node)
		{
			AttrList asList = attr.AsList;
			for (int i = 0; i < asList.Count; i++)
			{
				MPTournamentGoalData mptournamentGoalData = new MPTournamentGoalData(asList[i].AsDic);
				this.Goals.Add(mptournamentGoalData.ID, mptournamentGoalData);
			}
		}
	}

	// Token: 0x060056D6 RID: 22230 RVA: 0x00188B60 File Offset: 0x00186D60
	public void SetActiveGoal(string id)
	{
		if (this.ActiveGoals.Count > 0)
		{
			this.Goals[this.ActiveGoals[0]].IsActive = false;
			this.ActiveGoals.RemoveAt(0);
		}
		this.ActiveGoals.Add(id);
		this.Goals[id].IsActive = true;
		this.Goals[id].GoalProgress = 0;
	}

	// Token: 0x060056D7 RID: 22231 RVA: 0x00188BD8 File Offset: 0x00186DD8
	public Dictionary<string, MPTournamentGoalData> GetGoalsData()
	{
		return this.Goals;
	}

	// Token: 0x060056D8 RID: 22232 RVA: 0x00188BE0 File Offset: 0x00186DE0
	public MPTournamentGoalData GetGoalData(string id)
	{
		if (this.Goals.ContainsKey(id))
		{
			return this.Goals[id];
		}
		return null;
	}

	// Token: 0x060056D9 RID: 22233 RVA: 0x00188C04 File Offset: 0x00186E04
	public void SendTournamentGoalsProgressToBackend()
	{
		foreach (KeyValuePair<string, MPTournamentGoalData> keyValuePair in this.Goals)
		{
			if (keyValuePair.Value.IsActive && !keyValuePair.Value.IsNotificatedCompleted)
			{
				CommandHelper.UpdateMPGoalMessageCommand(keyValuePair.Value.ID, keyValuePair.Value.GoalProgress);
				if (keyValuePair.Value.Achieved(UserState.Instance.CurrentTournamentCategoryType) && !keyValuePair.Value.IsNotificatedCompleted)
				{
					keyValuePair.Value.IsNotificatedCompleted = true;
					CommandHelper.FinishMPGoalMessageCommand(keyValuePair.Value.ID);
				}
			}
		}
	}

	// Token: 0x060056DA RID: 22234 RVA: 0x00188CEC File Offset: 0x00186EEC
	public void ResetAllGoals()
	{
		foreach (KeyValuePair<string, MPTournamentGoalData> keyValuePair in this.Goals)
		{
			keyValuePair.Value.IsActive = false;
			keyValuePair.Value.GoalProgress = 0;
		}
		this.ActiveGoals.Clear();
	}

	// Token: 0x060056DB RID: 22235 RVA: 0x00188D70 File Offset: 0x00186F70
	public void InitializeTournamentGoalByBackend(string id, int progress)
	{
		if (this.Goals.ContainsKey(id))
		{
			this.Goals[id].IsActive = true;
			this.Goals[id].GoalProgress = progress;
			this.Goals[id].IsNotificatedCompleted = this.Goals[id].Achieved(UserState.Instance.CurrentTournamentCategoryType);
			this.ActiveGoals.Add(this.Goals[id].ID);
		}
	}

	// Token: 0x060056DC RID: 22236 RVA: 0x00188DFC File Offset: 0x00186FFC
	public void AdminPanelAddProgress(int index)
	{
		MPTournamentGoalData mptournamentGoalData;
		this.Goals.TryGetValue(this.ActiveGoals[index], out mptournamentGoalData);
		if (mptournamentGoalData != null)
		{
			mptournamentGoalData.AdminPanelAddProgress(UserState.Instance.CurrentTournamentCategoryType);
		}
	}

	// Token: 0x0400474E RID: 18254
	private Dictionary<string, MPTournamentGoalData> Goals;

	// Token: 0x0400474F RID: 18255
	private List<string> ActiveGoals = new List<string>();
}
