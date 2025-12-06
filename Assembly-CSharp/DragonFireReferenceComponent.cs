using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D4F RID: 3407
public class DragonFireReferenceComponent : PrefabReferenceComponent
{
	// Token: 0x06006538 RID: 25912 RVA: 0x001DB4B8 File Offset: 0x001D96B8
	protected override void PreparePrefab()
	{
		if (base.IsDefaultPrefabLoaded)
		{
			DragonPrefabReferenceHelper.PrepareDefaultDragon(this._prefabClone);
		}
		else if (this._prefabClone != null && this.SpriteSheetGameObjects != null)
		{
			for (int i = 0; i < this.SpriteSheetGameObjects.Count; i++)
			{
				Transform transform = this._prefabClone.transform.Find(this.SpriteSheetGameObjects[i].spriteSheetName);
				if (transform != null)
				{
					transform.gameObject.AddComponent<SpriteSheetAnimation>();
					Renderer component = transform.gameObject.GetComponent<Renderer>();
					if (component != null)
					{
						component.material = (Material)Resources.Load(this.SpriteSheetGameObjects[i].nameMaterial);
					}
				}
			}
		}
	}

	// Token: 0x040056D1 RID: 22225
	public List<DragonFireReferenceComponent.MaterialSpriteSheet> SpriteSheetGameObjects;

	// Token: 0x02000D50 RID: 3408
	[Serializable]
	public class MaterialSpriteSheet
	{
		// Token: 0x040056D2 RID: 22226
		public string spriteSheetName;

		// Token: 0x040056D3 RID: 22227
		public string nameMaterial;
	}
}
