using System;
using UnityEngine;

// Token: 0x02000AA0 RID: 2720
public class InitScreenCampaignCellController : MonoBehaviour
{
	// Token: 0x170008F4 RID: 2292
	// (get) Token: 0x06005050 RID: 20560 RVA: 0x0016E748 File Offset: 0x0016C948
	// (set) Token: 0x06005051 RID: 20561 RVA: 0x0016E750 File Offset: 0x0016C950
	public int GameModeDataId { get; private set; }

	// Token: 0x06005052 RID: 20562 RVA: 0x0016E75C File Offset: 0x0016C95C
	public void Init(int gameModeDataId)
	{
		this.typeGame = GAMEMODE.EPISODE;
		this.GameModeDataId = gameModeDataId;
		this.SetupLocalizations();
		this.LoadTextures();
		this._initialized = true;
	}

	// Token: 0x06005053 RID: 20563 RVA: 0x0016E780 File Offset: 0x0016C980
	private void OnEnable()
	{
		if (this._initialized)
		{
			this.Init(this.GameModeDataId);
		}
	}

	// Token: 0x06005054 RID: 20564 RVA: 0x0016E79C File Offset: 0x0016C99C
	private void SetupLocalizations()
	{
		this.SetupTitlesLocalizations();
		this.SetupContinuePlayingLocalization();
	}

	// Token: 0x06005055 RID: 20565 RVA: 0x0016E7AC File Offset: 0x0016C9AC
	private void SetupTitlesLocalizations()
	{
		if (!this._initialized)
		{
			this._topTitle.gameObject.SetActive(true);
			this._topTitle.SetKey("tid_initScreen_title_EPISODE", true);
		}
	}

	// Token: 0x06005056 RID: 20566 RVA: 0x0016E7DC File Offset: 0x0016C9DC
	private void SetupContinuePlayingLocalization()
	{
		this._bottomTitle.SetKey("tid_initScreen_campaign_bottom_title_continue", true);
		this._overrideLevelId = UserState.Instance.MaxLevelReached;
		string maxPlayableCampaignIdForMode = UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE);
		int num = GameData.Instance.GetLevelNodeIDByCampaignIDAndLevelID(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode, this._overrideLevelId);
		if (num == -1)
		{
			LevelData firstLevelInCampaign = GameData.Instance.GetFirstLevelInCampaign(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode);
			if (firstLevelInCampaign != null)
			{
				this._overrideLevelId = firstLevelInCampaign.Id;
				num = GameData.Instance.GetLevelNodeIDByCampaignIDAndLevelID(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode, this._overrideLevelId);
			}
		}
		if (num == -1)
		{
			num = 1;
			this._overrideLevelId = -1;
		}
		int num2 = maxPlayableCampaignIdForMode.IndexOf("_") + 1;
		string text = maxPlayableCampaignIdForMode.Substring(num2, maxPlayableCampaignIdForMode.Length - num2);
		this._bottomDesc.SetKey("tid_initScreen_campaign_bottom_desc", true, new string[]
		{
			text,
			num.ToString()
		});
	}

	// Token: 0x06005057 RID: 20567 RVA: 0x0016E8B8 File Offset: 0x0016CAB8
	private void LoadTextures()
	{
		this._topCard.SetupCardTexture("card_campaign_small", "card_coming_soon", true);
		this.LoadBottomTexture();
	}

	// Token: 0x06005058 RID: 20568 RVA: 0x0016E8D8 File Offset: 0x0016CAD8
	public void ActionCampaign()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		NodemapScenesController.Instance.OpenMode(this.typeGame, null);
	}

	// Token: 0x06005059 RID: 20569 RVA: 0x0016E8F8 File Offset: 0x0016CAF8
	public void ActionContinue()
	{
		TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.DEFAULT);
		NodeMapHelper.ContinuingCampaign = true;
		NodeMapHelper.OverrideCurrentLevel = this._overrideLevelId;
		SharedDataDragon.Instance.GoToCampaignData = true;
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		string maxPlayableCampaignIdForMode = UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE);
		GameData.Instance.CurrentEpisodeId = maxPlayableCampaignIdForMode;
		NodemapScenesController.Instance.OpenCampaign(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode);
	}

	// Token: 0x0600505A RID: 20570 RVA: 0x0016E95C File Offset: 0x0016CB5C
	private void LoadBottomTexture()
	{
		if (this._cardBottom.mainTexture == null)
		{
			this._bottomCard.SetupCardTexture("card_continue_node", "card_coming_soon", true);
		}
	}

	// Token: 0x04004034 RID: 16436
	private const string TOP_CARD_NAME = "card_campaign_small";

	// Token: 0x04004035 RID: 16437
	private const string BOTTOM_CARD_NAME = "card_continue_node";

	// Token: 0x04004036 RID: 16438
	private const string TOP_TITLE_CONTINUE = "tid_initScreen_title_EPISODE";

	// Token: 0x04004037 RID: 16439
	private const string BOTTOM_TITLE_CONTINUE = "tid_initScreen_campaign_bottom_title_continue";

	// Token: 0x04004038 RID: 16440
	private const string BOTTOM_TITLE_LEVEL_FORMAT = "tid_initScreen_campaign_bottom_desc";

	// Token: 0x04004039 RID: 16441
	private const string DEFAULT_CARD = "card_coming_soon";

	// Token: 0x0400403A RID: 16442
	[SerializeField]
	private UITexture _cardBottom;

	// Token: 0x0400403B RID: 16443
	[SerializeField]
	private UILabel _topTitle;

	// Token: 0x0400403C RID: 16444
	[SerializeField]
	private UILabel _topDesc;

	// Token: 0x0400403D RID: 16445
	[SerializeField]
	private UILabel _bottomTitle;

	// Token: 0x0400403E RID: 16446
	[SerializeField]
	private UILabel _bottomDesc;

	// Token: 0x0400403F RID: 16447
	[SerializeField]
	private UIButton _buttonContinue;

	// Token: 0x04004040 RID: 16448
	[SerializeField]
	private CardAssetReferenceComponent _topCard;

	// Token: 0x04004041 RID: 16449
	[SerializeField]
	private CardAssetReferenceComponent _bottomCard;

	// Token: 0x04004042 RID: 16450
	private GAMEMODE typeGame;

	// Token: 0x04004043 RID: 16451
	private bool _initialized;

	// Token: 0x04004044 RID: 16452
	private int _overrideLevelId = -1;
}
