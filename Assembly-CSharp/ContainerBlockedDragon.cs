using System;
using UnityEngine;

// Token: 0x02000C23 RID: 3107
public class ContainerBlockedDragon : MonoBehaviour
{
	// Token: 0x17000B19 RID: 2841
	// (get) Token: 0x06005CF0 RID: 23792 RVA: 0x001A8E48 File Offset: 0x001A7048
	// (set) Token: 0x06005CF1 RID: 23793 RVA: 0x001A8E50 File Offset: 0x001A7050
	public int IDDragonUnlocked
	{
		get
		{
			return this._idDragon;
		}
		set
		{
			this._idDragon = value;
		}
	}

	// Token: 0x17000B1A RID: 2842
	// (get) Token: 0x06005CF2 RID: 23794 RVA: 0x001A8E5C File Offset: 0x001A705C
	// (set) Token: 0x06005CF3 RID: 23795 RVA: 0x001A8E64 File Offset: 0x001A7064
	public Quaternion Rotation
	{
		get
		{
			return this._rotation;
		}
		set
		{
			this._rotation = value;
		}
	}

	// Token: 0x06005CF4 RID: 23796 RVA: 0x001A8E70 File Offset: 0x001A7070
	private void Start()
	{
		DragonData dragonById = GameData.Instance.GetDragonById(this._idDragon);
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(dragonById.PrefabGUIName)) as GameObject;
		GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CageDragon", ResourcesFolderPathHelper.GAME_MODES))) as GameObject;
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject2.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("UI"));
		gameObject.transform.parent = base.transform.GetChild(0);
		gameObject2.transform.parent = base.transform.GetChild(0);
		gameObject.transform.localScale = Vector3.one * 20f;
		gameObject2.transform.localScale = Vector3.one * 15f + Vector3.up * 5f;
		gameObject.transform.localPosition = new Vector3(0f, 9.75f, -4.9f);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = this._rotation;
		gameObject2.transform.localRotation = this._rotation;
	}

	// Token: 0x04004DC0 RID: 19904
	private int _idDragon;

	// Token: 0x04004DC1 RID: 19905
	private Quaternion _rotation;
}
