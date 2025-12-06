using System;
using System.Reflection;
using SocialPoint.AssetSerializer.Exceptions;
using UnityEngine;

namespace SocialPoint.AssetSerializer.Utils
{
	// Token: 0x02000471 RID: 1137
	public class TypeUtils
	{
		// Token: 0x06002510 RID: 9488 RVA: 0x000B0DCC File Offset: 0x000AEFCC
		public static string GetSerializedType(Type itemType)
		{
			if (itemType.IsGenericType && TypeUtils.GetCompleteTypeName(itemType) == TypeUtils.LIST_COMPLETE_TYPE_NAME)
			{
				Type itemType2 = itemType.GetGenericArguments()[0];
				string serializedType = TypeUtils.GetSerializedType(itemType2);
				return TypeUtils.LIST_COMPLETE_TYPE_NAME + "[[" + serializedType + "]]";
			}
			if (itemType.IsArray)
			{
				Type elementType = itemType.GetElementType();
				string serializedType2 = TypeUtils.GetSerializedType(elementType);
				string[] array = TypeUtils.ParseTypeAndAssembly(serializedType2);
				if (array.Length == 2)
				{
					return string.Join(", ", new string[]
					{
						array[0] + "[]",
						array[1]
					});
				}
				return array[0] + "[]";
			}
			else
			{
				if (itemType.IsClass || itemType.IsEnum || itemType.Assembly.GetName().Name != "mscorlib")
				{
					string completeTypeName = TypeUtils.GetCompleteTypeName(itemType);
					string name = itemType.Assembly.GetName().Name;
					return string.Join(", ", new string[]
					{
						completeTypeName,
						name
					});
				}
				return TypeUtils.GetCompleteTypeName(itemType);
			}
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x000B0EFC File Offset: 0x000AF0FC
		public static string GetCompleteTypeName(Type itemType)
		{
			string text;
			if (itemType.IsEnum)
			{
				text = itemType.FullName;
			}
			else
			{
				text = itemType.Name;
				if (itemType.DeclaringType != null)
				{
					string name = itemType.DeclaringType.Name;
					text = string.Join("+", new string[]
					{
						name,
						text
					});
				}
				string @namespace = itemType.Namespace;
				if (@namespace != null && @namespace != string.Empty)
				{
					text = string.Join(".", new string[]
					{
						@namespace,
						text
					});
				}
			}
			return text;
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x000B0F90 File Offset: 0x000AF190
		public static string GetRepresentativeType(Type itemType)
		{
			string result = string.Empty;
			if (itemType.IsArray)
			{
				result = "Array";
			}
			else if (itemType.IsEnum)
			{
				result = "Enum";
			}
			else if (itemType.IsClass && itemType.FullName.StartsWith("System.Collections.Generic.List"))
			{
				result = "List";
			}
			else if (itemType.IsClass && (itemType == typeof(UnityEngine.Object) || itemType.IsSubclassOf(typeof(UnityEngine.Object))))
			{
				result = "UnityObjectReference";
			}
			else if (itemType.IsClass && TypeUtils.FindTypeRWInPropperAssembly(itemType))
			{
				result = TypeUtils.TypeNameToFactoryTypeName(itemType.Name);
			}
			else if (itemType.IsClass && !itemType.IsGenericType)
			{
				result = "Class";
			}
			else
			{
				if (!TypeUtils.FindTypeRWInPropperAssembly(itemType))
				{
					throw new SerializationTypeNotSupportedException(itemType, string.Empty);
				}
				result = TypeUtils.TypeNameToFactoryTypeName(itemType.Name);
			}
			return result;
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x000B10A8 File Offset: 0x000AF2A8
		public static string[] ParseTypeAndAssembly(string typeName)
		{
			int num = typeName.LastIndexOf(", ");
			if (num == -1)
			{
				return new string[]
				{
					typeName
				};
			}
			string text = typeName.Substring(0, num);
			string text2 = typeName.Substring(num + 2);
			if (text2.Contains("]"))
			{
				return new string[]
				{
					typeName
				};
			}
			return new string[]
			{
				text,
				text2
			};
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x000B1110 File Offset: 0x000AF310
		public static string TypeNameToFactoryTypeName(string typeName)
		{
			return char.ToUpper(typeName[0]) + typeName.Substring(1);
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x000B1130 File Offset: 0x000AF330
		public static bool FindTypeRWInPropperAssembly(Type itemType)
		{
			string newValue = TypeUtils.TypeNameToFactoryTypeName(itemType.Name);
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (executingAssembly.GetName().Name.EndsWith("-Editor"))
			{
				string name = TypeUtils.WRITER_TMPL.Replace("{{TYPE_NAME}}", newValue);
				if (executingAssembly.GetType(name) == null)
				{
					return false;
				}
			}
			else
			{
				string name2 = TypeUtils.READER_TMPL.Replace("{{TYPE_NAME}}", newValue);
				if (executingAssembly.GetType(name2) == null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x000B11B0 File Offset: 0x000AF3B0
		public static bool CompareToNull(object instance, bool exceptOnMissing = false)
		{
			if (instance is UnityEngine.Object)
			{
				try
				{
					string name = (instance as UnityEngine.Object).name;
				}
				catch (Exception ex)
				{
					if (ex is UnassignedReferenceException || ex is NullReferenceException)
					{
						return true;
					}
					if (ex is MissingReferenceException && exceptOnMissing)
					{
						throw new SerializationMissingReferenceException(string.Empty);
					}
				}
				return false;
			}
			return object.Equals(instance, null);
		}

		// Token: 0x04001B67 RID: 7015
		public static string LIST_COMPLETE_TYPE_NAME = "System.Collections.Generic.List`1";

		// Token: 0x04001B68 RID: 7016
		private static string WRITER_TMPL = "SocialPoint.AssetSerializer.Serializers.{{TYPE_NAME}}PropertyWriter";

		// Token: 0x04001B69 RID: 7017
		private static string READER_TMPL = "SocialPoint.AssetSerializer.Serializers.{{TYPE_NAME}}PropertyReader";
	}
}
