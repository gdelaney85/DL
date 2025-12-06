using System;
using UnityEngine;

// Token: 0x02000A75 RID: 2677
public class GUIDialogBoss : MonoBehaviour
{
	// Token: 0x06004E93 RID: 20115 RVA: 0x00162B98 File Offset: 0x00160D98
	private void Start()
	{
		this.Reset();
	}

	// Token: 0x06004E94 RID: 20116 RVA: 0x00162BA0 File Offset: 0x00160DA0
	public void Reset()
	{
		this._dLBSD = GameData.Instance.GetDialogBossByLevel(Mathf.Max(UserState.Instance.CurrentLevel, 1));
		if (this._dLBSD == null)
		{
			this._dLBSD = GameData.Instance.GetDialogIntro(Mathf.Max(UserState.Instance.CurrentLevel, 1));
			if (this._dLBSD == null)
			{
				return;
			}
		}
		this._dB = this._dLBSD.GetDialogBoss(0);
		if (!this._dragon && this.CanPressScreen)
		{
			this.Init();
		}
	}

	// Token: 0x06004E95 RID: 20117 RVA: 0x00162C38 File Offset: 0x00160E38
	private void Init()
	{
		string layer = LayerMask.LayerToName(this.containerPlayer3D.gameObject.layer);
		this.containerPlayer3D.GetComponent<UI3DDragonLoader>().ReloadDragon(UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), layer, 120f, 121f, false);
		this._dragon = this.containerPlayer3D.transform.GetChild(0).gameObject;
		this._dragon.transform.localPosition += Vector3.forward * 100f;
		this._dialogBoxPlayer = this.containerLabelPlayer.GetComponent<DialogBoxEffect>();
		this._dialogBoxBoss = this.containerLabelBoss.GetComponent<DialogBoxEffect>();
	}

	// Token: 0x06004E96 RID: 20118 RVA: 0x00162CF4 File Offset: 0x00160EF4
	private void Update()
	{
		if (this._phase == GUIDialogBoss.PhaseDialog.NONE || this._end)
		{
			return;
		}
		this.UpdateState();
	}

	// Token: 0x06004E97 RID: 20119 RVA: 0x00162D14 File Offset: 0x00160F14
	private void UpdateState()
	{
		switch (this._phase)
		{
		case GUIDialogBoss.PhaseDialog.APPEAR:
			this.UpdateAppear();
			break;
		case GUIDialogBoss.PhaseDialog.SPEAKING:
			this.UpdateSpeaking();
			break;
		case GUIDialogBoss.PhaseDialog.DISAPPEARING:
			this.UpdateDissapear();
			break;
		}
	}

	// Token: 0x06004E98 RID: 20120 RVA: 0x00162D68 File Offset: 0x00160F68
	private void UpdateAppear()
	{
		this._deltaTimeAppearing += Time.deltaTime;
		if (this._dB == null)
		{
			return;
		}
		if ((this._character == GUIDialogBoss.CHARACTER_APPEARING.ONE_CHARACTER && this._dB.speaker == DialogBoss.Speaker.BOSS) || this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
		{
			this._boss.transform.localPosition = Vector3.Lerp(this._startPositionBoss, this._endPositionBoss, Mathf.Min(this._deltaTimeAppearing / 0.5f, 1f));
		}
		if (this._deltaTimeAppearing > 0.25f && (this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH || (this._character == GUIDialogBoss.CHARACTER_APPEARING.ONE_CHARACTER && this._dB.speaker == DialogBoss.Speaker.BOSS)))
		{
			this._deltaTimeAppearingSecondCharacter += Time.deltaTime;
			if (this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
			{
				this._dragon.transform.localPosition = Vector3.Lerp(this._startPositionPlayer, this._endPositionPlayer, Mathf.Min(this._deltaTimeAppearingSecondCharacter / 0.5f, 1f));
			}
		}
		else if (this._character == GUIDialogBoss.CHARACTER_APPEARING.ONE_CHARACTER && this._dB.speaker == DialogBoss.Speaker.PLAYER)
		{
			this._deltaTimeAppearingSecondCharacter += Time.deltaTime;
			this._dragon.transform.localPosition = Vector3.Lerp(this._startPositionPlayer, this._endPositionPlayer, Mathf.Min(this._deltaTimeAppearing / 0.5f, 1f));
		}
		if (this._deltaTimeAppearingSecondCharacter > 0.5f)
		{
			this._deltaTimeAppearing = 0f;
			this._deltaTimeAppearingSecondCharacter = 0f;
			this._phase = GUIDialogBoss.PhaseDialog.SPEAKING;
			this.ChangeStep(this._dBC.GetStep());
			this._dBC.CanStart();
		}
	}

	// Token: 0x06004E99 RID: 20121 RVA: 0x00162F34 File Offset: 0x00161134
	private void UpdateDissapear()
	{
		this._deltaTimeAppearing += Time.deltaTime;
		if (this._dB == null)
		{
			return;
		}
		if ((this._character == GUIDialogBoss.CHARACTER_APPEARING.ONE_CHARACTER && this._dB.speaker == DialogBoss.Speaker.BOSS) || this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
		{
			this._boss.transform.localPosition = Vector3.Lerp(this._startPositionBoss, this._endPositionBoss, Mathf.Max(1f - this._deltaTimeAppearing / 0.5f, 0f));
		}
		if (this._deltaTimeAppearing > 0.25f)
		{
			this._deltaTimeAppearingSecondCharacter += Time.deltaTime;
			if ((this._character == GUIDialogBoss.CHARACTER_APPEARING.ONE_CHARACTER && this._dB.speaker == DialogBoss.Speaker.PLAYER) || this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
			{
				this._dragon.transform.localPosition = Vector3.Lerp(this._startPositionPlayer, this._endPositionPlayer, Mathf.Max(1f - this._deltaTimeAppearingSecondCharacter / 0.5f, 0f));
			}
		}
		if (this._deltaTimeAppearingSecondCharacter > 0.5f)
		{
			this._deltaTimeAppearing = 0f;
			this._deltaTimeAppearingSecondCharacter = 0f;
			this._phase = GUIDialogBoss.PhaseDialog.NONE;
			if (this._callbackEndDialog != null)
			{
				if (this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
				{
					this._end = true;
				}
				this._callbackEndDialog();
			}
		}
	}

	// Token: 0x06004E9A RID: 20122 RVA: 0x001630A4 File Offset: 0x001612A4
	public void ForceEnd()
	{
		this._end = true;
	}

	// Token: 0x06004E9B RID: 20123 RVA: 0x001630B0 File Offset: 0x001612B0
	private void UpdateSpeaking()
	{
		this._deltaTimeSkip += Time.deltaTime;
	}

	// Token: 0x06004E9C RID: 20124 RVA: 0x001630C4 File Offset: 0x001612C4
	public void ChangeAnimator(string nameTrigger)
	{
		this._boss.GetComponentInChildren<Animator>().SetTrigger(nameTrigger);
	}

	// Token: 0x06004E9D RID: 20125 RVA: 0x001630D8 File Offset: 0x001612D8
	public void ChangeStepDialogBoss()
	{
		if (this.CanPressScreen && this._deltaTimeSkip > 0.5f && this._dBC != null)
		{
			this._dBC.ForceChangeStep();
			this._deltaTimeSkip = 0f;
		}
	}

	// Token: 0x06004E9E RID: 20126 RVA: 0x00163128 File Offset: 0x00161328
	public void EndDialog(Action callbackEndDialog)
	{
		this._phase = GUIDialogBoss.PhaseDialog.DISAPPEARING;
		this._callbackEndDialog = callbackEndDialog;
		if (this._speakerPrevious == DialogBoss.Speaker.PLAYER)
		{
			this._dialogBoxPlayer.StartEffect(true);
		}
		else
		{
			this._dialogBoxBoss.StartEffect(true);
		}
	}

	// Token: 0x06004E9F RID: 20127 RVA: 0x00163164 File Offset: 0x00161364
	public void AppearDragon()
	{
		this._phase = GUIDialogBoss.PhaseDialog.APPEAR;
	}

	// Token: 0x06004EA0 RID: 20128 RVA: 0x00163170 File Offset: 0x00161370
	public void SetDialogBossController(DialogBossController dbc)
	{
		this._dBC = dbc;
		this._deltaTimeSkip = 0f;
		this.AppearDragon();
		if (!this._dragon)
		{
			this.Init();
		}
		this._endPositionPlayer = this._dragon.transform.localPosition;
		this._endPositionBoss = this._boss.transform.localPosition;
		this._startPositionPlayer = this._dragon.transform.localPosition - Vector3.right * 300f;
		this._startPositionBoss = this._boss.transform.localPosition - Vector3.right * 700f;
		Vector3 position = this._boss.transform.FindChild("DummyDialog").position;
		position.z = 0f;
		this._dialogBoxBoss.transform.position = position;
		position = this._dragon.transform.FindChild("DummyDialog").position;
		position.z = 0f;
		this._dialogBoxPlayer.transform.position = position;
		this._dialogBoxBoss.InitPosition();
		this._dialogBoxPlayer.InitPosition();
		this._dragon.transform.localPosition = this._startPositionPlayer;
		this._boss.transform.localPosition = this._startPositionBoss;
	}

	// Token: 0x06004EA1 RID: 20129 RVA: 0x001632E0 File Offset: 0x001614E0
	public void ChangeScaleBoss(Vector3 scale, string name)
	{
		this.boss.transform.localScale = 100f * scale;
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(name)) as GameObject;
		gameObject.transform.SetParent(this.boss.transform.parent);
		gameObject.transform.ChangeLayerAndChildrens(this.boss.gameObject.layer);
		gameObject.transform.localPosition = this.boss.transform.localPosition;
		gameObject.transform.localScale = 100f * scale;
		gameObject.transform.localRotation = this.boss.transform.localRotation;
		this._boss = gameObject;
	}

	// Token: 0x06004EA2 RID: 20130 RVA: 0x001633A4 File Offset: 0x001615A4
	public void UpdateStep(int step)
	{
		this._dB = this._dLBSD.GetDialogBoss(step);
	}

	// Token: 0x06004EA3 RID: 20131 RVA: 0x001633B8 File Offset: 0x001615B8
	public void CheckInit()
	{
		if (!this._dragon)
		{
			this.Init();
		}
	}

	// Token: 0x06004EA4 RID: 20132 RVA: 0x001633D0 File Offset: 0x001615D0
	public void CleanAndNewText(string localizedText)
	{
		if (this._dB == null)
		{
			return;
		}
		if (this._dB.speaker == DialogBoss.Speaker.PLAYER)
		{
			DialogEffectText componentInChildren = this._dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
			if (componentInChildren)
			{
				componentInChildren.InitEffectText(localizedText);
			}
		}
		else
		{
			DialogEffectText componentInChildren2 = this._dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
			if (componentInChildren2)
			{
				componentInChildren2.InitEffectText(localizedText);
			}
		}
	}

	// Token: 0x06004EA5 RID: 20133 RVA: 0x0016343C File Offset: 0x0016163C
	public void ModifyStep(int step, bool enabled)
	{
		this._dB = this._dLBSD.GetDialogBoss(step);
		if (this._dB == null)
		{
			return;
		}
		if (this._dB.speaker == DialogBoss.Speaker.PLAYER)
		{
			this._dialogBoxPlayer.StartEffect(enabled);
		}
		else
		{
			this._dialogBoxBoss.StartEffect(enabled);
		}
		if (this._dB.speaker == DialogBoss.Speaker.PLAYER && enabled)
		{
			string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._dB.TextDialog, null);
			text = this.GetFormatText(text);
			this.labelPlayer.SetText(text, false);
			DialogEffectText componentInChildren = this._dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
			if (componentInChildren)
			{
				componentInChildren.InitEffectText(this.labelPlayer.text);
			}
		}
		else if (enabled)
		{
			string text2 = ServiceLocator.Instance.LocalizationManager.GetWord(this._dB.TextDialog, null);
			text2 = this.GetFormatText(text2);
			this.labelBoss.SetKey(text2, false);
			DialogEffectText componentInChildren2 = this._dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
			if (componentInChildren2)
			{
				componentInChildren2.InitEffectText(this.labelBoss.text);
			}
		}
	}

	// Token: 0x06004EA6 RID: 20134 RVA: 0x0016356C File Offset: 0x0016176C
	private string GetFormatText(string text)
	{
		int length = text.Length;
		int num = Mathf.Max(0, 11 - length);
		if (length < 11)
		{
			string text2 = string.Empty;
			for (int i = 0; i < num; i++)
			{
				if (i % 2 == 0)
				{
					text2 += " ";
				}
				else
				{
					text += " ";
				}
			}
			text2 += text;
			text = text2;
		}
		return text;
	}

	// Token: 0x06004EA7 RID: 20135 RVA: 0x001635E0 File Offset: 0x001617E0
	public void ChangeStep(int step)
	{
		DialogsLevelBossesData dialogsLevelBossesData = GameData.Instance.GetDialogBossByLevel(Mathf.Max(UserState.Instance.CurrentLevel, 1));
		if (dialogsLevelBossesData == null)
		{
			dialogsLevelBossesData = GameData.Instance.GetDialogIntro(Mathf.Max(UserState.Instance.CurrentLevel, 1));
			if (dialogsLevelBossesData == null)
			{
				return;
			}
		}
		this._dB = dialogsLevelBossesData.GetDialogBoss(step);
		if (this._dB == null)
		{
			return;
		}
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(this._dB.TextDialog, null);
		text = this.GetFormatText(text);
		if (this._speakerPrevious == this._dB.speaker && this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
		{
			if (this._dB.speaker == DialogBoss.Speaker.PLAYER)
			{
				this.labelPlayer.SetText(text, false);
				iTween.PunchScale(this.containerLabelPlayer.gameObject, iTween.Hash(new object[]
				{
					"amount",
					new Vector3(-0.1f, -0.1f, 0f),
					"time",
					1f,
					"ignoretimescale",
					true
				}));
				DialogEffectText componentInChildren = this._dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
				if (componentInChildren)
				{
					componentInChildren.InitEffectText(this.labelPlayer.text);
				}
			}
			else
			{
				this.labelBoss.SetText(text, false);
				iTween.PunchScale(this.containerLabelBoss.gameObject, iTween.Hash(new object[]
				{
					"amount",
					new Vector3(-0.1f, -0.1f, 0f),
					"time",
					1f,
					"ignoretimescale",
					true
				}));
				DialogEffectText componentInChildren2 = this._dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
				if (componentInChildren2)
				{
					componentInChildren2.InitEffectText(this.labelBoss.text);
				}
			}
		}
		else
		{
			if (this._dB.speaker == DialogBoss.Speaker.PLAYER)
			{
				if (this._speakerPrevious != DialogBoss.Speaker.NONE && this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
				{
					this._dialogBoxBoss.StartEffect(true);
				}
				this._dialogBoxPlayer.StartEffect(false);
				this.labelPlayer.SetText(text, false);
				DialogEffectText componentInChildren3 = this._dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
				if (componentInChildren3)
				{
					componentInChildren3.InitEffectText(this.labelPlayer.text);
				}
			}
			else
			{
				if (this._speakerPrevious != DialogBoss.Speaker.NONE && this._character == GUIDialogBoss.CHARACTER_APPEARING.BOTH)
				{
					this._dialogBoxPlayer.StartEffect(true);
				}
				this._dialogBoxBoss.StartEffect(false);
				this.labelBoss.SetText(text, false);
				DialogEffectText componentInChildren4 = this._dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
				if (componentInChildren4)
				{
					componentInChildren4.InitEffectText(this.labelBoss.text);
				}
			}
			this._speakerPrevious = this._dB.speaker;
		}
	}

	// Token: 0x04003E18 RID: 15896
	private const int kMinLettersInText = 11;

	// Token: 0x04003E19 RID: 15897
	private const float kMaxTimeAppearing = 0.5f;

	// Token: 0x04003E1A RID: 15898
	private const float kDelayAppearing = 0.25f;

	// Token: 0x04003E1B RID: 15899
	private const float kOffsetPositionCharacters = 700f;

	// Token: 0x04003E1C RID: 15900
	private const float kOffsetPositionPlayer = 300f;

	// Token: 0x04003E1D RID: 15901
	private const float kPunchScale = -0.1f;

	// Token: 0x04003E1E RID: 15902
	private const float kScaleFactor = 100f;

	// Token: 0x04003E1F RID: 15903
	private const float kScaleFactorPlayer = 120f;

	// Token: 0x04003E20 RID: 15904
	private const float kTimeEnableSkip = 0.5f;

	// Token: 0x04003E21 RID: 15905
	public GameObject boss;

	// Token: 0x04003E22 RID: 15906
	public UIWidget containerPlayer3D;

	// Token: 0x04003E23 RID: 15907
	public UILabel labelPlayer;

	// Token: 0x04003E24 RID: 15908
	public UILabel labelBoss;

	// Token: 0x04003E25 RID: 15909
	public UIWidget containerLabelPlayer;

	// Token: 0x04003E26 RID: 15910
	public UIWidget containerLabelBoss;

	// Token: 0x04003E27 RID: 15911
	[HideInInspector]
	public bool CanPressScreen = true;

	// Token: 0x04003E28 RID: 15912
	private GameObject _dragon;

	// Token: 0x04003E29 RID: 15913
	private GameObject _boss;

	// Token: 0x04003E2A RID: 15914
	private float _deltaTimeSkip;

	// Token: 0x04003E2B RID: 15915
	private float _deltaTimeAppearing;

	// Token: 0x04003E2C RID: 15916
	private float _deltaTimeAppearingSecondCharacter;

	// Token: 0x04003E2D RID: 15917
	private DialogBossController _dBC;

	// Token: 0x04003E2E RID: 15918
	private bool _end;

	// Token: 0x04003E2F RID: 15919
	private Action _callbackEndDialog;

	// Token: 0x04003E30 RID: 15920
	private Vector3 _startPositionPlayer = Vector3.zero;

	// Token: 0x04003E31 RID: 15921
	private Vector3 _startPositionBoss = Vector3.zero;

	// Token: 0x04003E32 RID: 15922
	private Vector3 _endPositionPlayer = Vector3.zero;

	// Token: 0x04003E33 RID: 15923
	private Vector3 _endPositionBoss = Vector3.zero;

	// Token: 0x04003E34 RID: 15924
	private DialogBoxEffect _dialogBoxPlayer;

	// Token: 0x04003E35 RID: 15925
	private DialogBoxEffect _dialogBoxBoss;

	// Token: 0x04003E36 RID: 15926
	private DialogBoss.Speaker _speakerPrevious;

	// Token: 0x04003E37 RID: 15927
	private DialogsLevelBossesData _dLBSD;

	// Token: 0x04003E38 RID: 15928
	private DialogBoss _dB;

	// Token: 0x04003E39 RID: 15929
	public GUIDialogBoss.CHARACTER_APPEARING _character = GUIDialogBoss.CHARACTER_APPEARING.BOTH;

	// Token: 0x04003E3A RID: 15930
	private GUIDialogBoss.PhaseDialog _phase;

	// Token: 0x02000A76 RID: 2678
	private enum PhaseDialog
	{
		// Token: 0x04003E3C RID: 15932
		NONE,
		// Token: 0x04003E3D RID: 15933
		APPEAR,
		// Token: 0x04003E3E RID: 15934
		START_SPEAKING,
		// Token: 0x04003E3F RID: 15935
		SPEAKING,
		// Token: 0x04003E40 RID: 15936
		DISAPPEARING
	}

	// Token: 0x02000A77 RID: 2679
	public enum CHARACTER_APPEARING
	{
		// Token: 0x04003E42 RID: 15938
		ONE_CHARACTER,
		// Token: 0x04003E43 RID: 15939
		BOTH
	}
}
