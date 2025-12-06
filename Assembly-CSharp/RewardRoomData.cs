using System;
using System.Collections.Generic;

// Token: 0x02000B64 RID: 2916
public class RewardRoomData
{
	// Token: 0x0600581E RID: 22558 RVA: 0x001914DC File Offset: 0x0018F6DC
	public RewardRoomData(int idRoom, int idLevel, int chestAvailable, List<ResourceData> resources)
	{
		this._idRoom = idRoom;
		this._idLevel = idLevel;
		this._chestAvailable = chestAvailable;
		this._resources = resources;
	}

	// Token: 0x17000AB6 RID: 2742
	// (get) Token: 0x0600581F RID: 22559 RVA: 0x00191504 File Offset: 0x0018F704
	public int IdRoom
	{
		get
		{
			return this._idRoom;
		}
	}

	// Token: 0x17000AB7 RID: 2743
	// (get) Token: 0x06005820 RID: 22560 RVA: 0x0019150C File Offset: 0x0018F70C
	public int IdLevel
	{
		get
		{
			return this._idLevel;
		}
	}

	// Token: 0x17000AB8 RID: 2744
	// (get) Token: 0x06005821 RID: 22561 RVA: 0x00191514 File Offset: 0x0018F714
	public int NumChestAvailable
	{
		get
		{
			return this._chestAvailable;
		}
	}

	// Token: 0x17000AB9 RID: 2745
	// (get) Token: 0x06005822 RID: 22562 RVA: 0x0019151C File Offset: 0x0018F71C
	public int LengthResources
	{
		get
		{
			return this._resources.Count;
		}
	}

	// Token: 0x06005823 RID: 22563 RVA: 0x0019152C File Offset: 0x0018F72C
	public ResourceData GetResourceById(int id)
	{
		if (id >= this._resources.Count)
		{
			return null;
		}
		return this._resources[id];
	}

	// Token: 0x0400498A RID: 18826
	private int _idRoom;

	// Token: 0x0400498B RID: 18827
	private int _idLevel;

	// Token: 0x0400498C RID: 18828
	private int _chestAvailable;

	// Token: 0x0400498D RID: 18829
	private List<ResourceData> _resources;
}
