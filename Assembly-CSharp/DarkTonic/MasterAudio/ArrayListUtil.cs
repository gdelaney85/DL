using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	// Token: 0x02000259 RID: 601
	public static class ArrayListUtil
	{
		// Token: 0x060012C9 RID: 4809 RVA: 0x00041E58 File Offset: 0x00040058
		public static void SortIntArray(ref List<int> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int value = list[i];
				int index = UnityEngine.Random.Range(i, list.Count);
				list[i] = list[index];
				list[index] = value;
			}
		}
	}
}
