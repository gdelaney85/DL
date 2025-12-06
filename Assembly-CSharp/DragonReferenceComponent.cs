using System;

// Token: 0x02000D53 RID: 3411
public class DragonReferenceComponent : PrefabReferenceComponent
{
	// Token: 0x06006542 RID: 25922 RVA: 0x001DB6D8 File Offset: 0x001D98D8
	protected override void PreparePrefab()
	{
		if (base.IsDefaultPrefabLoaded)
		{
			DragonPrefabReferenceHelper.PrepareDefaultDragon(this._prefabClone);
		}
	}
}
