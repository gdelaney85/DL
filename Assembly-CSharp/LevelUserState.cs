using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000DB2 RID: 3506
public class LevelUserState
{
	// Token: 0x060069AA RID: 27050 RVA: 0x001EDDA0 File Offset: 0x001EBFA0
	public LevelUserState()
	{
		this._typeLevelComplete = CompleteType.Locked;
		this._keysSpend = false;
		this._resourcesPicked = new Dictionary<GameResourcesManager.ResourceType, List<int>>();
	}

	// Token: 0x060069AB RID: 27051 RVA: 0x001EDDC4 File Offset: 0x001EBFC4
	public LevelUserState(AttrDic node)
	{
		this._typeLevelComplete = (CompleteType)node["_typeLevelComplete"].AsValue.ToInt();
		this._keysSpend = node["_keysSpend"].AsValue.ToBool();
		this._resourcesPicked = AttrHelper.ParseDictionaryResourceTypeListInt(node["_itemsPicked"].AsDic);
	}

	// Token: 0x060069AC RID: 27052 RVA: 0x001EDE28 File Offset: 0x001EC028
	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic(null);
		attrDic.SetValue("_typeLevelComplete", (int)this._typeLevelComplete);
		attrDic.SetValue("_keysSpend", this.KeysSpend);
		attrDic.Set("_itemsPicked", AttrHelper.Serialize(this._resourcesPicked));
		return attrDic;
	}

	// Token: 0x17000BE6 RID: 3046
	// (get) Token: 0x060069AD RID: 27053 RVA: 0x001EDE78 File Offset: 0x001EC078
	public Dictionary<GameResourcesManager.ResourceType, List<int>> ItemsPickedColletedInLevel
	{
		get
		{
			return this._resourcesPicked;
		}
	}

	// Token: 0x17000BE7 RID: 3047
	// (get) Token: 0x060069AE RID: 27054 RVA: 0x001EDE80 File Offset: 0x001EC080
	public Dictionary<int, List<int>> ItemsColletedInLevel
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000BE8 RID: 3048
	// (get) Token: 0x060069AF RID: 27055 RVA: 0x001EDE84 File Offset: 0x001EC084
	public bool IsLocked
	{
		get
		{
			return this._typeLevelComplete.Equals(CompleteType.Locked);
		}
	}

	// Token: 0x17000BE9 RID: 3049
	// (get) Token: 0x060069B0 RID: 27056 RVA: 0x001EDE9C File Offset: 0x001EC09C
	public bool IsUnlocked
	{
		get
		{
			return this._typeLevelComplete.Equals(CompleteType.Unlocked);
		}
	}

	// Token: 0x17000BEA RID: 3050
	// (get) Token: 0x060069B1 RID: 27057 RVA: 0x001EDEB4 File Offset: 0x001EC0B4
	public bool IsComplete
	{
		get
		{
			return this._typeLevelComplete.Equals(CompleteType.Complete);
		}
	}

	// Token: 0x17000BEB RID: 3051
	// (get) Token: 0x060069B2 RID: 27058 RVA: 0x001EDECC File Offset: 0x001EC0CC
	public bool IsToBuy
	{
		get
		{
			return this._typeLevelComplete.Equals(CompleteType.ToBuy);
		}
	}

	// Token: 0x17000BEC RID: 3052
	// (get) Token: 0x060069B3 RID: 27059 RVA: 0x001EDEE4 File Offset: 0x001EC0E4
	public int CountItemsCollected
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000BED RID: 3053
	// (get) Token: 0x060069B4 RID: 27060 RVA: 0x001EDEE8 File Offset: 0x001EC0E8
	public bool KeysSpend
	{
		get
		{
			return this._keysSpend;
		}
	}

	// Token: 0x060069B5 RID: 27061 RVA: 0x001EDEF0 File Offset: 0x001EC0F0
	public bool HasItemCollected(GameResourcesManager.ResourceType type, int id)
	{
		if (this._resourcesPicked.Count > 0)
		{
			List<int> list = new List<int>();
			if (this._resourcesPicked.TryGetValue(type, out list))
			{
				return list.Contains(id);
			}
		}
		return false;
	}

	// Token: 0x060069B6 RID: 27062 RVA: 0x001EDF30 File Offset: 0x001EC130
	public List<int> GetItemsCollectedByResource(GameResourcesManager.ResourceType type)
	{
		List<int> result = null;
		if (this._resourcesPicked.Count > 0)
		{
			this._resourcesPicked.TryGetValue(type, out result);
		}
		return result;
	}

	// Token: 0x060069B7 RID: 27063 RVA: 0x001EDF60 File Offset: 0x001EC160
	public void AddItemPickedToCollected(GameResourcesManager.ResourceType type, int id)
	{
		if (!this.HasItemCollected(type, id))
		{
			if (!this._resourcesPicked.ContainsKey(type))
			{
				List<int> value = new List<int>
				{
					id
				};
				this._resourcesPicked.Add(type, value);
			}
			else
			{
				this._resourcesPicked[type].Add(id);
			}
		}
	}

	// Token: 0x060069B8 RID: 27064 RVA: 0x001EDFC0 File Offset: 0x001EC1C0
	public void AddItemToCollected(int id, int spawnPoint)
	{
	}

	// Token: 0x060069B9 RID: 27065 RVA: 0x001EDFC4 File Offset: 0x001EC1C4
	public bool ExistGem(int id)
	{
		return this.HasItemCollected(GameResourcesManager.ResourceType.GEMS, id);
	}

	// Token: 0x060069BA RID: 27066 RVA: 0x001EDFD0 File Offset: 0x001EC1D0
	public bool ExistLife(int id)
	{
		return this.HasItemCollected(GameResourcesManager.ResourceType.LIVES, id);
	}

	// Token: 0x060069BB RID: 27067 RVA: 0x001EDFDC File Offset: 0x001EC1DC
	public void ResetGem()
	{
		if (this._resourcesPicked.Count > 0)
		{
			List<int> list = new List<int>();
			if (this._resourcesPicked.TryGetValue(GameResourcesManager.ResourceType.GEMS, out list))
			{
				list.Clear();
			}
		}
	}

	// Token: 0x060069BC RID: 27068 RVA: 0x001EE01C File Offset: 0x001EC21C
	public void RemoveResource(GameResourcesManager.ResourceType type)
	{
		if (this._resourcesPicked.Count > 0 && this._resourcesPicked.ContainsKey(type))
		{
			this._resourcesPicked.Remove(type);
		}
	}

	// Token: 0x060069BD RID: 27069 RVA: 0x001EE050 File Offset: 0x001EC250
	public bool ItemIsCollected(int id, int spawnPoint)
	{
		return false;
	}

	// Token: 0x060069BE RID: 27070 RVA: 0x001EE054 File Offset: 0x001EC254
	public bool ItemIsCollected(int id)
	{
		return false;
	}

	// Token: 0x060069BF RID: 27071 RVA: 0x001EE058 File Offset: 0x001EC258
	public void ChangeStateLevel(CompleteType stateLevel)
	{
		this._typeLevelComplete = stateLevel;
	}

	// Token: 0x060069C0 RID: 27072 RVA: 0x001EE064 File Offset: 0x001EC264
	public bool UnlockLevel()
	{
		if (this._typeLevelComplete.Equals(CompleteType.Locked))
		{
			this._typeLevelComplete = CompleteType.Unlocked;
			return true;
		}
		return false;
	}

	// Token: 0x060069C1 RID: 27073 RVA: 0x001EE08C File Offset: 0x001EC28C
	public void UnlockLevelWithKeys()
	{
		this._keysSpend = true;
	}

	// Token: 0x040059E7 RID: 23015
	private const string LevelCompleteTypeAttrKey = "_typeLevelComplete";

	// Token: 0x040059E8 RID: 23016
	private const string LevelKeysSpendAttrKey = "_keysSpend";

	// Token: 0x040059E9 RID: 23017
	private const string LevelItemsAttrKey = "_itemsPicked";

	// Token: 0x040059EA RID: 23018
	private CompleteType _typeLevelComplete;

	// Token: 0x040059EB RID: 23019
	private bool _keysSpend;

	// Token: 0x040059EC RID: 23020
	private Dictionary<GameResourcesManager.ResourceType, List<int>> _resourcesPicked;
}
