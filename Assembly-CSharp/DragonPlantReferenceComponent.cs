using System;

// Token: 0x02000D51 RID: 3409
public class DragonPlantReferenceComponent : PrefabReferenceComponent
{
	// Token: 0x0600653B RID: 25915 RVA: 0x001DB59C File Offset: 0x001D979C
	protected override void PreparePrefab()
	{
		if (base.IsDefaultPrefabLoaded)
		{
			DragonPrefabReferenceHelper.PrepareDefaultDragon(this._prefabClone);
		}
		else if (this._prefabClone != null)
		{
			this._prefabClone.AddComponent<ParticlesController>();
		}
	}
}
