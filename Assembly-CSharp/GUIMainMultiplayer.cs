using System;
using UnityEngine;

// Token: 0x02000A80 RID: 2688
public class GUIMainMultiplayer : MonoBehaviour
{
	// Token: 0x06004F41 RID: 20289 RVA: 0x00167FF0 File Offset: 0x001661F0
	private void Awake()
	{
		GUIMainMultiplayer.Instance = this;
	}

	// Token: 0x06004F42 RID: 20290 RVA: 0x00167FF8 File Offset: 0x001661F8
	private void OnDestroy()
	{
		GUIMainMultiplayer.Instance = null;
	}

	// Token: 0x06004F43 RID: 20291 RVA: 0x00168000 File Offset: 0x00166200
	public void Start()
	{
		this.pausePopup.SetActive(false);
	}

	// Token: 0x06004F44 RID: 20292 RVA: 0x00168010 File Offset: 0x00166210
	public void SetCurrentPosition(int position)
	{
		this.CurrentPosition.SetKey(DLUtils.GetPositionString(position), false);
		this.SetPositionLabelColor(position);
	}

	// Token: 0x06004F45 RID: 20293 RVA: 0x0016802C File Offset: 0x0016622C
	public void SetTimeLeft(float time)
	{
		this.TimerLabel.SetText(PrototypeHelper.FormatTimeMinSec(time), false);
	}

	// Token: 0x06004F46 RID: 20294 RVA: 0x00168040 File Offset: 0x00166240
	public void SetCurrentPowerUpEmpty()
	{
		TweenPosition.Begin(this.PowerUpFrame.gameObject, 0.3f, this.BoosterOutAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x06004F47 RID: 20295 RVA: 0x00168078 File Offset: 0x00166278
	public void SetCurrentPowerUp(NetworkPowerUp npu)
	{
		this.PowerUpLabel.SetKey(npu.GetNameLocalized(), false);
		this.PowerUpImage.mainTexture = (Resources.Load(npu.GetIconName()) as Texture);
		TweenPosition.Begin(this.PowerUpFrame.gameObject, 0.3f, this.BoosterInAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x06004F48 RID: 20296 RVA: 0x001680E0 File Offset: 0x001662E0
	private void SetPositionLabelColor(int pos)
	{
		switch (pos)
		{
		case 1:
			this.CurrentPosition.gradientTop = new Color(1f, 1f, 0f, 1f);
			this.CurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		case 2:
			this.CurrentPosition.gradientTop = new Color(1f, 1f, 1f, 1f);
			this.CurrentPosition.gradientBottom = new Color(0.5f, 0.5f, 0.5f, 1f);
			break;
		case 3:
			this.CurrentPosition.gradientTop = new Color(1f, 0.75f, 0.5f, 1f);
			this.CurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		default:
			this.CurrentPosition.gradientTop = new Color(1f, 0.5f, 0.5f, 1f);
			this.CurrentPosition.gradientBottom = new Color(1f, 0f, 0f, 1f);
			break;
		}
	}

	// Token: 0x06004F49 RID: 20297 RVA: 0x0016823C File Offset: 0x0016643C
	public void PowerUpButtonPressed()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.Attack();
	}

	// Token: 0x06004F4A RID: 20298 RVA: 0x00168258 File Offset: 0x00166458
	public void Pause()
	{
		this.pausePopup.SetActive(true);
		NetworkGameController.instance.ActivateJoystick(false, false);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.Resume), true);
		}
	}

	// Token: 0x06004F4B RID: 20299 RVA: 0x001682A4 File Offset: 0x001664A4
	public void Resume()
	{
		this.pausePopup.SetActive(false);
		if (!NetworkGameController.instance.LevelEnded)
		{
			NetworkGameController.instance.ActivateJoystick(true, false);
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.Pause), true);
		}
	}

	// Token: 0x06004F4C RID: 20300 RVA: 0x00168300 File Offset: 0x00166500
	public void Exit()
	{
		IGameController.IGCInstance.LevelEnd(false);
		UserState.Instance.LevelCompleteMultiplayer(false, true, false, -1, NetworkGameInfo.Instance.BotCount(), 0);
		PhotonNetwork.Disconnect();
		NetworkGameInfo.Instance.ClearGameObjects();
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x04003EF2 RID: 16114
	public static GUIMainMultiplayer Instance;

	// Token: 0x04003EF3 RID: 16115
	public UILabel CurrentPosition;

	// Token: 0x04003EF4 RID: 16116
	public UISprite PowerUpFrame;

	// Token: 0x04003EF5 RID: 16117
	public UITexture PowerUpImage;

	// Token: 0x04003EF6 RID: 16118
	public UILabel PowerUpLabel;

	// Token: 0x04003EF7 RID: 16119
	public UILabel TimerLabel;

	// Token: 0x04003EF8 RID: 16120
	public GameObject BoosterInAP;

	// Token: 0x04003EF9 RID: 16121
	public GameObject BoosterOutAP;

	// Token: 0x04003EFA RID: 16122
	public GameObject pausePopup;
}
