using System;

// Token: 0x02000922 RID: 2338
public class PowerUpDisabledArgs : EventArgs
{
	// Token: 0x06004303 RID: 17155 RVA: 0x00125430 File Offset: 0x00123630
	public PowerUpDisabledArgs(PowerUpItem powerUpRef)
	{
		this.PowerUpRef = powerUpRef;
	}

	// Token: 0x17000884 RID: 2180
	// (get) Token: 0x06004304 RID: 17156 RVA: 0x00125440 File Offset: 0x00123640
	// (set) Token: 0x06004305 RID: 17157 RVA: 0x00125448 File Offset: 0x00123648
	public PowerUpItem PowerUpRef { get; private set; }
}
