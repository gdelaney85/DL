using System;

namespace Facebook.Unity.Mobile.Android
{
	// Token: 0x0200008E RID: 142
	internal class AndroidFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001E988 File Offset: 0x0001CB88
		protected override FacebookGameObject FBGameObject
		{
			get
			{
				AndroidFacebookGameObject component = ComponentFactory.GetComponent<AndroidFacebookGameObject>(ComponentFactory.IfNotExist.AddNew);
				if (component.Facebook == null)
				{
					component.Facebook = new AndroidFacebook();
				}
				return component;
			}
		}
	}
}
