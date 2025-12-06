using System;

namespace Facebook.Unity.Canvas
{
	// Token: 0x02000071 RID: 113
	internal class CanvasFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001D004 File Offset: 0x0001B204
		protected override FacebookGameObject FBGameObject
		{
			get
			{
				CanvasFacebookGameObject component = ComponentFactory.GetComponent<CanvasFacebookGameObject>(ComponentFactory.IfNotExist.AddNew);
				if (component.Facebook == null)
				{
					component.Facebook = new CanvasFacebook();
				}
				return component;
			}
		}
	}
}
