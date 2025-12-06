using System;

// Token: 0x02000BE5 RID: 3045
public abstract class PowerUpItem : BaseItem
{
	// Token: 0x06005B69 RID: 23401 RVA: 0x0019FA5C File Offset: 0x0019DC5C
	public PowerUpItem(ItemData itemData) : base(itemData)
	{
		this.Duration = Math.Max(base.ItemDataRef.ExtraData.GetValueOrDefault("duration_secs").ToFloat(0f), 1f);
	}

	// Token: 0x06005B6A RID: 23402 RVA: 0x0019FAA0 File Offset: 0x0019DCA0
	public virtual void Init()
	{
		this.IsWornOut = false;
	}

	// Token: 0x06005B6B RID: 23403
	public abstract void Update(float deltaTime);

	// Token: 0x06005B6C RID: 23404 RVA: 0x0019FAAC File Offset: 0x0019DCAC
	public virtual void MarkAsWornOut()
	{
		this.IsWornOut = true;
	}

	// Token: 0x17000B0B RID: 2827
	// (get) Token: 0x06005B6D RID: 23405 RVA: 0x0019FAB8 File Offset: 0x0019DCB8
	public ItemUserState ItemStateRef
	{
		get
		{
			return UserState.Instance.GetOrCreateUserStateById(base.ItemDataRef.Id);
		}
	}

	// Token: 0x17000B0C RID: 2828
	// (get) Token: 0x06005B6E RID: 23406 RVA: 0x0019FAD0 File Offset: 0x0019DCD0
	// (set) Token: 0x06005B6F RID: 23407 RVA: 0x0019FAD8 File Offset: 0x0019DCD8
	public bool IsWornOut { get; protected set; }

	// Token: 0x17000B0D RID: 2829
	// (get) Token: 0x06005B70 RID: 23408 RVA: 0x0019FAE4 File Offset: 0x0019DCE4
	public virtual int Priority
	{
		get
		{
			return base.ItemDataRef.Priority;
		}
	}

	// Token: 0x17000B0E RID: 2830
	// (get) Token: 0x06005B71 RID: 23409 RVA: 0x0019FAF4 File Offset: 0x0019DCF4
	public override int Amount
	{
		get
		{
			return this.ItemStateRef.Count;
		}
	}

	// Token: 0x17000B0F RID: 2831
	// (get) Token: 0x06005B72 RID: 23410 RVA: 0x0019FB04 File Offset: 0x0019DD04
	// (set) Token: 0x06005B73 RID: 23411 RVA: 0x0019FB0C File Offset: 0x0019DD0C
	public float Duration { get; protected set; }
}
