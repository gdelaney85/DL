using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D57 RID: 3415
public class FunnelController : MonoBehaviour
{
	// Token: 0x17000B68 RID: 2920
	// (get) Token: 0x0600655E RID: 25950 RVA: 0x001DBD84 File Offset: 0x001D9F84
	// (set) Token: 0x0600655F RID: 25951 RVA: 0x001DBD8C File Offset: 0x001D9F8C
	public int FunnelsCompleted
	{
		get
		{
			return this._numTrackingComplete;
		}
		set
		{
			this._numTrackingComplete = value;
		}
	}

	// Token: 0x17000B69 RID: 2921
	// (get) Token: 0x06006560 RID: 25952 RVA: 0x001DBD98 File Offset: 0x001D9F98
	public int NumFunnels
	{
		get
		{
			return this._numFunnels;
		}
	}

	// Token: 0x17000B6A RID: 2922
	// (get) Token: 0x06006561 RID: 25953 RVA: 0x001DBDA0 File Offset: 0x001D9FA0
	public int FunnelCheckpointRaw
	{
		get
		{
			return this._numTrackingComplete;
		}
	}

	// Token: 0x06006562 RID: 25954 RVA: 0x001DBDA8 File Offset: 0x001D9FA8
	private void Start()
	{
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById == null)
		{
			return;
		}
		this._levelFunnel = levelById.Funnel;
		this._numFunnels = base.transform.childCount;
		for (int i = 0; i < this._numFunnels; i++)
		{
			this.Funnels.Add(base.transform.GetChild(i).gameObject);
		}
		this._sendFunnels = (this._levelFunnel != null && this._levelFunnel != "-1");
	}

	// Token: 0x06006563 RID: 25955 RVA: 0x001DBE48 File Offset: 0x001DA048
	public void CheckUpdateFunnerForwardAndBackward(GameObject funnelG, bool isForward)
	{
		string name = funnelG.name;
		if (isForward)
		{
			this._idCurrentFunnel = name;
		}
		else
		{
			int num = this.Funnels.IndexOf(funnelG);
			if (num == 0)
			{
				this._idCurrentFunnel = string.Empty;
			}
			else
			{
				this._idCurrentFunnel = this.Funnels[num - 1].name;
			}
		}
		if (this._idMaxFunner.CompareTo(name) < 0)
		{
			this._idMaxFunner = name;
			this._numTrackingComplete++;
		}
	}

	// Token: 0x06006564 RID: 25956 RVA: 0x001DBED4 File Offset: 0x001DA0D4
	public void CheckUpdateFunner(string funnel)
	{
		if (funnel.CompareTo(this._idCurrentFunnel) > 0)
		{
			this._idCurrentFunnel = funnel;
			this._numTrackingComplete++;
			if (this._sendFunnels)
			{
				EventTrackerHelper.Funnel("MapPosition", this._levelFunnel + this._idCurrentFunnel);
			}
		}
	}

	// Token: 0x040056E5 RID: 22245
	private string _idCurrentFunnel;

	// Token: 0x040056E6 RID: 22246
	private int _numTrackingComplete;

	// Token: 0x040056E7 RID: 22247
	private int _numFunnels;

	// Token: 0x040056E8 RID: 22248
	public List<GameObject> Funnels = new List<GameObject>();

	// Token: 0x040056E9 RID: 22249
	private string _idMaxFunner;

	// Token: 0x040056EA RID: 22250
	private string _levelFunnel;

	// Token: 0x040056EB RID: 22251
	private bool _sendFunnels;
}
