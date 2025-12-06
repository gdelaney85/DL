using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using SocialPoint.AssetSerializer.Exceptions;
using SocialPoint.AssetSerializer.Serializers;
using SocialPoint.AssetSerializer.Utils;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;
using SocialPoint.Attributes;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Helpers
{
	// Token: 0x02000452 RID: 1106
	public class ComponentHelper
	{
		// Token: 0x0600248B RID: 9355 RVA: 0x000ADEB8 File Offset: 0x000AC0B8
		public static List<Component> GetComponentsFromObject(UnityEngine.Object obj, bool excludeComponents = true)
		{
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				List<Component> list = gameObject.GetComponents<Component>().ToList<Component>();
				for (int i = list.Count - 1; i >= 0; i--)
				{
					Component component = list[i];
					if (TypeUtils.CompareToNull(component, false))
					{
						SerializerLogger.LogError("Missing Component. Please relink or remove it to continue.");
						list.RemoveAt(i);
					}
					else if (!excludeComponents || (excludeComponents && ComponentHelper.IsExcludedComponent(component)))
					{
						list.RemoveAt(i);
					}
				}
				return list;
			}
			return new List<Component>();
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x000ADF4C File Offset: 0x000AC14C
		public static List<Component> GetSortedRemovableComponentsFromObject(UnityEngine.Object obj, bool excludeComponents = true)
		{
			List<Component> componentsFromObject = ComponentHelper.GetComponentsFromObject(obj, excludeComponents);
			List<KeyValuePair<Component, HashSet<Type>>> list = new List<KeyValuePair<Component, HashSet<Type>>>();
			foreach (Component component in componentsFromObject)
			{
				Type type = component.GetType();
				HashSet<Type> hashSet = new HashSet<Type>();
				foreach (object obj2 in type.GetCustomAttributes(true))
				{
					if (obj2.GetType() == typeof(RequireComponent))
					{
						RequireComponent requireComponent = obj2 as RequireComponent;
						Type type2 = requireComponent.m_Type0;
						if (type2 != null)
						{
							hashSet.Add(type2);
						}
						type2 = requireComponent.m_Type1;
						if (type2 != null)
						{
							hashSet.Add(type2);
						}
						type2 = requireComponent.m_Type2;
						if (type2 != null)
						{
							hashSet.Add(type2);
						}
					}
				}
				KeyValuePair<Component, HashSet<Type>> item = new KeyValuePair<Component, HashSet<Type>>(component, hashSet);
				list.Add(item);
			}
			list.Sort(delegate(KeyValuePair<Component, HashSet<Type>> compA, KeyValuePair<Component, HashSet<Type>> compB)
			{
				if (compA.Value.Count == 0 && compB.Value.Count == 0)
				{
					return 0;
				}
				if (compA.Value.Count == 0)
				{
					return 1;
				}
				if (compB.Value.Count == 0)
				{
					return -1;
				}
				if (compA.Value.Contains(compB.Key.GetType()))
				{
					return -1;
				}
				return 1;
			});
			List<Component> list2 = new List<Component>();
			foreach (KeyValuePair<Component, HashSet<Type>> keyValuePair in list)
			{
				list2.Add(keyValuePair.Key);
			}
			return list2;
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x000AE0F4 File Offset: 0x000AC2F4
		private static bool IsExcludedComponent(Component comp)
		{
			string name = comp.GetType().Assembly.GetName().Name;
			return ComponentHelper.AssembliesExcluded.Contains(name);
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000AE124 File Offset: 0x000AC324
		private static bool AreAllExcludedComponents(IEnumerable<Component> components)
		{
			foreach (Component comp in components)
			{
				if (!ComponentHelper.IsExcludedComponent(comp))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000AE190 File Offset: 0x000AC390
		public static Dictionary<string, KeyValuePair<Type, object>> GetFieldsFromComponent(Component comp, BindingFlags flags = BindingFlags.Instance | BindingFlags.Public)
		{
			Dictionary<string, KeyValuePair<Type, object>> dictionary = new Dictionary<string, KeyValuePair<Type, object>>();
			foreach (FieldInfo fieldInfo in comp.GetType().GetFields(flags))
			{
				if ((fieldInfo.Attributes & FieldAttributes.Literal) == FieldAttributes.PrivateScope)
				{
					object[] customAttributes = fieldInfo.GetCustomAttributes(true);
					if (ComponentHelper.AllowFieldInfo(customAttributes))
					{
						object value = fieldInfo.GetValue(comp);
						dictionary.Add(fieldInfo.Name, new KeyValuePair<Type, object>(fieldInfo.FieldType, value));
					}
				}
			}
			foreach (PropertyInfo propertyInfo in comp.GetType().GetProperties(flags))
			{
				if (propertyInfo.GetGetMethod() == null)
				{
					object[] customAttributes2 = propertyInfo.GetCustomAttributes(true);
					if (ComponentHelper.AllowFieldInfo(customAttributes2) && propertyInfo.CanWrite && propertyInfo.CanRead)
					{
						dictionary.Add(propertyInfo.Name, new KeyValuePair<Type, object>(propertyInfo.PropertyType, ComponentHelper.GetPropertyValue(comp, propertyInfo)));
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x000AE298 File Offset: 0x000AC498
		public static void RemoveAllBehaviorFromList(UnityEngine.Object[] objArr, bool destroyImmediate = false)
		{
			for (int i = 0; i < objArr.Length; i++)
			{
				ComponentHelper.RemoveAllBehaviours(objArr[i], destroyImmediate);
			}
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000AE2C4 File Offset: 0x000AC4C4
		public static void RemoveAllBehaviours(UnityEngine.Object obj, bool destroyImmediate = false)
		{
			if (!obj)
			{
				return;
			}
			List<Component> sortedRemovableComponentsFromObject = ComponentHelper.GetSortedRemovableComponentsFromObject(obj, true);
			foreach (Component component in sortedRemovableComponentsFromObject)
			{
				if (component is Behaviour)
				{
					try
					{
						if (destroyImmediate)
						{
							UnityEngine.Object.DestroyImmediate(component, true);
						}
						else
						{
							UnityEngine.Object.Destroy(component);
						}
					}
					catch (Exception arg)
					{
						Debug.Log("CATCH EXCEPTION " + arg);
					}
				}
			}
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
					ComponentHelper.RemoveAllBehaviours(gameObject2, destroyImmediate);
				}
			}
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000AE3DC File Offset: 0x000AC5DC
		public static void RemoveAllComponents(UnityEngine.Object obj, bool excludeComponents = true)
		{
			if (!obj)
			{
				return;
			}
			List<Component> sortedRemovableComponentsFromObject = ComponentHelper.GetSortedRemovableComponentsFromObject(obj, excludeComponents);
			bool flag = false;
			int num = sortedRemovableComponentsFromObject.Count - 1;
			while (!flag)
			{
				Component component = sortedRemovableComponentsFromObject[num];
				if (component != null)
				{
					Debug.Log(string.Concat(new object[]
					{
						"PRE ",
						component.name,
						" / TYPE: ",
						component.GetType()
					}));
					if (!component.GetType().Equals(typeof(Transform)))
					{
						try
						{
							UnityEngine.Object.DestroyImmediate(component);
						}
						catch (Exception arg)
						{
							Debug.Log("CATCH EXCEPTION " + arg);
						}
					}
					if (component != null)
					{
						Debug.Log(string.Concat(new object[]
						{
							"POST ",
							component.name,
							" / TYPE: ",
							component.GetType()
						}));
					}
					else
					{
						Debug.Log("COMPONENT HAS BEEN DESTROYED");
					}
				}
				else
				{
					Debug.Log("COMPONENT IS NULL!");
				}
				sortedRemovableComponentsFromObject = ComponentHelper.GetSortedRemovableComponentsFromObject(obj, excludeComponents);
				Debug.Log("COMPONENTS: " + sortedRemovableComponentsFromObject.Count);
				foreach (Component component2 in sortedRemovableComponentsFromObject)
				{
					Debug.Log(string.Concat(new object[]
					{
						"EXIST COMPONENT ",
						component2.name,
						" -> TYPE: ",
						component2.GetType()
					}));
				}
				num--;
				if (num < 0)
				{
					num = sortedRemovableComponentsFromObject.Count - 1;
				}
				if (sortedRemovableComponentsFromObject.Count == 0 || (sortedRemovableComponentsFromObject.Count == 1 && sortedRemovableComponentsFromObject[0].GetType().Equals(typeof(Transform))) || ComponentHelper.AreAllExcludedComponents(sortedRemovableComponentsFromObject))
				{
					flag = true;
				}
			}
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000AE608 File Offset: 0x000AC808
		private static bool AllowFieldInfo(object[] attributes)
		{
			if (attributes == null)
			{
				return true;
			}
			foreach (object obj in attributes)
			{
				if (obj.GetType() == typeof(HideInInspector) || obj.GetType() == typeof(ObsoleteAttribute))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000AE664 File Offset: 0x000AC864
		public static void DeserializeScene(JSONSceneContainer jsonSceneContainer)
		{
			IAttrParser attrParser = new JsonAttrParser();
			JsonData jsonData = JsonData.Parse(jsonSceneContainer.serializationJSONData.text, attrParser);
			for (int i = 0; i < jsonData.Count; i++)
			{
				JsonData jsonData2 = jsonData[i];
				int instanceID = (int)jsonData2["instanceID"];
				GameObject gameObjectByInstanceID = ComponentHelper.GetGameObjectByInstanceID(jsonSceneContainer.rootGameObjects, jsonSceneContainer.rootGameObjectIDs, instanceID);
				if (gameObjectByInstanceID != null)
				{
					ComponentHelper.DeserializeObject(gameObjectByInstanceID, jsonData2);
				}
			}
			BuildUnityObjectAnnotatorSingleton.Clear();
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000AE6EC File Offset: 0x000AC8EC
		private static GameObject GetGameObjectByInstanceID(GameObject[] rootGameObjects, int[] rootGameObjectIDs, int instanceID)
		{
			for (int i = 0; i < rootGameObjectIDs.Length; i++)
			{
				if (rootGameObjectIDs[i] == instanceID)
				{
					return rootGameObjects[i];
				}
			}
			return null;
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000AE71C File Offset: 0x000AC91C
		public static void DeserializeObject(UnityEngine.Object obj, string data, IAttrParser attrParser = null)
		{
			JsonData jsonData = JsonData.Parse(data, attrParser);
			ComponentHelper.DeserializeObject(obj, jsonData);
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000AE738 File Offset: 0x000AC938
		public static void DeserializeObject(UnityEngine.Object obj, JsonData jsonData)
		{
			BuildUnityObjectAnnotatorSingleton.BeginBuilding();
			ComponentHelper.DeserializeObjectRec(obj, jsonData, true);
			BuildUnityObjectAnnotatorSingleton.EndBuilding();
			BuildUnityObjectAnnotatorSingleton.LinkActions();
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000AE754 File Offset: 0x000AC954
		private static void DeserializeObjectRec(UnityEngine.Object obj, JsonData jsonData, bool allowAllAttributres = true)
		{
			if (!(obj is GameObject))
			{
				return;
			}
			GameObject gameObject = (GameObject)obj;
			bool activeSelf = gameObject.activeSelf;
			gameObject.SetActive(false);
			int objId = (int)jsonData["instanceID"];
			BuildUnityObjectAnnotatorSingleton.AddObjectAndID(gameObject, objId);
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			JsonData jsonData2 = jsonData["components"];
			for (int i = 0; i < jsonData2.Count; i++)
			{
				string text = (string)jsonData2[i]["name"];
				int objId2 = (int)jsonData2[i]["instanceID"];
				bool enabled = (bool)jsonData2[i]["active"];
				Type type = ComponentHelper.GetType(text);
				if (type == null)
				{
					list.Add(text);
				}
				else
				{
					Component component = gameObject.AddComponent(type);
					if (component != null)
					{
						if (component is Behaviour)
						{
							(component as Behaviour).enabled = enabled;
						}
						BuildUnityObjectAnnotatorSingleton.AddObjectAndID(component, objId2);
						JsonData jsonData3 = jsonData2[i]["props"];
						for (int j = 0; j < jsonData3.Count; j++)
						{
							JsonData jsonData4 = jsonData3[j];
							string text2 = (string)jsonData4["name"];
							string text3 = (string)jsonData4["type"];
							AbstractPropertyReader abstractPropertyReader = null;
							try
							{
								abstractPropertyReader = ReaderSerializerFactory.GetPropertyReader(text3, jsonData4);
							}
							catch (Exception ex)
							{
								list4.Add(ex.ToString());
							}
							if (abstractPropertyReader != null)
							{
								object obj2 = abstractPropertyReader.ReadValueObject();
								FieldInfo field = type.GetField(text2);
								if (field != null)
								{
									if (abstractPropertyReader is UnityObjectReferencePropertyReader && obj2 != null)
									{
										BuildUnityObjectAnnotatorSingleton.AddLinkAction(new LinkActionArguments
										{
											actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_FIELD,
											instanceObject = component,
											fieldInfo = field,
											refObjectId = (int)obj2
										});
										field.SetValue(component, null);
									}
									else if (allowAllAttributres || ComponentHelper.AllowFieldInfo(field.GetCustomAttributes(true)))
									{
										field.SetValue(component, obj2);
									}
								}
								else
								{
									PropertyInfo property = type.GetProperty(text2);
									if (property != null)
									{
										if (allowAllAttributres || ComponentHelper.AllowFieldInfo(property.GetCustomAttributes(true)))
										{
											property.SetValue(component, obj2, null);
										}
									}
									else
									{
										list2.Add(text + "." + text2);
									}
								}
							}
							else
							{
								list3.Add(text3);
							}
						}
					}
				}
			}
			if (list.Count > 0 || list2.Count > 0 || list3.Count > 0)
			{
				Debug.LogError(new DeserializationException
				{
					MissingFields = list2,
					MissingComponents = list,
					MissingReaders = list3,
					MissingTypes = list4
				}.ToString());
			}
			JsonData jsonData5 = jsonData["children"];
			Dictionary<string, GameObject> dictionary = null;
			for (int k = 0; k < jsonData5.Count; k++)
			{
				JsonData jsonData6 = jsonData5[k];
				string a = (string)jsonData6["type"];
				bool flag = jsonData6.ContainsKey("childID");
				if (a == "UnityEngine.GameObject")
				{
					if (flag)
					{
						int index = (int)jsonData6["childID"];
						Transform child = gameObject.transform.GetChild(index);
						if (child != null)
						{
							ComponentHelper.DeserializeObjectRec(child.gameObject, jsonData6, true);
						}
					}
					else
					{
						if (dictionary == null)
						{
							dictionary = ComponentHelper.GetChildDict(gameObject.transform);
						}
						string key = (string)jsonData6["prefab"];
						GameObject obj3;
						if (dictionary.TryGetValue(key, out obj3))
						{
							ComponentHelper.DeserializeObjectRec(obj3, jsonData6, true);
						}
					}
				}
			}
			if (activeSelf)
			{
				gameObject.SetActive(true);
			}
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000AEB8C File Offset: 0x000ACD8C
		private static Dictionary<string, GameObject> GetChildDict(Transform parent)
		{
			Dictionary<string, GameObject> dictionary = new Dictionary<string, GameObject>();
			StringBuilder stringBuilder = new StringBuilder(string.Empty);
			foreach (object obj in parent)
			{
				Transform transform = (Transform)obj;
				if (transform != null)
				{
					GameObject gameObject = transform.gameObject;
					if (dictionary.ContainsKey(gameObject.name))
					{
						if (stringBuilder.ToString() == string.Empty)
						{
							Transform transform2 = parent;
							stringBuilder.Append(transform2.name + " - ");
							while (transform2.parent != null)
							{
								transform2 = transform2.parent;
								stringBuilder.Insert(0, transform2.name + " - ");
							}
						}
						DuplicatedChildNameException ex = new DuplicatedChildNameException(gameObject.name, stringBuilder.ToString());
						Debug.LogError(ex.ToString());
					}
					else
					{
						dictionary.Add(gameObject.name, gameObject);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000AECC8 File Offset: 0x000ACEC8
		private static object ReadValueObject(JsonData propDef)
		{
			string propType = (string)propDef["type"];
			AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(propType, propDef);
			if (propertyReader != null)
			{
				return propertyReader.ReadValueObject();
			}
			throw new Exception("No reader found for property of type '" + propDef["type"] + "'");
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000AED1C File Offset: 0x000ACF1C
		public static Type GetType(string TypeName)
		{
			Type type = Type.GetType(TypeName);
			if (type != null)
			{
				return type;
			}
			Debug.LogError(TypeName);
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				AssemblyName[] referencedAssemblies = assembly.GetReferencedAssemblies();
				foreach (AssemblyName assemblyName in referencedAssemblies)
				{
					try
					{
						Assembly assembly2 = Assembly.Load(assemblyName);
						if (assembly2 != null)
						{
							type = assembly2.GetType(TypeName);
							if (type != null)
							{
								return type;
							}
						}
					}
					catch
					{
						Debug.LogError("Component Helper : Missing assembly for " + assemblyName);
					}
				}
			}
			return null;
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x000AEDF8 File Offset: 0x000ACFF8
		public static bool IsCustomGameObject(UnityEngine.Object obj)
		{
			if (ComponentHelper.GetComponentsFromObject(obj, true).Count > 0)
			{
				return true;
			}
			if (obj is GameObject)
			{
				GameObject gameObject = obj as GameObject;
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					GameObject gameObject2 = gameObject.transform.GetChild(i).gameObject;
					if (ComponentHelper.IsCustomGameObject(gameObject2))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600249D RID: 9373 RVA: 0x000AEE68 File Offset: 0x000AD068
		private static object GetPropertyValue(Component comp, PropertyInfo pi)
		{
			object value = pi.GetValue(comp, null);
			if (value != null)
			{
				return value;
			}
			return null;
		}

		// Token: 0x04001B4F RID: 6991
		public static string[] AssembliesExcluded = new string[]
		{
			"UnityEngine",
			"ProBuilderCore",
			"ProBuilderCore-Unity5",
			"PlayMaker",
			"DOTweenPro"
		};

		// Token: 0x04001B50 RID: 6992
		public static string[] ComponentsExcluded = new string[0];
	}
}
