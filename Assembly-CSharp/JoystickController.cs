using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200091E RID: 2334
public class JoystickController : MonoBehaviour
{
	// Token: 0x06004289 RID: 17033 RVA: 0x00121D64 File Offset: 0x0011FF64
	private void Start()
	{
		if (IGameController.IGCInstance == null)
		{
			Debug.LogException(new Exception("IGameController.IGCInstance is null"), this);
			return;
		}
		IGameController.IGCInstance.JoystickControllerRef = this;
		this.JoysticDynamicIPHONE.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLFollowFinger = true;
		this.JoysticDynamicIPHONEMedium.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLFollowFinger = true;
		this.JoysticDynamicIPHONESmall.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLFollowFinger = true;
		this.JoysticDynamicIPADMini.GetStick(this.JoysticDynamicIPADMini.GetStickId("STICK")).DLFollowFinger = true;
		this.JoysticDynamicIPAD.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = true;
		this.JoysticDynamicIPHONE.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLAnchored = JoystickController.DLAnchored;
		this.JoysticDynamicIPHONEMedium.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLAnchored = JoystickController.DLAnchored;
		this.JoysticDynamicIPHONESmall.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLAnchored = JoystickController.DLAnchored;
		this.JoysticDynamicIPADMini.GetStick(this.JoysticDynamicIPADMini.GetStickId("STICK")).DLAnchored = JoystickController.DLAnchored;
		this.JoysticDynamicIPAD.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLAnchored = JoystickController.DLAnchored;
		this.JoysticDynamicIPHONE.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = true;
		this.JoysticDynamicIPHONEMedium.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = true;
		this.JoysticDynamicIPHONESmall.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = true;
		this.JoysticDynamicIPADMini.GetStick(this.JoysticDynamicIPADMini.GetStickId("STICK")).DLDisappear = true;
		this.JoysticDynamicIPAD.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLDisappear = true;
		this.JoysticDynamicIPHONE.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = JoystickController.DLDisappear;
		this.JoysticDynamicIPHONEMedium.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = JoystickController.DLDisappear;
		this.JoysticDynamicIPHONESmall.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLDisappear = JoystickController.DLDisappear;
		this.JoysticDynamicIPADMini.GetStick(this.JoysticDynamicIPADMini.GetStickId("STICK")).DLDisappear = JoystickController.DLDisappear;
		this.JoysticDynamicIPAD.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLDisappear = JoystickController.DLDisappear;
		this.JoysticDynamicIPHONE.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLScreenLimit = JoystickController.DLLimits;
		this.JoysticDynamicIPHONEMedium.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLScreenLimit = JoystickController.DLLimits;
		this.JoysticDynamicIPHONESmall.GetStick(this.JoysticDynamicIPHONE.GetStickId("STICK")).DLScreenLimit = JoystickController.DLLimits;
		this.JoysticDynamicIPADMini.GetStick(this.JoysticDynamicIPADMini.GetStickId("STICK")).DLScreenLimit = JoystickController.DLLimits;
		this.JoysticDynamicIPAD.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLScreenLimit = JoystickController.DLLimits;
		this.JoysticStaticIPHONE.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = false;
		this.JoysticStaticIPADMini.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = false;
		this.JoysticStaticIPAD.GetStick(this.JoysticDynamicIPAD.GetStickId("STICK")).DLFollowFinger = false;
	}

	// Token: 0x0600428A RID: 17034 RVA: 0x00122178 File Offset: 0x00120378
	public void SetPlayer(ProxyPlayer player)
	{
		this.DeactivateAllJoysticks();
		if (this.JumpButton != null)
		{
			this.JumpButton.gameObject.SetActive(true);
		}
		if (this.FlyButton != null)
		{
			this.FlyButton.gameObject.SetActive(true);
		}
		if (this.FireButton != null)
		{
			this.FireButton.gameObject.SetActive(true);
		}
		if (this.FireBackButton != null)
		{
			this.FireBackButton.gameObject.SetActive(true);
		}
		if (this.FireAttackMultiplayer != null)
		{
			this.DisableAttackButtonMultiplayer();
		}
		if (ScreenResolution.Instance.IsMobile)
		{
			if (JoystickController.Dynamic)
			{
				this.JoysticDynamicIPHONEMedium.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = this.JoysticDynamicIPHONEMedium;
			}
			else
			{
				this.JoysticStaticIPHONE.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = this.JoysticStaticIPHONE;
			}
			this.InterfaceIPHONE.gameObject.SetActive(true);
			this.JumpButton = this.JumpButtonIPHONE;
			this.FlyButton = this.FlyButtonIPHONE;
			this.FireButton = this.FireButtonIPHONE;
			this.FireBackButton = this.FireBackButtonIPHONE;
			this.blackCoolDown = this.blackCoolDownIPHONE;
			this.FireAttackMultiplayer = this.FireAttackMultiplayerIPHONE;
			this.ArrowTutorialFire = this.ArrowTutorialFireIPHONE;
			this.ArrowTutorialFly = this.ArrowTutorialFlyIPHONE;
			this.ArrowTutorialJump = this.ArrowTutorialJumpIPHONE;
		}
		else if (ScreenResolution.Instance.IsTabletMini)
		{
			if (JoystickController.Dynamic)
			{
				this.JoysticDynamicIPADMini.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = this.JoysticDynamicIPADMini;
			}
			else
			{
				this.JoysticStaticIPADMini.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = this.JoysticStaticIPADMini;
			}
			this.InterfaceIPAD.gameObject.SetActive(true);
			this.JumpButton = this.JumpButtonIPAD;
			this.FlyButton = this.FlyButtonIPAD;
			this.FireButton = this.FireButtonIPAD;
			this.FireBackButton = this.FireBackButtonIPAD;
			this.blackCoolDown = this.blackCoolDownIPAD;
			this.FireAttackMultiplayer = this.FireAttackMultiplayerIPAD;
			this.ArrowTutorialFire = this.ArrowTutorialFireIPAD;
			this.ArrowTutorialFly = this.ArrowTutorialFlyIPAD;
			this.ArrowTutorialJump = this.ArrowTutorialJumpIPAD;
		}
		else
		{
			if (JoystickController.Dynamic)
			{
				this.JoysticDynamicIPAD.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = this.JoysticDynamicIPAD;
			}
			else
			{
				this.JoysticDynamicIPAD.gameObject.SetActive(true);
				player.GetDragon().GetInputController()._joystick = this.JoysticDynamicIPAD;
			}
			this.InterfaceIPAD.gameObject.SetActive(true);
			this.JumpButton = this.JumpButtonIPAD;
			this.FlyButton = this.FlyButtonIPAD;
			this.FireButton = this.FireButtonIPAD;
			this.FireBackButton = this.FireBackButtonIPAD;
			this.blackCoolDown = this.blackCoolDownIPAD;
			this.FireAttackMultiplayer = this.FireAttackMultiplayerIPAD;
			this.ArrowTutorialFire = this.ArrowTutorialFireIPAD;
			this.ArrowTutorialFly = this.ArrowTutorialFlyIPAD;
			this.ArrowTutorialJump = this.ArrowTutorialJumpIPAD;
		}
		this.LabelArrowTutorialJump = this.ArrowTutorialJump.transform.parent.GetChild(1).GetComponent<UILabel>();
		player.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
		this._currentJoystick = player.GetDragon().GetInputController()._joystick;
		this._currentJoystick.gameObject.SetActive(true);
		if (GameController.instance)
		{
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			bool flag = levelById != null && levelById.LearnAttack;
			if (!UserState.Instance.AttackLearned && !flag)
			{
				this.FireButton.gameObject.SetActive(false);
				this.FireBackButton.gameObject.SetActive(false);
			}
			if (levelById == null || !levelById.LearnGlide)
			{
				this.FlyButton.gameObject.SetActive(false);
			}
		}
		this.blackCoolDown.gameObject.SetActive(false);
		this.FireButton.transform.GetChild(0).GetComponent<UISprite>().alpha = 0f;
		this.FireButton.Disable();
		this.UpdateSpecialSkillButton(player);
		AttackButton attackButton = this.FireButton as AttackButton;
		if (attackButton)
		{
			attackButton.numUses.Clear();
			if (NetworkGameController.instance)
			{
				attackButton.numUses.gameObject.SetActive(false);
			}
		}
		this.CurrentStick.DLScreenLimitX = 0.5f;
		this.CurrentStick.DLScreenLimitX = 0.5f;
		player.GetDragon().GetInputController().SetJoystick(this);
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			this.DisableJoystickByPad();
		}
	}

	// Token: 0x0600428B RID: 17035 RVA: 0x001226C0 File Offset: 0x001208C0
	private void DisableJoystickByPad()
	{
		Camera componentInChildren = base.gameObject.GetComponentInChildren<Camera>();
		if (componentInChildren != null)
		{
			componentInChildren.gameObject.SetActive(false);
		}
		TouchController componentInChildren2 = base.gameObject.transform.parent.GetComponentInChildren<TouchController>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.enabled = false;
		}
	}

	// Token: 0x0600428C RID: 17036 RVA: 0x0012271C File Offset: 0x0012091C
	public DragonCharacterController GetPlayer()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}

	// Token: 0x1700087F RID: 2175
	// (get) Token: 0x0600428D RID: 17037 RVA: 0x00122730 File Offset: 0x00120930
	public TouchStick CurrentStick
	{
		get
		{
			TouchController currentJoystic = this.GetCurrentJoystic();
			if (currentJoystic == null)
			{
				return null;
			}
			return currentJoystic.GetStick("STICK");
		}
	}

	// Token: 0x0600428E RID: 17038 RVA: 0x00122760 File Offset: 0x00120960
	public void EnableLabelArrow(bool enabled, string text = "")
	{
		if (this.LabelArrowTutorialJump != null)
		{
			this.LabelArrowTutorialJump.gameObject.SetActive(enabled);
			if (!string.IsNullOrEmpty(text))
			{
				this.LabelArrowTutorialJump.SetKey(text, false);
			}
		}
	}

	// Token: 0x0600428F RID: 17039 RVA: 0x001227A8 File Offset: 0x001209A8
	public void ShowCheck()
	{
		base.StartCoroutine(this.OnDisableTooltip());
	}

	// Token: 0x06004290 RID: 17040 RVA: 0x001227B8 File Offset: 0x001209B8
	private IEnumerator OnDisableTooltip()
	{
		if (this.LabelArrowTutorialJump != null)
		{
			this.LabelArrowTutorialJump.transform.FindChild("Check").gameObject.SetActive(true);
			yield return new WaitForSeconds(2f);
			this.LabelArrowTutorialJump.gameObject.SetActive(false);
		}
		yield break;
	}

	// Token: 0x06004291 RID: 17041 RVA: 0x001227D4 File Offset: 0x001209D4
	private void UnloadStick()
	{
		if (this.JoysticDynamicIPHONE != null && this.JoysticDynamicIPHONE.StickCount > 0)
		{
			for (int i = 0; i < this.JoysticDynamicIPHONE.StickCount; i++)
			{
				TouchStick touchStick = this.JoysticDynamicIPHONE.sticks[i];
				if (touchStick != null)
				{
					Texture2D releasedHatImg = touchStick.releasedHatImg;
					Texture2D releasedBaseImg = touchStick.releasedBaseImg;
					if (releasedHatImg != null)
					{
						Resources.UnloadAsset(releasedHatImg);
					}
					if (releasedBaseImg != null)
					{
						Resources.UnloadAsset(releasedBaseImg);
					}
				}
			}
		}
	}

	// Token: 0x06004292 RID: 17042 RVA: 0x00122868 File Offset: 0x00120A68
	private void OnDestroy()
	{
		if (this.FireBackButton != null && this.FireBackButton.atlas != null && this.FireBackButton.atlas.texture != null)
		{
			Resources.UnloadAsset(this.FireBackButton.atlas.texture);
		}
		this.UnloadStick();
	}

	// Token: 0x06004293 RID: 17043 RVA: 0x001228D4 File Offset: 0x00120AD4
	private Rect GetJoystickRegionInPixels()
	{
		TouchController currentJoystic = this.GetCurrentJoystic();
		TouchStick stick = currentJoystic.GetStick("STICK");
		return Rect.MinMaxRect(currentJoystic.GetScreenX(stick.dynamicRegion.xMin), currentJoystic.GetScreenY(stick.dynamicRegion.yMin), currentJoystic.GetScreenX(stick.dynamicRegion.xMax), currentJoystic.GetScreenY(stick.dynamicRegion.yMax));
	}

	// Token: 0x06004294 RID: 17044 RVA: 0x00122940 File Offset: 0x00120B40
	public TouchController ActivateDynamicJoystick()
	{
		this.DeactivateCurrentJoystick(true);
		if (ScreenResolution.Instance.IsMobile)
		{
			this.JoysticDynamicIPHONE.gameObject.SetActive(true);
			this._currentJoystick = this.JoysticDynamicIPHONE;
		}
		else if (ScreenResolution.Instance.IsTabletMini)
		{
			this.JoysticDynamicIPADMini.gameObject.SetActive(true);
			this._currentJoystick = this.JoysticDynamicIPADMini;
		}
		else
		{
			this.JoysticDynamicIPAD.gameObject.SetActive(true);
			this._currentJoystick = this.JoysticDynamicIPAD;
		}
		this._previousJumpButtonState = true;
		this._previousFlyButtonState = true;
		this._previousFireButtonState = true;
		return this._currentJoystick;
	}

	// Token: 0x06004295 RID: 17045 RVA: 0x001229F0 File Offset: 0x00120BF0
	public TouchController ActivateStaticJoystick()
	{
		this.DeactivateCurrentJoystick(true);
		if (ScreenResolution.Instance.IsMobile)
		{
			this.JoysticStaticIPHONE.gameObject.SetActive(true);
			this._currentJoystick = this.JoysticStaticIPHONE;
		}
		else if (ScreenResolution.Instance.IsTabletMini)
		{
			this.JoysticStaticIPADMini.gameObject.SetActive(true);
			this._currentJoystick = this.JoysticStaticIPADMini;
		}
		else
		{
			this.JoysticStaticIPAD.gameObject.SetActive(true);
			this._currentJoystick = this.JoysticStaticIPAD;
		}
		this._previousJumpButtonState = true;
		this._previousFlyButtonState = true;
		this._previousFireButtonState = true;
		return this._currentJoystick;
	}

	// Token: 0x06004296 RID: 17046 RVA: 0x00122AA0 File Offset: 0x00120CA0
	public void DeactivateAllJoysticks()
	{
		this.JoysticDynamicIPHONE.gameObject.SetActive(false);
		this.JoysticDynamicIPADMini.gameObject.SetActive(false);
		this.JoysticDynamicIPAD.gameObject.SetActive(false);
		this.JoysticStaticIPHONE.gameObject.SetActive(false);
		this.JoysticStaticIPADMini.gameObject.SetActive(false);
		this.JoysticStaticIPAD.gameObject.SetActive(false);
		this._previousJumpButtonState = false;
		this._previousFlyButtonState = false;
		this._previousFireButtonState = false;
		this._currentJoystick = null;
	}

	// Token: 0x06004297 RID: 17047 RVA: 0x00122B30 File Offset: 0x00120D30
	public TouchController GetCurrentJoystic()
	{
		return this._currentJoystick;
	}

	// Token: 0x06004298 RID: 17048 RVA: 0x00122B38 File Offset: 0x00120D38
	public void DeactivateCurrentJoystick(bool onlyJoystick = false)
	{
		if (this._currentJoystick)
		{
			this._currentJoystick.gameObject.SetActive(false);
		}
		if (this.JumpButton && !onlyJoystick && this.JumpButton.gameObject.activeSelf)
		{
			this._previousJumpButtonState = this.JumpButton.gameObject.activeSelf;
			this.JumpButton.gameObject.SetActive(false);
		}
		if (this.FlyButton && !onlyJoystick && this.FlyButton.gameObject.activeSelf)
		{
			this._previousFlyButtonState = this.FlyButton.gameObject.activeSelf;
			this.FlyButton.gameObject.SetActive(false);
		}
		if (this.FireButton && !onlyJoystick && this.FireButton.gameObject.activeSelf)
		{
			this._previousFireButtonState = this.FireButton.gameObject.activeSelf;
			this.FireButton.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004299 RID: 17049 RVA: 0x00122C5C File Offset: 0x00120E5C
	public void ForceActivateCurrentJoystick()
	{
		if (this._currentJoystick)
		{
			this._currentJoystick.gameObject.SetActive(true);
		}
		if (this.JumpButton)
		{
			this._previousJumpButtonState = true;
			this.JumpButton.gameObject.SetActive(this._previousJumpButtonState);
		}
		if (this.FireButton)
		{
			this._previousFireButtonState = true;
			this.FireButton.gameObject.SetActive(this._previousFireButtonState);
		}
		if (this.FlyButton)
		{
			this._previousFlyButtonState = true;
			this.FlyButton.gameObject.SetActive(this._previousFlyButtonState);
		}
		if (GameController.instance)
		{
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			bool flag = GameController.instance._itemPickedCounter > 0;
			if (!UserState.Instance.AttackLearned && levelById != null && !levelById.LearnAttack && !flag)
			{
				this.FireButton.gameObject.SetActive(false);
			}
			if (levelById != null && !levelById.LearnGlide)
			{
				this.FlyButton.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600429A RID: 17050 RVA: 0x00122D9C File Offset: 0x00120F9C
	public void ActivateCurrentJoystick(bool onlyJoystick = false)
	{
		if (this._currentJoystick)
		{
			this._currentJoystick.gameObject.SetActive(true);
		}
		if (this.JumpButton && !onlyJoystick)
		{
			this.JumpButton.gameObject.SetActive(this._previousJumpButtonState);
		}
		if (this.FireButton && !onlyJoystick)
		{
			this.FireButton.gameObject.SetActive(this._previousFireButtonState);
		}
		if (this.FlyButton && !onlyJoystick)
		{
			this.FlyButton.gameObject.SetActive(this._previousFlyButtonState);
		}
		if (GameController.instance)
		{
			LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
			if (levelById == null)
			{
				Debug.LogError("JOYSTICK CONTROLLER : Could not find level data");
				return;
			}
			bool flag = GameController.instance._itemPickedCounter > 0;
			if (!UserState.Instance.AttackLearned && !levelById.LearnAttack && !flag)
			{
				this.FireButton.gameObject.SetActive(false);
			}
			if (!levelById.LearnGlide)
			{
				this.FlyButton.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600429B RID: 17051 RVA: 0x00122EE0 File Offset: 0x001210E0
	public void DeactivateJumpButton()
	{
		this.JumpButton.gameObject.SetActive(false);
	}

	// Token: 0x0600429C RID: 17052 RVA: 0x00122EF4 File Offset: 0x001210F4
	public void ActivateJumpButton()
	{
		this.JumpButton.gameObject.SetActive(true);
	}

	// Token: 0x0600429D RID: 17053 RVA: 0x00122F08 File Offset: 0x00121108
	public bool IsAnyButtonPressed()
	{
		return this.JumpButton.isPressed() || this.FireButton.isPressed() || this.FlyButton.isPressed();
	}

	// Token: 0x0600429E RID: 17054 RVA: 0x00122F44 File Offset: 0x00121144
	public void ChangeIPhoneJoystickBig()
	{
		if (this._currentJoystick)
		{
			this._currentJoystick.gameObject.SetActive(false);
		}
		this.JoysticDynamicIPHONE.gameObject.SetActive(true);
		this._currentJoystick = this.JoysticDynamicIPHONE;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = this._currentJoystick;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
	}

	// Token: 0x0600429F RID: 17055 RVA: 0x00122FEC File Offset: 0x001211EC
	public void ChangeIPhoneJoystickMedium()
	{
		if (this._currentJoystick)
		{
			this._currentJoystick.gameObject.SetActive(false);
		}
		this.JoysticDynamicIPHONEMedium.gameObject.SetActive(true);
		this._currentJoystick = this.JoysticDynamicIPHONEMedium;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = this._currentJoystick;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
	}

	// Token: 0x060042A0 RID: 17056 RVA: 0x00123094 File Offset: 0x00121294
	public void ChangeIPhoneJoystickSmall()
	{
		if (this._currentJoystick)
		{
			this._currentJoystick.gameObject.SetActive(false);
		}
		this.JoysticDynamicIPHONESmall.gameObject.SetActive(true);
		this._currentJoystick = this.JoysticDynamicIPHONESmall;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = this._currentJoystick;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystickStickId = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick.GetStickId("STICK");
	}

	// Token: 0x060042A1 RID: 17057 RVA: 0x0012313C File Offset: 0x0012133C
	public int GetJoystickSize()
	{
		if (this._currentJoystick == this.JoysticDynamicIPHONESmall)
		{
			return 1;
		}
		if (this._currentJoystick == this.JoysticDynamicIPHONEMedium)
		{
			return 2;
		}
		if (this._currentJoystick == this.JoysticDynamicIPHONE)
		{
			return 3;
		}
		return 0;
	}

	// Token: 0x060042A2 RID: 17058 RVA: 0x00123194 File Offset: 0x00121394
	public void EnableArrowTutorialFire(bool enabled)
	{
		this.ArrowTutorialFire.gameObject.SetActive(enabled);
		if (enabled)
		{
			this.ArrowTutorialFire.GetComponent<TutorialArrowToButton>().StartAnimations();
		}
	}

	// Token: 0x060042A3 RID: 17059 RVA: 0x001231C0 File Offset: 0x001213C0
	public void EnableArrowTutorialFly(bool enabled, string text = "")
	{
		this.ArrowTutorialFly.gameObject.SetActive(enabled);
		if (enabled)
		{
			this.ArrowTutorialFly.GetComponent<TutorialArrowToButton>().StartAnimations();
			if (!string.IsNullOrEmpty(text))
			{
				this.ArrowTutorialFlyIPHONE.transform.parent.FindChild("Label").GetComponent<UILabel>().SetKey(text, false);
			}
		}
		else
		{
			this.ArrowTutorialFly.GetComponent<TutorialArrowToButton>().StopHold();
		}
	}

	// Token: 0x060042A4 RID: 17060 RVA: 0x0012323C File Offset: 0x0012143C
	public void EnableArrowTutorialJump(bool enabled)
	{
		this.ArrowTutorialJump.gameObject.SetActive(enabled);
		if (enabled)
		{
			this.ArrowTutorialJump.GetComponent<TutorialArrowToButton>().StartAnimations();
		}
	}

	// Token: 0x060042A5 RID: 17061 RVA: 0x00123268 File Offset: 0x00121468
	public void HideAllArrows()
	{
		this.ArrowTutorialFire.gameObject.SetActive(false);
		this.ArrowTutorialFly.gameObject.SetActive(false);
		this.ArrowTutorialJump.gameObject.SetActive(false);
	}

	// Token: 0x060042A6 RID: 17062 RVA: 0x001232A8 File Offset: 0x001214A8
	public void DisableAttackButton()
	{
		if (this.FireButton == null)
		{
			return;
		}
		this.FireButton.GetComponent<UISprite>().spriteName = "ic_snatch";
		this.FireButton.GetComponent<UISprite>().alpha = 0.25f;
		this.FireButton.Disable();
		((AttackButton)this.FireButton).numUses.gameObject.SetActive(false);
		this.DisableCooldown();
	}

	// Token: 0x060042A7 RID: 17063 RVA: 0x00123320 File Offset: 0x00121520
	public void DisableAttackButtonMultiplayer()
	{
		if (this.FireButton == null)
		{
			return;
		}
		if (this.FireAttackMultiplayer != null)
		{
			this.FireAttackMultiplayer.gameObject.SetActive(false);
		}
		this.FireBackButton.spriteName = "bt-ingame";
		this.FireBackButton.color = new Color(1f, 1f, 1f, 1f);
		this.FireButton.GetComponent<UISprite>().spriteName = "ic_snatch";
		this.FireButton.GetComponent<UISprite>().alpha = 0.25f;
		this.FireButton.Disable();
		((AttackButton)this.FireButton).numUses.gameObject.SetActive(false);
		this.DisableCooldown();
	}

	// Token: 0x060042A8 RID: 17064 RVA: 0x001233EC File Offset: 0x001215EC
	public void EnableAttackButton()
	{
		if (this.FireButton != null)
		{
			this.FireButton.gameObject.SetActive(true);
			this.FireButton.Enable();
			((AttackButton)this.FireButton).numUses.gameObject.SetActive(true);
			this.FireButton.GetComponent<UISprite>().alpha = 1f;
		}
		if (this.FireBackButton != null)
		{
			this.FireBackButton.gameObject.SetActive(true);
		}
	}

	// Token: 0x060042A9 RID: 17065 RVA: 0x00123478 File Offset: 0x00121678
	public void EnableAttackButtonMultiplayer(NetworkPowerUp networkPowerUp)
	{
		if (this.FireButton == null)
		{
			return;
		}
		this.FireBackButton.spriteName = "bt-ingame";
		this.FireBackButton.color = new Color(1f, 0.9019608f, 0f, 1f);
		this.FireButton.gameObject.SetActive(true);
		this.FireButton.Enable();
		this.FireButton.GetComponent<UISprite>().alpha = 1f;
		this.FireButton.GetComponent<UISprite>().spriteName = string.Empty;
		if (this.FireAttackMultiplayer != null)
		{
			this.FireAttackMultiplayer.gameObject.SetActive(true);
		}
		if (networkPowerUp != null)
		{
			this.SetAttackButtonTextureName(networkPowerUp.GetIconName());
		}
	}

	// Token: 0x060042AA RID: 17066 RVA: 0x00123548 File Offset: 0x00121748
	public void DisableJumpButton()
	{
		if (this.JumpButton == null)
		{
			return;
		}
		this.JumpButton.GetComponent<UISprite>().alpha = 0.25f;
		this.JumpButton.Disable();
	}

	// Token: 0x060042AB RID: 17067 RVA: 0x00123588 File Offset: 0x00121788
	public void EnableJumpButton()
	{
		if (this.JumpButton == null)
		{
			return;
		}
		this.JumpButton.GetComponent<UISprite>().alpha = 1f;
		this.JumpButton.Enable();
	}

	// Token: 0x060042AC RID: 17068 RVA: 0x001235C8 File Offset: 0x001217C8
	public void DisableGlideButton()
	{
		if (this.FlyButton == null)
		{
			return;
		}
		this.FlyButton.GetComponent<UITexture>().alpha = 0.25f;
		this.FlyButton.Disable();
	}

	// Token: 0x060042AD RID: 17069 RVA: 0x00123608 File Offset: 0x00121808
	public void EnableGlideButton()
	{
		if (this.FlyButton == null)
		{
			return;
		}
		this.FlyButton.GetComponent<UITexture>().alpha = 1f;
		this.FlyButton.Enable();
	}

	// Token: 0x060042AE RID: 17070 RVA: 0x00123648 File Offset: 0x00121848
	public void EnableCooldown(float coolDown)
	{
		this._deltaTimeCoolDown = 0f;
		this._coolDownMax = coolDown;
		this.blackCoolDown.gameObject.SetActive(true);
	}

	// Token: 0x060042AF RID: 17071 RVA: 0x00123670 File Offset: 0x00121870
	public void DisableCooldown()
	{
		this.blackCoolDown.gameObject.SetActive(false);
		this.FireButton.GetComponent<UISprite>().fillAmount = 1f;
		this.FireBackButton.fillAmount = 1f;
		this._deltaTimeCoolDownFlash = -1f;
		this.FireButton.transform.FindChild("flashCoolDown").GetComponent<UISprite>().alpha = 0f;
		this._deltaTimeCoolDown = -1f;
	}

	// Token: 0x060042B0 RID: 17072 RVA: 0x001236F0 File Offset: 0x001218F0
	public void SetAttackButtonSpriteName(string buttonName)
	{
		if (this.FireButton == null)
		{
			return;
		}
		UISprite component = this.FireButton.GetComponent<UISprite>();
		if (component)
		{
			component.spriteName = buttonName;
		}
	}

	// Token: 0x060042B1 RID: 17073 RVA: 0x00123730 File Offset: 0x00121930
	public void SetAttackButtonTextureName(string buttonName)
	{
		if (this.FireButton == null)
		{
			return;
		}
		if (this.FireAttackMultiplayer != null)
		{
			this.FireAttackMultiplayer.mainTexture = (Resources.Load(buttonName) as Texture);
		}
	}

	// Token: 0x060042B2 RID: 17074 RVA: 0x0012376C File Offset: 0x0012196C
	public void SetJoystickAlwaysVisible()
	{
		this.CurrentStick.DLDisappear = false;
		this.CurrentStick.DLFadeOutGradual = true;
	}

	// Token: 0x060042B3 RID: 17075 RVA: 0x00123788 File Offset: 0x00121988
	public void SetJoystickNormalState()
	{
		this.CurrentStick.DLDisappear = true;
		this.CurrentStick.DLFadeOutGradual = true;
	}

	// Token: 0x060042B4 RID: 17076 RVA: 0x001237A4 File Offset: 0x001219A4
	private void Update()
	{
		if (this._deltaTimeCoolDown >= 0f && IGameController.GameTimeScale > 0f)
		{
			this._deltaTimeCoolDown += Time.deltaTime;
			this.FireButton.GetComponent<UISprite>().fillAmount = this._deltaTimeCoolDown / this._coolDownMax;
			this.FireBackButton.fillAmount = this._deltaTimeCoolDown / this._coolDownMax;
			if (this._deltaTimeCoolDown > this._coolDownMax)
			{
				this.FireButton.Enable();
				this._deltaTimeCoolDown = -1f;
				this._deltaTimeCoolDownFlash = 0f;
			}
		}
		if (this._deltaTimeCoolDownFlash >= 0f)
		{
			this._deltaTimeCoolDownFlash += Time.deltaTime;
			this.FireButton.transform.FindChild("flashCoolDown").GetComponent<UISprite>().alpha = 1f - this._deltaTimeCoolDownFlash / 0.5f;
			if (this._deltaTimeCoolDownFlash >= 0.5f)
			{
				this.FireButton.transform.FindChild("flashCoolDown").GetComponent<UISprite>().alpha = 0f;
				this._deltaTimeCoolDownFlash = -1f;
			}
		}
		if (this.FireButton && this.FireButton.GetComponent<UISprite>().alpha == 1f && this.FireButton.IsDisable())
		{
			this.FireButton.GetComponent<UISprite>().alpha = 0.25f;
		}
	}

	// Token: 0x060042B5 RID: 17077 RVA: 0x0012392C File Offset: 0x00121B2C
	public void UpdateSpecialSkillButton(ProxyPlayer player)
	{
		this.FlyButton.GetComponent<UITexture>().mainTexture = (Resources.Load("SpecialSkills/" + player.GetDragon().GetSpecialSkillData().IconName) as Texture);
	}

	// Token: 0x040034C4 RID: 13508
	private const float kMaxTimeFlashCoolDown = 0.5f;

	// Token: 0x040034C5 RID: 13509
	public TouchController JoysticDynamicIPHONE;

	// Token: 0x040034C6 RID: 13510
	public TouchController JoysticDynamicIPADMini;

	// Token: 0x040034C7 RID: 13511
	public TouchController JoysticDynamicIPAD;

	// Token: 0x040034C8 RID: 13512
	public TouchController JoysticDynamicIPHONEMedium;

	// Token: 0x040034C9 RID: 13513
	public TouchController JoysticDynamicIPHONESmall;

	// Token: 0x040034CA RID: 13514
	public TouchController JoysticStaticIPHONE;

	// Token: 0x040034CB RID: 13515
	public TouchController JoysticStaticIPADMini;

	// Token: 0x040034CC RID: 13516
	public TouchController JoysticStaticIPAD;

	// Token: 0x040034CD RID: 13517
	public UIWidget InterfaceIPHONE;

	// Token: 0x040034CE RID: 13518
	public UIWidget InterfaceIPAD;

	// Token: 0x040034CF RID: 13519
	public UISprite blackCoolDownIPHONE;

	// Token: 0x040034D0 RID: 13520
	public UISprite blackCoolDownIPAD;

	// Token: 0x040034D1 RID: 13521
	public UISprite blackCoolDown;

	// Token: 0x040034D2 RID: 13522
	public CircleButtonExtended JumpButtonIPAD;

	// Token: 0x040034D3 RID: 13523
	public CircleButtonExtended FlyButtonIPAD;

	// Token: 0x040034D4 RID: 13524
	public CircleButtonExtended FireButtonIPAD;

	// Token: 0x040034D5 RID: 13525
	public UISprite FireBackButtonIPAD;

	// Token: 0x040034D6 RID: 13526
	public UITexture FireAttackMultiplayerIPAD;

	// Token: 0x040034D7 RID: 13527
	public CircleButtonExtended JumpButtonIPHONE;

	// Token: 0x040034D8 RID: 13528
	public CircleButtonExtended FlyButtonIPHONE;

	// Token: 0x040034D9 RID: 13529
	public CircleButtonExtended FireButtonIPHONE;

	// Token: 0x040034DA RID: 13530
	public UISprite FireBackButtonIPHONE;

	// Token: 0x040034DB RID: 13531
	public UITexture FireAttackMultiplayerIPHONE;

	// Token: 0x040034DC RID: 13532
	public CircleButtonExtended JumpButton;

	// Token: 0x040034DD RID: 13533
	public CircleButtonExtended FlyButton;

	// Token: 0x040034DE RID: 13534
	public CircleButtonExtended FireButton;

	// Token: 0x040034DF RID: 13535
	public UISprite FireBackButton;

	// Token: 0x040034E0 RID: 13536
	public UITexture FireAttackMultiplayer;

	// Token: 0x040034E1 RID: 13537
	private bool _previousJumpButtonState;

	// Token: 0x040034E2 RID: 13538
	private bool _previousFlyButtonState;

	// Token: 0x040034E3 RID: 13539
	private bool _previousFireButtonState;

	// Token: 0x040034E4 RID: 13540
	private TouchController _currentJoystick;

	// Token: 0x040034E5 RID: 13541
	public UITexture ArrowTutorialFireIPAD;

	// Token: 0x040034E6 RID: 13542
	public UITexture ArrowTutorialFireIPHONE;

	// Token: 0x040034E7 RID: 13543
	public UITexture ArrowTutorialFlyIPAD;

	// Token: 0x040034E8 RID: 13544
	public UITexture ArrowTutorialFlyIPHONE;

	// Token: 0x040034E9 RID: 13545
	public UITexture ArrowTutorialJumpIPAD;

	// Token: 0x040034EA RID: 13546
	public UITexture ArrowTutorialJumpIPHONE;

	// Token: 0x040034EB RID: 13547
	private string _nameButtonShot;

	// Token: 0x040034EC RID: 13548
	private float _deltaTimeCoolDown = -1f;

	// Token: 0x040034ED RID: 13549
	private float _coolDownMax;

	// Token: 0x040034EE RID: 13550
	private float _deltaTimeCoolDownFlash = -1f;

	// Token: 0x040034EF RID: 13551
	public static bool DLAnchored = true;

	// Token: 0x040034F0 RID: 13552
	public static bool DLLimits;

	// Token: 0x040034F1 RID: 13553
	public static bool Dynamic = true;

	// Token: 0x040034F2 RID: 13554
	public static bool DLDisappear;

	// Token: 0x040034F3 RID: 13555
	private UITexture ArrowTutorialFire;

	// Token: 0x040034F4 RID: 13556
	private UITexture ArrowTutorialFly;

	// Token: 0x040034F5 RID: 13557
	private UITexture ArrowTutorialJump;

	// Token: 0x040034F6 RID: 13558
	private UILabel LabelArrowTutorialJump;
}
