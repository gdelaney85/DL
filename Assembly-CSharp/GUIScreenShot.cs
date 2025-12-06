using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A87 RID: 2695
public class GUIScreenShot : MonoBehaviour
{
	// Token: 0x06004FA3 RID: 20387 RVA: 0x00169FB8 File Offset: 0x001681B8
	public void SetActionAfterShare(Action act)
	{
		this.AfterShareAction = act;
	}

	// Token: 0x06004FA4 RID: 20388 RVA: 0x00169FC4 File Offset: 0x001681C4
	public void SetActionAfterFailShare(Action act)
	{
		this.AfterFailShareAction = act;
	}

	// Token: 0x06004FA5 RID: 20389 RVA: 0x00169FD0 File Offset: 0x001681D0
	public void ComposeAndSaveScreenShot(GameObject parentObj, Camera screenShotCamera, int episode, int level)
	{
		this.confettis1.Play();
		this.confettis2.Play();
		this._parentObject = parentObj;
		this.campaignShare.SetActive(true);
		this.fastTrackNormalShare.SetActive(false);
		LevelData anyLevelById = GameData.Instance.GetAnyLevelById(UserState.Instance.CurrentLevel);
		string localizedText = string.Empty;
		if (anyLevelById != null && !anyLevelById.IsNormalNode)
		{
			this.completedLabel.SetKey("tid_share_sshot_bonus", false);
			localizedText = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_bonus", null), GlobalAppData.HTTPVersionURL);
		}
		else
		{
			this.completedLabel.SetKey("tid_share_sshot_campaign", false, new string[]
			{
				episode.ToString(),
				level.ToString()
			});
			localizedText = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_campaign", null), GlobalAppData.HTTPVersionURL, episode.ToString(), level.ToString());
		}
		if (ScreenShotController.IsValid)
		{
			this.baseTexture.mainTexture = ScreenShotController.Instance.GetFirstTexture();
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_screen_share_subject", null);
		base.StartCoroutine(this.SaveFinalScreenShot(screenShotCamera, localizedText, word));
	}

	// Token: 0x06004FA6 RID: 20390 RVA: 0x0016A114 File Offset: 0x00168314
	public void ComposeAndSaveFastTrack(GameObject parentObj, Camera screenShotCamera, int score, int maxScore, bool isMax)
	{
		this.confettis1.Play();
		this.confettis2.Play();
		this._parentObject = parentObj;
		this.campaignShare.SetActive(false);
		this.fastTrackNormalShare.SetActive(true);
		this.fastTrackScore.SetText(score.ToString(), false);
		this.fastTrackBestScore.SetText(maxScore.ToString(), false);
		if (ScreenShotController.IsValid)
		{
			this.baseTexture.mainTexture = ScreenShotController.Instance.GetFirstTexture();
		}
		string localizedText = string.Empty;
		if (isMax)
		{
			localizedText = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_fastTrack_high_score", null), GlobalAppData.HTTPVersionURL, maxScore.ToString());
		}
		else
		{
			localizedText = string.Format(ServiceLocator.Instance.LocalizationManager.GetWord("tid_share_text_fastTrack_normal", null), GlobalAppData.HTTPVersionURL, score.ToString(), maxScore.ToString());
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_screen_share_subject", null);
		base.StartCoroutine(this.SaveFinalScreenShot(screenShotCamera, localizedText, word));
	}

	// Token: 0x06004FA7 RID: 20391 RVA: 0x0016A228 File Offset: 0x00168428
	private IEnumerator SaveFinalScreenShot(Camera screenShotCamera, string localizedText, string localizedSubject)
	{
		UIController.Instance.ShowBlockScreen(false);
		yield return 0;
		yield return new WaitForEndOfFrame();
		if (!this.shareTexture)
		{
			this.shareTexture = PrototypeHelper.GetScreenShotTexture(screenShotCamera, true, false, false);
		}
		this.confettis1.Stop();
		this.confettis2.Stop();
		if (ScreenShotController.IsValid)
		{
			ScreenShotController.Instance.ShareScreenShot(this._parentObject.transform, this.shareTexture, localizedText, localizedSubject, this.AfterShareAction, this.AfterFailShareAction);
		}
		yield break;
	}

	// Token: 0x06004FA8 RID: 20392 RVA: 0x0016A270 File Offset: 0x00168470
	private void UnloadScreenShot()
	{
		if (this.shareTexture != null)
		{
			Resources.UnloadAsset(this.shareTexture);
			UnityEngine.Object.Destroy(this.shareTexture);
			this.shareTexture = null;
		}
	}

	// Token: 0x06004FA9 RID: 20393 RVA: 0x0016A2AC File Offset: 0x001684AC
	private void OnDestroy()
	{
		this.UnloadScreenShot();
	}

	// Token: 0x04003F60 RID: 16224
	public GameObject campaignShare;

	// Token: 0x04003F61 RID: 16225
	public GameObject fastTrackNormalShare;

	// Token: 0x04003F62 RID: 16226
	public UITexture baseTexture;

	// Token: 0x04003F63 RID: 16227
	public ParticleSystem confettis1;

	// Token: 0x04003F64 RID: 16228
	public ParticleSystem confettis2;

	// Token: 0x04003F65 RID: 16229
	public UILabel completedLabel;

	// Token: 0x04003F66 RID: 16230
	public UILabel fastTrackScore;

	// Token: 0x04003F67 RID: 16231
	public UILabel fastTrackBestScore;

	// Token: 0x04003F68 RID: 16232
	private Texture2D shareTexture;

	// Token: 0x04003F69 RID: 16233
	private GameObject _parentObject;

	// Token: 0x04003F6A RID: 16234
	private Action AfterShareAction;

	// Token: 0x04003F6B RID: 16235
	private Action AfterFailShareAction;
}
