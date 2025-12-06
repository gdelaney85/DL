using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.ObjectPool
{
	// Token: 0x0200053F RID: 1343
	public static class ObjectPoolExtensions
	{
		// Token: 0x06002D97 RID: 11671 RVA: 0x000CEC50 File Offset: 0x000CCE50
		public static void CreatePool<T>(this T prefab) where T : Component
		{
			ObjectPool.CreatePool<T>(prefab, 0);
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000CEC5C File Offset: 0x000CCE5C
		public static void CreatePool<T>(this T prefab, int initialPoolSize) where T : Component
		{
			ObjectPool.CreatePool<T>(prefab, initialPoolSize);
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000CEC68 File Offset: 0x000CCE68
		public static void CreatePool(this GameObject prefab)
		{
			ObjectPool.CreatePool(prefab, 0);
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000CEC74 File Offset: 0x000CCE74
		public static void CreatePool(this GameObject prefab, int initialPoolSize)
		{
			ObjectPool.CreatePool(prefab, initialPoolSize);
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000CEC80 File Offset: 0x000CCE80
		public static T Spawn<T>(this T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component
		{
			return ObjectPool.Spawn<T>(prefab, parent, position, rotation);
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000CEC8C File Offset: 0x000CCE8C
		public static T Spawn<T>(this T prefab, Vector3 position, Quaternion rotation) where T : Component
		{
			return ObjectPool.Spawn<T>(prefab, null, position, rotation);
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000CEC98 File Offset: 0x000CCE98
		public static T Spawn<T>(this T prefab, Transform parent, Vector3 position) where T : Component
		{
			return ObjectPool.Spawn<T>(prefab, parent, position, Quaternion.identity);
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000CECA8 File Offset: 0x000CCEA8
		public static T Spawn<T>(this T prefab, Vector3 position) where T : Component
		{
			return ObjectPool.Spawn<T>(prefab, null, position, Quaternion.identity);
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x000CECB8 File Offset: 0x000CCEB8
		public static T Spawn<T>(this T prefab, Transform parent) where T : Component
		{
			return ObjectPool.Spawn<T>(prefab, parent, Vector3.zero, Quaternion.identity);
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000CECCC File Offset: 0x000CCECC
		public static T Spawn<T>(this T prefab) where T : Component
		{
			return ObjectPool.Spawn<T>(prefab, null, Vector3.zero, Quaternion.identity);
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000CECE0 File Offset: 0x000CCEE0
		public static GameObject Spawn(this GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
		{
			return ObjectPool.Spawn(prefab, parent, position, rotation);
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x000CECEC File Offset: 0x000CCEEC
		public static GameObject Spawn(this GameObject prefab, Vector3 position, Quaternion rotation)
		{
			return ObjectPool.Spawn(prefab, null, position, rotation);
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x000CECF8 File Offset: 0x000CCEF8
		public static GameObject Spawn(this GameObject prefab, Transform parent, Vector3 position)
		{
			return ObjectPool.Spawn(prefab, parent, position, Quaternion.identity);
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x000CED08 File Offset: 0x000CCF08
		public static GameObject Spawn(this GameObject prefab, Vector3 position)
		{
			return ObjectPool.Spawn(prefab, null, position, Quaternion.identity);
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x000CED18 File Offset: 0x000CCF18
		public static GameObject Spawn(this GameObject prefab, Transform parent)
		{
			return ObjectPool.Spawn(prefab, parent, Vector3.zero, Quaternion.identity);
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000CED2C File Offset: 0x000CCF2C
		public static GameObject Spawn(this GameObject prefab)
		{
			return ObjectPool.Spawn(prefab, null, Vector3.zero, Quaternion.identity);
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000CED40 File Offset: 0x000CCF40
		public static void Recycle<T>(this T obj) where T : Component
		{
			ObjectPool.Recycle<T>(obj);
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000CED48 File Offset: 0x000CCF48
		public static void Recycle(this GameObject obj)
		{
			ObjectPool.Recycle(obj);
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000CED50 File Offset: 0x000CCF50
		public static void RecycleAll<T>(this T prefab) where T : Component
		{
			ObjectPool.RecycleAll<T>(prefab);
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000CED58 File Offset: 0x000CCF58
		public static void RecycleAll(this GameObject prefab)
		{
			ObjectPool.RecycleAll(prefab);
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000CED60 File Offset: 0x000CCF60
		public static int CountPooled<T>(this T prefab) where T : Component
		{
			return ObjectPool.CountPooled<T>(prefab);
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x000CED68 File Offset: 0x000CCF68
		public static int CountPooled(this GameObject prefab)
		{
			return ObjectPool.CountPooled(prefab);
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000CED70 File Offset: 0x000CCF70
		public static int CountSpawned<T>(this T prefab) where T : Component
		{
			return ObjectPool.CountSpawned<T>(prefab);
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x000CED78 File Offset: 0x000CCF78
		public static int CountSpawned(this GameObject prefab)
		{
			return ObjectPool.CountSpawned(prefab);
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x000CED80 File Offset: 0x000CCF80
		public static List<GameObject> GetSpawned(this GameObject prefab, List<GameObject> list, bool appendList)
		{
			return ObjectPool.GetSpawned(prefab, list, appendList);
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x000CED8C File Offset: 0x000CCF8C
		public static List<GameObject> GetSpawned(this GameObject prefab, List<GameObject> list)
		{
			return ObjectPool.GetSpawned(prefab, list, false);
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x000CED98 File Offset: 0x000CCF98
		public static List<GameObject> GetSpawned(this GameObject prefab)
		{
			return ObjectPool.GetSpawned(prefab, null, false);
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000CEDA4 File Offset: 0x000CCFA4
		public static List<T> GetSpawned<T>(this T prefab, List<T> list, bool appendList) where T : Component
		{
			return ObjectPool.GetSpawned<T>(prefab, list, appendList);
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x000CEDB0 File Offset: 0x000CCFB0
		public static List<T> GetSpawned<T>(this T prefab, List<T> list) where T : Component
		{
			return ObjectPool.GetSpawned<T>(prefab, list, false);
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x000CEDBC File Offset: 0x000CCFBC
		public static List<T> GetSpawned<T>(this T prefab) where T : Component
		{
			return ObjectPool.GetSpawned<T>(prefab, null, false);
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x000CEDC8 File Offset: 0x000CCFC8
		public static List<GameObject> GetPooled(this GameObject prefab, List<GameObject> list, bool appendList)
		{
			return ObjectPool.GetPooled(prefab, list, appendList);
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000CEDD4 File Offset: 0x000CCFD4
		public static List<GameObject> GetPooled(this GameObject prefab, List<GameObject> list)
		{
			return ObjectPool.GetPooled(prefab, list, false);
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000CEDE0 File Offset: 0x000CCFE0
		public static List<GameObject> GetPooled(this GameObject prefab)
		{
			return ObjectPool.GetPooled(prefab, null, false);
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000CEDEC File Offset: 0x000CCFEC
		public static List<T> GetPooled<T>(this T prefab, List<T> list, bool appendList) where T : Component
		{
			return ObjectPool.GetPooled<T>(prefab, list, appendList);
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x000CEDF8 File Offset: 0x000CCFF8
		public static List<T> GetPooled<T>(this T prefab, List<T> list) where T : Component
		{
			return ObjectPool.GetPooled<T>(prefab, list, false);
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000CEE04 File Offset: 0x000CD004
		public static List<T> GetPooled<T>(this T prefab) where T : Component
		{
			return ObjectPool.GetPooled<T>(prefab, null, false);
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000CEE10 File Offset: 0x000CD010
		public static void DestroyPooled(this GameObject prefab)
		{
			ObjectPool.DestroyPooled(prefab);
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x000CEE18 File Offset: 0x000CD018
		public static void DestroyPooled<T>(this T prefab) where T : Component
		{
			ObjectPool.DestroyPooled(prefab.gameObject);
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000CEE2C File Offset: 0x000CD02C
		public static void DestroyAll(this GameObject prefab)
		{
			ObjectPool.DestroyAll(prefab);
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000CEE34 File Offset: 0x000CD034
		public static void DestroyAll<T>(this T prefab) where T : Component
		{
			ObjectPool.DestroyAll(prefab.gameObject);
		}
	}
}
