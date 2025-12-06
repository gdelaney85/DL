using System;

// Token: 0x020009C8 RID: 2504
public class ProxyPlayer
{
	// Token: 0x06004A37 RID: 18999 RVA: 0x0014A510 File Offset: 0x00148710
	public ProxyPlayer(DragonCharacterController dcc)
	{
		this._dcc = dcc;
	}

	// Token: 0x06004A38 RID: 19000 RVA: 0x0014A520 File Offset: 0x00148720
	public void ChangeDragon(DragonCharacterController dcc)
	{
		this._dcc = dcc;
	}

	// Token: 0x06004A39 RID: 19001 RVA: 0x0014A52C File Offset: 0x0014872C
	public DragonCharacterController GetDragon()
	{
		return this._dcc;
	}

	// Token: 0x06004A3A RID: 19002 RVA: 0x0014A534 File Offset: 0x00148734
	public bool IsValidDragon()
	{
		return this._dcc != null;
	}

	// Token: 0x040039E9 RID: 14825
	private DragonCharacterController _dcc;
}
