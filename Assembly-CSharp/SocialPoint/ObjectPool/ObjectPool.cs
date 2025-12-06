using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.ObjectPool
{
	// Token: 0x0200053C RID: 1340
	public sealed class ObjectPool : MonoBehaviour
	{
		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x000CE18C File Offset: 0x000CC38C
		public static ObjectPool Instance
		{
			get
			{
				if (ObjectPool._instance != null)
				{
					return ObjectPool._instance;
				}
				ObjectPool._instance = UnityEngine.Object.FindObjectOfType<ObjectPool>();
				if (ObjectPool._instance != null)
				{
					return ObjectPool._instance;
				}
				GameObject gameObject = new GameObject("ObjectPool");
				ObjectPool._instance = gameObject.AddComponent<ObjectPool>();
				return ObjectPool._instance;
			}
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x000CE1EC File Offset: 0x000CC3EC
		private void Awake()
		{
			ObjectPool._instance = this;
			if (this.StartupPoolMode == ObjectPool.StartupPoolModeEnum.Awake)
			{
				ObjectPool.CreateStartupPools();
			}
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x000CE204 File Offset: 0x000CC404
		private void Start()
		{
			if (this.StartupPoolMode == ObjectPool.StartupPoolModeEnum.Start)
			{
				ObjectPool.CreateStartupPools();
			}
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x000CE218 File Offset: 0x000CC418
		public static void CreateStartupPools()
		{
			if (!ObjectPool.Instance.startupPoolsCreated)
			{
				ObjectPool.Instance.startupPoolsCreated = true;
				ObjectPool.StartupPool[] startupPools = ObjectPool.Instance.StartupPools;
				if (startupPools != null && startupPools.Length > 0)
				{
					for (int i = 0; i < startupPools.Length; i++)
					{
						ObjectPool.CreatePool(startupPools[i].prefab, startupPools[i].size);
					}
				}
			}
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x000CE284 File Offset: 0x000CC484
		public static void CreatePool<T>(T prefab, int initialPoolSize) where T : Component
		{
			ObjectPool.CreatePool(prefab.gameObject, initialPoolSize);
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000CE29C File Offset: 0x000CC49C
		public static void CreatePool(GameObject prefab, int initialPoolSize)
		{
			if (prefab == null || initialPoolSize == 0)
			{
				return;
			}
			if (!ObjectPool.Instance._pooledObjects.ContainsKey(prefab))
			{
				List<GameObject> list = new List<GameObject>();
				ObjectPool.Instance._pooledObjects.Add(prefab, list);
				bool activeSelf = prefab.activeSelf;
				prefab.SetActive(false);
				Transform transform = new GameObject().transform;
				transform.parent = ObjectPool._instance.transform;
				transform.name = "Pool_" + prefab.name;
				while (list.Count < initialPoolSize)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab);
					ObjectPool.SetupTransform(transform, Vector3.zero, Quaternion.identity, gameObject);
					list.Add(gameObject);
				}
				prefab.SetActive(activeSelf);
			}
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x000CE360 File Offset: 0x000CC560
		public static T Spawn<T>(T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component
		{
			return ObjectPool.Spawn(prefab.gameObject, parent, position, rotation).GetComponent<T>();
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x000CE37C File Offset: 0x000CC57C
		public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
		{
			return ObjectPool.Spawn(prefab.gameObject, null, position, rotation).GetComponent<T>();
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x000CE398 File Offset: 0x000CC598
		public static T Spawn<T>(T prefab, Transform parent, Vector3 position) where T : Component
		{
			return ObjectPool.Spawn(prefab.gameObject, parent, position, Quaternion.identity).GetComponent<T>();
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x000CE3B8 File Offset: 0x000CC5B8
		public static T Spawn<T>(T prefab, Vector3 position) where T : Component
		{
			return ObjectPool.Spawn(prefab.gameObject, null, position, Quaternion.identity).GetComponent<T>();
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x000CE3D8 File Offset: 0x000CC5D8
		public static T Spawn<T>(T prefab, Transform parent) where T : Component
		{
			return ObjectPool.Spawn(prefab.gameObject, parent, Vector3.zero, Quaternion.identity).GetComponent<T>();
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x000CE408 File Offset: 0x000CC608
		public static T Spawn<T>(T prefab) where T : Component
		{
			return ObjectPool.Spawn(prefab.gameObject, null, Vector3.zero, Quaternion.identity).GetComponent<T>();
		}

		// Token: 0x06002D78 RID: 11640 RVA: 0x000CE438 File Offset: 0x000CC638
		public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
		{
			if (!prefab)
			{
				return null;
			}
			List<GameObject> list;
			if (ObjectPool.Instance._pooledObjects.TryGetValue(prefab, out list))
			{
				GameObject gameObject = null;
				if (list.Count > 0)
				{
					while (gameObject == null && list.Count > 0)
					{
						gameObject = list[0];
						list.RemoveAt(0);
					}
				}
				return ObjectPool.CreateObject(prefab, parent, position, rotation, gameObject, true);
			}
			ObjectPool.LogWarningSpawningPrefabNotInPool(prefab);
			return ObjectPool.CreateObject(prefab, parent, position, rotation, null, false);
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x000CE4C0 File Offset: 0x000CC6C0
		private static GameObject CreateObject(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation, GameObject obj, bool addToSpawnedObjects)
		{
			if (obj == null)
			{
				obj = UnityEngine.Object.Instantiate<GameObject>(prefab);
			}
			ObjectPool.SetupTransform(parent, position, rotation, obj);
			ObjectPool.SetupParticleSystems(obj);
			if (addToSpawnedObjects)
			{
				ObjectPool.Instance._spawnedObjects.Add(obj, prefab);
			}
			return obj;
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x000CE510 File Offset: 0x000CC710
		private static void SetupTransform(Transform parent, Vector3 position, Quaternion rotation, GameObject obj)
		{
			obj.transform.parent = parent;
			obj.transform.localPosition = position;
			obj.transform.localRotation = rotation;
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x000CE544 File Offset: 0x000CC744
		private static void SetupParticleSystems(GameObject obj)
		{
			ParticleSystem[] componentsInChildren = obj.GetComponentsInChildren<ParticleSystem>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Stop();
				componentsInChildren[i].enableEmission = false;
			}
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].Play();
				componentsInChildren[j].enableEmission = true;
			}
			obj.SetActive(false);
			obj.SetActive(true);
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x000CE5B4 File Offset: 0x000CC7B4
		private static void LogWarningSpawningPrefabNotInPool(GameObject nonPooledPrefab)
		{
			if (!ObjectPool.Instance._nonPulledPrefabs.Contains(nonPooledPrefab))
			{
				ObjectPool.Instance._nonPulledPrefabs.Add(nonPooledPrefab);
			}
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x000CE5E8 File Offset: 0x000CC7E8
		public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position)
		{
			return ObjectPool.Spawn(prefab, parent, position, Quaternion.identity);
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x000CE5F8 File Offset: 0x000CC7F8
		public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
		{
			return ObjectPool.Spawn(prefab, null, position, rotation);
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x000CE604 File Offset: 0x000CC804
		public static GameObject Spawn(GameObject prefab, Transform parent)
		{
			return ObjectPool.Spawn(prefab, parent, Vector3.zero, Quaternion.identity);
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x000CE618 File Offset: 0x000CC818
		public static GameObject Spawn(GameObject prefab, Vector3 position)
		{
			return ObjectPool.Spawn(prefab, null, position, Quaternion.identity);
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000CE628 File Offset: 0x000CC828
		public static GameObject Spawn(GameObject prefab)
		{
			return ObjectPool.Spawn(prefab, null, Vector3.zero, Quaternion.identity);
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x000CE63C File Offset: 0x000CC83C
		public static void Recycle<T>(T obj) where T : Component
		{
			ObjectPool.Recycle(obj.gameObject);
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x000CE650 File Offset: 0x000CC850
		public static void Recycle(GameObject obj)
		{
			if (!ObjectPool.Instance)
			{
				return;
			}
			GameObject prefab;
			if (ObjectPool.Instance._spawnedObjects.TryGetValue(obj, out prefab))
			{
				ObjectPool.Recycle(obj, prefab);
			}
			else
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x000CE698 File Offset: 0x000CC898
		private static void Recycle(GameObject obj, GameObject prefab)
		{
			ObjectPool.Instance._pooledObjects[prefab].Add(obj);
			ObjectPool.Instance._spawnedObjects.Remove(obj);
			Transform transform = ObjectPool.Instance.gameObject.transform.FindChild("Pool_" + prefab.name).transform;
			if (obj)
			{
				ObjectPool.SetupTransform((!transform) ? ObjectPool._instance.transform : transform, Vector3.zero, Quaternion.identity, obj);
				obj.SetActive(false);
			}
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x000CE734 File Offset: 0x000CC934
		public static void RecycleAll<T>(T prefab) where T : Component
		{
			ObjectPool.RecycleAll(prefab.gameObject);
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x000CE748 File Offset: 0x000CC948
		public static void RecycleAll(GameObject prefab)
		{
			foreach (KeyValuePair<GameObject, GameObject> keyValuePair in ObjectPool.Instance._spawnedObjects)
			{
				if (keyValuePair.Value == prefab)
				{
					ObjectPool._recycleList.Add(keyValuePair.Key);
				}
			}
			for (int i = 0; i < ObjectPool._recycleList.Count; i++)
			{
				ObjectPool.Recycle(ObjectPool._recycleList[i]);
			}
			ObjectPool._recycleList.Clear();
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000CE804 File Offset: 0x000CCA04
		public static void RecycleAll()
		{
			ObjectPool._recycleList.AddRange(ObjectPool.Instance._spawnedObjects.Keys);
			for (int i = 0; i < ObjectPool._recycleList.Count; i++)
			{
				ObjectPool.Recycle(ObjectPool._recycleList[i]);
			}
			ObjectPool._recycleList.Clear();
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x000CE860 File Offset: 0x000CCA60
		public static bool IsSpawned(GameObject obj)
		{
			return ObjectPool.Instance._spawnedObjects.ContainsKey(obj);
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x000CE874 File Offset: 0x000CCA74
		public static int CountPooled<T>(T prefab) where T : Component
		{
			return ObjectPool.CountPooled(prefab.gameObject);
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x000CE888 File Offset: 0x000CCA88
		public static int CountPooled(GameObject prefab)
		{
			List<GameObject> list;
			if (ObjectPool.Instance._pooledObjects.TryGetValue(prefab, out list))
			{
				return list.Count;
			}
			return 0;
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x000CE8B4 File Offset: 0x000CCAB4
		public static int CountSpawned<T>(T prefab) where T : Component
		{
			return ObjectPool.CountSpawned(prefab.gameObject);
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x000CE8C8 File Offset: 0x000CCAC8
		public static int CountSpawned(GameObject prefab)
		{
			int num = 0;
			foreach (GameObject y in ObjectPool.Instance._spawnedObjects.Values)
			{
				if (prefab == y)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000CE944 File Offset: 0x000CCB44
		public static int CountAllPooled()
		{
			int num = 0;
			foreach (List<GameObject> list in ObjectPool.Instance._pooledObjects.Values)
			{
				num += list.Count;
			}
			return num;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000CE9B8 File Offset: 0x000CCBB8
		public static List<GameObject> GetPooled(GameObject prefab, List<GameObject> list, bool appendList)
		{
			if (list == null)
			{
				list = new List<GameObject>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			List<GameObject> collection;
			if (ObjectPool.Instance._pooledObjects.TryGetValue(prefab, out collection))
			{
				list.AddRange(collection);
			}
			return list;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000CEA00 File Offset: 0x000CCC00
		public static List<T> GetPooled<T>(T prefab, List<T> list, bool appendList) where T : Component
		{
			if (list == null)
			{
				list = new List<T>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			List<GameObject> list2;
			if (ObjectPool.Instance._pooledObjects.TryGetValue(prefab.gameObject, out list2))
			{
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(list2[i].GetComponent<T>());
				}
			}
			return list;
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x000CEA74 File Offset: 0x000CCC74
		public static List<GameObject> GetSpawned(GameObject prefab, List<GameObject> list, bool appendList)
		{
			if (list == null)
			{
				list = new List<GameObject>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			foreach (KeyValuePair<GameObject, GameObject> keyValuePair in ObjectPool.Instance._spawnedObjects)
			{
				if (keyValuePair.Value == prefab)
				{
					list.Add(keyValuePair.Key);
				}
			}
			return list;
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x000CEB10 File Offset: 0x000CCD10
		public static List<T> GetSpawned<T>(T prefab, List<T> list, bool appendList) where T : Component
		{
			if (list == null)
			{
				list = new List<T>();
			}
			if (!appendList)
			{
				list.Clear();
			}
			GameObject gameObject = prefab.gameObject;
			foreach (KeyValuePair<GameObject, GameObject> keyValuePair in ObjectPool.Instance._spawnedObjects)
			{
				if (keyValuePair.Value == gameObject)
				{
					list.Add(keyValuePair.Key.GetComponent<T>());
				}
			}
			return list;
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000CEBC0 File Offset: 0x000CCDC0
		public static void DestroyPooled(GameObject prefab)
		{
			List<GameObject> list;
			if (ObjectPool.Instance._pooledObjects.TryGetValue(prefab, out list))
			{
				for (int i = 0; i < list.Count; i++)
				{
					UnityEngine.Object.Destroy(list[i]);
				}
				list.Clear();
			}
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000CEC10 File Offset: 0x000CCE10
		public static void DestroyPooled<T>(T prefab) where T : Component
		{
			ObjectPool.DestroyPooled(prefab.gameObject);
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000CEC24 File Offset: 0x000CCE24
		public static void DestroyAll(GameObject prefab)
		{
			ObjectPool.RecycleAll(prefab);
			ObjectPool.DestroyPooled(prefab);
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000CEC34 File Offset: 0x000CCE34
		public static void DestroyAll<T>(T prefab) where T : Component
		{
			ObjectPool.DestroyAll(prefab.gameObject);
		}

		// Token: 0x0400208E RID: 8334
		public ObjectPool.StartupPoolModeEnum StartupPoolMode;

		// Token: 0x0400208F RID: 8335
		public ObjectPool.StartupPool[] StartupPools;

		// Token: 0x04002090 RID: 8336
		private static ObjectPool _instance;

		// Token: 0x04002091 RID: 8337
		private static List<GameObject> _recycleList = new List<GameObject>();

		// Token: 0x04002092 RID: 8338
		private Dictionary<GameObject, List<GameObject>> _pooledObjects = new Dictionary<GameObject, List<GameObject>>();

		// Token: 0x04002093 RID: 8339
		private Dictionary<GameObject, GameObject> _spawnedObjects = new Dictionary<GameObject, GameObject>();

		// Token: 0x04002094 RID: 8340
		private HashSet<GameObject> _nonPulledPrefabs = new HashSet<GameObject>();

		// Token: 0x04002095 RID: 8341
		private bool startupPoolsCreated;

		// Token: 0x0200053D RID: 1341
		public enum StartupPoolModeEnum
		{
			// Token: 0x04002097 RID: 8343
			Awake,
			// Token: 0x04002098 RID: 8344
			Start,
			// Token: 0x04002099 RID: 8345
			CallManually
		}

		// Token: 0x0200053E RID: 1342
		[Serializable]
		public class StartupPool
		{
			// Token: 0x0400209A RID: 8346
			public int size;

			// Token: 0x0400209B RID: 8347
			public GameObject prefab;
		}
	}
}
