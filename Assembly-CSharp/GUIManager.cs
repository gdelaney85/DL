using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A82 RID: 2690
public class GUIManager : MonoBehaviour
{
	// Token: 0x06004F55 RID: 20309 RVA: 0x001684DC File Offset: 0x001666DC
	private void Awake()
	{
		GUIManager.instance = this;
	}

	// Token: 0x06004F56 RID: 20310 RVA: 0x001684E4 File Offset: 0x001666E4
	private void Start()
	{
		this.Reset();
	}

	// Token: 0x06004F57 RID: 20311 RVA: 0x001684EC File Offset: 0x001666EC
	public void Reset()
	{
		this._countingDown = false;
		this._startTimeServer = 0f;
		this._startTimeLocal = 0f;
		this._countingDownNumber = 3;
		this.CountdownFinishAction = null;
		this.ComboLabel.gameObject.SetActive(false);
		this.CounterLabel.gameObject.SetActive(false);
		this.CounterLabelAux.gameObject.SetActive(false);
		this.NewCounterFade.gameObject.SetActive(false);
		if (this.DefaultMessageLabel != null)
		{
			this.ForceDisableInfoMessage();
			this.DefaultMessageLabel.color = new Color(1f, 1f, 1f, 0f);
		}
		this._counterPosDown = new Vector3(0f, -200f, 0f);
		this._counterPosMiddle = Vector3.zero;
		this._counterPosUp = this._counterPosMiddle + (this._counterPosMiddle - this._counterPosDown);
	}

	// Token: 0x06004F58 RID: 20312 RVA: 0x001685EC File Offset: 0x001667EC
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

	// Token: 0x06004F59 RID: 20313 RVA: 0x00168664 File Offset: 0x00166864
	public void ShowCombo(int hits)
	{
		this.ComboLabel.SetKey("tid_combo", false, new string[]
		{
			hits.ToString()
		});
		base.StartCoroutine(this.AppearAndDisappear(this.ComboLabel.gameObject));
	}

	// Token: 0x06004F5A RID: 20314 RVA: 0x001686AC File Offset: 0x001668AC
	private IEnumerator AppearAndDisappear(GameObject go)
	{
		go.transform.localScale = Vector3.zero;
		go.SetActive(true);
		iTween.ScaleTo(go, Vector3.one, 0.5f);
		yield return new WaitForSeconds(1f);
		iTween.ScaleTo(go, Vector3.zero, 0.5f);
		yield return new WaitForSeconds(0.5f);
		go.SetActive(false);
		yield break;
	}

	// Token: 0x06004F5B RID: 20315 RVA: 0x001686D0 File Offset: 0x001668D0
	public void HideRaceWithColors()
	{
		this.CounterLabel.gameObject.SetActive(false);
		this.CounterLabelAux.gameObject.SetActive(false);
	}

	// Token: 0x06004F5C RID: 20316 RVA: 0x00168700 File Offset: 0x00166900
	public void ShowInfoMessage(bool enabled, string text, Color c)
	{
		this.DefaultMessageLabel.SetKey(text, false);
		this.DefaultMessageLabel.color = c;
		AlphaAnimation alphaAnimation = this.DefaultMessageLabel.gameObject.AddComponent<AlphaAnimation>();
		alphaAnimation.isReverse = !enabled;
		this.DefaultMessageLabel.gameObject.SetActive(enabled);
	}

	// Token: 0x06004F5D RID: 20317 RVA: 0x00168754 File Offset: 0x00166954
	public void ForceDisableInfoMessage()
	{
		this.DefaultMessageLabel.gameObject.SetActive(false);
		this.DefaultMessageLabel.Clear();
		AlphaAnimation component = this.DefaultMessageLabel.gameObject.GetComponent<AlphaAnimation>();
		if (component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x06004F5E RID: 20318 RVA: 0x001687A0 File Offset: 0x001669A0
	public void ShowRaceStartCountDownWithColors()
	{
		this.CounterLabel.gameObject.SetActive(true);
		this.CounterLabelAux.gameObject.SetActive(true);
		this.CounterLabel.alpha = 0f;
		this.CounterLabelAux.alpha = 0f;
		this.CounterLabelAux.SetText("3", false);
		this.CounterLabelAux.color = Color.red;
		this.CounterLabelAux.transform.localPosition = this._counterPosDown;
		TweenPosition tweenPosition = TweenPosition.Begin(this.CounterLabelAux.gameObject, 0.5f, this._counterPosMiddle);
		tweenPosition.method = UITweener.Method.EaseOut;
		TweenAlpha tweenAlpha = TweenAlpha.Begin(this.CounterLabelAux.gameObject, 0.5f, 1f);
		tweenAlpha.method = UITweener.Method.EaseOut;
		MasterAudio.PlaySoundAndForget("LVLCountDown", 1f, null, 0f, null);
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_race_countdown_go", null);
		base.StartCoroutine(this.CountDownToWithColors(2, word));
	}

	// Token: 0x06004F5F RID: 20319 RVA: 0x001688B0 File Offset: 0x00166AB0
	private IEnumerator CountDownToWithColors(int secondsLeft, string zeroText)
	{
		yield return new WaitForSeconds(1f);
		UILabel aux = this.CounterLabel;
		this.CounterLabel = this.CounterLabelAux;
		this.CounterLabelAux = aux;
		this.CounterLabelAux.alpha = 0f;
		this.CounterLabelAux.transform.localPosition = this._counterPosDown;
		if (secondsLeft > 0)
		{
			if (secondsLeft <= 1)
			{
				this.CounterLabelAux.color = Color.yellow;
			}
			else
			{
				this.CounterLabelAux.color = Color.red;
			}
			this.CounterLabelAux.SetText(secondsLeft.ToString(), false);
			MasterAudio.PlaySoundAndForget("LVLCountDown", 1f, null, 0f, null);
		}
		else
		{
			this.CounterLabelAux.color = Color.green;
			this.CounterLabelAux.SetText(zeroText, false);
			MasterAudio.PlaySoundAndForget("LVLCountDownLast", 1f, null, 0f, null);
		}
		TweenPosition tweenPositionUp = TweenPosition.Begin(this.CounterLabel.gameObject, 0.5f, this._counterPosUp);
		tweenPositionUp.method = UITweener.Method.EaseOut;
		TweenAlpha tweenAlphaUp = TweenAlpha.Begin(this.CounterLabel.gameObject, 0.5f, 0f);
		tweenAlphaUp.method = UITweener.Method.EaseOut;
		TweenPosition tweenPositionMiddle = TweenPosition.Begin(this.CounterLabelAux.gameObject, 0.5f, this._counterPosMiddle);
		tweenPositionMiddle.method = UITweener.Method.EaseOut;
		TweenAlpha tweenAlphaMiddle = TweenAlpha.Begin(this.CounterLabelAux.gameObject, 0.5f, 1f);
		tweenAlphaMiddle.method = UITweener.Method.EaseOut;
		if (secondsLeft > 0)
		{
			base.StartCoroutine(this.CountDownToWithColors(secondsLeft - 1, zeroText));
		}
		else
		{
			if (this.CountdownFinishAction != null)
			{
				this.CountdownFinishAction();
			}
			yield return new WaitForSeconds(0.5f);
			TweenAlpha tweenAlphaGO = TweenAlpha.Begin(this.CounterLabelAux.gameObject, 0.5f, 0f);
			tweenAlphaGO.method = UITweener.Method.EaseOut;
		}
		yield break;
	}

	// Token: 0x06004F60 RID: 20320 RVA: 0x001688E8 File Offset: 0x00166AE8
	private IEnumerator ShowCountdown(int n)
	{
		iTween.Stop(this.NewCounterFade.gameObject);
		this.NewCounterFade.alpha = 1f;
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
		this.NewCounterFade.SetText(text, false);
		this.NewCounterFade.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.5f);
		TweenAlpha ta = TweenAlpha.Begin(this.NewCounterFade.gameObject, 0.3f, 0f);
		ta.from = 1f;
		yield break;
	}

	// Token: 0x04003EFF RID: 16127
	private const float kCounterAnimationTime = 0.5f;

	// Token: 0x04003F00 RID: 16128
	private const string kRaceCountdownGoMessage = "tid_race_countdown_go";

	// Token: 0x04003F01 RID: 16129
	private const string kCountDownSound = "LVLCountDown";

	// Token: 0x04003F02 RID: 16130
	private const string kCountDownLastSound = "LVLCountDownLast";

	// Token: 0x04003F03 RID: 16131
	public static GUIManager instance;

	// Token: 0x04003F04 RID: 16132
	public UILabel ComboLabel;

	// Token: 0x04003F05 RID: 16133
	public UILabel CounterLabel;

	// Token: 0x04003F06 RID: 16134
	public UILabel CounterLabelAux;

	// Token: 0x04003F07 RID: 16135
	public UILabel NewCounterFade;

	// Token: 0x04003F08 RID: 16136
	public UIWidget containerAppearCollectedGem;

	// Token: 0x04003F09 RID: 16137
	public UILabel DefaultMessageLabel;

	// Token: 0x04003F0A RID: 16138
	private Vector3 _counterPosDown;

	// Token: 0x04003F0B RID: 16139
	private Vector3 _counterPosMiddle;

	// Token: 0x04003F0C RID: 16140
	private Vector3 _counterPosUp;

	// Token: 0x04003F0D RID: 16141
	private bool _countingDown;

	// Token: 0x04003F0E RID: 16142
	private float _startTimeServer;

	// Token: 0x04003F0F RID: 16143
	private float _startTimeLocal;

	// Token: 0x04003F10 RID: 16144
	private int _countingDownNumber = 3;

	// Token: 0x04003F11 RID: 16145
	[HideInInspector]
	public Action CountdownFinishAction;
}
