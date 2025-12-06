using System;
using System.Linq;
using UnityEngine;

namespace ProGroups
{
	// Token: 0x020003CD RID: 973
	[Serializable]
	public class Group
	{
		// Token: 0x06001FA4 RID: 8100 RVA: 0x00096EEC File Offset: 0x000950EC
		public Group(string InName, GameObject[] InObjects, bool InFrozen, bool InHidden)
		{
			this.name = InName;
			this.objects = InObjects.Distinct<GameObject>().ToArray<GameObject>();
			this.frozen = InFrozen;
			this.hidden = InHidden;
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x00096F1C File Offset: 0x0009511C
		public void RemoveNullOrEmpty()
		{
			if (this.objects == null)
			{
				this.objects = new GameObject[0];
			}
			else
			{
				this.objects = (from x in this.objects
				where !x.Equals(null)
				select x).ToArray<GameObject>();
			}
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x00096F78 File Offset: 0x00095178
		public void AddObjects(GameObject[] InObjects)
		{
			ArrayExt.AddRange<GameObject>(ref this.objects, InObjects);
			this.objects = this.objects.Distinct<GameObject>().ToArray<GameObject>();
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x00096FA8 File Offset: 0x000951A8
		public void RemoveObject(GameObject InObject)
		{
			ArrayExt.Remove<GameObject>(ref this.objects, InObject);
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x00096FB8 File Offset: 0x000951B8
		public void RemoveObjects(GameObject[] InObjects)
		{
			ArrayExt.Remove<GameObject>(ref this.objects, InObjects);
		}

		// Token: 0x0400184D RID: 6221
		public string name;

		// Token: 0x0400184E RID: 6222
		public GameObject[] objects;

		// Token: 0x0400184F RID: 6223
		public bool frozen;

		// Token: 0x04001850 RID: 6224
		public bool hidden;
	}
}
