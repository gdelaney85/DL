using System;
using System.Reflection;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000458 RID: 1112
	public class ClassPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024AC RID: 9388 RVA: 0x000AF2C0 File Offset: 0x000AD4C0
		public ClassPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000AF2CC File Offset: 0x000AD4CC
		public override object ReadValueObject()
		{
			JsonData jsonData = this.value["fields"];
			object obj;
			if (jsonData == null || this.propType == null)
			{
				obj = null;
			}
			else
			{
				obj = Activator.CreateInstance(this.propType);
				for (int i = 0; i < jsonData.Count; i++)
				{
					JsonData jsonData2 = jsonData[i];
					string propType = (string)jsonData2["type"];
					AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(propType, jsonData2);
					if (propertyReader != null)
					{
						string name = (string)jsonData2["name"];
						object obj2 = propertyReader.ReadValueObject();
						FieldInfo field = this.propType.GetField(name);
						if (propertyReader is UnityObjectReferencePropertyReader && obj2 != null)
						{
							BuildUnityObjectAnnotatorSingleton.AddLinkAction(new LinkActionArguments
							{
								actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_FIELD,
								instanceObject = obj,
								fieldInfo = field,
								refObjectId = (int)obj2
							});
							field.SetValue(obj, null);
						}
						else
						{
							field.SetValue(obj, obj2);
						}
					}
				}
			}
			return obj;
		}
	}
}
