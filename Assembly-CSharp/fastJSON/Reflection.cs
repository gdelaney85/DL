using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;
using System.Reflection.Emit;

namespace fastJSON
{
	// Token: 0x020004A0 RID: 1184
	internal sealed class Reflection
	{
		// Token: 0x060026B8 RID: 9912 RVA: 0x000B7C6C File Offset: 0x000B5E6C
		private Reflection()
		{
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x000B7CF0 File Offset: 0x000B5EF0
		public static Reflection Instance
		{
			get
			{
				return Reflection.instance;
			}
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x000B7CF8 File Offset: 0x000B5EF8
		internal object CreateCustom(string v, Type type)
		{
			Deserialize deserialize;
			this._customDeserializer.TryGetValue(type, out deserialize);
			return deserialize(v);
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x000B7D1C File Offset: 0x000B5F1C
		internal void RegisterCustomType(Type type, Serialize serializer, Deserialize deserializer)
		{
			if (type != null && serializer != null && deserializer != null)
			{
				this._customSerializer.Add(type, serializer);
				this._customDeserializer.Add(type, deserializer);
				Reflection.Instance.ResetPropertyCache();
			}
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x000B7D60 File Offset: 0x000B5F60
		internal bool IsTypeRegistered(Type t)
		{
			Serialize serialize;
			return this._customSerializer.Count != 0 && this._customSerializer.TryGetValue(t, out serialize);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x000B7D90 File Offset: 0x000B5F90
		public Type GetGenericTypeDefinition(Type t)
		{
			Type type = null;
			if (this._genericTypeDef.TryGetValue(t, out type))
			{
				return type;
			}
			type = t.GetGenericTypeDefinition();
			this._genericTypeDef.Add(t, type);
			return type;
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x000B7DCC File Offset: 0x000B5FCC
		public Type[] GetGenericArguments(Type t)
		{
			Type[] array = null;
			if (this._genericTypes.TryGetValue(t, out array))
			{
				return array;
			}
			array = t.GetGenericArguments();
			this._genericTypes.Add(t, array);
			return array;
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x000B7E08 File Offset: 0x000B6008
		public Dictionary<string, myPropInfo> Getproperties(Type type, string typename, bool customType)
		{
			Dictionary<string, myPropInfo> dictionary = null;
			if (this._propertycache.TryGetValue(typename, out dictionary))
			{
				return dictionary;
			}
			dictionary = new Dictionary<string, myPropInfo>();
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.GetIndexParameters().Length <= 0)
				{
					myPropInfo value = this.CreateMyProp(propertyInfo.PropertyType, propertyInfo.Name, customType);
					value.setter = Reflection.CreateSetMethod(type, propertyInfo);
					if (value.setter != null)
					{
						value.CanWrite = true;
					}
					value.getter = Reflection.CreateGetMethod(type, propertyInfo);
					dictionary.Add(propertyInfo.Name.ToLower(), value);
				}
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				myPropInfo value2 = this.CreateMyProp(fieldInfo.FieldType, fieldInfo.Name, customType);
				if (!fieldInfo.IsLiteral)
				{
					value2.setter = Reflection.CreateSetField(type, fieldInfo);
					if (value2.setter != null)
					{
						value2.CanWrite = true;
					}
					value2.getter = Reflection.CreateGetField(type, fieldInfo);
					dictionary.Add(fieldInfo.Name.ToLower(), value2);
				}
			}
			this._propertycache.Add(typename, dictionary);
			return dictionary;
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x000B7F6C File Offset: 0x000B616C
		private myPropInfo CreateMyProp(Type t, string name, bool customType)
		{
			myPropInfo result = default(myPropInfo);
			myPropInfoType type = myPropInfoType.Unknown;
			if (t == typeof(int) || t == typeof(int?))
			{
				type = myPropInfoType.Int;
			}
			else if (t == typeof(long) || t == typeof(long?))
			{
				type = myPropInfoType.Long;
			}
			else if (t == typeof(string))
			{
				type = myPropInfoType.String;
			}
			else if (t == typeof(bool) || t == typeof(bool?))
			{
				type = myPropInfoType.Bool;
			}
			else if (t == typeof(DateTime) || t == typeof(DateTime?))
			{
				type = myPropInfoType.DateTime;
			}
			else if (t.IsEnum)
			{
				type = myPropInfoType.Enum;
			}
			else if (t == typeof(Guid) || t == typeof(Guid?))
			{
				type = myPropInfoType.Guid;
			}
			else if (t == typeof(StringDictionary))
			{
				type = myPropInfoType.StringDictionary;
			}
			else if (t == typeof(NameValueCollection))
			{
				type = myPropInfoType.NameValue;
			}
			else if (t.IsArray)
			{
				result.bt = t.GetElementType();
				if (t == typeof(byte[]))
				{
					type = myPropInfoType.ByteArray;
				}
				else
				{
					type = myPropInfoType.Array;
				}
			}
			else if (t.Name.Contains("Dictionary"))
			{
				result.GenericTypes = Reflection.Instance.GetGenericArguments(t);
				if (result.GenericTypes.Length > 0 && result.GenericTypes[0] == typeof(string))
				{
					type = myPropInfoType.StringKeyDictionary;
				}
				else
				{
					type = myPropInfoType.Dictionary;
				}
			}
			else if (customType)
			{
				type = myPropInfoType.Custom;
			}
			if (t.IsValueType && !t.IsPrimitive && !t.IsEnum && t != typeof(decimal))
			{
				result.IsStruct = true;
			}
			result.IsClass = t.IsClass;
			result.IsValueType = t.IsValueType;
			if (t.IsGenericType)
			{
				result.IsGenericType = true;
				result.bt = t.GetGenericArguments()[0];
			}
			result.pt = t;
			result.Name = name;
			result.changeType = this.GetChangeType(t);
			result.Type = type;
			return result;
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x000B81DC File Offset: 0x000B63DC
		private Type GetChangeType(Type conversionType)
		{
			if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
			{
				return Reflection.Instance.GetGenericArguments(conversionType)[0];
			}
			return conversionType;
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x000B8220 File Offset: 0x000B6420
		internal string GetTypeAssemblyName(Type t)
		{
			string empty = string.Empty;
			if (this._tyname.TryGetValue(t, out empty))
			{
				return empty;
			}
			string assemblyQualifiedName = t.AssemblyQualifiedName;
			this._tyname.Add(t, assemblyQualifiedName);
			return assemblyQualifiedName;
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x000B8260 File Offset: 0x000B6460
		internal Type GetTypeFromCache(string typename)
		{
			Type result = null;
			if (this._typecache.TryGetValue(typename, out result))
			{
				return result;
			}
			Type type = Type.GetType(typename);
			this._typecache.Add(typename, type);
			return type;
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x000B829C File Offset: 0x000B649C
		internal object FastCreateInstance(Type objtype)
		{
			object result;
			try
			{
				Reflection.CreateObject createObject = null;
				if (this._constrcache.TryGetValue(objtype, out createObject))
				{
					result = createObject();
				}
				else
				{
					if (objtype.IsClass)
					{
						DynamicMethod dynamicMethod = new DynamicMethod("_", objtype, null);
						ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
						ilgenerator.Emit(OpCodes.Newobj, objtype.GetConstructor(Type.EmptyTypes));
						ilgenerator.Emit(OpCodes.Ret);
						createObject = (Reflection.CreateObject)dynamicMethod.CreateDelegate(typeof(Reflection.CreateObject));
						this._constrcache.Add(objtype, createObject);
					}
					else
					{
						DynamicMethod dynamicMethod2 = new DynamicMethod("_", typeof(object), null);
						ILGenerator ilgenerator2 = dynamicMethod2.GetILGenerator();
						LocalBuilder local = ilgenerator2.DeclareLocal(objtype);
						ilgenerator2.Emit(OpCodes.Ldloca_S, local);
						ilgenerator2.Emit(OpCodes.Initobj, objtype);
						ilgenerator2.Emit(OpCodes.Ldloc_0);
						ilgenerator2.Emit(OpCodes.Box, objtype);
						ilgenerator2.Emit(OpCodes.Ret);
						createObject = (Reflection.CreateObject)dynamicMethod2.CreateDelegate(typeof(Reflection.CreateObject));
						this._constrcache.Add(objtype, createObject);
					}
					result = createObject();
				}
			}
			catch (Exception innerException)
			{
				throw new Exception(string.Format("Failed to fast create instance for type '{0}' from assembly '{1}'", objtype.FullName, objtype.AssemblyQualifiedName), innerException);
			}
			return result;
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x000B8414 File Offset: 0x000B6614
		internal static Reflection.GenericSetter CreateSetField(Type type, FieldInfo fieldInfo)
		{
			Type[] array = new Type[2];
			array[0] = (array[1] = typeof(object));
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), array, type);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = ilgenerator.DeclareLocal(type);
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Unbox_Any, type);
				ilgenerator.Emit(OpCodes.Stloc_0);
				ilgenerator.Emit(OpCodes.Ldloca_S, local);
				ilgenerator.Emit(OpCodes.Ldarg_1);
				if (fieldInfo.FieldType.IsClass)
				{
					ilgenerator.Emit(OpCodes.Castclass, fieldInfo.FieldType);
				}
				else
				{
					ilgenerator.Emit(OpCodes.Unbox_Any, fieldInfo.FieldType);
				}
				ilgenerator.Emit(OpCodes.Stfld, fieldInfo);
				ilgenerator.Emit(OpCodes.Ldloc_0);
				ilgenerator.Emit(OpCodes.Box, type);
				ilgenerator.Emit(OpCodes.Ret);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Ldarg_1);
				if (fieldInfo.FieldType.IsValueType)
				{
					ilgenerator.Emit(OpCodes.Unbox_Any, fieldInfo.FieldType);
				}
				ilgenerator.Emit(OpCodes.Stfld, fieldInfo);
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Ret);
			}
			return (Reflection.GenericSetter)dynamicMethod.CreateDelegate(typeof(Reflection.GenericSetter));
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x000B8580 File Offset: 0x000B6780
		internal static Reflection.GenericSetter CreateSetMethod(Type type, PropertyInfo propertyInfo)
		{
			MethodInfo setMethod = propertyInfo.GetSetMethod();
			if (setMethod == null)
			{
				return null;
			}
			Type[] array = new Type[2];
			array[0] = (array[1] = typeof(object));
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), array);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = ilgenerator.DeclareLocal(type);
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Unbox_Any, type);
				ilgenerator.Emit(OpCodes.Stloc_0);
				ilgenerator.Emit(OpCodes.Ldloca_S, local);
				ilgenerator.Emit(OpCodes.Ldarg_1);
				if (propertyInfo.PropertyType.IsClass)
				{
					ilgenerator.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
				}
				else
				{
					ilgenerator.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
				}
				ilgenerator.EmitCall(OpCodes.Call, setMethod, null);
				ilgenerator.Emit(OpCodes.Ldloc_0);
				ilgenerator.Emit(OpCodes.Box, type);
			}
			else if (!setMethod.IsStatic)
			{
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
				ilgenerator.Emit(OpCodes.Ldarg_1);
				if (propertyInfo.PropertyType.IsClass)
				{
					ilgenerator.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
				}
				else
				{
					ilgenerator.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
				}
				ilgenerator.EmitCall(OpCodes.Callvirt, setMethod, null);
				ilgenerator.Emit(OpCodes.Ldarg_0);
			}
			else
			{
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Ldarg_1);
				if (propertyInfo.PropertyType.IsClass)
				{
					ilgenerator.Emit(OpCodes.Castclass, propertyInfo.PropertyType);
				}
				else
				{
					ilgenerator.Emit(OpCodes.Unbox_Any, propertyInfo.PropertyType);
				}
				ilgenerator.Emit(OpCodes.Call, setMethod);
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (Reflection.GenericSetter)dynamicMethod.CreateDelegate(typeof(Reflection.GenericSetter));
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x000B8784 File Offset: 0x000B6984
		internal static Reflection.GenericGetter CreateGetField(Type type, FieldInfo fieldInfo)
		{
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), new Type[]
			{
				typeof(object)
			}, type);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = ilgenerator.DeclareLocal(type);
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Unbox_Any, type);
				ilgenerator.Emit(OpCodes.Stloc_0);
				ilgenerator.Emit(OpCodes.Ldloca_S, local);
				ilgenerator.Emit(OpCodes.Ldfld, fieldInfo);
				if (fieldInfo.FieldType.IsValueType)
				{
					ilgenerator.Emit(OpCodes.Box, fieldInfo.FieldType);
				}
			}
			else
			{
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Ldfld, fieldInfo);
				if (fieldInfo.FieldType.IsValueType)
				{
					ilgenerator.Emit(OpCodes.Box, fieldInfo.FieldType);
				}
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (Reflection.GenericGetter)dynamicMethod.CreateDelegate(typeof(Reflection.GenericGetter));
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x000B888C File Offset: 0x000B6A8C
		internal static Reflection.GenericGetter CreateGetMethod(Type type, PropertyInfo propertyInfo)
		{
			MethodInfo getMethod = propertyInfo.GetGetMethod();
			if (getMethod == null)
			{
				return null;
			}
			DynamicMethod dynamicMethod = new DynamicMethod("_", typeof(object), new Type[]
			{
				typeof(object)
			}, type);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			if (!type.IsClass)
			{
				LocalBuilder local = ilgenerator.DeclareLocal(type);
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Unbox_Any, type);
				ilgenerator.Emit(OpCodes.Stloc_0);
				ilgenerator.Emit(OpCodes.Ldloca_S, local);
				ilgenerator.EmitCall(OpCodes.Call, getMethod, null);
				if (propertyInfo.PropertyType.IsValueType)
				{
					ilgenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
				}
			}
			else
			{
				if (!getMethod.IsStatic)
				{
					ilgenerator.Emit(OpCodes.Ldarg_0);
					ilgenerator.Emit(OpCodes.Castclass, propertyInfo.DeclaringType);
					ilgenerator.EmitCall(OpCodes.Callvirt, getMethod, null);
				}
				else
				{
					ilgenerator.Emit(OpCodes.Call, getMethod);
				}
				if (propertyInfo.PropertyType.IsValueType)
				{
					ilgenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
				}
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (Reflection.GenericGetter)dynamicMethod.CreateDelegate(typeof(Reflection.GenericGetter));
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x000B89D4 File Offset: 0x000B6BD4
		internal Getters[] GetGetters(Type type, bool ShowReadOnlyProperties, List<Type> IgnoreAttributes)
		{
			Getters[] array = null;
			if (this._getterscache.TryGetValue(type, out array))
			{
				return array;
			}
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			List<Getters> list = new List<Getters>();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.GetIndexParameters().Length <= 0)
				{
					if (propertyInfo.CanWrite || ShowReadOnlyProperties)
					{
						if (IgnoreAttributes != null)
						{
							bool flag = false;
							foreach (Type attributeType in IgnoreAttributes)
							{
								if (propertyInfo.IsDefined(attributeType, false))
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								goto IL_107;
							}
						}
						Reflection.GenericGetter genericGetter = Reflection.CreateGetMethod(type, propertyInfo);
						if (genericGetter != null)
						{
							list.Add(new Getters
							{
								Getter = genericGetter,
								Name = propertyInfo.Name,
								lcName = propertyInfo.Name.ToLower()
							});
						}
					}
				}
				IL_107:;
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			FieldInfo[] array3 = fields;
			int j = 0;
			while (j < array3.Length)
			{
				FieldInfo fieldInfo = array3[j];
				if (IgnoreAttributes == null)
				{
					goto IL_195;
				}
				bool flag2 = false;
				foreach (Type attributeType2 in IgnoreAttributes)
				{
					if (fieldInfo.IsDefined(attributeType2, false))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					goto IL_195;
				}
				IL_1EC:
				j++;
				continue;
				IL_195:
				if (fieldInfo.IsLiteral)
				{
					goto IL_1EC;
				}
				Reflection.GenericGetter genericGetter2 = Reflection.CreateGetField(type, fieldInfo);
				if (genericGetter2 != null)
				{
					list.Add(new Getters
					{
						Getter = genericGetter2,
						Name = fieldInfo.Name,
						lcName = fieldInfo.Name.ToLower()
					});
					goto IL_1EC;
				}
				goto IL_1EC;
			}
			array = list.ToArray();
			this._getterscache.Add(type, array);
			return array;
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x000B8C28 File Offset: 0x000B6E28
		internal void ResetPropertyCache()
		{
			this._propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x000B8C38 File Offset: 0x000B6E38
		internal void ClearReflectionCache()
		{
			this._tyname = new SafeDictionary<Type, string>();
			this._typecache = new SafeDictionary<string, Type>();
			this._constrcache = new SafeDictionary<Type, Reflection.CreateObject>();
			this._getterscache = new SafeDictionary<Type, Getters[]>();
			this._propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();
			this._genericTypes = new SafeDictionary<Type, Type[]>();
			this._genericTypeDef = new SafeDictionary<Type, Type>();
		}

		// Token: 0x04001C17 RID: 7191
		private static readonly Reflection instance = new Reflection();

		// Token: 0x04001C18 RID: 7192
		private SafeDictionary<Type, string> _tyname = new SafeDictionary<Type, string>();

		// Token: 0x04001C19 RID: 7193
		private SafeDictionary<string, Type> _typecache = new SafeDictionary<string, Type>();

		// Token: 0x04001C1A RID: 7194
		private SafeDictionary<Type, Reflection.CreateObject> _constrcache = new SafeDictionary<Type, Reflection.CreateObject>();

		// Token: 0x04001C1B RID: 7195
		private SafeDictionary<Type, Getters[]> _getterscache = new SafeDictionary<Type, Getters[]>();

		// Token: 0x04001C1C RID: 7196
		private SafeDictionary<string, Dictionary<string, myPropInfo>> _propertycache = new SafeDictionary<string, Dictionary<string, myPropInfo>>();

		// Token: 0x04001C1D RID: 7197
		private SafeDictionary<Type, Type[]> _genericTypes = new SafeDictionary<Type, Type[]>();

		// Token: 0x04001C1E RID: 7198
		private SafeDictionary<Type, Type> _genericTypeDef = new SafeDictionary<Type, Type>();

		// Token: 0x04001C1F RID: 7199
		internal SafeDictionary<Type, Serialize> _customSerializer = new SafeDictionary<Type, Serialize>();

		// Token: 0x04001C20 RID: 7200
		internal SafeDictionary<Type, Deserialize> _customDeserializer = new SafeDictionary<Type, Deserialize>();

		// Token: 0x02000E56 RID: 3670
		// (Invoke) Token: 0x06006F16 RID: 28438
		internal delegate object GenericSetter(object target, object value);

		// Token: 0x02000E57 RID: 3671
		// (Invoke) Token: 0x06006F1A RID: 28442
		internal delegate object GenericGetter(object obj);

		// Token: 0x02000E58 RID: 3672
		// (Invoke) Token: 0x06006F1E RID: 28446
		private delegate object CreateObject();
	}
}
