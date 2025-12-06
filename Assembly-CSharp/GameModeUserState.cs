using System;
using SocialPoint.Attributes;

// Token: 0x02000DAF RID: 3503
public class GameModeUserState
{
	// Token: 0x06006995 RID: 27029 RVA: 0x001EDB38 File Offset: 0x001EBD38
	public GameModeUserState()
	{
		this.CompleteStatus = CompleteType.Locked;
		this.StatusChanged = false;
	}

	// Token: 0x06006996 RID: 27030 RVA: 0x001EDB50 File Offset: 0x001EBD50
	public GameModeUserState(AttrDic node)
	{
		this.CompleteStatus = (CompleteType)node["Status"].AsValue.ToInt();
		this.StatusChanged = node["StatusChanged"].AsValue.ToBool();
	}

	// Token: 0x17000BDE RID: 3038
	// (get) Token: 0x06006997 RID: 27031 RVA: 0x001EDB9C File Offset: 0x001EBD9C
	// (set) Token: 0x06006998 RID: 27032 RVA: 0x001EDBA4 File Offset: 0x001EBDA4
	public CompleteType CompleteStatus { get; private set; }

	// Token: 0x17000BDF RID: 3039
	// (get) Token: 0x06006999 RID: 27033 RVA: 0x001EDBB0 File Offset: 0x001EBDB0
	// (set) Token: 0x0600699A RID: 27034 RVA: 0x001EDBB8 File Offset: 0x001EBDB8
	public bool StatusChanged { get; private set; }

	// Token: 0x17000BE0 RID: 3040
	// (get) Token: 0x0600699B RID: 27035 RVA: 0x001EDBC4 File Offset: 0x001EBDC4
	public bool IsLocked
	{
		get
		{
			return this.CompleteStatus.Equals(CompleteType.Locked);
		}
	}

	// Token: 0x17000BE1 RID: 3041
	// (get) Token: 0x0600699C RID: 27036 RVA: 0x001EDBDC File Offset: 0x001EBDDC
	public bool IsUnlocked
	{
		get
		{
			return this.CompleteStatus.Equals(CompleteType.Unlocked);
		}
	}

	// Token: 0x17000BE2 RID: 3042
	// (get) Token: 0x0600699D RID: 27037 RVA: 0x001EDBF4 File Offset: 0x001EBDF4
	public bool IsComplete
	{
		get
		{
			return this.CompleteStatus.Equals(CompleteType.Complete);
		}
	}

	// Token: 0x0600699E RID: 27038 RVA: 0x001EDC0C File Offset: 0x001EBE0C
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("Status", (int)this.CompleteStatus);
		attrDic.SetValue("StatusChanged", this.StatusChanged);
		return attrDic;
	}

	// Token: 0x0600699F RID: 27039 RVA: 0x001EDC48 File Offset: 0x001EBE48
	public bool Unlock()
	{
		if (this.CompleteStatus.Equals(CompleteType.Locked))
		{
			this.CompleteStatus = CompleteType.Unlocked;
			this.StatusChanged = true;
			return true;
		}
		return false;
	}

	// Token: 0x060069A0 RID: 27040 RVA: 0x001EDC84 File Offset: 0x001EBE84
	public void ProcessStatusChanged()
	{
		this.StatusChanged = false;
	}

	// Token: 0x040059D9 RID: 23001
	private const string GameModeStatusAttrKey = "Status";

	// Token: 0x040059DA RID: 23002
	private const string GameModeStatusChangedAttrKey = "StatusChanged";
}
