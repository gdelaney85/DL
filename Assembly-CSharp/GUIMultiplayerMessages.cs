using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A85 RID: 2693
public class GUIMultiplayerMessages : MonoBehaviour
{
	// Token: 0x06004F90 RID: 20368 RVA: 0x00169A48 File Offset: 0x00167C48
	private void Awake()
	{
		GUIMultiplayerMessages.instance = this;
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x00169A50 File Offset: 0x00167C50
	private void Start()
	{
		this.Reset();
	}

	// Token: 0x06004F92 RID: 20370 RVA: 0x00169A58 File Offset: 0x00167C58
	public void Reset()
	{
		this._countingDown = false;
		this._startTimeServer = 0f;
		this._startTimeLocal = 0f;
		this._countingDownNumber = 3;
		this._warningAttacks.Clear();
	}

	// Token: 0x06004F93 RID: 20371 RVA: 0x00169A8C File Offset: 0x00167C8C
	private void Update()
	{
		if (this._countingDown && this._countingDownNumber >= 0)
		{
			float val = this._startTimeServer - (float)PhotonNetwork.time;
			float val2 = this._startTimeLocal - Time.realtimeSinceStartup;
			float num = Math.Min(val, val2);
			if (num <= (float)this._countingDownNumber)
			{
				base.StartCoroutine(this.ShowCountdown(this._countingDownNumber));
				this._countingDownNumber--;
			}
		}
	}

	// Token: 0x06004F94 RID: 20372 RVA: 0x00169B04 File Offset: 0x00167D04
	public void ShowMutiplayerFinish()
	{
		iTween.Stop(this.NetworkCounterLabel.gameObject);
		iTween.Stop(this.NetworkCounterLabelAux.gameObject);
		this.NetworkCounterLabel.alpha = 0f;
		this.NetworkCounterLabelAux.alpha = 0f;
		this.FinishLabel.gameObject.SetActive(true);
		this.FinishLabel.transform.localScale = Vector3.zero;
		iTween.ScaleTo(this.FinishLabel.gameObject, iTween.Hash(new object[]
		{
			"scale",
			Vector3.one,
			"time",
			1f
		}));
		this.WaitingForPlayersLabel.gameObject.SetActive(true);
		this.WaitingForPlayersLabel.transform.localScale = Vector3.zero;
		iTween.ScaleTo(this.WaitingForPlayersLabel.gameObject, iTween.Hash(new object[]
		{
			"scale",
			Vector3.one,
			"time",
			1f,
			"delay",
			1f
		}));
	}

	// Token: 0x06004F95 RID: 20373 RVA: 0x00169C3C File Offset: 0x00167E3C
	public void ShowMultiplayerStartCountDown(float StartTimeServer, float offsetTimeLocal)
	{
		this._startTimeServer = StartTimeServer;
		this._startTimeLocal = Time.realtimeSinceStartup + offsetTimeLocal;
		this._countingDown = true;
	}

	// Token: 0x06004F96 RID: 20374 RVA: 0x00169C5C File Offset: 0x00167E5C
	private IEnumerator ShowCountdown(int n)
	{
		iTween.Stop(this.NewNetworkCounterFade.gameObject);
		this.NewNetworkCounterFade.alpha = 1f;
		string text = string.Empty;
		if (n > 0)
		{
			text = n.ToString();
			MasterAudio.PlaySoundAndForget("LVLCountDown", 1f, null, 0f, null);
		}
		else
		{
			text = ServiceLocator.Instance.LocalizationManager.GetWord("tid_race_countdown_go", null);
			MasterAudio.PlaySoundAndForget("LVLCountDownLast", 1f, null, 0f, null);
		}
		this.NewNetworkCounterFade.SetText(text, false);
		this.NewNetworkCounterFade.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.5f);
		TweenAlpha ta = TweenAlpha.Begin(this.NewNetworkCounterFade.gameObject, 0.3f, 0f);
		ta.from = 1f;
		yield break;
	}

	// Token: 0x06004F97 RID: 20375 RVA: 0x00169C88 File Offset: 0x00167E88
	public void SetSOSMessageActive(bool active)
	{
		this.NetworkSOSMessage.gameObject.SetActive(active);
		this.NetworkSOSTimer.gameObject.SetActive(active);
		this.NetworkSOSMeters.gameObject.SetActive(active);
	}

	// Token: 0x06004F98 RID: 20376 RVA: 0x00169CC8 File Offset: 0x00167EC8
	public void ShowBadNotification(string message)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(this.BadNotificationLabel.gameObject, this.BadNotificationLabel.transform.position, this.BadNotificationLabel.transform.rotation) as GameObject;
		gameObject.transform.parent = this.BadNotificationLabel.transform.parent;
		gameObject.transform.localScale = this.BadNotificationLabel.transform.localScale;
		gameObject.GetComponent<UILabel>().SetKey(message, false);
		gameObject.SetActive(true);
		TweenPosition.Begin(gameObject, 1.5f, gameObject.transform.localPosition + Vector3.up * 100f);
		base.StartCoroutine(this.FadeOutAndDestroy(gameObject, 1f, 0.5f));
	}

	// Token: 0x06004F99 RID: 20377 RVA: 0x00169D98 File Offset: 0x00167F98
	private IEnumerator FadeOutAndDestroy(GameObject go, float waitTime, float fadeTime)
	{
		yield return new WaitForSeconds(waitTime);
		TweenAlpha ta = TweenAlpha.Begin(go, fadeTime, 0f);
		ta.from = 1f;
		UnityEngine.Object.Destroy(go, fadeTime + 0.2f);
		yield break;
	}

	// Token: 0x06004F9A RID: 20378 RVA: 0x00169DD8 File Offset: 0x00167FD8
	public void ShowAttackWarning(NetworkAttackObject missile)
	{
		this._warningAttacks.Add(missile);
		if (!this.WarningAdviceSprite.gameObject.activeSelf)
		{
			this.WarningAdviceSprite.gameObject.SetActive(true);
			this.WarningAttackTexture.mainTexture = (Resources.Load(missile.GetIconName()) as Texture);
			TweenAlpha tweenAlpha = TweenAlpha.Begin(this.WarningAdviceSprite.gameObject, 0.3f, 0.5f);
			tweenAlpha.from = 1f;
			tweenAlpha.style = UITweener.Style.PingPong;
		}
	}

	// Token: 0x06004F9B RID: 20379 RVA: 0x00169E60 File Offset: 0x00168060
	public void HideAttackWarning(NetworkAttackObject missile)
	{
		this._warningAttacks.Remove(missile);
		if (this._warningAttacks.Count == 0)
		{
			iTween.Stop(this.WarningAdviceSprite.gameObject);
			this.WarningAdviceSprite.gameObject.SetActive(false);
		}
		else
		{
			this.WarningAttackTexture.mainTexture = (Resources.Load(this._warningAttacks[0].GetIconName()) as Texture);
		}
	}

	// Token: 0x04003F49 RID: 16201
	private const string kRaceCountdownGoMessage = "tid_race_countdown_go";

	// Token: 0x04003F4A RID: 16202
	private const string kCountDownSound = "LVLCountDown";

	// Token: 0x04003F4B RID: 16203
	private const string kCountDownLastSound = "LVLCountDownLast";

	// Token: 0x04003F4C RID: 16204
	public static GUIMultiplayerMessages instance;

	// Token: 0x04003F4D RID: 16205
	public UILabel NetworkCounterLabel;

	// Token: 0x04003F4E RID: 16206
	public UILabel NetworkCounterLabelAux;

	// Token: 0x04003F4F RID: 16207
	public UILabel NewNetworkCounterFade;

	// Token: 0x04003F50 RID: 16208
	public UILabel FinishLabel;

	// Token: 0x04003F51 RID: 16209
	public UILabel WaitingForPlayersLabel;

	// Token: 0x04003F52 RID: 16210
	public UILabel NetworkSOSMessage;

	// Token: 0x04003F53 RID: 16211
	public UILabel NetworkSOSTimer;

	// Token: 0x04003F54 RID: 16212
	public UILabel NetworkSOSMeters;

	// Token: 0x04003F55 RID: 16213
	public UILabel BadNotificationLabel;

	// Token: 0x04003F56 RID: 16214
	public UISprite WarningAdviceSprite;

	// Token: 0x04003F57 RID: 16215
	public UITexture WarningAttackTexture;

	// Token: 0x04003F58 RID: 16216
	private bool _countingDown;

	// Token: 0x04003F59 RID: 16217
	private float _startTimeServer;

	// Token: 0x04003F5A RID: 16218
	private float _startTimeLocal;

	// Token: 0x04003F5B RID: 16219
	private int _countingDownNumber = 3;

	// Token: 0x04003F5C RID: 16220
	private readonly List<NetworkAttackObject> _warningAttacks = new List<NetworkAttackObject>();
}
