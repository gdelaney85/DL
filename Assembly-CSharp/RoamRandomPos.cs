using System;
using UnityEngine;

// Token: 0x0200098E RID: 2446
public class RoamRandomPos : EventArgs
{
	// Token: 0x06004796 RID: 18326 RVA: 0x0013A44C File Offset: 0x0013864C
	public RoamRandomPos(Vector3 pos)
	{
		this.Position = pos;
	}

	// Token: 0x17000899 RID: 2201
	// (get) Token: 0x06004797 RID: 18327 RVA: 0x0013A45C File Offset: 0x0013865C
	// (set) Token: 0x06004798 RID: 18328 RVA: 0x0013A464 File Offset: 0x00138664
	public Vector3 Position { get; set; }
}
