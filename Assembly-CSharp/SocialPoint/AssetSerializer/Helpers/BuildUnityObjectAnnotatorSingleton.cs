using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SocialPoint.AssetSerializer.Utils;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Helpers
{
	// Token: 0x02000451 RID: 1105
	public static class BuildUnityObjectAnnotatorSingleton
	{
		// Token: 0x0600247D RID: 9341 RVA: 0x000ADB4C File Offset: 0x000ABD4C
		static BuildUnityObjectAnnotatorSingleton()
		{
			BuildUnityObjectAnnotatorSingleton.Clear();
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x0600247E RID: 9342 RVA: 0x000ADB68 File Offset: 0x000ABD68
		// (set) Token: 0x0600247F RID: 9343 RVA: 0x000ADB70 File Offset: 0x000ABD70
		public static bool IsBuilding { get; private set; }

		// Token: 0x06002480 RID: 9344 RVA: 0x000ADB78 File Offset: 0x000ABD78
		public static void Clear()
		{
			BuildUnityObjectAnnotatorSingleton.IsBuilding = false;
			BuildUnityObjectAnnotatorSingleton.assetidmapperDict.Clear();
			BuildUnityObjectAnnotatorSingleton.linkActionsList.Clear();
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x000ADB94 File Offset: 0x000ABD94
		public static void BeginBuilding()
		{
			if (BuildUnityObjectAnnotatorSingleton.IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton instance is already building.");
			}
			BuildUnityObjectAnnotatorSingleton.IsBuilding = true;
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x000ADBB4 File Offset: 0x000ABDB4
		public static void EndBuilding()
		{
			if (!BuildUnityObjectAnnotatorSingleton.IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton instance wasn't building.");
			}
			BuildUnityObjectAnnotatorSingleton.IsBuilding = false;
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x000ADBD4 File Offset: 0x000ABDD4
		public static void AddObject(UnityEngine.Object obj)
		{
			if (!BuildUnityObjectAnnotatorSingleton.IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton - AddObject. instance is not building.");
			}
			int instanceID = obj.GetInstanceID();
			BuildUnityObjectAnnotatorSingleton.assetidmapperDict[instanceID] = obj;
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x000ADC0C File Offset: 0x000ABE0C
		public static void AddObjectAndID(UnityEngine.Object obj, int objId)
		{
			if (!BuildUnityObjectAnnotatorSingleton.IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton - AddObject. instance is not building.");
			}
			BuildUnityObjectAnnotatorSingleton.assetidmapperDict[objId] = obj;
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x000ADC30 File Offset: 0x000ABE30
		public static void PrepareSceneForSerialization(ref UnityEngine.Object[] serializedAssets, ref int[] serializedAssetIDs)
		{
			List<UnityEngine.Object> list = new List<UnityEngine.Object>();
			List<int> list2 = new List<int>();
			foreach (KeyValuePair<int, UnityEngine.Object> keyValuePair in BuildUnityObjectAnnotatorSingleton.assetidmapperDict)
			{
				list.Add(keyValuePair.Value);
				list2.Add(keyValuePair.Key);
			}
			serializedAssets = list.ToArray();
			serializedAssetIDs = list2.ToArray();
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x000ADCC4 File Offset: 0x000ABEC4
		public static void ReadMapperFromSceneContainer(UnityEngine.Object[] serializedAssets, int[] serializedAssetIDs)
		{
			if (BuildUnityObjectAnnotatorSingleton.IsBuilding)
			{
				throw new Exception("BuildUnityObjectAnnotatorSingleton instance is building.");
			}
			for (int i = 0; i < serializedAssets.Length; i++)
			{
				int key = serializedAssetIDs[i];
				UnityEngine.Object value = serializedAssets[i];
				BuildUnityObjectAnnotatorSingleton.assetidmapperDict[key] = value;
			}
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x000ADD10 File Offset: 0x000ABF10
		public static void AddLinkAction(LinkActionArguments linkAction)
		{
			BuildUnityObjectAnnotatorSingleton.linkActionsList.Add(linkAction);
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x000ADD20 File Offset: 0x000ABF20
		public static void LinkActions()
		{
			foreach (LinkActionArguments linkActionArguments in BuildUnityObjectAnnotatorSingleton.linkActionsList)
			{
				UnityEngine.Object @object;
				BuildUnityObjectAnnotatorSingleton.assetidmapperDict.TryGetValue(linkActionArguments.refObjectId, out @object);
				if (TypeUtils.CompareToNull(@object, false))
				{
					throw new Exception("BuildUnityObjectAnnotatorSingleton referenced object not in the map.");
				}
				switch (linkActionArguments.actionType)
				{
				case LinkActionArguments.LinkActionType.LINK_OBJECT_TO_LIST:
				{
					object instanceObject = linkActionArguments.instanceObject;
					Type type = instanceObject.GetType();
					PropertyInfo property = type.GetProperty("Item");
					property.SetValue(instanceObject, @object, new object[]
					{
						linkActionArguments.containerPosition
					});
					continue;
				}
				case LinkActionArguments.LinkActionType.LINK_OBJECT_TO_ARRAY:
				{
					IList list = (IList)linkActionArguments.instanceObject;
					list[linkActionArguments.containerPosition] = @object;
					continue;
				}
				case LinkActionArguments.LinkActionType.LINK_OBJECT_TO_FIELD:
				{
					object instanceObject2 = linkActionArguments.instanceObject;
					FieldInfo fieldInfo = linkActionArguments.fieldInfo;
					fieldInfo.SetValue(instanceObject2, @object);
					continue;
				}
				}
				throw new Exception("BuildUnityObjectAnnotatorSingleton link action type not supported.");
			}
			BuildUnityObjectAnnotatorSingleton.linkActionsList.Clear();
		}

		// Token: 0x04001B4C RID: 6988
		private static Dictionary<int, UnityEngine.Object> assetidmapperDict = new Dictionary<int, UnityEngine.Object>();

		// Token: 0x04001B4D RID: 6989
		private static List<LinkActionArguments> linkActionsList = new List<LinkActionArguments>();
	}
}
