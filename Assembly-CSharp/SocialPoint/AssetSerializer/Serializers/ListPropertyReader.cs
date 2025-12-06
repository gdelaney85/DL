using System;
using System.Reflection;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000461 RID: 1121
	public class ListPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024BE RID: 9406 RVA: 0x000AF600 File Offset: 0x000AD800
		public ListPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x000AF60C File Offset: 0x000AD80C
		public override object ReadValueObject()
		{
			Type propType = this.propType.GetGenericArguments()[0];
			object obj = Activator.CreateInstance(this.propType);
			MethodInfo method = this.propType.GetMethod("Add");
			JsonData value = this.value;
			for (int i = 0; i < value.Count; i++)
			{
				AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(propType, value[i]);
				object obj2 = propertyReader.ReadValueObject();
				if (propertyReader is UnityObjectReferencePropertyReader && obj2 != null)
				{
					BuildUnityObjectAnnotatorSingleton.AddLinkAction(new LinkActionArguments
					{
						actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_LIST,
						instanceObject = obj,
						containerPosition = i,
						refObjectId = (int)obj2
					});
					method.Invoke(obj, new object[1]);
				}
				else
				{
					method.Invoke(obj, new object[]
					{
						obj2
					});
				}
			}
			return obj;
		}
	}
}
