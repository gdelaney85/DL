using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000923 RID: 2339
public class PowerUpController
{
	// Token: 0x14000090 RID: 144
	// (add) Token: 0x06004307 RID: 17159 RVA: 0x00125474 File Offset: 0x00123674
	// (remove) Token: 0x06004308 RID: 17160 RVA: 0x00125490 File Offset: 0x00123690
	private event EventHandler<PowerUpDisabledArgs> PowerupDisabled;

	// Token: 0x17000885 RID: 2181
	// (get) Token: 0x06004309 RID: 17161 RVA: 0x001254AC File Offset: 0x001236AC
	// (set) Token: 0x0600430A RID: 17162 RVA: 0x001254B4 File Offset: 0x001236B4
	public PassivePowerUpItem CurrentPassivePowerup
	{
		get
		{
			return this._currentPassivePowerup;
		}
		private set
		{
			if (this.HasPassivePowerupEnabled)
			{
				this.OnPowerupDisabled(new PowerUpDisabledArgs(this._currentPassivePowerup));
			}
			this._currentPassivePowerup = value;
		}
	}

	// Token: 0x0600430B RID: 17163 RVA: 0x001254DC File Offset: 0x001236DC
	public void UpdateDragonOwned(DragonCharacterController dcc)
	{
		this._dcc = dcc;
	}

	// Token: 0x17000886 RID: 2182
	// (get) Token: 0x0600430C RID: 17164 RVA: 0x001254E8 File Offset: 0x001236E8
	// (set) Token: 0x0600430D RID: 17165 RVA: 0x001254F0 File Offset: 0x001236F0
	public ActivePowerUpItem CurrentActivePowerup
	{
		get
		{
			return this._currentActivePowerup;
		}
		private set
		{
			if (this.HasActivePowerupEnabled)
			{
				this.OnPowerupDisabled(new PowerUpDisabledArgs(this._currentActivePowerup));
			}
			this._currentActivePowerup = value;
		}
	}

	// Token: 0x0600430E RID: 17166 RVA: 0x00125518 File Offset: 0x00123718
	public void PickedUpPowerUp(DragonCharacterController dcc, PowerUpItem powerUp, bool level)
	{
		this._dcc = dcc;
		this.ProcessInmediateItem(powerUp as InmediatePowerUpItem);
		this.ProcessActiveItem(powerUp as ActivePowerUpItem);
		this.ProcessPassiveItem(powerUp as PassivePowerUpItem);
		MasterAudio.PlaySoundAndForget("GPPowerUpPicked", 1f, null, 0f, null);
	}

	// Token: 0x17000887 RID: 2183
	// (get) Token: 0x0600430F RID: 17167 RVA: 0x00125570 File Offset: 0x00123770
	public bool HasActivePowerupEnabled
	{
		get
		{
			return this.CurrentActivePowerup != null;
		}
	}

	// Token: 0x17000888 RID: 2184
	// (get) Token: 0x06004310 RID: 17168 RVA: 0x00125580 File Offset: 0x00123780
	public bool HasPassivePowerupEnabled
	{
		get
		{
			return this.CurrentPassivePowerup != null;
		}
	}

	// Token: 0x17000889 RID: 2185
	// (get) Token: 0x06004311 RID: 17169 RVA: 0x00125590 File Offset: 0x00123790
	public float SpeedModifier
	{
		get
		{
			return (this.CurrentPassivePowerup == null) ? 1f : this.CurrentPassivePowerup.SpeedMultiplier;
		}
	}

	// Token: 0x1700088A RID: 2186
	// (get) Token: 0x06004312 RID: 17170 RVA: 0x001255C0 File Offset: 0x001237C0
	public float JumpModifier
	{
		get
		{
			return (this.CurrentPassivePowerup == null) ? 1f : this.CurrentPassivePowerup.JumpMultiplier;
		}
	}

	// Token: 0x1700088B RID: 2187
	// (get) Token: 0x06004313 RID: 17171 RVA: 0x001255F0 File Offset: 0x001237F0
	public bool IsInvulnerable
	{
		get
		{
			return this.CurrentPassivePowerup != null && this.CurrentPassivePowerup.DoesGrantInmunity;
		}
	}

	// Token: 0x1700088C RID: 2188
	// (get) Token: 0x06004314 RID: 17172 RVA: 0x0012560C File Offset: 0x0012380C
	public bool CanFirePowerup
	{
		get
		{
			return this.CurrentActivePowerup != null && this.CurrentActivePowerup.CanUsePowerup;
		}
	}

	// Token: 0x1700088D RID: 2189
	// (get) Token: 0x06004315 RID: 17173 RVA: 0x00125628 File Offset: 0x00123828
	public bool HasTurbo
	{
		get
		{
			return this.SpeedModifier > 1f && !this.IsInvulnerable;
		}
	}

	// Token: 0x1700088E RID: 2190
	// (get) Token: 0x06004316 RID: 17174 RVA: 0x00125648 File Offset: 0x00123848
	public bool HasInfiniteStamina
	{
		get
		{
			return this.CurrentPassivePowerup != null && this.CurrentPassivePowerup.ItemType == PowerUpType.STAMINA;
		}
	}

	// Token: 0x1700088F RID: 2191
	// (get) Token: 0x06004317 RID: 17175 RVA: 0x00125674 File Offset: 0x00123874
	public bool HasExtraJump
	{
		get
		{
			return this.CurrentPassivePowerup != null && this.CurrentPassivePowerup.ItemType == PowerUpType.EXTRA_JUMP;
		}
	}

	// Token: 0x06004318 RID: 17176 RVA: 0x001256A0 File Offset: 0x001238A0
	public bool HasNetworkPowerUp()
	{
		return this._networkPowerUp != null;
	}

	// Token: 0x06004319 RID: 17177 RVA: 0x001256B0 File Offset: 0x001238B0
	public NetworkPowerUp GetNetworkPowerUp()
	{
		return this._networkPowerUp;
	}

	// Token: 0x0600431A RID: 17178 RVA: 0x001256B8 File Offset: 0x001238B8
	public bool UseActivePowerup()
	{
		if (!this.HasActivePowerupEnabled)
		{
			return false;
		}
		if (this.CurrentActivePowerup.CanUsePowerup)
		{
			this.CurrentActivePowerup.UsePowerup();
			this.JoystickControllerRef.Value.EnableCooldown(this.CurrentActivePowerup.CoolDownTime);
			return true;
		}
		return false;
	}

	// Token: 0x0600431B RID: 17179 RVA: 0x0012570C File Offset: 0x0012390C
	public void NetworlPowerUpPicked(NetworkPowerUp networkPowerUp)
	{
		this._networkPowerUp = networkPowerUp;
	}

	// Token: 0x0600431C RID: 17180 RVA: 0x00125718 File Offset: 0x00123918
	public void NetworkPowerUpUsed()
	{
		this._networkPowerUp = null;
	}

	// Token: 0x0600431D RID: 17181 RVA: 0x00125724 File Offset: 0x00123924
	public void Update(float deltaTime)
	{
		this.UpdateActivePowerUp(deltaTime);
		this.UpdatePassivePowerUp(deltaTime);
		this.UpdateActivePowerUpGUI();
		this.UpdatePassivePowerUpGUI();
	}

	// Token: 0x0600431E RID: 17182 RVA: 0x00125740 File Offset: 0x00123940
	public bool DisablePassivePowerUp()
	{
		if (this.CurrentPassivePowerup != null)
		{
			this.CurrentPassivePowerup = null;
			if (this._dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && GameController.instance != null && GameController.instance.GuiMain != null)
			{
				Fade fade = GameController.instance.GuiMain.InfoBooster[1].gameObject.AddComponent<Fade>();
				GameController.instance.GuiMain.InfoBooster[1].gameObject.SetActive(true);
				fade.TimeWait = 0f;
				fade.TimeBeforeFade = 0f;
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600431F RID: 17183 RVA: 0x001257F4 File Offset: 0x001239F4
	public void DisableActivePowerUp()
	{
		this.CurrentActivePowerup = null;
		if (this._dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && GameController.instance != null && GameController.instance.GuiMain != null)
		{
			Fade fade = GameController.instance.GuiMain.InfoBooster[0].gameObject.AddComponent<Fade>();
			GameController.instance.GuiMain.InfoBooster[0].gameObject.SetActive(true);
			fade.TimeWait = 0f;
			fade.TimeBeforeFade = 0f;
		}
	}

	// Token: 0x06004320 RID: 17184 RVA: 0x0012589C File Offset: 0x00123A9C
	private void UpdateActivePowerUp(float deltaTime)
	{
		if (this.HasActivePowerupEnabled)
		{
			this.CurrentActivePowerup.Update(deltaTime);
			if (this.CurrentActivePowerup.IsWornOut)
			{
				this.DisableActivePowerUp();
			}
		}
	}

	// Token: 0x06004321 RID: 17185 RVA: 0x001258D8 File Offset: 0x00123AD8
	private void UpdatePassivePowerUp(float deltaTime)
	{
		if (this.HasPassivePowerupEnabled && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			this.CurrentPassivePowerup.Update(deltaTime);
			if (this.CurrentPassivePowerup.IsWornOut)
			{
				this.DisablePassivePowerUp();
			}
		}
		this.UpdatePassivePowerUpGUI();
	}

	// Token: 0x06004322 RID: 17186 RVA: 0x0012592C File Offset: 0x00123B2C
	private void UpdateActivePowerUpGUI()
	{
		if (this.GUIMainRef.Value == null)
		{
			return;
		}
		if (this._dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && this.HasActivePowerupEnabled && this.JoystickControllerRef.Value != null && this.JoystickControllerRef.Value.FireButton != null && ((AttackButton)this.JoystickControllerRef.Value.FireButton).numUses.parent != null)
		{
			this.UpdateLabelWithUses(((AttackButton)this.JoystickControllerRef.Value.FireButton).numUses.parent.GetComponent<UIWidget>(), this.CurrentActivePowerup.RemainingUses);
		}
	}

	// Token: 0x06004323 RID: 17187 RVA: 0x00125A0C File Offset: 0x00123C0C
	private void UpdatePassivePowerUpGUI()
	{
		if (this.GUIMainRef.Value == null)
		{
			return;
		}
		if (this.HasPassivePowerupEnabled && MultiplayerGameController.instance == null && this._dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			if (GameController.instance != null && GameController.instance.GuiMain != null)
			{
				GameController.instance.GuiMain.SetPassivePowerupUIEnabled(true);
				this.SetActiveContainerTexture(GameController.instance.GuiMain.PassivePowerupContainer, this.CurrentPassivePowerup);
				this.UpdateLabelWithDuration(GameController.instance.GuiMain.PassivePowerupContainer, this.CurrentPassivePowerup.RemainingTimeSeconds);
			}
		}
		else
		{
			this.GUIMainRef.Value.SetPassivePowerupUIEnabled(false);
		}
	}

	// Token: 0x06004324 RID: 17188 RVA: 0x00125AF0 File Offset: 0x00123CF0
	private void ProcessInmediateItem(InmediatePowerUpItem item)
	{
		if (item == null)
		{
			return;
		}
		item.ApplyPowerUp();
	}

	// Token: 0x06004325 RID: 17189 RVA: 0x00125B00 File Offset: 0x00123D00
	private void ProcessActiveItem(ActivePowerUpItem newPowerup)
	{
		if (newPowerup == null)
		{
			return;
		}
		if (this.HasActivePowerupEnabled && newPowerup.Priority > this.CurrentActivePowerup.Priority && NetworkGameController.instance)
		{
			return;
		}
		this.CurrentActivePowerup = newPowerup;
		this.CurrentActivePowerup.Init();
	}

	// Token: 0x06004326 RID: 17190 RVA: 0x00125B58 File Offset: 0x00123D58
	private void ProcessPassiveItem(PassivePowerUpItem newPowerup)
	{
		if (newPowerup == null)
		{
			return;
		}
		if (this.HasPassivePowerupEnabled && newPowerup.Priority > this.CurrentPassivePowerup.Priority && NetworkGameController.instance)
		{
			return;
		}
		this.CurrentPassivePowerup = newPowerup;
		this.CurrentPassivePowerup.Init();
	}

	// Token: 0x06004327 RID: 17191 RVA: 0x00125BB0 File Offset: 0x00123DB0
	private void UpdateLabelWithDuration(UIWidget container, float remainingTime)
	{
		UILabel component = container.transform.FindChild("TextLabel").GetComponent<UILabel>();
		component.SetText(string.Format("{0}s", (int)Mathf.Max(remainingTime, 0f)), false);
		if (remainingTime <= 5f)
		{
			component.alpha = Mathf.Abs(Mathf.Sin(Time.time * 5f));
			container.transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one * 1.4f, Mathf.Abs(Mathf.Sin(Time.time * 5f)));
		}
		else
		{
			container.transform.localScale = Vector2.one;
			component.alpha = 1f;
		}
	}

	// Token: 0x06004328 RID: 17192 RVA: 0x00125C84 File Offset: 0x00123E84
	private void UpdateLabelWithUses(UIWidget container, float uses)
	{
		if (container == null)
		{
			return;
		}
		Transform transform = container.transform.FindChild("TextLabel");
		if (transform != null)
		{
			transform.GetComponent<UILabel>().SetKey("tid_powerup_uses", false, new string[]
			{
				((int)Mathf.Max(uses, 0f)).ToString()
			});
		}
	}

	// Token: 0x06004329 RID: 17193 RVA: 0x00125CEC File Offset: 0x00123EEC
	private void UpdateLabelWithRemainingUses(UIWidget container, int currentUses, int maxUses)
	{
		UILabel component = container.transform.FindChild("TextLabel").GetComponent<UILabel>();
		component.SetKey("tid_powerup_remaining_uses", false, new string[]
		{
			currentUses.ToString(),
			maxUses.ToString()
		});
		if (currentUses <= 1)
		{
			component.alpha = Mathf.Abs(Mathf.Sin(Time.time * 5f));
			container.transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one * 1.4f, Mathf.Abs(Mathf.Sin(Time.time * 5f)));
		}
	}

	// Token: 0x0600432A RID: 17194 RVA: 0x00125D9C File Offset: 0x00123F9C
	public void SetActiveContainerTexture(UIWidget container, PowerUpItem item)
	{
		container.transform.FindChild("PowerUpSprite").GetComponent<UITexture>().mainTexture = (Resources.Load(GameResourcesManager.GetBoosterIconResourceByType(item.ItemType)) as Texture2D);
	}

	// Token: 0x0600432B RID: 17195 RVA: 0x00125DD8 File Offset: 0x00123FD8
	public void OnPowerupDisabled(PowerUpDisabledArgs args)
	{
		if (this.PowerupDisabled != null)
		{
			this.PowerupDisabled(this, args);
		}
	}

	// Token: 0x04003521 RID: 13601
	private DragonCharacterController _dcc;

	// Token: 0x04003522 RID: 13602
	private ActivePowerUpItem _currentActivePowerup;

	// Token: 0x04003523 RID: 13603
	private PassivePowerUpItem _currentPassivePowerup;

	// Token: 0x04003524 RID: 13604
	private NetworkPowerUp _networkPowerUp;

	// Token: 0x04003525 RID: 13605
	private LazyComponent<GUIMain> GUIMainRef = new LazyComponent<GUIMain>();

	// Token: 0x04003526 RID: 13606
	private LazyComponent<JoystickController> JoystickControllerRef = new LazyComponent<JoystickController>();
}
