using System;
using UnityEngine;

// Token: 0x020009BD RID: 2493
public class DragonInputsController : MonoBehaviour
{
	// Token: 0x170008B8 RID: 2232
	// (get) Token: 0x06004958 RID: 18776 RVA: 0x00144708 File Offset: 0x00142908
	// (set) Token: 0x06004959 RID: 18777 RVA: 0x00144710 File Offset: 0x00142910
	public bool IgnoreInput
	{
		get
		{
			return this._ignoreInput;
		}
		set
		{
			this._ignoreInput = value;
			if (value && this._dragonCharacterController)
			{
				this._dragonCharacterController.DragonMovementController.ResetMovementVector();
			}
		}
	}

	// Token: 0x170008B9 RID: 2233
	// (set) Token: 0x0600495A RID: 18778 RVA: 0x00144740 File Offset: 0x00142940
	public bool IgnoreInputInAction
	{
		set
		{
			this._ignoreInput = value;
		}
	}

	// Token: 0x170008BA RID: 2234
	// (get) Token: 0x0600495B RID: 18779 RVA: 0x0014474C File Offset: 0x0014294C
	// (set) Token: 0x0600495C RID: 18780 RVA: 0x00144754 File Offset: 0x00142954
	public bool IgnoreJump
	{
		get
		{
			return this._ignoreJump;
		}
		set
		{
			this._ignoreJump = value;
		}
	}

	// Token: 0x0600495D RID: 18781 RVA: 0x00144760 File Offset: 0x00142960
	private void Awake()
	{
		this._dragonCharacterController = base.GetComponent<DragonCharacterController>();
	}

	// Token: 0x0600495E RID: 18782 RVA: 0x00144770 File Offset: 0x00142970
	private void Start()
	{
		if (this.PointToGoPrefab != null)
		{
			this._clickDestTargetImage = UnityEngine.Object.Instantiate<GameObject>(this.PointToGoPrefab);
			this._clickDestTargetImage.SetActive(false);
		}
		this._lastJoystickMovement = Vector2.zero;
		this._level2d = (GameController.instance && IGameController.IGCInstance.Is2DLevel);
		if (this._level2d)
		{
			this._movement2D = Vector3.right;
		}
	}

	// Token: 0x0600495F RID: 18783 RVA: 0x001447F0 File Offset: 0x001429F0
	public Vector3 GetMovementIn2D()
	{
		return this._movement2D;
	}

	// Token: 0x06004960 RID: 18784 RVA: 0x001447F8 File Offset: 0x001429F8
	public bool Is2DLevel()
	{
		return this._level2d;
	}

	// Token: 0x06004961 RID: 18785 RVA: 0x00144800 File Offset: 0x00142A00
	public Vector3 GetMovementVectorByInput()
	{
		bool isBot = this._dragonCharacterController.IsBot;
		bool flag = this._dragonCharacterController.DragonMovementController.IsFlying();
		Vector3 vector = Vector3.zero;
		if (!this._ignoreInput && Camera.main)
		{
			if (!isBot && this._joystick && this._joystick.gameObject.activeSelf)
			{
				if (!flag && !this._ignoreMovement)
				{
					vector += this.ProcessStickMovementWalking();
				}
				else if (flag)
				{
					vector += this.ProcessStickMovementFlying();
				}
			}
			else if (isBot)
			{
				vector += this.GetMovementVectorBot();
			}
		}
		return vector;
	}

	// Token: 0x06004962 RID: 18786 RVA: 0x001448C4 File Offset: 0x00142AC4
	private Vector3 GetMovementVectorBot()
	{
		Vector3 vector = Vector3.zero;
		DragonMovementControllerBot dragonMovementControllerBot = (DragonMovementControllerBot)this._dragonCharacterController.DragonMovementController;
		if (this._clickDest)
		{
			float num = Vector3.Distance(base.transform.position, this._clickDest.transform.position);
			float num2 = Vector3.Distance(PrototypeHelper.HorizontalComponents(base.transform.position), PrototypeHelper.HorizontalComponents(this._clickDest.transform.position));
			if (num < this._clickDest.Radius)
			{
				dragonMovementControllerBot.PerformPathPointAction(this._clickDest);
				this._clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			else if (this._clickDest.CollisionUp && num2 < this._clickDest.Radius && base.transform.position.y > this._clickDest.transform.position.y)
			{
				dragonMovementControllerBot.PerformPathPointAction(this._clickDest);
				this._clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			else if (this._clickDest.CollisionDown && num2 < this._clickDest.Radius && base.transform.position.y < this._clickDest.transform.position.y)
			{
				dragonMovementControllerBot.PerformPathPointAction(this._clickDest);
				this._clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			else if (this._dragonCharacterController.DragonMovementController.IsFlying() && num2 < this._clickDest.Radius)
			{
				dragonMovementControllerBot.PerformPathPointAction(this._clickDest);
				this._clickDest = dragonMovementControllerBot.GetNextPointBot();
			}
			if (this._clickDest && (!this._clickDest.UnsafeElement || this._clickDest.UnsafeElement.IsSafe()))
			{
				vector = this._clickDest.transform.position - base.transform.position;
				vector.y = 0f;
				vector.Normalize();
				Vector3 b = PrototypeHelper.HorizontalComponents(this._clickDest.transform.position);
				Vector3 a = PrototypeHelper.HorizontalComponents(base.transform.position);
				float num3 = Vector3.Distance(a, b);
				vector *= Mathf.Lerp(0f, 1f, num3 * 3f);
				vector *= this.GetBotSpeedModifier();
			}
		}
		return vector;
	}

	// Token: 0x06004963 RID: 18787 RVA: 0x00144B60 File Offset: 0x00142D60
	public void SetNextDestination(BotPathPoint dest)
	{
		this._clickDest = dest;
	}

	// Token: 0x06004964 RID: 18788 RVA: 0x00144B6C File Offset: 0x00142D6C
	public BotPathPoint GetNextClickDestination()
	{
		return this._clickDest;
	}

	// Token: 0x06004965 RID: 18789 RVA: 0x00144B74 File Offset: 0x00142D74
	public void DestroyClickDest()
	{
		UnityEngine.Object.Destroy(this._clickDest);
		this._clickDest = null;
	}

	// Token: 0x06004966 RID: 18790 RVA: 0x00144B88 File Offset: 0x00142D88
	public void SetStartPath(BotPathPoint startPointPath)
	{
		this._clickAndGoEnabled = true;
		this._clickDest = startPointPath;
	}

	// Token: 0x06004967 RID: 18791 RVA: 0x00144B98 File Offset: 0x00142D98
	public void SetNewParentToTarget(Transform parent)
	{
		if (this._clickDestTargetImage != null)
		{
			this._clickDestTargetImage.transform.parent = parent;
		}
	}

	// Token: 0x06004968 RID: 18792 RVA: 0x00144BC8 File Offset: 0x00142DC8
	private float GetBotSpeedModifier()
	{
		if (MultiplayerGameController.instance != null)
		{
			return this._slowMovementFactor;
		}
		GameModeRace gameModeRace = GameController.instance.GameMode as GameModeRace;
		if (!gameModeRace)
		{
			return 1f;
		}
		float result = 1f;
		float distanceBetweenDragons = gameModeRace.DistanceBetweenDragons;
		if (distanceBetweenDragons < 0f)
		{
			float num = Mathf.Min(-distanceBetweenDragons / 5f, 1f);
			result = 1f - num * 0.15f;
		}
		return result;
	}

	// Token: 0x06004969 RID: 18793 RVA: 0x00144C48 File Offset: 0x00142E48
	private Vector2 GetDirectionalInputByHardward()
	{
		Vector2 result = Vector2.zero;
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			result = ProxyPadController.Instance.PadControlManager.GetJoystickValue(ProxyPadController.Instance.PadControlManager.GetJoystickName());
		}
		if (Input.GetKey(KeyCode.W))
		{
			result.y += 1f;
		}
		if (Input.GetKey(KeyCode.S))
		{
			result.y -= 1f;
		}
		if (Input.GetKey(KeyCode.D))
		{
			result.x += 1f;
		}
		if (Input.GetKey(KeyCode.A))
		{
			result.x -= 1f;
		}
		return result;
	}

	// Token: 0x0600496A RID: 18794 RVA: 0x00144D0C File Offset: 0x00142F0C
	private void CheckTutorialInput(float magnitude)
	{
		if (TutorialController.instance && TutorialController.instance.IsTutorialEnabled(TutorialController.TutorialEvent.TutorialEventJoystickMove))
		{
			this._walkingCounter += Time.deltaTime * magnitude;
			if (this._walkingCounter > 0.75f)
			{
				TutorialController.instance.TutorialEventComplete();
			}
		}
	}

	// Token: 0x0600496B RID: 18795 RVA: 0x00144D68 File Offset: 0x00142F68
	private Vector2 UpdateDirectionalInputHardware()
	{
		Vector2 normalized = this.GetDirectionalInputByHardward().normalized;
		this.CheckTutorialInput(normalized.magnitude);
		return normalized;
	}

	// Token: 0x0600496C RID: 18796 RVA: 0x00144D94 File Offset: 0x00142F94
	private Vector2 UpdateDirectionalInputMobile()
	{
		if (this._joystick)
		{
			TouchStick stick = this._joystick.GetStick(this._joystickStickId);
			Vector2 vector = Vector2.zero;
			if (stick.Pressed())
			{
				vector = stick.GetVec();
				if (vector.magnitude < 0.5f)
				{
					vector *= 2f;
				}
				else
				{
					vector.Normalize();
				}
				this.CheckTutorialInput(vector.magnitude);
				this._lastJoystickMovement = vector;
			}
			else if (this._rememberLastJoystickPosition)
			{
				vector = this._lastJoystickMovement;
			}
			return vector;
		}
		return Vector2.zero;
	}

	// Token: 0x0600496D RID: 18797 RVA: 0x00144E38 File Offset: 0x00143038
	public Vector2 GetUserDirectionalInput()
	{
		Vector2 zero = Vector2.zero;
		return this.UpdateDirectionalInputHardware() + this.UpdateDirectionalInputMobile();
	}

	// Token: 0x0600496E RID: 18798 RVA: 0x00144E60 File Offset: 0x00143060
	private Vector3 GetDragonMovement(Vector3 userInput)
	{
		if (userInput != Vector3.zero)
		{
			Vector3 a = Vector3.zero;
			Vector3 forward = Camera.main.transform.forward;
			forward.y = 0f;
			Vector3 right = Camera.main.transform.right;
			right.y = 0f;
			a += forward.normalized * userInput.y * 1f * this._slowMovementFactor;
			return a + right.normalized * userInput.x * 1f * this._slowMovementFactor;
		}
		return Vector3.zero;
	}

	// Token: 0x0600496F RID: 18799 RVA: 0x00144F20 File Offset: 0x00143120
	public Vector2 GetProcessJoystick2DLevels()
	{
		return this.GetUserDirectionalInput() * 0.2f;
	}

	// Token: 0x06004970 RID: 18800 RVA: 0x00144F34 File Offset: 0x00143134
	private Vector3 ProcessStickMovementWalking()
	{
		Vector2 userDirectionalInput = this.GetUserDirectionalInput();
		return this.GetDragonMovement(userDirectionalInput);
	}

	// Token: 0x06004971 RID: 18801 RVA: 0x00144F54 File Offset: 0x00143154
	private Vector3 ProcessStickMovementFlying()
	{
		Vector3 result = Vector3.zero;
		Vector2 userDirectionalInput = this.GetUserDirectionalInput();
		result = this.GetDragonMovement(userDirectionalInput);
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		float y = Mathf.Lerp(eulerAngles.y, PrototypeHelper.GetDesiredYRotation(new Vector2(result.x, result.z), eulerAngles), 0.03f * PrototypeHelper.GetDeltaTimeToLerp());
		base.transform.rotation = Quaternion.Euler(new Vector3(0f, y, 0f));
		result = base.transform.forward;
		result.y = 0f;
		result = result.normalized * 1f;
		result.y = this._dragonCharacterController.DragonMovementController.GetYSpeed();
		return result;
	}

	// Token: 0x06004972 RID: 18802 RVA: 0x00145024 File Offset: 0x00143224
	public JoystickController GetJoystickController()
	{
		PrototypeHelper.GetInstanceIfNull<JoystickController>(ref this._joystickController);
		return this._joystickController;
	}

	// Token: 0x06004973 RID: 18803 RVA: 0x00145038 File Offset: 0x00143238
	public void DestroyJoystick()
	{
		UnityEngine.Object.Destroy(this._joystick);
		this._joystick = null;
	}

	// Token: 0x06004974 RID: 18804 RVA: 0x0014504C File Offset: 0x0014324C
	public bool JumpButtonPressed()
	{
		JoystickController joystickController = this.GetJoystickController();
		return joystickController && joystickController.JumpButton && !this.IgnoreJump && (joystickController.JumpButton.isPressed() || Input.GetKey(KeyCode.Space));
	}

	// Token: 0x06004975 RID: 18805 RVA: 0x001450A4 File Offset: 0x001432A4
	public bool FlyButtonPressed(bool checkJoystick = true)
	{
		JoystickController joystickController = this.GetJoystickController();
		if (joystickController && joystickController.FlyButton && !this.IgnoreJump)
		{
			bool flag = false;
			if (checkJoystick && ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				flag = IGameController.IGCInstance.IsFlyPressed;
			}
			return (joystickController.FlyButton.isPressed() || Input.GetKey(KeyCode.LeftShift) || flag) && !this._ignoreInput;
		}
		return false;
	}

	// Token: 0x06004976 RID: 18806 RVA: 0x00145138 File Offset: 0x00143338
	public void SetJoystick(JoystickController jc)
	{
		this._joystickController = jc;
		if (base.GetComponent<PowerUpsDragonController>())
		{
			base.GetComponent<PowerUpsDragonController>().SetJoystick(jc);
		}
	}

	// Token: 0x06004977 RID: 18807 RVA: 0x00145160 File Offset: 0x00143360
	public bool IsSlowed()
	{
		return this._slowMovementFactor < 1f;
	}

	// Token: 0x06004978 RID: 18808 RVA: 0x00145170 File Offset: 0x00143370
	public void SlowMovement(bool value)
	{
		this._slowMovementFactor = ((!value) ? 1f : 0.2f);
		this.IgnoreJump = value;
	}

	// Token: 0x06004979 RID: 18809 RVA: 0x001451A0 File Offset: 0x001433A0
	public void EnableIgnoreInput(bool enabled)
	{
		this.IgnoreInput = enabled;
	}

	// Token: 0x04003969 RID: 14697
	private const float kMovementVertical2DLevel = 0.2f;

	// Token: 0x0400396A RID: 14698
	private const float kJoystickLimitThreshold = 0.5f;

	// Token: 0x0400396B RID: 14699
	private const float kMovementHorizontalFactor = 1f;

	// Token: 0x0400396C RID: 14700
	private const float kFlyRotateFactor = 0.03f;

	// Token: 0x0400396D RID: 14701
	private bool _ignoreInput;

	// Token: 0x0400396E RID: 14702
	private bool _ignoreJump;

	// Token: 0x0400396F RID: 14703
	private DragonCharacterController _dragonCharacterController;

	// Token: 0x04003970 RID: 14704
	private GameObject _clickDestTargetImage;

	// Token: 0x04003971 RID: 14705
	private BotPathPoint _clickDest;

	// Token: 0x04003972 RID: 14706
	private Vector2 _lastJoystickMovement;

	// Token: 0x04003973 RID: 14707
	private float _slowMovementFactor = 1f;

	// Token: 0x04003974 RID: 14708
	private bool _level2d;

	// Token: 0x04003975 RID: 14709
	private Vector3 _movement2D = Vector3.one;

	// Token: 0x04003976 RID: 14710
	private JoystickController _joystickController;

	// Token: 0x04003977 RID: 14711
	public TouchController _joystick;

	// Token: 0x04003978 RID: 14712
	public int _joystickStickId;

	// Token: 0x04003979 RID: 14713
	public GameObject PointToGoPrefab;

	// Token: 0x0400397A RID: 14714
	public bool _ignoreMovement;

	// Token: 0x0400397B RID: 14715
	public bool _clickAndGoEnabled;

	// Token: 0x0400397C RID: 14716
	public float _walkingCounter;

	// Token: 0x0400397D RID: 14717
	public bool _rememberLastJoystickPosition;

	// Token: 0x0400397E RID: 14718
	public float kDirectionalInoutAngleThreshold = 3f;
}
