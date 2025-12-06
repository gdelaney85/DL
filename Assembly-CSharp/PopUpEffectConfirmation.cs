using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000D09 RID: 3337
public class PopUpEffectConfirmation : ViewController
{
	// Token: 0x060062AF RID: 25263 RVA: 0x001CD2D8 File Offset: 0x001CB4D8
	public static PopUpEffectConfirmation Create()
	{
		GameObject original = Resources.Load("Popups/PopUpConfirmation") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectConfirmation component = gameObject.GetComponent<PopUpEffectConfirmation>();
		component.Init();
		return component;
	}

	// Token: 0x060062B0 RID: 25264 RVA: 0x001CD30C File Offset: 0x001CB50C
	public override void Init()
	{
		base.Init();
		Time.timeScale = 0f;
		bool flag = GameData.Instance.IsInfiniteLivesEnabled();
		if (flag)
		{
			if (flag)
			{
				this.labelText.SetKey("LoseProgresion", false);
				this.textureBase.mainTexture = (Resources.Load("gr-sad-dragon") as Texture2D);
			}
		}
		else
		{
			this.labelText.SetKey("LoseLife", false);
			this.textureBase.mainTexture = (Resources.Load("broken-heart") as Texture2D);
		}
	}

	// Token: 0x060062B1 RID: 25265 RVA: 0x001CD3A8 File Offset: 0x001CB5A8
	public void onclickPlay()
	{
		if (!this._tapButton)
		{
			IGameController.IGCInstance.LevelEnd(false);
			DLTrackerHelper.StageCompletedDragons(GameController.instance.GetUsedDragons());
			UserState.Instance.LevelComplete(0, false, false, true, false, (int)GameController.instance.GetTime(), GameController.instance.GetUsedDragonsCount(), GameController.instance._skinsUsed, GameController.instance._enemyKilledCounter, GameController.instance._enemyDamageAmount, GameController.instance._itemPickedCounter, GameController.instance._itemPickedPotionHpCounter, GameController.instance._piecesLostCounter, GameController.instance.CurrentLife, 0, null, (!(MultiplayerGameController.instance == null)) ? MultiplayerGameController.instance.MultiplayerRace.GetFinalRanking(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().playerID) : 0, false);
			Time.timeScale = 1f;
			UserState.Instance.LifeLost("Campaign");
			TransitionScreenController.GoToScene(SceneManager.GetActiveScene().name, true);
			this._tapButton = true;
		}
	}

	// Token: 0x060062B2 RID: 25266 RVA: 0x001CD4B4 File Offset: 0x001CB6B4
	public override void OnClose()
	{
		if (this._jc)
		{
			this._jc.ActivateCurrentJoystick(false);
		}
		base.OnClose();
	}

	// Token: 0x04005439 RID: 21561
	public UILabel labelText;

	// Token: 0x0400543A RID: 21562
	public UITexture textureBase;

	// Token: 0x0400543B RID: 21563
	private JoystickController _jc;

	// Token: 0x0400543C RID: 21564
	private bool _tapButton;
}
