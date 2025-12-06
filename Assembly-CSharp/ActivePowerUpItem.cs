using System;

// Token: 0x02000BCB RID: 3019
public class ActivePowerUpItem : PowerUpItem
{
	// Token: 0x06005AC8 RID: 23240 RVA: 0x0019D710 File Offset: 0x0019B910
	public ActivePowerUpItem(ItemData itemData) : base(itemData)
	{
	}

	// Token: 0x17000AE8 RID: 2792
	// (get) Token: 0x06005AC9 RID: 23241 RVA: 0x0019D71C File Offset: 0x0019B91C
	private JoystickController Joystick
	{
		get
		{
			if (this._joystickController == null)
			{
				this._joystickController = GameController.instance.JoystickControllerRef;
			}
			return this._joystickController;
		}
	}

	// Token: 0x17000AE9 RID: 2793
	// (get) Token: 0x06005ACA RID: 23242 RVA: 0x0019D748 File Offset: 0x0019B948
	// (set) Token: 0x06005ACB RID: 23243 RVA: 0x0019D750 File Offset: 0x0019B950
	public float CoolDownTime { get; private set; }

	// Token: 0x06005ACC RID: 23244 RVA: 0x0019D75C File Offset: 0x0019B95C
	public override void Init()
	{
		base.Init();
		this._numUses = 0;
		this._remainingCooldown = 0f;
		this.Joystick.EnableAttackButton();
		if (base.ItemType == PowerUpType.ATTACK)
		{
			this.Joystick.SetAttackButtonSpriteName("ic_snatch");
		}
		else if (base.ItemType == PowerUpType.SPECIAL_ATTACK)
		{
			this.Joystick.SetAttackButtonSpriteName("ic_snatch");
		}
		this.CoolDownTime = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).SpecialAttackCooldown;
	}

	// Token: 0x06005ACD RID: 23245 RVA: 0x0019D7E8 File Offset: 0x0019B9E8
	public void ForceNumUses(int num)
	{
		this._numUses = num;
	}

	// Token: 0x06005ACE RID: 23246 RVA: 0x0019D7F4 File Offset: 0x0019B9F4
	public int GetNumUses()
	{
		return this._numUses;
	}

	// Token: 0x06005ACF RID: 23247 RVA: 0x0019D7FC File Offset: 0x0019B9FC
	public void SetHits(int num)
	{
		base.Duration = (float)num;
	}

	// Token: 0x06005AD0 RID: 23248 RVA: 0x0019D808 File Offset: 0x0019BA08
	public void AddExtraHits(int num)
	{
		this._extraHits = num;
	}

	// Token: 0x06005AD1 RID: 23249 RVA: 0x0019D814 File Offset: 0x0019BA14
	public void ReloadBaseTime()
	{
		this._numUses = 0;
	}

	// Token: 0x17000AEA RID: 2794
	// (get) Token: 0x06005AD2 RID: 23250 RVA: 0x0019D820 File Offset: 0x0019BA20
	public float RemainingUses
	{
		get
		{
			return Math.Max(base.Duration + (float)this._extraHits - (float)this._numUses, 0f);
		}
	}

	// Token: 0x06005AD3 RID: 23251 RVA: 0x0019D850 File Offset: 0x0019BA50
	private void UpdateByNumUses()
	{
		this._numUses++;
		if ((float)this._numUses == base.Duration + (float)this._extraHits)
		{
			this.MarkAsWornOut();
			this.Joystick.DisableAttackButton();
		}
	}

	// Token: 0x06005AD4 RID: 23252 RVA: 0x0019D88C File Offset: 0x0019BA8C
	public override void Update(float deltaTime)
	{
		if (this._remainingCooldown > 0f)
		{
			this._remainingCooldown -= deltaTime;
			if (this._remainingCooldown <= 0f && !base.IsWornOut)
			{
				this.Joystick.EnableAttackButton();
			}
		}
	}

	// Token: 0x17000AEB RID: 2795
	// (get) Token: 0x06005AD5 RID: 23253 RVA: 0x0019D8E0 File Offset: 0x0019BAE0
	public bool CanUsePowerup
	{
		get
		{
			return !base.IsWornOut && !this.IsInCooldown;
		}
	}

	// Token: 0x17000AEC RID: 2796
	// (get) Token: 0x06005AD6 RID: 23254 RVA: 0x0019D8FC File Offset: 0x0019BAFC
	public bool IsInCooldown
	{
		get
		{
			return this._remainingCooldown > 0f;
		}
	}

	// Token: 0x06005AD7 RID: 23255 RVA: 0x0019D90C File Offset: 0x0019BB0C
	public void UsePowerup()
	{
		if (this.IsInCooldown || base.IsWornOut)
		{
			return;
		}
		this.UpdateByNumUses();
		this._remainingCooldown = this.CoolDownTime;
		this.Joystick.EnableCooldown(3f);
	}

	// Token: 0x04004B91 RID: 19345
	private JoystickController _joystickController;

	// Token: 0x04004B92 RID: 19346
	private int _numUses;

	// Token: 0x04004B93 RID: 19347
	private float _remainingCooldown;

	// Token: 0x04004B94 RID: 19348
	private int _extraHits;
}
