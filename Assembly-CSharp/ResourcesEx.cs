using System;
using UnityEngine;

// Token: 0x02000DA9 RID: 3497
public static class ResourcesEx
{
	// Token: 0x06006903 RID: 26883 RVA: 0x001EBD90 File Offset: 0x001E9F90
	public static T Load<T>(string pathToResource) where T : UnityEngine.Object
	{
		T t = Resources.Load<T>(pathToResource);
		if (ResourcesEx.PrintLoadResource)
		{
			if (t == null)
			{
				Debug.LogError(string.Format("Could not load a resource of type {0} at path {1}", typeof(T), pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded resource of type {0} at path {1}", typeof(T), pathToResource));
			}
		}
		return t;
	}

	// Token: 0x06006904 RID: 26884 RVA: 0x001EBDFC File Offset: 0x001E9FFC
	public static UnityEngine.Object Load(string pathToResource)
	{
		UnityEngine.Object @object = Resources.Load(pathToResource);
		if (ResourcesEx.PrintLoadResource)
		{
			if (@object == null)
			{
				Debug.LogError(string.Format("Could not load a resource at path {0}", pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded resource of at path {0}", pathToResource));
			}
		}
		return @object;
	}

	// Token: 0x06006905 RID: 26885 RVA: 0x001EBE4C File Offset: 0x001EA04C
	public static UnityEngine.Object Load(string pathToResource, Type systemTypeInstance)
	{
		UnityEngine.Object @object = Resources.Load(pathToResource, systemTypeInstance);
		if (ResourcesEx.PrintLoadResource)
		{
			if (@object == null)
			{
				Debug.LogError(string.Format("Could not load a resource of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded resource of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
		}
		return @object;
	}

	// Token: 0x06006906 RID: 26886 RVA: 0x001EBEA0 File Offset: 0x001EA0A0
	public static UnityEngine.Object[] LoadAll(string pathToResource)
	{
		UnityEngine.Object[] array = Resources.LoadAll(pathToResource);
		if (ResourcesEx.PrintLoadResource)
		{
			if (array == null)
			{
				Debug.LogError(string.Format("Could not load all resources at path {0}", pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded all resources at path {0}", pathToResource));
			}
		}
		return array;
	}

	// Token: 0x06006907 RID: 26887 RVA: 0x001EBEEC File Offset: 0x001EA0EC
	public static UnityEngine.Object[] LoadAll(string pathToResource, Type systemTypeInstance)
	{
		UnityEngine.Object[] array = Resources.LoadAll(pathToResource, systemTypeInstance);
		if (ResourcesEx.PrintLoadResource)
		{
			if (array == null)
			{
				Debug.LogError(string.Format("Could not load all resources of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
			else
			{
				Debug.Log(string.Format("Loaded all resources of type {0} at path {1}", systemTypeInstance, pathToResource));
			}
		}
		return array;
	}

	// Token: 0x040059AE RID: 22958
	private static bool PrintLoadResource;
}
