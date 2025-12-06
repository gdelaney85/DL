using System;

// Token: 0x020004B4 RID: 1204
public interface IControlInput
{
	// Token: 0x170005D0 RID: 1488
	// (get) Token: 0x0600276C RID: 10092
	bool Pressed { get; }

	// Token: 0x170005D1 RID: 1489
	// (get) Token: 0x0600276D RID: 10093
	bool JustPressed { get; }

	// Token: 0x170005D2 RID: 1490
	// (get) Token: 0x0600276E RID: 10094
	bool JustReleased { get; }
}
