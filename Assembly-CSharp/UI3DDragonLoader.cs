using System;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000AD3 RID: 2771
public class UI3DDragonLoader : MonoBehaviour
{
	// Token: 0x060051D6 RID: 20950 RVA: 0x0017935C File Offset: 0x0017755C
	public void ReloadDragon(int id, int skinId, string layer, float scale, float yRot, bool canOverride)
	{
		int num = 0;
		int idSkin = 0;
		if (!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref num) || !canOverride)
		{
			num = id;
			idSkin = skinId;
		}
		DragonData dragonById = GameData.Instance.GetDragonById(num);
		this._idDragon = num;
		this._idSkin = idSkin;
		foreach (object obj in this.ContainerDragon.transform)
		{
			Transform transform = (Transform)obj;
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		this.ContainerDragon.transform.localRotation = Quaternion.identity;
		this.InitLoading();
		if (dragonById == null)
		{
			Debug.LogError(id + "    is invalid!");
		}
		this._dragon3D = (UnityEngine.Object.Instantiate(ResourcesEx.Load(dragonById.PrefabGUIName)) as GameObject);
		this._dragon3D.transform.parent = this.ContainerDragon.transform;
		this._dragon3D.transform.localPosition = Vector3.zero;
		this._dragon3D.transform.localScale = new Vector3(scale, scale, scale);
		this._dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * yRot);
		this._dragon3D.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer(layer));
		this.SetupLoadingDragon();
		this.ShowSKin();
	}

	// Token: 0x060051D7 RID: 20951 RVA: 0x001794FC File Offset: 0x001776FC
	private void ShowSKin()
	{
		if (this._dragon3D != null)
		{
			SkinEffect component = this._dragon3D.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				component.ApplySkin(this._idDragon, this._idSkin, 5);
			}
		}
	}

	// Token: 0x060051D8 RID: 20952 RVA: 0x0017954C File Offset: 0x0017774C
	private void InitLoading()
	{
		this._isPrefabLoaded = false;
		this._isSkinLoaded = false;
		if (this.LoadingSprite != null)
		{
			this.LoadingSprite.SetActive(true);
		}
	}

	// Token: 0x060051D9 RID: 20953 RVA: 0x0017957C File Offset: 0x0017777C
	private void SetupLoadingDragon()
	{
		if (this._dragon3D != null)
		{
			PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(this._dragon3D.transform);
			if (componentInChildrenRecursive != null)
			{
				if (componentInChildrenRecursive.IsAssetLoaded)
				{
					this.PrefabLoaded();
				}
				else
				{
					componentInChildrenRecursive.AssetLoadedEvent += this.PrefabLoaded;
				}
			}
			SkinEffect component = this._dragon3D.GetComponent<SkinEffect>();
			if (component != null)
			{
				component.LoadDefaultShader = true;
				if (component.IsAssetLoaded)
				{
					this.SkinLoaded();
				}
				else
				{
					component.AssetLoadedEvent += this.SkinLoaded;
				}
			}
		}
	}

	// Token: 0x060051DA RID: 20954 RVA: 0x00179628 File Offset: 0x00177828
	private void PrefabLoaded()
	{
		this._isPrefabLoaded = true;
		Animator componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<Animator>(this._dragon3D.transform);
		if (componentInChildrenRecursive != null)
		{
			componentInChildrenRecursive.updateMode = AnimatorUpdateMode.UnscaledTime;
		}
		this.EvaluateLoading();
	}

	// Token: 0x060051DB RID: 20955 RVA: 0x00179668 File Offset: 0x00177868
	private void SkinLoaded()
	{
		this._isSkinLoaded = true;
		this.EvaluateLoading();
	}

	// Token: 0x060051DC RID: 20956 RVA: 0x00179678 File Offset: 0x00177878
	private void EvaluateLoading()
	{
		if (this._isPrefabLoaded && this._isSkinLoaded && this.LoadingSprite != null)
		{
			this.LoadingSprite.SetActive(false);
		}
	}

	// Token: 0x060051DD RID: 20957 RVA: 0x001796B0 File Offset: 0x001778B0
	public void PlayLevelUpAnimation()
	{
		Animator componentInChildren = this._dragon3D.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			MasterAudio.PlaySoundAndForget("ANDragonSelected", 1f, null, 0f, null);
			componentInChildren.SetTrigger("LevelUp");
		}
	}

	// Token: 0x04004268 RID: 17000
	public GameObject ContainerDragon;

	// Token: 0x04004269 RID: 17001
	public GameObject LoadingSprite;

	// Token: 0x0400426A RID: 17002
	private GameObject _dragon3D;

	// Token: 0x0400426B RID: 17003
	private bool _isPrefabLoaded;

	// Token: 0x0400426C RID: 17004
	private bool _isSkinLoaded;

	// Token: 0x0400426D RID: 17005
	private int _idDragon;

	// Token: 0x0400426E RID: 17006
	private int _idSkin;
}
