using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000958 RID: 2392
public class DebugTournamentPanel : IDebugPanel
{
	// Token: 0x060045C6 RID: 17862 RVA: 0x00130CDC File Offset: 0x0012EEDC
	public DebugTournamentPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060045C7 RID: 17863 RVA: 0x00130CE8 File Offset: 0x0012EEE8
	public override void Start()
	{
	}

	// Token: 0x060045C8 RID: 17864 RVA: 0x00130CEC File Offset: 0x0012EEEC
	public override void OnDestroy()
	{
	}

	// Token: 0x060045C9 RID: 17865 RVA: 0x00130CF0 File Offset: 0x0012EEF0
	public override void OnEnable()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Bronze", Color.white, new IDebugPanel.Function(this.SetBronzeCategory), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Silver", Color.white, new IDebugPanel.Function(this.SetSilverCategory), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Gold", Color.white, new IDebugPanel.Function(this.SetGoldCategory), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Set Time To Finish To 10s", Color.white, new IDebugPanel.Function(this.SetTimeToFinishTournament), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Win 100 points", Color.white, new IDebugPanel.Function(this.Win), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Win goal 1", Color.white, new IDebugPanel.Function(this.WinGoal0), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Win goal 2", Color.white, new IDebugPanel.Function(this.WinGoal1), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Win goal 3", Color.white, new IDebugPanel.Function(this.WinGoal2), 0));
		this.goalKeys = new List<string>(GameData.Instance.GetTournamentsGoals().GetGoalsData().Keys);
		for (int i = 0; i < GameData.Instance.GetTournamentsGoals().GetGoalsData().Count; i++)
		{
			string id = this.goalKeys[i];
			string text = string.Format("Goal : {0}", GameData.Instance.GetTournamentsGoals().GetGoalData(id).ID);
			this._buttons.Add(new IDebugPanel.DebugButtonInfo(text, Color.white, new IDebugPanel.Function(this.SetTournamentGoal), i));
		}
	}

	// Token: 0x060045CA RID: 17866 RVA: 0x00130ED4 File Offset: 0x0012F0D4
	public override void OnDisable()
	{
	}

	// Token: 0x060045CB RID: 17867 RVA: 0x00130ED8 File Offset: 0x0012F0D8
	public override void Update()
	{
	}

	// Token: 0x060045CC RID: 17868 RVA: 0x00130EDC File Offset: 0x0012F0DC
	private void SetBronzeCategory(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_BRONZE), 0, 0, 1);
	}

	// Token: 0x060045CD RID: 17869 RVA: 0x00130EEC File Offset: 0x0012F0EC
	private void SetSilverCategory(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_SILVER), 0, 0, 1);
	}

	// Token: 0x060045CE RID: 17870 RVA: 0x00130EFC File Offset: 0x0012F0FC
	private void SetGoldCategory(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		CommandHelper.ChangeTournamentCategoryCommand(RankingData.StringGivenTournamentType(RankingType.MP_GOLD), 0, 0, 1);
	}

	// Token: 0x060045CF RID: 17871 RVA: 0x00130F0C File Offset: 0x0012F10C
	private void WinGoal0(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		MPTournamentGoals tournamentsGoals = GameData.Instance.GetTournamentsGoals();
		tournamentsGoals.AdminPanelAddProgress(0);
		tournamentsGoals.SendTournamentGoalsProgressToBackend();
	}

	// Token: 0x060045D0 RID: 17872 RVA: 0x00130F34 File Offset: 0x0012F134
	private void WinGoal1(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		MPTournamentGoals tournamentsGoals = GameData.Instance.GetTournamentsGoals();
		tournamentsGoals.AdminPanelAddProgress(1);
		tournamentsGoals.SendTournamentGoalsProgressToBackend();
	}

	// Token: 0x060045D1 RID: 17873 RVA: 0x00130F5C File Offset: 0x0012F15C
	private void WinGoal2(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		MPTournamentGoals tournamentsGoals = GameData.Instance.GetTournamentsGoals();
		tournamentsGoals.AdminPanelAddProgress(2);
		tournamentsGoals.SendTournamentGoalsProgressToBackend();
	}

	// Token: 0x060045D2 RID: 17874 RVA: 0x00130F84 File Offset: 0x0012F184
	private void Win(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		CommandHelper.SendStartRaceCommand();
		CommandHelper.SendEndRaceCommand(1, 0, 0, 1);
	}

	// Token: 0x060045D3 RID: 17875 RVA: 0x00130F94 File Offset: 0x0012F194
	private void SetTournamentGoal(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		string activeGoal = this.goalKeys[buttonInfo.IntParam];
		GameData.Instance.GetTournamentsGoals().SetActiveGoal(activeGoal);
	}

	// Token: 0x060045D4 RID: 17876 RVA: 0x00130FC4 File Offset: 0x0012F1C4
	private void SetTimeToFinishTournament(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLoginWithTime(10f);
	}

	// Token: 0x060045D5 RID: 17877 RVA: 0x00130FD8 File Offset: 0x0012F1D8
	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x040035EB RID: 13803
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x040035EC RID: 13804
	private List<string> goalKeys;
}
