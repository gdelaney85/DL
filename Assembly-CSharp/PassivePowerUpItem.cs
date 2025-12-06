using System;

// Token: 0x02000BE0 RID: 3040
public class PassivePowerUpItem : PowerUpItem
{
	// Token: 0x06005B59 RID: 23385 RVA: 0x0019F914 File Offset: 0x0019DB14
	public PassivePowerUpItem(ItemData itemData) : base(itemData)
	{
		this.SpeedMultiplier = base.ItemDataRef.ExtraData.GetValueOrDefault("speed_mult").ToFloat(1f);
		this.JumpMultiplier = base.ItemDataRef.ExtraData.GetValueOrDefault("jump_mult").ToFloat(1f);
		this.DoesGrantInmunity = false;
	}

	// Token: 0x06005B5A RID: 23386 RVA: 0x0019F97C File Offset: 0x0019DB7C
	public override void Init()
	{
		base.Init();
		this._elapsedDuration = 0f;
	}

	// Token: 0x06005B5B RID: 23387 RVA: 0x0019F990 File Offset: 0x0019DB90
	public override void Update(float deltaTime)
	{
		this._elapsedDuration += deltaTime;
		if (this._elapsedDuration >= base.Duration + this._extraDuration && this.DoesWearOut)
		{
			this.MarkAsWornOut();
		}
	}

	// Token: 0x06005B5C RID: 23388 RVA: 0x0019F9CC File Offset: 0x0019DBCC
	public void AddExtraTime(float time)
	{
		this._extraDuration = time;
	}

	// Token: 0x17000B06 RID: 2822
	// (get) Token: 0x06005B5D RID: 23389 RVA: 0x0019F9D8 File Offset: 0x0019DBD8
	public float RemainingTimeSeconds
	{
		get
		{
			return Math.Max(base.Duration + this._extraDuration - this._elapsedDuration, 0f);
		}
	}

	// Token: 0x17000B07 RID: 2823
	// (get) Token: 0x06005B5E RID: 23390 RVA: 0x0019F9F8 File Offset: 0x0019DBF8
	public virtual bool DoesWearOut
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000B08 RID: 2824
	// (get) Token: 0x06005B5F RID: 23391 RVA: 0x0019F9FC File Offset: 0x0019DBFC
	// (set) Token: 0x06005B60 RID: 23392 RVA: 0x0019FA04 File Offset: 0x0019DC04
	public bool DoesGrantInmunity { get; protected set; }

	// Token: 0x17000B09 RID: 2825
	// (get) Token: 0x06005B61 RID: 23393 RVA: 0x0019FA10 File Offset: 0x0019DC10
	// (set) Token: 0x06005B62 RID: 23394 RVA: 0x0019FA18 File Offset: 0x0019DC18
	public float JumpMultiplier { get; protected set; }

	// Token: 0x17000B0A RID: 2826
	// (get) Token: 0x06005B63 RID: 23395 RVA: 0x0019FA24 File Offset: 0x0019DC24
	// (set) Token: 0x06005B64 RID: 23396 RVA: 0x0019FA2C File Offset: 0x0019DC2C
	public float SpeedMultiplier { get; set; }

	// Token: 0x04004BF2 RID: 19442
	private float _elapsedDuration;

	// Token: 0x04004BF3 RID: 19443
	private float _extraDuration;
}
