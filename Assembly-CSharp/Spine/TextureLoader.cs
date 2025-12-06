using System;

namespace Spine
{
	// Token: 0x020003EA RID: 1002
	public interface TextureLoader
	{
		// Token: 0x0600206B RID: 8299
		void Load(AtlasPage page, string path);

		// Token: 0x0600206C RID: 8300
		void Unload(object texture);
	}
}
