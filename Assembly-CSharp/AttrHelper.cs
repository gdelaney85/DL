using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

// Token: 0x02000DB9 RID: 3513
public static class AttrHelper
{
	// Token: 0x06006B5F RID: 27487 RVA: 0x001F6588 File Offset: 0x001F4788
	public static Attr Serialize(List<int> listInt)
	{
		AttrList attrList = new AttrList(null);
		for (int i = 0; i < listInt.Count; i++)
		{
			attrList.AddValue(listInt[i]);
		}
		return attrList;
	}

	// Token: 0x06006B60 RID: 27488 RVA: 0x001F65C4 File Offset: 0x001F47C4
	public static Attr Serialize(Dictionary<int, bool> dictionaryIntBool)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, bool> keyValuePair in dictionaryIntBool)
		{
			attrDic.SetValue(keyValuePair.Key.ToString(), keyValuePair.Value);
		}
		return attrDic;
	}

	// Token: 0x06006B61 RID: 27489 RVA: 0x001F6644 File Offset: 0x001F4844
	public static Attr Serialize(Dictionary<int, int> dictionaryIntInt)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, int> keyValuePair in dictionaryIntInt)
		{
			attrDic.SetValue(keyValuePair.Key.ToString(), keyValuePair.Value);
		}
		return attrDic;
	}

	// Token: 0x06006B62 RID: 27490 RVA: 0x001F66C4 File Offset: 0x001F48C4
	public static Attr Serialize(Dictionary<int, double> dictionaryIntDouble)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, double> keyValuePair in dictionaryIntDouble)
		{
			attrDic.SetValue(keyValuePair.Key.ToString(), keyValuePair.Value);
		}
		return attrDic;
	}

	// Token: 0x06006B63 RID: 27491 RVA: 0x001F6744 File Offset: 0x001F4944
	public static Attr Serialize(Dictionary<int, List<int>> dictionaryIntListInt)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, List<int>> keyValuePair in dictionaryIntListInt)
		{
			attrDic.Set(keyValuePair.Key.ToString(), AttrHelper.Serialize(keyValuePair.Value));
		}
		return attrDic;
	}

	// Token: 0x06006B64 RID: 27492 RVA: 0x001F67C8 File Offset: 0x001F49C8
	public static Attr Serialize(Dictionary<int, KeyValuePair<int, int>> dictionaryPairInt)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, KeyValuePair<int, int>> keyValuePair in dictionaryPairInt)
		{
			AttrDic attrDic2 = new AttrDic(null);
			attrDic2.SetValue(keyValuePair.Value.Key.ToString(), keyValuePair.Value.Value);
			attrDic.Set(keyValuePair.Key.ToString(), attrDic2);
		}
		return attrDic;
	}

	// Token: 0x06006B65 RID: 27493 RVA: 0x001F687C File Offset: 0x001F4A7C
	public static Attr Serialize(Dictionary<GameResourcesManager.ResourceType, List<int>> dictionaryResourceTypeListInt)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<GameResourcesManager.ResourceType, List<int>> keyValuePair in dictionaryResourceTypeListInt)
		{
			attrDic.Set(keyValuePair.Key.ToString(), AttrHelper.Serialize(keyValuePair.Value));
		}
		return attrDic;
	}

	// Token: 0x06006B66 RID: 27494 RVA: 0x001F6904 File Offset: 0x001F4B04
	public static Attr Serialize(Dictionary<int, DragonUserState> dragons)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, DragonUserState> keyValuePair in dragons)
		{
			attrDic.Set(keyValuePair.Key.ToString(), keyValuePair.Value.Serialize());
		}
		return attrDic;
	}

	// Token: 0x06006B67 RID: 27495 RVA: 0x001F6988 File Offset: 0x001F4B88
	public static Attr Serialize(Dictionary<int, DragonSkinsUserState> dragonsSkins)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, DragonSkinsUserState> keyValuePair in dragonsSkins)
		{
			attrDic.Set(keyValuePair.Key.ToString(), keyValuePair.Value.Serialize());
		}
		return attrDic;
	}

	// Token: 0x06006B68 RID: 27496 RVA: 0x001F6A0C File Offset: 0x001F4C0C
	public static Attr Serialize(List<ItemUserState> items)
	{
		AttrList attrList = new AttrList(null);
		for (int i = 0; i < items.Count; i++)
		{
			attrList.Add(items[i].Serialize());
		}
		return attrList;
	}

	// Token: 0x06006B69 RID: 27497 RVA: 0x001F6A4C File Offset: 0x001F4C4C
	public static Attr Serialize(Dictionary<int, LevelUserState> levels)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<int, LevelUserState> keyValuePair in levels)
		{
			attrDic.Set(keyValuePair.Key.ToString(), keyValuePair.Value.Serialize());
		}
		return attrDic;
	}

	// Token: 0x06006B6A RID: 27498 RVA: 0x001F6AD0 File Offset: 0x001F4CD0
	public static Attr Serialize(Dictionary<string, GameModeUserState> gameModes)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<string, GameModeUserState> keyValuePair in gameModes)
		{
			attrDic.Set(keyValuePair.Key, keyValuePair.Value.Serialize());
		}
		return attrDic;
	}

	// Token: 0x06006B6B RID: 27499 RVA: 0x001F6B4C File Offset: 0x001F4D4C
	public static Attr Serialize(Dictionary<string, CampaignPhaseUserState> campaigns)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<string, CampaignPhaseUserState> keyValuePair in campaigns)
		{
			attrDic.Set(keyValuePair.Key, keyValuePair.Value.Serialize());
		}
		return attrDic;
	}

	// Token: 0x06006B6C RID: 27500 RVA: 0x001F6BC8 File Offset: 0x001F4DC8
	public static Attr Serialize(Dictionary<string, bool> cinematics)
	{
		AttrDic attrDic = new AttrDic(null);
		foreach (KeyValuePair<string, bool> keyValuePair in cinematics)
		{
			attrDic.SetValue(keyValuePair.Key, keyValuePair.Value);
		}
		return attrDic;
	}

	// Token: 0x06006B6D RID: 27501 RVA: 0x001F6C40 File Offset: 0x001F4E40
	public static List<int> ParseListInt(AttrList node)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < node.Count; i++)
		{
			list.Add(node.GetValue(i).ToInt());
		}
		return list;
	}

	// Token: 0x06006B6E RID: 27502 RVA: 0x001F6C80 File Offset: 0x001F4E80
	public static Dictionary<int, List<int>> ParseDictionaryIntListInt(AttrDic node)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<int, List<int>> dictionary2 = dictionary;
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			int key = keyValuePair.Key.ToInt(0);
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			dictionary2.Add(key, AttrHelper.ParseListInt(keyValuePair2.Value.AsList));
		}
		return dictionary;
	}

	// Token: 0x06006B6F RID: 27503 RVA: 0x001F6CE0 File Offset: 0x001F4EE0
	public static Dictionary<GameResourcesManager.ResourceType, List<int>> ParseDictionaryResourceTypeListInt(AttrDic node)
	{
		Dictionary<GameResourcesManager.ResourceType, List<int>> dictionary = new Dictionary<GameResourcesManager.ResourceType, List<int>>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<GameResourcesManager.ResourceType, List<int>> dictionary2 = dictionary;
			Type typeFromHandle = typeof(GameResourcesManager.ResourceType);
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			GameResourcesManager.ResourceType key = (GameResourcesManager.ResourceType)((int)Enum.Parse(typeFromHandle, keyValuePair.Key.ToString()));
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			dictionary2.Add(key, AttrHelper.ParseListInt(keyValuePair2.Value.AsList));
		}
		return dictionary;
	}

	// Token: 0x06006B70 RID: 27504 RVA: 0x001F6D50 File Offset: 0x001F4F50
	public static Dictionary<int, int> ParseDictionaryIntInt(AttrDic node)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<int, int> dictionary2 = dictionary;
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			int key = keyValuePair.Key.ToInt(0);
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			dictionary2.Add(key, keyValuePair2.Value.AsValue.ToInt());
		}
		return dictionary;
	}

	// Token: 0x06006B71 RID: 27505 RVA: 0x001F6DB0 File Offset: 0x001F4FB0
	public static Dictionary<int, bool> ParseDictionaryIntBool(AttrDic node)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Dictionary<int, bool> dictionary2 = dictionary;
			KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
			int key = keyValuePair.Key.ToInt(0);
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			dictionary2.Add(key, keyValuePair2.Value.AsValue.ToBool());
		}
		return dictionary;
	}

	// Token: 0x06006B72 RID: 27506 RVA: 0x001F6E10 File Offset: 0x001F5010
	public static Dictionary<int, double> ParseDictionaryIntDouble(AttrDic node)
	{
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<int, double> dictionary2 = dictionary;
				KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
				int key = keyValuePair.Key.ToInt(0);
				KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
				dictionary2.Add(key, keyValuePair2.Value.AsValue.ToDouble());
			}
		}
		return dictionary;
	}

	// Token: 0x06006B73 RID: 27507 RVA: 0x001F6E7C File Offset: 0x001F507C
	public static Dictionary<string, bool> ParserDictionaryStringBool(AttrDic node)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<string, bool> dictionary2 = dictionary;
				KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
				string key = keyValuePair.Key;
				KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
				dictionary2.Add(key, keyValuePair2.Value.ToString().ToBool());
			}
		}
		return dictionary;
	}

	// Token: 0x06006B74 RID: 27508 RVA: 0x001F6EE0 File Offset: 0x001F50E0
	public static Dictionary<int, DragonUserState> ParseDragons(AttrDic node)
	{
		Dictionary<int, DragonUserState> dictionary = new Dictionary<int, DragonUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<int, DragonUserState> dictionary2 = dictionary;
				KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
				int key = keyValuePair.Key.ToInt(0);
				KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
				dictionary2.Add(key, new DragonUserState(keyValuePair2.Value.AsDic));
			}
		}
		return dictionary;
	}

	// Token: 0x06006B75 RID: 27509 RVA: 0x001F6F4C File Offset: 0x001F514C
	public static Dictionary<int, DragonSkinsUserState> ParseDragonsSkins(AttrDic node)
	{
		Dictionary<int, DragonSkinsUserState> dictionary = new Dictionary<int, DragonSkinsUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<int, DragonSkinsUserState> dictionary2 = dictionary;
				KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
				int key = keyValuePair.Key.ToInt(0);
				KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
				dictionary2.Add(key, new DragonSkinsUserState(keyValuePair2.Value.AsDic));
			}
		}
		return dictionary;
	}

	// Token: 0x06006B76 RID: 27510 RVA: 0x001F6FB8 File Offset: 0x001F51B8
	public static List<ItemUserState> ParseItems(AttrList node)
	{
		List<ItemUserState> list = new List<ItemUserState>();
		if (node != null)
		{
			for (int i = 0; i < node.Count; i++)
			{
				list.Add(new ItemUserState(node.Get(i).AsDic));
			}
		}
		return list;
	}

	// Token: 0x06006B77 RID: 27511 RVA: 0x001F7008 File Offset: 0x001F5208
	public static Dictionary<int, LevelUserState> ParseLevels(AttrDic node)
	{
		Dictionary<int, LevelUserState> dictionary = new Dictionary<int, LevelUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<int, LevelUserState> dictionary2 = dictionary;
				KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
				int key = keyValuePair.Key.ToInt(0);
				KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
				dictionary2.Add(key, new LevelUserState(keyValuePair2.Value.AsDic));
			}
		}
		return dictionary;
	}

	// Token: 0x06006B78 RID: 27512 RVA: 0x001F7074 File Offset: 0x001F5274
	public static Dictionary<string, GameModeUserState> ParseGameModes(AttrDic node)
	{
		Dictionary<string, GameModeUserState> dictionary = new Dictionary<string, GameModeUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<string, GameModeUserState> dictionary2 = dictionary;
				KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
				string key = keyValuePair.Key;
				KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
				dictionary2.Add(key, new GameModeUserState(keyValuePair2.Value.AsDic));
			}
		}
		return dictionary;
	}

	// Token: 0x06006B79 RID: 27513 RVA: 0x001F70D8 File Offset: 0x001F52D8
	public static Dictionary<string, CampaignPhaseUserState> ParseCampaigns(AttrDic node)
	{
		Dictionary<string, CampaignPhaseUserState> dictionary = new Dictionary<string, CampaignPhaseUserState>();
		if (node != null)
		{
			IEnumerator<KeyValuePair<string, Attr>> enumerator = node.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Dictionary<string, CampaignPhaseUserState> dictionary2 = dictionary;
				KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
				string key = keyValuePair.Key;
				KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
				dictionary2.Add(key, new CampaignPhaseUserState(keyValuePair2.Value.AsDic));
			}
		}
		return dictionary;
	}

	// Token: 0x06006B7A RID: 27514 RVA: 0x001F713C File Offset: 0x001F533C
	public static Dictionary<int, KeyValuePair<int, int>> ParseDictionaryIntPairInt(AttrDic node)
	{
		Dictionary<int, KeyValuePair<int, int>> dictionary = new Dictionary<int, KeyValuePair<int, int>>();
		foreach (KeyValuePair<string, Attr> keyValuePair in node)
		{
			List<string> list = new List<string>(keyValuePair.Value.AsDic.Keys);
			int key = int.Parse(list[0]);
			IEnumerator<KeyValuePair<string, Attr>> enumerator;
			KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
			KeyValuePair<int, int> value = new KeyValuePair<int, int>(key, keyValuePair2.Value.AsDic.Get(list[0]).AsValue.ToInt());
			Dictionary<int, KeyValuePair<int, int>> dictionary2 = dictionary;
			KeyValuePair<string, Attr> keyValuePair3 = enumerator.Current;
			dictionary2.Add(keyValuePair3.Key.ToInt(0), value);
		}
		return dictionary;
	}

	// Token: 0x06006B7B RID: 27515 RVA: 0x001F71E0 File Offset: 0x001F53E0
	public static VideoAdsUserState ParseVideoAds(AttrDic node)
	{
		return new VideoAdsUserState(node);
	}
}
