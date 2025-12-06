using System;
using UnityEngine;

// Token: 0x02000D03 RID: 3331
public class LocalEmergentNotification : InboxMessage
{
	// Token: 0x06006288 RID: 25224 RVA: 0x001CC874 File Offset: 0x001CAA74
	public void ReloadParams(string infoText, string spriteName)
	{
		this.ReloadParams(infoText, spriteName, new Vector2((float)this.imageSprite.width, (float)this.imageSprite.height));
	}

	// Token: 0x06006289 RID: 25225 RVA: 0x001CC8A8 File Offset: 0x001CAAA8
	public void ReloadParams(string infoText, string spriteName, Vector2 size)
	{
		this._infoText = infoText;
		this._spriteName = spriteName;
		this._size = size;
		this.ShowMessageElements();
	}

	// Token: 0x0600628A RID: 25226 RVA: 0x001CC8C8 File Offset: 0x001CAAC8
	private string GetTitle()
	{
		MessageElement.EmergentNotifType notificationType = this.element.notificationType;
		if (notificationType != MessageElement.EmergentNotifType.TOURNAMENT_GOAL)
		{
			return string.Empty;
		}
		return "tid_title_tournament_goal";
	}

	// Token: 0x0600628B RID: 25227 RVA: 0x001CC8F8 File Offset: 0x001CAAF8
	private string GetNotificationText()
	{
		MessageElement.EmergentNotifType notificationType = this.element.notificationType;
		if (notificationType != MessageElement.EmergentNotifType.TOURNAMENT_GOAL)
		{
			return string.Empty;
		}
		string arg = PrototypeHelper.FormatValueWithPoints(GameData.Instance.GetTournamentsGoalsById(this.element.messageId).Requirements[UserState.Instance.CurrentTournamentCategoryType].Value);
		NetworkBoosterType key = GameData.Instance.GetTournamentsGoalsById(this.element.messageId).Requirements[UserState.Instance.CurrentTournamentCategoryType].Key;
		return string.Format(ServiceLocator.Instance.LocalizationManager.GetWord(this._infoText, null), arg, this.GetBoosterName(key));
	}

	// Token: 0x0600628C RID: 25228 RVA: 0x001CC9B0 File Offset: 0x001CABB0
	private string GetBoosterName(NetworkBoosterType booster)
	{
		string result = string.Empty;
		if (booster != NetworkBoosterType.NONE)
		{
			string key = "tid_nbt_" + booster.ToString().ToLower();
			string word = ServiceLocator.Instance.LocalizationManager.GetWord(key, null);
			result = word;
		}
		return result;
	}

	// Token: 0x0600628D RID: 25229 RVA: 0x001CC9FC File Offset: 0x001CABFC
	public override void ShowMessageElements()
	{
		this.imageSprite.mainTexture = (Resources.Load(this._spriteName) as Texture);
		this.MessageSubject.SetKey(this.GetTitle(), false);
		this.MessageBody.SetText(this.GetNotificationText(), false);
		this.changeSize = true;
	}

	// Token: 0x0600628E RID: 25230 RVA: 0x001CCA50 File Offset: 0x001CAC50
	private void ReloadSize()
	{
		this.imageSprite.width = (int)this._size.x;
		this.imageSprite.height = (int)this._size.y;
	}

	// Token: 0x0600628F RID: 25231 RVA: 0x001CCA8C File Offset: 0x001CAC8C
	public override void OnClickButtonAccept()
	{
	}

	// Token: 0x06006290 RID: 25232 RVA: 0x001CCA90 File Offset: 0x001CAC90
	public override void AcceptEffect()
	{
	}

	// Token: 0x06006291 RID: 25233 RVA: 0x001CCA94 File Offset: 0x001CAC94
	private void Update()
	{
		if (this.changeSize)
		{
			this.changeSize = false;
			this.ReloadSize();
		}
	}

	// Token: 0x04005416 RID: 21526
	private string _spriteName = string.Empty;

	// Token: 0x04005417 RID: 21527
	private string _infoText = string.Empty;

	// Token: 0x04005418 RID: 21528
	private Vector2 _size = Vector3.zero;

	// Token: 0x04005419 RID: 21529
	private bool changeSize;

	// Token: 0x0400541A RID: 21530
	public UITexture imageSprite;
}
