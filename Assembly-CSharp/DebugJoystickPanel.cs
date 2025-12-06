using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000946 RID: 2374
public class DebugJoystickPanel : IDebugPanel
{
	// Token: 0x060044A4 RID: 17572 RVA: 0x0012BECC File Offset: 0x0012A0CC
	public DebugJoystickPanel(AdminPanel rootPanel, IDebugPanel parentPanel) : base(rootPanel, parentPanel)
	{
	}

	// Token: 0x060044A5 RID: 17573 RVA: 0x0012BED8 File Offset: 0x0012A0D8
	public override void Start()
	{
		this._buttons = new List<IDebugPanel.DebugButtonInfo>();
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Last Position Active", Color.white, new IDebugPanel.Function(this.LastPositionActive), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Hat 1.0", Color.white, new IDebugPanel.Function(this.JoystickHat10), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Hat 1.5", Color.white, new IDebugPanel.Function(this.JoystickHat15), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Big", Color.white, new IDebugPanel.Function(this.JoystickBig), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Medium", Color.white, new IDebugPanel.Function(this.JoystickMedium), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Small", Color.white, new IDebugPanel.Function(this.JoystickSmall), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Visible", Color.white, new IDebugPanel.Function(this.JoystickVisible), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Opacity", Color.white, new IDebugPanel.Function(this.JoystickOpacity), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Anchored", Color.white, new IDebugPanel.Function(this.JoystickAnchored), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Disappear", Color.white, new IDebugPanel.Function(this.JoystickDisappear), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Follow Delay", Color.white, new IDebugPanel.Function(this.JoystickFollowDelay), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Limits", Color.white, new IDebugPanel.Function(this.JoystickLimits), 0));
		this.limitXButton = new IDebugPanel.DebugButtonInfo("Joystick Limit X", Color.white, new IDebugPanel.Function(this.JoystickIncreaseX), 0);
		this.limitYButton = new IDebugPanel.DebugButtonInfo("Joystick Limit Y", Color.white, new IDebugPanel.Function(this.JoystickIncreaseY), 0);
		this._buttons.Add(this.limitXButton);
		this._buttons.Add(this.limitYButton);
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Magnet", Color.white, new IDebugPanel.Function(this.JoystickMagnet), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Static", Color.white, new IDebugPanel.Function(this.JoystickStatic), 0));
		this._buttons.Add(new IDebugPanel.DebugButtonInfo("Joystick Dinamic", Color.white, new IDebugPanel.Function(this.JoystickDinamic), 0));
	}

	// Token: 0x060044A6 RID: 17574 RVA: 0x0012C1A0 File Offset: 0x0012A3A0
	public override void OnDestroy()
	{
	}

	// Token: 0x060044A7 RID: 17575 RVA: 0x0012C1A4 File Offset: 0x0012A3A4
	public override void OnEnable()
	{
	}

	// Token: 0x060044A8 RID: 17576 RVA: 0x0012C1A8 File Offset: 0x0012A3A8
	public override void OnDisable()
	{
	}

	// Token: 0x060044A9 RID: 17577 RVA: 0x0012C1AC File Offset: 0x0012A3AC
	public override void Update()
	{
	}

	// Token: 0x060044AA RID: 17578 RVA: 0x0012C1B0 File Offset: 0x0012A3B0
	public override void OnGUI()
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			this.limitXButton.Text = "Limit X " + touchController.GetStick(this._joystickStickId).DLScreenLimitX;
			this.limitYButton.Text = "Limit Y " + touchController.GetStick(this._joystickStickId).DLScreenLimitY;
		}
		IDebugPanel.OnGUIButtonList(this._buttons, this._rootPanel, this._parentPanel, 200, 40);
	}

	// Token: 0x060044AB RID: 17579 RVA: 0x0012C244 File Offset: 0x0012A444
	private JoystickController GetJoystickController()
	{
		if (this._joystickController == null)
		{
			GameObject gameObject = GameObject.Find("JoystickController");
			if (gameObject != null)
			{
				this._joystickController = gameObject.GetComponent<JoystickController>();
			}
		}
		return this._joystickController;
	}

	// Token: 0x060044AC RID: 17580 RVA: 0x0012C28C File Offset: 0x0012A48C
	private TouchController GetTouchController()
	{
		if (this._touchController == null)
		{
			JoystickController joystickController = this.GetJoystickController();
			if (joystickController)
			{
				this._touchController = joystickController.GetCurrentJoystic();
				this._joystickStickId = this._touchController.GetStickId("STICK");
			}
		}
		return this._touchController;
	}

	// Token: 0x060044AD RID: 17581 RVA: 0x0012C2E4 File Offset: 0x0012A4E4
	private void LastPositionActive(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		if (gameObject != null)
		{
			DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
			if (component != null)
			{
				component.GetInputController()._rememberLastJoystickPosition = !component.GetInputController()._rememberLastJoystickPosition;
			}
		}
	}

	// Token: 0x060044AE RID: 17582 RVA: 0x0012C340 File Offset: 0x0012A540
	private void JoystickHat10(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(this._joystickStickId).hatMoveScale = 0.8f;
		}
	}

	// Token: 0x060044AF RID: 17583 RVA: 0x0012C378 File Offset: 0x0012A578
	private void JoystickHat15(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(this._joystickStickId).hatMoveScale = 1.15f;
		}
	}

	// Token: 0x060044B0 RID: 17584 RVA: 0x0012C3B0 File Offset: 0x0012A5B0
	private void JoystickBig(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		JoystickController joystickController = this.GetJoystickController();
		if (joystickController)
		{
			joystickController.ChangeIPhoneJoystickBig();
		}
	}

	// Token: 0x060044B1 RID: 17585 RVA: 0x0012C3D8 File Offset: 0x0012A5D8
	private void JoystickMedium(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		JoystickController joystickController = this.GetJoystickController();
		if (joystickController)
		{
			joystickController.ChangeIPhoneJoystickMedium();
		}
	}

	// Token: 0x060044B2 RID: 17586 RVA: 0x0012C400 File Offset: 0x0012A600
	private void JoystickSmall(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		JoystickController joystickController = this.GetJoystickController();
		if (joystickController)
		{
			joystickController.ChangeIPhoneJoystickSmall();
		}
	}

	// Token: 0x060044B3 RID: 17587 RVA: 0x0012C428 File Offset: 0x0012A628
	private void JoystickVisible(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			if (touchController.GetStick(this._joystickStickId).DefaultGUIEnabled())
			{
				touchController.GetStick(this._joystickStickId).DisableGUI();
			}
			else
			{
				touchController.GetStick(this._joystickStickId).EnableGUI();
			}
		}
	}

	// Token: 0x060044B4 RID: 17588 RVA: 0x0012C488 File Offset: 0x0012A688
	private void JoystickOpacity(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(this._joystickStickId).DLFadeOutGradual = !touchController.GetStick(this._joystickStickId).DLFadeOutGradual;
		}
	}

	// Token: 0x060044B5 RID: 17589 RVA: 0x0012C4D0 File Offset: 0x0012A6D0
	private void JoystickAnchored(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		JoystickController.DLAnchored = !JoystickController.DLAnchored;
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(this._joystickStickId).DLAnchored = !touchController.GetStick(this._joystickStickId).DLAnchored;
		}
	}

	// Token: 0x060044B6 RID: 17590 RVA: 0x0012C524 File Offset: 0x0012A724
	private void JoystickDisappear(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(this._joystickStickId).DLDisappear = !touchController.GetStick(this._joystickStickId).DLDisappear;
		}
	}

	// Token: 0x060044B7 RID: 17591 RVA: 0x0012C56C File Offset: 0x0012A76C
	private void JoystickFollowDelay(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(this._joystickStickId).DLFollowDelay = !touchController.GetStick(this._joystickStickId).DLFollowDelay;
		}
	}

	// Token: 0x060044B8 RID: 17592 RVA: 0x0012C5B4 File Offset: 0x0012A7B4
	private void JoystickLimits(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		JoystickController.DLLimits = !JoystickController.DLLimits;
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			touchController.GetStick(this._joystickStickId).DLScreenLimit = !touchController.GetStick(this._joystickStickId).DLScreenLimit;
		}
	}

	// Token: 0x060044B9 RID: 17593 RVA: 0x0012C608 File Offset: 0x0012A808
	private void JoystickIncreaseX(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			float num = touchController.GetStick(this._joystickStickId).DLScreenLimitX;
			num += 0.1f;
			if (num > 1f)
			{
				num = 0f;
			}
			touchController.GetStick(this._joystickStickId).DLScreenLimitX = num;
		}
	}

	// Token: 0x060044BA RID: 17594 RVA: 0x0012C668 File Offset: 0x0012A868
	private void JoystickIncreaseY(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		TouchController touchController = this.GetTouchController();
		if (touchController != null)
		{
			float num = touchController.GetStick(this._joystickStickId).DLScreenLimitY;
			num += 0.1f;
			if (num > 1f)
			{
				num = 0f;
			}
			touchController.GetStick(this._joystickStickId).DLScreenLimitY = num;
		}
	}

	// Token: 0x060044BB RID: 17595 RVA: 0x0012C6C8 File Offset: 0x0012A8C8
	private void JoystickMagnet(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		if (gameObject != null)
		{
			DragonCharacterController component = gameObject.GetComponent<DragonCharacterController>();
			if (component != null)
			{
				component.DragonMovementController.MagnetDisablesJoystick = !component.DragonMovementController.MagnetDisablesJoystick;
			}
		}
	}

	// Token: 0x060044BC RID: 17596 RVA: 0x0012C724 File Offset: 0x0012A924
	private void JoystickStatic(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		JoystickController.Dynamic = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = this.GetJoystickController().ActivateStaticJoystick();
	}

	// Token: 0x060044BD RID: 17597 RVA: 0x0012C75C File Offset: 0x0012A95C
	private void JoystickDinamic(IDebugPanel.DebugButtonInfo buttonInfo)
	{
		JoystickController.Dynamic = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._joystick = this.GetJoystickController().ActivateDynamicJoystick();
	}

	// Token: 0x04003593 RID: 13715
	private List<IDebugPanel.DebugButtonInfo> _buttons;

	// Token: 0x04003594 RID: 13716
	private JoystickController _joystickController;

	// Token: 0x04003595 RID: 13717
	private TouchController _touchController;

	// Token: 0x04003596 RID: 13718
	private int _joystickStickId;

	// Token: 0x04003597 RID: 13719
	private IDebugPanel.DebugButtonInfo limitXButton;

	// Token: 0x04003598 RID: 13720
	private IDebugPanel.DebugButtonInfo limitYButton;
}
