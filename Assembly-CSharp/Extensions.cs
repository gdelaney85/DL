using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using ExitGames.Client.Photon;
using UnityEngine;

// Token: 0x02000357 RID: 855
public static class Extensions
{
	// Token: 0x06001C5E RID: 7262 RVA: 0x00085314 File Offset: 0x00083514
	public static ParameterInfo[] GetCachedParemeters(this MethodInfo mo)
	{
		ParameterInfo[] parameters;
		if (!Extensions.parametersOfMethods.TryGetValue(mo, out parameters))
		{
			parameters = mo.GetParameters();
			Extensions.parametersOfMethods[mo] = parameters;
		}
		return parameters;
	}

	// Token: 0x06001C5F RID: 7263 RVA: 0x0008534C File Offset: 0x0008354C
	public static PhotonView[] GetPhotonViewsInChildren(this GameObject go)
	{
		return go.GetComponentsInChildren<PhotonView>(true);
	}

	// Token: 0x06001C60 RID: 7264 RVA: 0x00085358 File Offset: 0x00083558
	public static PhotonView GetPhotonView(this GameObject go)
	{
		return go.GetComponent<PhotonView>();
	}

	// Token: 0x06001C61 RID: 7265 RVA: 0x00085360 File Offset: 0x00083560
	public static bool AlmostEquals(this Vector3 target, Vector3 second, float sqrMagnitudePrecision)
	{
		return (target - second).sqrMagnitude < sqrMagnitudePrecision;
	}

	// Token: 0x06001C62 RID: 7266 RVA: 0x00085380 File Offset: 0x00083580
	public static bool AlmostEquals(this Vector2 target, Vector2 second, float sqrMagnitudePrecision)
	{
		return (target - second).sqrMagnitude < sqrMagnitudePrecision;
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x000853A0 File Offset: 0x000835A0
	public static bool AlmostEquals(this Quaternion target, Quaternion second, float maxAngle)
	{
		return Quaternion.Angle(target, second) < maxAngle;
	}

	// Token: 0x06001C64 RID: 7268 RVA: 0x000853AC File Offset: 0x000835AC
	public static bool AlmostEquals(this float target, float second, float floatDiff)
	{
		return Mathf.Abs(target - second) < floatDiff;
	}

	// Token: 0x06001C65 RID: 7269 RVA: 0x000853BC File Offset: 0x000835BC
	public static void Merge(this IDictionary target, IDictionary addHash)
	{
		if (addHash == null || target.Equals(addHash))
		{
			return;
		}
		foreach (object key in addHash.Keys)
		{
			target[key] = addHash[key];
		}
	}

	// Token: 0x06001C66 RID: 7270 RVA: 0x00085440 File Offset: 0x00083640
	public static void MergeStringKeys(this IDictionary target, IDictionary addHash)
	{
		if (addHash == null || target.Equals(addHash))
		{
			return;
		}
		foreach (object obj in addHash.Keys)
		{
			if (obj is string)
			{
				target[obj] = addHash[obj];
			}
		}
	}

	// Token: 0x06001C67 RID: 7271 RVA: 0x000854D0 File Offset: 0x000836D0
	public static string ToStringFull(this IDictionary origin)
	{
		return SupportClass.DictionaryToString(origin, false);
	}

	// Token: 0x06001C68 RID: 7272 RVA: 0x000854DC File Offset: 0x000836DC
	public static ExitGames.Client.Photon.Hashtable StripToStringKeys(this IDictionary original)
	{
		ExitGames.Client.Photon.Hashtable hashtable = new ExitGames.Client.Photon.Hashtable();
		if (original != null)
		{
			foreach (object obj in original.Keys)
			{
				if (obj is string)
				{
					hashtable[obj] = original[obj];
				}
			}
		}
		return hashtable;
	}

	// Token: 0x06001C69 RID: 7273 RVA: 0x00085568 File Offset: 0x00083768
	public static void StripKeysWithNullValues(this IDictionary original)
	{
		object[] array = new object[original.Count];
		int num = 0;
		foreach (object obj in original.Keys)
		{
			array[num++] = obj;
		}
		foreach (object key in array)
		{
			if (original[key] == null)
			{
				original.Remove(key);
			}
		}
	}

	// Token: 0x06001C6A RID: 7274 RVA: 0x00085618 File Offset: 0x00083818
	public static bool Contains(this int[] target, int nr)
	{
		if (target == null)
		{
			return false;
		}
		for (int i = 0; i < target.Length; i++)
		{
			if (target[i] == nr)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04001577 RID: 5495
	public static Dictionary<MethodInfo, ParameterInfo[]> parametersOfMethods = new Dictionary<MethodInfo, ParameterInfo[]>();
}
