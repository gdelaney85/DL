using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200028A RID: 650
[AddComponentMenu("NGUI/Examples/Item Database")]
[ExecuteInEditMode]
public class InvDatabase : MonoBehaviour
{
	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06001507 RID: 5383 RVA: 0x0004CBE0 File Offset: 0x0004ADE0
	public static InvDatabase[] list
	{
		get
		{
			if (InvDatabase.mIsDirty)
			{
				InvDatabase.mIsDirty = false;
				InvDatabase.mList = NGUITools.FindActive<InvDatabase>();
			}
			return InvDatabase.mList;
		}
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x0004CC04 File Offset: 0x0004AE04
	private void OnEnable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0004CC0C File Offset: 0x0004AE0C
	private void OnDisable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x0004CC14 File Offset: 0x0004AE14
	private InvBaseItem GetItem(int id16)
	{
		int i = 0;
		int count = this.items.Count;
		while (i < count)
		{
			InvBaseItem invBaseItem = this.items[i];
			if (invBaseItem.id16 == id16)
			{
				return invBaseItem;
			}
			i++;
		}
		return null;
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x0004CC5C File Offset: 0x0004AE5C
	private static InvDatabase GetDatabase(int dbID)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.databaseID == dbID)
			{
				return invDatabase;
			}
			i++;
		}
		return null;
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x0004CC9C File Offset: 0x0004AE9C
	public static InvBaseItem FindByID(int id32)
	{
		InvDatabase database = InvDatabase.GetDatabase(id32 >> 16);
		return (!(database != null)) ? null : database.GetItem(id32 & 65535);
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x0004CCD4 File Offset: 0x0004AED4
	public static InvBaseItem FindByName(string exact)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			int j = 0;
			int count = invDatabase.items.Count;
			while (j < count)
			{
				InvBaseItem invBaseItem = invDatabase.items[j];
				if (invBaseItem.name == exact)
				{
					return invBaseItem;
				}
				j++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x0004CD48 File Offset: 0x0004AF48
	public static int FindItemID(InvBaseItem item)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.items.Contains(item))
			{
				return invDatabase.databaseID << 16 | item.id16;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x04000EC6 RID: 3782
	private static InvDatabase[] mList;

	// Token: 0x04000EC7 RID: 3783
	private static bool mIsDirty = true;

	// Token: 0x04000EC8 RID: 3784
	public int databaseID;

	// Token: 0x04000EC9 RID: 3785
	public List<InvBaseItem> items = new List<InvBaseItem>();

	// Token: 0x04000ECA RID: 3786
	public UIAtlas iconAtlas;
}
