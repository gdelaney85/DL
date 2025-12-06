using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000BC9 RID: 3017
public class LoadIntroduction : DialogBossController
{
	// Token: 0x06005A9B RID: 23195 RVA: 0x0019CBF4 File Offset: 0x0019ADF4
	private void Awake()
	{
		GameData instance = GameData.Instance;
		PrototypeHelper.AddPerformanceInfo();
		this._dialogRoot = GameObject.Find("GUIScene").transform.GetChild(0).GetComponent<GUIDialogBoss>();
		this._kI = GameObject.Find("GUIScene").transform.GetChild(0).GetComponent<KinematicIntroduction>();
		this._dialogRoot.CanPressScreen = false;
		this._dialogRoot._character = GUIDialogBoss.CHARACTER_APPEARING.ONE_CHARACTER;
		this._kI.Fade(true);
		this._kI._callbackFade = new Action(this.OnStartIntro);
		this._dI = UnityEngine.Object.FindObjectsOfType<DragonIntroduction>();
		foreach (DragonIntroduction dragonIntroduction in this._dI)
		{
			SkinEffect componentInChildren = dragonIntroduction.GetComponentInChildren<SkinEffect>();
			if (componentInChildren)
			{
				componentInChildren.LoadDefaultShader = true;
			}
		}
	}

	// Token: 0x06005A9C RID: 23196 RVA: 0x0019CCD0 File Offset: 0x0019AED0
	private void InitBoss()
	{
		base.StartCoroutine(this.OnInitBoss());
	}

	// Token: 0x06005A9D RID: 23197 RVA: 0x0019CCE0 File Offset: 0x0019AEE0
	private IEnumerator OnInitBoss()
	{
		yield return new WaitForSeconds(this.DelayAppearBoss);
		this.Boss.ActivateKinematic();
		yield break;
	}

	// Token: 0x06005A9E RID: 23198 RVA: 0x0019CCFC File Offset: 0x0019AEFC
	public void ExecuteCallback()
	{
		if (this._callbackAfterAction != null)
		{
			this._callbackAfterAction();
			this._callbackAfterAction = null;
		}
	}

	// Token: 0x06005A9F RID: 23199 RVA: 0x0019CD1C File Offset: 0x0019AF1C
	private void StartDialog()
	{
		this._frameRate = Application.targetFrameRate;
		RenderData.ApplySettings();
		base.StartCoroutine(this.OnStartDialog());
	}

	// Token: 0x06005AA0 RID: 23200 RVA: 0x0019CD3C File Offset: 0x0019AF3C
	private void EndCallbackStartDialog()
	{
		base.StartCoroutine(this.OnEndCallbackStartDialog());
	}

	// Token: 0x06005AA1 RID: 23201 RVA: 0x0019CD4C File Offset: 0x0019AF4C
	private IEnumerator OnEndCallbackStartDialog()
	{
		yield return new WaitForSeconds(1.5f);
		this._dBE.StartEffect(true);
		yield return new WaitForSeconds(0.5f);
		this._dialogRoot.gameObject.SetActive(true);
		DialogsLevelBossesData dLBSD = GameData.Instance.GetDialogIntro(UserState.Instance.CurrentLevel);
		if (dLBSD != null)
		{
			this._kI.EnableKinematic(true);
			base.InitDialog(dLBSD);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroTalkWithBars);
			this._delayOffsetTime = (float)Mathf.Max(0, ServiceLocator.Instance.LocalizationManager.GetWord(dLBSD.GetDialogBoss(0).TextDialog, null).Length - this.LettersDefaultValue) * this.DelayByLetter;
			this.PlayDefaultButton(0.5f);
		}
		this.AddStepCallback();
		this._blocked = true;
		base.StartCoroutine(this.OnSkip());
		yield return new WaitForSeconds(this.DelayCleanFirstText);
		if (this._dialogRoot != null)
		{
			this._dialogRoot.CheckInit();
		}
		base.StartCoroutine(this.OnCleanText());
		yield break;
	}

	// Token: 0x06005AA2 RID: 23202 RVA: 0x0019CD68 File Offset: 0x0019AF68
	private IEnumerator OnStartDialog()
	{
		yield return new WaitForSeconds(this.DelayStartDialog3D);
		GameObject dialog = UnityEngine.Object.Instantiate(Resources.Load("Dialog3D"), this.EarthDragonDummy.transform.position, Quaternion.LookRotation(this.EarthDragonDummy.transform.forward)) as GameObject;
		this.PlayDefaultButton(0.125f);
		this._dBE = dialog.GetComponentInChildren<DialogBoxEffect>();
		this._dET = dialog.GetComponentInChildren<DialogEffectText>();
		this._dET.InitEffectKeyText("tid_intro_rocky");
		this._dET.EndCallback = new Action(this.EndCallbackStartDialog);
		this._dET.EnableBottomPeack();
		this._dBE.InitPosition();
		this._dBE.StartEffect(false);
		yield break;
	}

	// Token: 0x06005AA3 RID: 23203 RVA: 0x0019CD84 File Offset: 0x0019AF84
	private void PlayDefaultButton(float delay)
	{
		Action action = delegate()
		{
			MasterAudio.PlaySoundAndForget(ButtonSoundOnClick.ButtonSound.UIDefaultButton.ToString(), 1f, null, 0f, null);
		};
		if (delay > 0f)
		{
			base.StartCoroutine(this.OnPlayDefault(delay, action));
		}
		else
		{
			action();
		}
	}

	// Token: 0x06005AA4 RID: 23204 RVA: 0x0019CDD4 File Offset: 0x0019AFD4
	private IEnumerator OnPlayDefault(float delay, Action c)
	{
		yield return new WaitForSeconds(delay);
		if (c != null)
		{
			c();
		}
		yield break;
	}

	// Token: 0x06005AA5 RID: 23205 RVA: 0x0019CE04 File Offset: 0x0019B004
	private IEnumerator OnCleanText()
	{
		yield return new WaitForSeconds(this._delayOffsetTime + this.DelayCleanSecondText);
		this.CleanText("tid_intro_p_1_b");
		yield return new WaitForSeconds(this._delayOffsetTime + this.DelayCleanThirdText);
		this.CleanText("tid_intro_p_2");
		this._blocked = false;
		yield break;
	}

	// Token: 0x06005AA6 RID: 23206 RVA: 0x0019CE20 File Offset: 0x0019B020
	private void CleanText(string text)
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(text, null);
		this._delayOffsetTime = (float)Mathf.Max(0, word.Length - this.LettersDefaultValue) * this.DelayByLetter;
		if (this._dialogRoot != null)
		{
			this.PlayDefaultButton(0f);
			this._dialogRoot.CleanAndNewText(word);
		}
	}

	// Token: 0x06005AA7 RID: 23207 RVA: 0x0019CE88 File Offset: 0x0019B088
	private void AddStepCallback()
	{
		switch (this._step)
		{
		case 0:
			this.EndDialogCallback = delegate()
			{
				this.SecondStepCallback();
			};
			break;
		case 1:
			this.EndDialogCallback = delegate()
			{
				this.ThirdStepCallback();
			};
			break;
		case 2:
			this.EndDialogCallback = new Action(this.EndDragons);
			break;
		case 3:
			this.EndDialogCallback = new Action(this.EndDialogIntroduction);
			break;
		}
	}

	// Token: 0x06005AA8 RID: 23208 RVA: 0x0019CF14 File Offset: 0x0019B114
	private void FirstStepCallback()
	{
		this._dialogRoot.AppearDragon();
		this.IncrementStep();
	}

	// Token: 0x06005AA9 RID: 23209 RVA: 0x0019CF28 File Offset: 0x0019B128
	private void SecondStepCallback()
	{
		this._kI.DisableKinematic(true);
		this._blocked = true;
		this.InitBoss();
		this._callbackAfterAction = new Action(this.FinishSecondStep);
	}

	// Token: 0x06005AAA RID: 23210 RVA: 0x0019CF58 File Offset: 0x0019B158
	private void EndDragons()
	{
		base.StartCoroutine(this.OnStartDisappearDragons());
	}

	// Token: 0x06005AAB RID: 23211 RVA: 0x0019CF68 File Offset: 0x0019B168
	private IEnumerator OnStartDisappearDragons()
	{
		this._kI.DisableKinematic(true);
		this._blocked = true;
		yield return new WaitForSeconds(this.DelayBeforeDisappearDragons);
		this.mEI.CanStart = true;
		MasterAudio.PlaySoundAndForget("GPBossStomp", 1f, null, 0f, null);
		this._callbackAfterAction = delegate()
		{
			this.EndDialogIntroduction();
		};
		yield break;
	}

	// Token: 0x06005AAC RID: 23212 RVA: 0x0019CF84 File Offset: 0x0019B184
	private void FinishSecondStep()
	{
		MasterAudio.PlaySoundAndForget("EFBossAppear", 1f, null, 0f, null);
		for (int i = 0; i < this._dI.Length; i++)
		{
			this._dI[i].InstantiateExclamation();
		}
		base.StartCoroutine(this.WaitAndAppearDialog(delegate
		{
			this.Boss.ChangeTransition();
			this._dialogRoot.ChangeAnimator("ATTACK02");
			this._kI.EnableKinematic(true);
			base.StartCoroutine(this.OnCleanTextBoss());
			this._dialogRoot.AppearDragon();
			this.IncrementStep();
			this.PlayDefaultButton(0.5f);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroBossTalks);
		}, this.DelayBetweenExclamationAndDialog));
	}

	// Token: 0x06005AAD RID: 23213 RVA: 0x0019CFF4 File Offset: 0x0019B1F4
	private IEnumerator WaitAndAppearDialog(Action callback, float time)
	{
		yield return new WaitForSeconds(time);
		callback();
		yield break;
	}

	// Token: 0x06005AAE RID: 23214 RVA: 0x0019D024 File Offset: 0x0019B224
	private void ThirdStepCallback()
	{
		this._kI.DisableKinematic(true);
		base.StartCoroutine(this.ThrowCages());
		this.Boss.ThrowCages();
		this._blocked = true;
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroDragonJailed);
		base.StartCoroutine(this.WaitAndAppearDialog(delegate
		{
			this._kI.EnableKinematic(true);
			this._blocked = false;
			this._dialogRoot.AppearDragon();
			this.IncrementStep();
			this.PlayDefaultButton(0.5f);
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroLastTalk);
		}, this.DelayBetweenCagesAndDialog));
	}

	// Token: 0x06005AAF RID: 23215 RVA: 0x0019D08C File Offset: 0x0019B28C
	private IEnumerator OnCleanTextBoss()
	{
		yield return new WaitForSeconds(this.DelayCleanTextBoss);
		this.CleanText("tid_intro_b_1_b");
		this._blocked = false;
		yield break;
	}

	// Token: 0x06005AB0 RID: 23216 RVA: 0x0019D0A8 File Offset: 0x0019B2A8
	private IEnumerator ThrowCages()
	{
		yield return new WaitForSeconds(0.3f);
		iTween.ShakePosition(Camera.main.gameObject, Vector3.one * 0.2f, this.TimeShake);
		for (int i = 0; i < this._dI.Length; i++)
		{
			this._dI[i].ActivateKinematic();
		}
		this._kI.Flash();
		MasterAudio.PlaySoundAndForget("GPPowerUpPicked", 1f, null, 0f, null);
		yield break;
	}

	// Token: 0x06005AB1 RID: 23217 RVA: 0x0019D0C4 File Offset: 0x0019B2C4
	private void EndDialogIntroduction()
	{
		this._blocked = true;
		base.StartCoroutine(this.WaitAndAppearDialog(delegate
		{
			this._kI.DisableKinematic(false);
			this._kI.Fade(false);
			this._kI._callbackFade = new Action(this.EndIntroduction);
		}, this.DelayBetweenDisappearAndEnd));
	}

	// Token: 0x06005AB2 RID: 23218 RVA: 0x0019D0F8 File Offset: 0x0019B2F8
	private IEnumerator OnSkip()
	{
		yield return new WaitForSeconds(this.TimeBeforeAppearSkip);
		this._kI.skipLabel.alpha = 1f;
		this._kI.CanSkip = true;
		yield break;
	}

	// Token: 0x06005AB3 RID: 23219 RVA: 0x0019D114 File Offset: 0x0019B314
	private void EndIntroduction()
	{
		Application.targetFrameRate = this._frameRate;
		this._dialogRoot.ForceEnd();
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x06005AB4 RID: 23220 RVA: 0x0019D138 File Offset: 0x0019B338
	private void OnStartIntro()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventIntroStart);
		this.StartDialog();
	}

	// Token: 0x06005AB5 RID: 23221 RVA: 0x0019D150 File Offset: 0x0019B350
	private void Start()
	{
		UnityEngine.Object.Instantiate(Resources.Load("DynamicSoundGroupLevel"));
		GameObject gameObject = GameObject.Find("GUIScene");
		if (gameObject && gameObject.transform.FindChild("GUIDialogBoss"))
		{
			Transform transform = gameObject.transform.FindChild("GUIDialogBoss");
			if (transform.FindChild("TouchDialog"))
			{
				UnityEngine.Object.Destroy(transform.FindChild("TouchDialog").gameObject);
			}
		}
		ProxyPadController.Instance.PadNavigation.DisableFocus();
		ProxyPadController.Instance.PadNavigation.LooseFocus();
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, new Action(this._kI.Skip));
	}

	// Token: 0x06005AB6 RID: 23222 RVA: 0x0019D21C File Offset: 0x0019B41C
	protected override void EndDialog()
	{
		if (this.EndDialogCallback != null)
		{
			this.EndDialogCallback();
		}
	}

	// Token: 0x06005AB7 RID: 23223 RVA: 0x0019D234 File Offset: 0x0019B434
	protected override void InitFirstStep()
	{
		this._deltaTime = 0f;
	}

	// Token: 0x06005AB8 RID: 23224 RVA: 0x0019D244 File Offset: 0x0019B444
	protected override void UpdateStepDialog()
	{
		if (this._endDialog || !this._canStart)
		{
			return;
		}
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime > this.TimeBetweenDialog + this._delayOffsetTime)
		{
			this.UpdateStep();
		}
	}

	// Token: 0x06005AB9 RID: 23225 RVA: 0x0019D298 File Offset: 0x0019B498
	protected override void UpdateStep()
	{
		this._deltaTime = 0f;
		if (this._step < this._maxSteps)
		{
			this._delayOffsetTime = (float)Mathf.Max(0, ServiceLocator.Instance.LocalizationManager.GetWord(this._dLBSD.GetDialogBoss(this._step).TextDialog, null).Length - this.LettersDefaultValue) * this.DelayByLetter;
			this._dialogRoot.ModifyStep(this._step, false);
			this._dialogRoot.EndDialog(new Action(this.EndDialog));
		}
	}

	// Token: 0x06005ABA RID: 23226 RVA: 0x0019D334 File Offset: 0x0019B534
	private void IncrementStep()
	{
		this._step++;
		this.AddStepCallback();
		this._dialogRoot.UpdateStep(this._step);
		if (this._step == this._maxSteps)
		{
			this._endDialog = true;
		}
	}

	// Token: 0x06005ABB RID: 23227 RVA: 0x0019D374 File Offset: 0x0019B574
	private void OnDestroy()
	{
		ProxyPadController.Instance.PadControlManager.UnRegisterEventJustPressed(IPadControlInputManager.kGamePadSubmit, new Action(this._kI.Skip));
		base.StopAllCoroutines();
	}

	// Token: 0x06005ABC RID: 23228 RVA: 0x0019D3A4 File Offset: 0x0019B5A4
	private void Update()
	{
		if (this._blocked)
		{
			return;
		}
		this.UpdateStepDialog();
	}

	// Token: 0x04004B6E RID: 19310
	public BossIntroduction Boss;

	// Token: 0x04004B6F RID: 19311
	public MovementEndIntro mEI;

	// Token: 0x04004B70 RID: 19312
	public int LettersDefaultValue = 10;

	// Token: 0x04004B71 RID: 19313
	public float DelayByLetter = 0.006f;

	// Token: 0x04004B72 RID: 19314
	public float DelayStartDialog3D = 1f;

	// Token: 0x04004B73 RID: 19315
	public float DelayStartDialog = 1f;

	// Token: 0x04004B74 RID: 19316
	public float DelayAppearBoss = 0.5f;

	// Token: 0x04004B75 RID: 19317
	public float DelayCleanFirstText = 2f;

	// Token: 0x04004B76 RID: 19318
	public float DelayCleanSecondText = 2f;

	// Token: 0x04004B77 RID: 19319
	public float DelayCleanThirdText = 2f;

	// Token: 0x04004B78 RID: 19320
	public float TimeBetweenDialog = 2f;

	// Token: 0x04004B79 RID: 19321
	public float TimeBeforeAppearSkip = 5f;

	// Token: 0x04004B7A RID: 19322
	public float DelayCleanTextBoss = 2f;

	// Token: 0x04004B7B RID: 19323
	public float TimeShake = 0.5f;

	// Token: 0x04004B7C RID: 19324
	public float DelayBeforeDisappearDragons = 2f;

	// Token: 0x04004B7D RID: 19325
	public float DelayBetweenExclamationAndDialog = 2f;

	// Token: 0x04004B7E RID: 19326
	public float DelayBetweenCagesAndDialog = 2f;

	// Token: 0x04004B7F RID: 19327
	public float DelayBetweenStartMovementAndDialog = 2f;

	// Token: 0x04004B80 RID: 19328
	public float DelayBetweenDisappearAndEnd = 0.5f;

	// Token: 0x04004B81 RID: 19329
	public GameObject EarthDragonDummy;

	// Token: 0x04004B82 RID: 19330
	private KinematicIntroduction _kI;

	// Token: 0x04004B83 RID: 19331
	private Action _callbackAfterAction;

	// Token: 0x04004B84 RID: 19332
	private DragonIntroduction[] _dI;

	// Token: 0x04004B85 RID: 19333
	private DialogBoxEffect _dBE;

	// Token: 0x04004B86 RID: 19334
	private DialogEffectText _dET;

	// Token: 0x04004B87 RID: 19335
	private int _frameRate;

	// Token: 0x04004B88 RID: 19336
	private bool _blocked;
}
