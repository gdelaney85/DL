using System;
using UnityEngine;

// Token: 0x02000AB3 RID: 2739
public class PopUpPlayKeyContainerController : MonoBehaviour
{
	// Token: 0x06005116 RID: 20758 RVA: 0x00174E9C File Offset: 0x0017309C
	public void Init(int level)
	{
		this._currentLevel = level;
		this._isRewardRoom = (GameData.Instance.GetRewardRoomByLevel(this._currentLevel) != null);
		if (UserState.Instance.Keys < GameData.Instance.GetLevelById(this._currentLevel).KeysRequired && NodeMapHelper.IsRequiredToSpendKeys(this._currentLevel))
		{
			this.buttonPlay.gameObject.SetActive(false);
			this.buttonPlayUnlock.gameObject.SetActive(true);
			this._haveRemark = true;
			this.labelKeyObtainer.color = Color.red;
			this.labelKeyObtainer.applyGradient = false;
			TweenScale[] components = this.labelKeyObtainer.GetComponents<TweenScale>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].PlayForward();
			}
		}
		if (!NodeMapHelper.IsRequiredToSpendKeys(this._currentLevel))
		{
			this.labelPlay.SetKey("Play", false);
			this.GiftPrefab.gameObject.SetActive(true);
			this.KeyPrefab.gameObject.SetActive(false);
			int lengthResources = GameData.Instance.GetRewardRoomByLevel(this._currentLevel).LengthResources;
			int num = 0;
			if (UserState.Instance.GetLevelUserStateById(this._currentLevel).IsComplete)
			{
				num = lengthResources;
				this.buttonPlay.gameObject.SetActive(false);
				this.textPassLevelReward.gameObject.SetActive(true);
			}
			this.labelKeyObtainer.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				num.ToString(),
				lengthResources.ToString()
			});
			this.labelObtainReward.SetKey("tid_popupplay_open_gifts", false);
		}
		else
		{
			this.labelPlay.SetKey("tid_unlock_button_play", false);
			int keysRequired = GameData.Instance.GetLevelById(this._currentLevel).KeysRequired;
			int keys = UserState.Instance.Keys;
			this.GiftPrefab.gameObject.SetActive(false);
			this.KeyPrefab.gameObject.SetActive(true);
			this.labelKeyObtainer.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				keys.ToString(),
				keysRequired.ToString()
			});
			this.labelObtainReward.SetKey("tid_objects_needed_popup_play", false);
		}
	}

	// Token: 0x06005117 RID: 20759 RVA: 0x001750DC File Offset: 0x001732DC
	public void Unlock()
	{
		this.labelPlay.SetKey("Play", false);
		if (this._isRewardRoom)
		{
			int lengthResources = GameData.Instance.GetRewardRoomByLevel(this._currentLevel).LengthResources;
			this.labelKeyObtainer.SetKey("tid_powerup_remaining_uses", false, new string[]
			{
				"0",
				lengthResources.ToString()
			});
			this.labelObtainReward.SetKey("tid_node_info_popup_find_object", false);
		}
		AchievementController.Instance.UnlockNode();
	}

	// Token: 0x06005118 RID: 20760 RVA: 0x00175160 File Offset: 0x00173360
	public void OnRestoreGift()
	{
		this.GiftPrefab.transform.localScale = Vector3.one * 320f;
	}

	// Token: 0x06005119 RID: 20761 RVA: 0x00175184 File Offset: 0x00173384
	private void Update()
	{
		if (this._haveRemark)
		{
			this._deltaTime += Time.deltaTime;
			this.Remark.fillAmount = Mathf.Min(this._deltaTime / 0.5f, 1f);
			if (this._deltaTime > 0.5f)
			{
				this._haveRemark = false;
			}
		}
	}

	// Token: 0x0400415A RID: 16730
	private const float kRemark = 0.5f;

	// Token: 0x0400415B RID: 16731
	public UILabel labelPlay;

	// Token: 0x0400415C RID: 16732
	public UILabel labelKeyObtainer;

	// Token: 0x0400415D RID: 16733
	public UILabel labelObtainReward;

	// Token: 0x0400415E RID: 16734
	public UILabel textPassLevelReward;

	// Token: 0x0400415F RID: 16735
	public UIButton buttonPlay;

	// Token: 0x04004160 RID: 16736
	public UIWidget buttonPlayUnlock;

	// Token: 0x04004161 RID: 16737
	public GameObject KeyPrefab;

	// Token: 0x04004162 RID: 16738
	public GameObject GiftPrefab;

	// Token: 0x04004163 RID: 16739
	public UISprite Remark;

	// Token: 0x04004164 RID: 16740
	private bool _haveRemark;

	// Token: 0x04004165 RID: 16741
	private int _currentLevel;

	// Token: 0x04004166 RID: 16742
	private bool _isRewardRoom;

	// Token: 0x04004167 RID: 16743
	private float _deltaTime;
}
