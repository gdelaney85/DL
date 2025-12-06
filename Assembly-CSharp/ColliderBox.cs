using System;
using UnityEngine;

// Token: 0x02000B7A RID: 2938
public class ColliderBox : MonoBehaviour
{
	// Token: 0x060058B8 RID: 22712 RVA: 0x00192B10 File Offset: 0x00190D10
	private void OnTriggerStay(Collider collider)
	{
		if (this._firstEnter && collider.CompareTag("Player"))
		{
			DragonData dragonById = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID);
			if (dragonById.Id == 1 && this.CanDestroyBox(collider))
			{
				Box[] componentsInChildren = base.transform.parent.GetComponentsInChildren<Box>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i].IdBox != Box.TypeBox.Blocked)
					{
						this._firstEnter = false;
						componentsInChildren[i].OnHitPlayer(false);
						break;
					}
				}
			}
		}
	}

	// Token: 0x060058B9 RID: 22713 RVA: 0x00192BAC File Offset: 0x00190DAC
	private bool CanDestroyBox(Collider collider)
	{
		return base.transform.parent != null && collider.GetComponent<SpecialPropertiesDragonEarth>() && collider.GetComponent<SpecialPropertiesDragonEarth>().CanDestroyObject();
	}

	// Token: 0x040049F1 RID: 18929
	private const int DRAGON_EARTH = 1;

	// Token: 0x040049F2 RID: 18930
	private bool _firstEnter = true;
}
