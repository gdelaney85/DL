using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000DAD RID: 3501
public class DragonSkinsUserState
{
	// Token: 0x06006953 RID: 26963 RVA: 0x001ED114 File Offset: 0x001EB314
	public DragonSkinsUserState() : this(new List<int>())
	{
	}

	// Token: 0x06006954 RID: 26964 RVA: 0x001ED124 File Offset: 0x001EB324
	public DragonSkinsUserState(int skinId)
	{
		if (this.OwnedSkins != null)
		{
			this.OwnedSkins.Add(skinId);
		}
		else
		{
			this.OwnedSkins = new List<int>
			{
				skinId
			};
		}
	}

	// Token: 0x06006955 RID: 26965 RVA: 0x001ED168 File Offset: 0x001EB368
	public DragonSkinsUserState(List<int> ownedSkins)
	{
		this.OwnedSkins = ownedSkins;
	}

	// Token: 0x06006956 RID: 26966 RVA: 0x001ED178 File Offset: 0x001EB378
	public DragonSkinsUserState(AttrDic node)
	{
		this.OwnedSkins = AttrHelper.ParseListInt(node["OwnedSkins"].AsList);
	}

	// Token: 0x06006957 RID: 26967 RVA: 0x001ED1A8 File Offset: 0x001EB3A8
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.Set("OwnedSkins", AttrHelper.Serialize(this.OwnedSkins));
		return attrDic;
	}

	// Token: 0x17000BD0 RID: 3024
	// (get) Token: 0x06006958 RID: 26968 RVA: 0x001ED1D4 File Offset: 0x001EB3D4
	// (set) Token: 0x06006959 RID: 26969 RVA: 0x001ED1DC File Offset: 0x001EB3DC
	public List<int> OwnedSkins { get; private set; }

	// Token: 0x0600695A RID: 26970 RVA: 0x001ED1E8 File Offset: 0x001EB3E8
	public void BuySkin(int skinId)
	{
		if (!this.OwnedSkins.Contains(skinId))
		{
			this.OwnedSkins.Add(skinId);
		}
	}

	// Token: 0x040059C3 RID: 22979
	private const string DragonsOwnedSkinAttrKey = "OwnedSkins";
}
