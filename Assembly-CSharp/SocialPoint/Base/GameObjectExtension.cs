using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004A9 RID: 1193
	public static class GameObjectExtension
	{
		// Token: 0x06002701 RID: 9985 RVA: 0x000B92F0 File Offset: 0x000B74F0
		public static T AddComponentIfNotFound<T>(this GameObject target) where T : Component
		{
			return target.AddComponentIfNotFound(null);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x000B92FC File Offset: 0x000B74FC
		public static T AddComponentIfNotFound<T>(this GameObject target, Action<T> configurator) where T : Component
		{
			T t = target.GetComponent<T>();
			if (t == null)
			{
				t = target.AddComponent<T>();
			}
			if (configurator != null)
			{
				configurator(t);
			}
			return t;
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x000B9338 File Offset: 0x000B7538
		public static I GetInterfaceComponent<I>(this GameObject obj) where I : class
		{
			return obj.GetComponent(typeof(I)) as I;
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x000B935C File Offset: 0x000B755C
		public static GameObject GetParentWithInterfaceComponent<I>(this GameObject obj) where I : class
		{
			GameObject gameObject = obj;
			while (gameObject != null)
			{
				if (gameObject.GetInterfaceComponent<I>() != null)
				{
					return gameObject;
				}
				if (gameObject.transform.parent == null)
				{
					break;
				}
				gameObject = gameObject.transform.parent.gameObject;
			}
			return null;
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x000B93BC File Offset: 0x000B75BC
		public static I GetParentInterfaceComponent<I>(this GameObject obj) where I : class
		{
			GameObject gameObject = obj;
			while (gameObject != null)
			{
				I interfaceComponent = gameObject.GetInterfaceComponent<I>();
				if (interfaceComponent != null)
				{
					return interfaceComponent;
				}
				if (gameObject.transform.parent == null)
				{
					break;
				}
				gameObject = gameObject.transform.parent.gameObject;
			}
			return (I)((object)null);
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x000B9424 File Offset: 0x000B7624
		public static GameObject GetParentWithComponent<I>(this GameObject obj) where I : Component
		{
			GameObject gameObject = obj;
			while (gameObject != null)
			{
				if (gameObject.GetComponent<I>() != null)
				{
					return gameObject;
				}
				if (gameObject.transform.parent == null)
				{
					break;
				}
				gameObject = gameObject.transform.parent.gameObject;
			}
			return null;
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x000B948C File Offset: 0x000B768C
		public static List<I> GetInterfaceComponentsInChildren<I>(this GameObject obj) where I : class
		{
			MonoBehaviour[] componentsInChildren = obj.GetComponentsInChildren<MonoBehaviour>();
			List<I> list = new List<I>();
			for (int i = 0; i < componentsInChildren.Count<MonoBehaviour>(); i++)
			{
				MonoBehaviour monoBehaviour = componentsInChildren.ElementAt(i);
				I i2 = monoBehaviour.GetComponent(typeof(I)) as I;
				if (i2 != null)
				{
					list.Add(i2);
				}
			}
			return list;
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x000B94FC File Offset: 0x000B76FC
		public static List<I> FindObjectsOfInterface<I>() where I : class
		{
			MonoBehaviour[] source = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>();
			List<I> list = new List<I>();
			for (int i = 0; i < source.Count<MonoBehaviour>(); i++)
			{
				MonoBehaviour monoBehaviour = source.ElementAt(i);
				I i2 = monoBehaviour.GetComponent(typeof(I)) as I;
				if (i2 != null)
				{
					list.Add(i2);
				}
			}
			return list;
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x000B956C File Offset: 0x000B776C
		public static T GetSafeComponent<T>(this GameObject obj) where T : MonoBehaviour
		{
			T component = obj.GetComponent<T>();
			if (component == null)
			{
				Debug.LogError("Expected to find component of type " + typeof(T) + " but found none", obj);
			}
			return component;
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x000B95B4 File Offset: 0x000B77B4
		public static void SetRecursiveActive(this GameObject obj, bool active)
		{
			obj.SetActive(active);
			for (int i = 0; i < obj.transform.childCount; i++)
			{
				Transform child = obj.transform.GetChild(i);
				child.gameObject.SetRecursiveActive(active);
			}
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000B9600 File Offset: 0x000B7800
		public static void SetRecursiveColliderActive(this GameObject obj, bool active)
		{
			BoxCollider component = obj.transform.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.enabled = active;
			}
			for (int i = 0; i < obj.transform.childCount; i++)
			{
				Transform child = obj.transform.GetChild(i);
				child.gameObject.SetRecursiveColliderActive(active);
			}
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000B9664 File Offset: 0x000B7864
		public static void GetObjectsOfTypeRecursiveUp<I>(this GameObject obj, List<I> outList) where I : class
		{
			if (obj == null)
			{
				return;
			}
			I i = obj.GetComponent(typeof(I)) as I;
			if (i != null)
			{
				outList.Add(i);
			}
			if (obj.transform.parent != null)
			{
				obj.transform.parent.gameObject.GetObjectsOfTypeRecursiveUp(outList);
			}
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x000B96DC File Offset: 0x000B78DC
		public static I GetObjectOfTypeRecursiveUp<I>(this GameObject obj) where I : class
		{
			if (obj == null)
			{
				return (I)((object)null);
			}
			I i = obj.GetComponent(typeof(I)) as I;
			if (i != null)
			{
				return i;
			}
			if (obj.transform.parent != null)
			{
				return obj.transform.parent.gameObject.GetObjectOfTypeRecursiveUp<I>();
			}
			return i;
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x000B9758 File Offset: 0x000B7958
		public static void GetObjectsOfTypeRecursiveDown<I>(this GameObject obj, List<I> outList) where I : class
		{
			I i = obj.GetComponent(typeof(I)) as I;
			if (i != null)
			{
				outList.Add(i);
			}
			for (int j = 0; j < obj.transform.childCount; j++)
			{
				Transform child = obj.transform.GetChild(j);
				child.gameObject.GetObjectsOfTypeRecursiveDown(outList);
			}
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x000B97CC File Offset: 0x000B79CC
		public static I GetObjectOfTypeRecursiveDown<I>(this GameObject obj) where I : class
		{
			I i = obj.GetComponent(typeof(I)) as I;
			if (i != null)
			{
				return i;
			}
			for (int j = 0; j < obj.transform.childCount; j++)
			{
				Transform child = obj.transform.GetChild(j);
				i = child.gameObject.GetObjectOfTypeRecursiveDown<I>();
				if (i != null)
				{
					break;
				}
			}
			return i;
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x000B984C File Offset: 0x000B7A4C
		public static GameObject GetChildRecursive(this GameObject gameObject, string name)
		{
			Component[] componentsInChildren = gameObject.transform.GetComponentsInChildren(typeof(Transform), true);
			for (int i = 0; i < componentsInChildren.Count<Component>(); i++)
			{
				Transform transform = componentsInChildren[i] as Transform;
				if (transform.name == name)
				{
					return transform.gameObject;
				}
			}
			return null;
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x000B98AC File Offset: 0x000B7AAC
		public static void SetLayerRecursively(this GameObject gameObject, int layer)
		{
			gameObject.layer = layer;
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				Transform child = gameObject.transform.GetChild(i);
				child.gameObject.SetLayerRecursively(layer);
			}
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x000B98F8 File Offset: 0x000B7AF8
		public static string GetFullPath(this GameObject gameObject)
		{
			string text = "/" + gameObject.name;
			while (gameObject.transform.parent != null)
			{
				text = "/" + gameObject.name + text;
				gameObject = gameObject.transform.parent.gameObject;
			}
			return text;
		}
	}
}
