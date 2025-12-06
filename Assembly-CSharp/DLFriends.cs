using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AFF RID: 2815
public class DLFriends
{
	// Token: 0x0600535E RID: 21342 RVA: 0x0017F398 File Offset: 0x0017D598
	public void InitFake()
	{
		this.friendsDic.Clear();
		this.FakeFriends();
		for (int i = 100; i < 150; i++)
		{
			FRIEND_STATE astate = (UnityEngine.Random.Range(0, 3) != 0) ? FRIEND_STATE.DISCONNECTED : FRIEND_STATE.CONNECTED;
			this.availableFakeDic.Add(i.ToString(), new DLFriend(i.ToString(), NamesPool.GetRandomName(), astate, true));
		}
	}

	// Token: 0x0600535F RID: 21343 RVA: 0x0017F408 File Offset: 0x0017D608
	public void FakeFriends()
	{
		for (int i = 0; i < 10; i++)
		{
			FRIEND_STATE astate = (i >= 5) ? FRIEND_STATE.DISCONNECTED : FRIEND_STATE.CONNECTED;
			this.friendsDic.Add(i.ToString(), new DLFriend(i.ToString(), NamesPool.GetRandomName(), astate, true));
		}
	}

	// Token: 0x06005360 RID: 21344 RVA: 0x0017F45C File Offset: 0x0017D65C
	public DLFriend GetFriend(string id)
	{
		if (this.friendsDic.ContainsKey(id))
		{
			return this.friendsDic[id];
		}
		return null;
	}

	// Token: 0x06005361 RID: 21345 RVA: 0x0017F480 File Offset: 0x0017D680
	public string GetFriendByName(string name)
	{
		foreach (KeyValuePair<string, DLFriend> keyValuePair in this.friendsDic)
		{
			if (this.NameIsEqual(name, keyValuePair.Value.Name))
			{
				return keyValuePair.Value.ID;
			}
		}
		return null;
	}

	// Token: 0x06005362 RID: 21346 RVA: 0x0017F50C File Offset: 0x0017D70C
	private bool NameIsEqual(string name, string fullName)
	{
		char[] array = name.ToCharArray();
		char[] array2 = fullName.ToCharArray();
		if (array2.Length < array.Length)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != array2[i])
			{
				return i == array2.Length || (array2[i] == ' ' && array2[i + 1] == '(');
			}
		}
		return true;
	}

	// Token: 0x06005363 RID: 21347 RVA: 0x0017F57C File Offset: 0x0017D77C
	public DLFriend GetAvailableFriendByName(string name)
	{
		foreach (KeyValuePair<string, DLFriend> keyValuePair in this.availableFakeDic)
		{
			if (keyValuePair.Value.Name.Equals(name))
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x06005364 RID: 21348 RVA: 0x0017F604 File Offset: 0x0017D804
	public void CleanFriends()
	{
		this.friendsDic.Clear();
	}

	// Token: 0x06005365 RID: 21349 RVA: 0x0017F614 File Offset: 0x0017D814
	public void CleanAvailableFriends()
	{
		this.availableFakeDic.Clear();
	}

	// Token: 0x06005366 RID: 21350 RVA: 0x0017F624 File Offset: 0x0017D824
	public void AddAvailableFriend(string id, string name)
	{
		DLFriend value = new DLFriend(id, name, FRIEND_STATE.CONNECTED, false);
		this.availableFakeDic.Add(id, value);
	}

	// Token: 0x06005367 RID: 21351 RVA: 0x0017F648 File Offset: 0x0017D848
	public DLFriend GetAvailableFriend(string id)
	{
		if (this.availableFakeDic.ContainsKey(id))
		{
			return this.availableFakeDic[id];
		}
		return null;
	}

	// Token: 0x06005368 RID: 21352 RVA: 0x0017F66C File Offset: 0x0017D86C
	public List<DLFriend> GetFriends()
	{
		List<DLFriend> list = new List<DLFriend>(this.friendsDic.Values);
		list.Sort(new Comparison<DLFriend>(DLFriends.SortByState));
		return list;
	}

	// Token: 0x06005369 RID: 21353 RVA: 0x0017F6A0 File Offset: 0x0017D8A0
	public List<DLFriend> GetAvailableFriends()
	{
		return new List<DLFriend>(this.availableFakeDic.Values);
	}

	// Token: 0x0600536A RID: 21354 RVA: 0x0017F6B4 File Offset: 0x0017D8B4
	public void AddFriend(string aid, string aName, FRIEND_STATE aState, bool sendCommand = false, bool isBot = false)
	{
		DLFriend dlfriend = new DLFriend(aid, aName, aState, isBot);
		if (isBot || !sendCommand)
		{
			this.friendsDic.Add(dlfriend.ID, dlfriend);
		}
		if (sendCommand && !isBot)
		{
			CommandHelper.SendFriendRequestCommand(new List<long>
			{
				long.Parse(aid)
			}, HttpConnectionManager.Instance.UserId);
		}
		if (this.availableFakeDic.ContainsKey(aid))
		{
			this.availableFakeDic.Remove(aid);
		}
	}

	// Token: 0x0600536B RID: 21355 RVA: 0x0017F73C File Offset: 0x0017D93C
	public void RemoveFriend(string aid)
	{
		if (this.friendsDic.ContainsKey(aid))
		{
			if (!this.friendsDic[aid].IsBot)
			{
				CommandHelper.SendRemoveFriendCommand(aid);
			}
			this.friendsDic.Remove(aid);
		}
	}

	// Token: 0x0600536C RID: 21356 RVA: 0x0017F784 File Offset: 0x0017D984
	private static int SortByState(DLFriend o1, DLFriend o2)
	{
		if (o1.State > o2.State)
		{
			return 1;
		}
		if (o1.State < o2.State)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x040043DB RID: 17371
	private Dictionary<string, DLFriend> friendsDic = new Dictionary<string, DLFriend>();

	// Token: 0x040043DC RID: 17372
	private Dictionary<string, DLFriend> availableFakeDic = new Dictionary<string, DLFriend>();
}
