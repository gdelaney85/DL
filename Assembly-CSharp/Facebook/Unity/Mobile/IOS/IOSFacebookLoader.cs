using System;

namespace Facebook.Unity.Mobile.IOS
{
	// Token: 0x02000099 RID: 153
	internal class IOSFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001F084 File Offset: 0x0001D284
		protected override FacebookGameObject FBGameObject
		{
			get
			{
				IOSFacebookGameObject component = ComponentFactory.GetComponent<IOSFacebookGameObject>(ComponentFactory.IfNotExist.AddNew);
				if (component.Facebook == null)
				{
					component.Facebook = new IOSFacebook();
				}
				return component;
			}
		}
	}
}
