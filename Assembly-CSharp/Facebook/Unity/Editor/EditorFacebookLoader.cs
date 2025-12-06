using System;

namespace Facebook.Unity.Editor
{
	// Token: 0x020000A1 RID: 161
	internal class EditorFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001F8EC File Offset: 0x0001DAEC
		protected override FacebookGameObject FBGameObject
		{
			get
			{
				EditorFacebookGameObject component = ComponentFactory.GetComponent<EditorFacebookGameObject>(ComponentFactory.IfNotExist.AddNew);
				component.Facebook = new EditorFacebook();
				return component;
			}
		}
	}
}
