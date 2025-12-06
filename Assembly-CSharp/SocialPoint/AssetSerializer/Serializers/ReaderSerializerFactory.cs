using System;
using System.Collections.Generic;
using SocialPoint.AssetSerializer.Utils;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000464 RID: 1124
	public class ReaderSerializerFactory
	{
		// Token: 0x060024C4 RID: 9412 RVA: 0x000AF7DC File Offset: 0x000AD9DC
		private ReaderSerializerFactory()
		{
			this._propertyReaderTypes = new Dictionary<string, Type>();
			this.RegisterReaderType("String", typeof(StringPropertyReader));
			this.RegisterReaderType("Boolean", typeof(BooleanPropertyReader));
			this.RegisterReaderType("Enum", typeof(EnumPropertyReader));
			this.RegisterReaderType("Int32", typeof(Int32PropertyReader));
			this.RegisterReaderType("Single", typeof(SinglePropertyReader));
			this.RegisterReaderType("Int64", typeof(Int64PropertyReader));
			this.RegisterReaderType("UInt64", typeof(UInt64PropertyReader));
			this.RegisterReaderType("Double", typeof(DoublePropertyReader));
			this.RegisterReaderType("Decimal", typeof(DecimalPropertyReader));
			this.RegisterReaderType("SerializableDecimal", typeof(SerializableDecimalPropertyReader));
			this.RegisterReaderType("Vector2", typeof(Vector2PropertyReader));
			this.RegisterReaderType("Vector3", typeof(Vector3PropertyReader));
			this.RegisterReaderType("Vector4", typeof(Vector4PropertyReader));
			this.RegisterReaderType("Quaternion", typeof(QuaternionPropertyReader));
			this.RegisterReaderType("Matrix4x4", typeof(Matrix4x4PropertyReader));
			this.RegisterReaderType("Color", typeof(ColorPropertyReader));
			this.RegisterReaderType("Color32", typeof(Color32PropertyReader));
			this.RegisterReaderType("LayerMask", typeof(LayerMaskPropertyReader));
			this.RegisterReaderType("UnityObjectReference", typeof(UnityObjectReferencePropertyReader));
			this.RegisterReaderType("List", typeof(ListPropertyReader));
			this.RegisterReaderType("Array", typeof(ArrayPropertyReader));
			this.RegisterReaderType("Class", typeof(ClassPropertyReader));
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x000AF9C8 File Offset: 0x000ADBC8
		public static ReaderSerializerFactory Instance
		{
			get
			{
				if (ReaderSerializerFactory._instance == null)
				{
					ReaderSerializerFactory._instance = new ReaderSerializerFactory();
				}
				return ReaderSerializerFactory._instance;
			}
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000AF9E4 File Offset: 0x000ADBE4
		public void RegisterReaderType(string key, Type value)
		{
			this._propertyReaderTypes.Add(key, value);
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x000AF9F4 File Offset: 0x000ADBF4
		private Type GetReaderType(string key)
		{
			if (this._propertyReaderTypes.ContainsKey(key))
			{
				return this._propertyReaderTypes[key];
			}
			DebugUtils.Log("ReaderSerializerFactory : not registered reader for " + key);
			return null;
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000AFA28 File Offset: 0x000ADC28
		private static Type GetPropertyReaderType(string typeName)
		{
			return ReaderSerializerFactory.Instance.GetReaderType(typeName);
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000AFA38 File Offset: 0x000ADC38
		private static AbstractPropertyReader GetPropertyReaderInstance(string typeName, object[] parameters)
		{
			Type propertyReaderType = ReaderSerializerFactory.GetPropertyReaderType(typeName);
			if (propertyReaderType != null)
			{
				return (AbstractPropertyReader)Activator.CreateInstance(propertyReaderType, parameters);
			}
			return null;
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x000AFA60 File Offset: 0x000ADC60
		public static AbstractPropertyReader GetPropertyReader(string propType, JsonData propDef)
		{
			string typeName = TypeUtils.TypeNameToFactoryTypeName(propType);
			object[] parameters = new object[]
			{
				propDef
			};
			AbstractPropertyReader propertyReaderInstance = ReaderSerializerFactory.GetPropertyReaderInstance(typeName, parameters);
			if (propertyReaderInstance == null)
			{
				typeName = TypeUtils.TypeNameToFactoryTypeName("Class");
				propertyReaderInstance = ReaderSerializerFactory.GetPropertyReaderInstance(typeName, parameters);
			}
			return propertyReaderInstance;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000AFAA4 File Offset: 0x000ADCA4
		public static AbstractPropertyReader GetPropertyReader(Type propType, JsonData propDef)
		{
			string representativeType = TypeUtils.GetRepresentativeType(propType);
			object[] parameters = new object[]
			{
				propDef
			};
			return ReaderSerializerFactory.GetPropertyReaderInstance(representativeType, parameters);
		}

		// Token: 0x04001B58 RID: 7000
		private static ReaderSerializerFactory _instance;

		// Token: 0x04001B59 RID: 7001
		private Dictionary<string, Type> _propertyReaderTypes;
	}
}
