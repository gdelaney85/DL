using System;
using System.Collections.Generic;
using System.Reflection;
using SocialPoint.AssetSerializer.Helpers;
using SocialPoint.AssetSerializer.Utils.JsonSerialization;

namespace SocialPoint.AssetSerializer.Serializers
{
	// Token: 0x02000456 RID: 1110
	public class ArrayPropertyReader : AbstractPropertyReader
	{
		// Token: 0x060024A8 RID: 9384 RVA: 0x000AF120 File Offset: 0x000AD320
		public ArrayPropertyReader(JsonData propDef) : base(propDef)
		{
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000AF12C File Offset: 0x000AD32C
		public override object ReadValueObject()
		{
			Type elementType = this.propType.GetElementType();
			Type typeFromHandle = typeof(List<>);
			Type type = typeFromHandle.MakeGenericType(new Type[]
			{
				elementType
			});
			object obj = Activator.CreateInstance(type);
			MethodInfo method = type.GetMethod("Add");
			MethodInfo method2 = type.GetMethod("ToArray");
			JsonData value = this.value;
			List<LinkActionArguments> list = new List<LinkActionArguments>();
			for (int i = 0; i < value.Count; i++)
			{
				AbstractPropertyReader propertyReader = ReaderSerializerFactory.GetPropertyReader(elementType, value[i]);
				object obj2 = propertyReader.ReadValueObject();
				if (propertyReader is UnityObjectReferencePropertyReader && obj2 != null)
				{
					list.Add(new LinkActionArguments
					{
						actionType = LinkActionArguments.LinkActionType.LINK_OBJECT_TO_ARRAY,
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
			object obj3 = method2.Invoke(obj, null);
			foreach (LinkActionArguments linkActionArguments in list)
			{
				linkActionArguments.instanceObject = obj3;
				BuildUnityObjectAnnotatorSingleton.AddLinkAction(linkActionArguments);
			}
			return obj3;
		}
	}
}
