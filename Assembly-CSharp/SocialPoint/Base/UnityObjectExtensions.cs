using System;
using UnityEngine;

namespace SocialPoint.Base
{
	// Token: 0x020004AC RID: 1196
	public static class UnityObjectExtensions
	{
		// Token: 0x0600271D RID: 10013 RVA: 0x000B9BB8 File Offset: 0x000B7DB8
		public static T GetComponentBreakIfNull<T>(this GameObject datGameObject) where T : Component
		{
			return datGameObject.GetComponent<T>().BreakIfNull("This GameObject requires a component of type " + typeof(T).Name, new object[0]);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x000B9BF0 File Offset: 0x000B7DF0
		public static T Instantiate<T>(this T datGameObject, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
		{
			return UnityEngine.Object.Instantiate(datGameObject, position, rotation) as T;
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x000B9C0C File Offset: 0x000B7E0C
		public static T InstantiateWithName<T>(this T datGameObject, string name) where T : UnityEngine.Object
		{
			T result = datGameObject.Instantiate<T>();
			result.name = name;
			return result;
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x000B9C30 File Offset: 0x000B7E30
		public static T InstantiateWithName<T>(this T datGameObject, string name, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
		{
			T result = datGameObject.Instantiate(position, rotation);
			result.name = name;
			return result;
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x000B9C58 File Offset: 0x000B7E58
		public static T Instantiate<T>(this T datGameObject) where T : UnityEngine.Object
		{
			return (T)((object)UnityEngine.Object.Instantiate<T>(datGameObject));
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x000B9C68 File Offset: 0x000B7E68
		public static T Copy<T>(this T datGameObject) where T : UnityEngine.Object
		{
			return datGameObject.InstantiateWithName(datGameObject.name);
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x000B9C80 File Offset: 0x000B7E80
		public static GameObject AddAsChild(this GameObject parentGameObject, GameObject childGameObject)
		{
			childGameObject.transform.parent = parentGameObject.transform;
			return childGameObject;
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x000B9C94 File Offset: 0x000B7E94
		public static GameObject AddAsChildRelative(this GameObject parentGameObject, GameObject childGameObject)
		{
			parentGameObject.AddAsChild(childGameObject);
			childGameObject.transform.localPosition = childGameObject.transform.position;
			childGameObject.transform.localRotation = childGameObject.transform.rotation;
			return childGameObject;
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x000B9CD8 File Offset: 0x000B7ED8
		public static GameObject FindOrCreateChildGameObject(this GameObject datGameObject, string name)
		{
			GameObject gameObject = datGameObject.GetChildRecursive(name);
			if (gameObject == null)
			{
				gameObject = new GameObject();
				datGameObject.AddAsChild(gameObject);
				gameObject.name = name;
			}
			return gameObject;
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x000B9D10 File Offset: 0x000B7F10
		public static T BreakIfNull<T>(this T datGameObject, string optionalMessage = null, params object[] formatArgs) where T : class
		{
			if (datGameObject == null)
			{
				Debug.LogError(string.Format("[ERROR] [{0}] object [{1}] is null{2}", Time.frameCount, typeof(T), (optionalMessage != null) ? (" --> " + string.Format(optionalMessage, formatArgs)) : string.Empty));
				Debug.Break();
			}
			return datGameObject;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x000B9D74 File Offset: 0x000B7F74
		public static T LogIfNull<T>(this T datGameObject, string optionalMessage = null, params object[] formatArgs) where T : class
		{
			if (datGameObject == null)
			{
				Debug.LogWarning(string.Format("[ERROR] [{0}] object [{1}] is null{2}", Time.frameCount, typeof(T), (optionalMessage != null) ? (" --> " + string.Format(optionalMessage, formatArgs)) : string.Empty));
			}
			return datGameObject;
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x000B9DD4 File Offset: 0x000B7FD4
		public static void Destroy(this UnityEngine.Object datGameObject)
		{
			datGameObject.DestroyAfterThisSeconds(0f);
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x000B9DE4 File Offset: 0x000B7FE4
		public static void DestroyAfterThisSeconds(this UnityEngine.Object datGameObject, float delaySeconds)
		{
			if (datGameObject == null)
			{
				return;
			}
			UnityEngine.Object.Destroy(datGameObject, delaySeconds);
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x000B9DFC File Offset: 0x000B7FFC
		public static void NukeItFromOrbit(this UnityEngine.Object datGameObject)
		{
			if (Application.isEditor)
			{
				UnityEngine.Object.DestroyImmediate(datGameObject, false);
				return;
			}
			throw new Exception("This method calls GameObject.DestroyInmediate, which should only be used in Editor scripts.");
		}
	}
}
