using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A0B RID: 2571
public class SkinEffect : AssetReferenceComponent
{
	// Token: 0x06004C7D RID: 19581 RVA: 0x001572C4 File Offset: 0x001554C4
	private void Awake()
	{
		PrefabReferenceComponent componentInChildren = base.GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += this.OnPrefabLoaded;
		}
	}

	// Token: 0x06004C7E RID: 19582 RVA: 0x001572F8 File Offset: 0x001554F8
	private void Start()
	{
		DragonCharacterController component = base.GetComponent<DragonCharacterController>();
		if (component == null || component.IsLocalPlayer)
		{
			if (UserState.Instance.IsDragonOwned(this.DragonID) && this.ForceSkinId == -1)
			{
				if (!this._skinApplied && this._skinMaterial == null)
				{
					this.ApplySkin(UserState.Instance.GetSkin(this.DragonID), 5);
				}
			}
			else if (!this._skinApplied)
			{
				this.ApplySkin(this.DragonID, Mathf.Max(0, this.ForceSkinId), 1);
			}
		}
		else if (component.DragonPhotonView != null)
		{
			int playerID = component.playerID;
			int dragonID = NetworkGameInfo.Instance.Dragons[playerID];
			int selectedSkin = NetworkGameInfo.Instance.Skins[playerID];
			PrefabReferenceComponent componentInChildren = base.GetComponentInChildren<PrefabReferenceComponent>();
			if (componentInChildren != null && componentInChildren.IsDefaultPrefabLoaded)
			{
				DragonPrefabReferenceHelper.SetupDefaultDragon(ref dragonID, ref selectedSkin);
			}
			if (!component.DragonPhotonView.isMine && !component.IsBot)
			{
				this.ApplySkin(dragonID, selectedSkin, 1);
			}
			else if (component.IsBot)
			{
				this.ApplySkin(dragonID, selectedSkin, 1);
			}
		}
	}

	// Token: 0x06004C7F RID: 19583 RVA: 0x00157448 File Offset: 0x00155648
	private void LoadRenderers()
	{
		List<Renderer> list = new List<Renderer>();
		Renderer[] componentsInChildren = base.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].GetComponent<SpriteSheetAnimation>() == null && componentsInChildren[i].GetComponent<ParticleSystem>() == null && !componentsInChildren[i].name.Contains("Shield"))
			{
				list.Add(componentsInChildren[i]);
			}
		}
		this._renderers = list.ToArray();
	}

	// Token: 0x06004C80 RID: 19584 RVA: 0x001574C8 File Offset: 0x001556C8
	public void ApplySkinUniqueID(int uniqueID, int priority = 1)
	{
		SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(uniqueID);
		this.ApplySkin(dragonSkinsByUniqueSkinId, priority);
	}

	// Token: 0x06004C81 RID: 19585 RVA: 0x001574EC File Offset: 0x001556EC
	public void ApplySkin(int dragonID, int selectedSkin, int priority = 1)
	{
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonID, selectedSkin);
		this.ApplySkin(dragonSkinByDragonIdAndSkinId, priority);
	}

	// Token: 0x06004C82 RID: 19586 RVA: 0x00157510 File Offset: 0x00155710
	private void ApplySkin(SkinsDragon skin, int priority)
	{
		if (skin != null)
		{
			this._skinMaterial = this.CreateMaterial(skin, priority);
			this.ApplySkinToRenderers();
			PowerUpsDragonController component = base.gameObject.GetComponent<PowerUpsDragonController>();
			if (component)
			{
				component.LoadMaterial();
			}
		}
	}

	// Token: 0x06004C83 RID: 19587 RVA: 0x00157554 File Offset: 0x00155754
	private Material CreateMaterial(SkinsDragon skin, int priority)
	{
		if (this._skinId.Equals(skin.SkinID))
		{
			return this._skinMaterial;
		}
		this._skinId = skin.SkinID;
		string name = (!this.LoadDefaultShader) ? skin.Shader : skin.SecondaryShader;
		Material material = new Material(Shader.Find(name));
		material.color = Color.black;
		UnityEngine.Object assetOrDownload = base.GetAssetOrDownload(skin.Texture, true, priority);
		if (assetOrDownload != null)
		{
			material.color = Color.white;
			if (!this.LoadDefaultShader)
			{
				material.SetTexture("_DF", assetOrDownload as Texture);
			}
			else
			{
				material.mainTexture = (assetOrDownload as Texture);
			}
			base.DispatchAssetLoaded();
		}
		if (!string.IsNullOrEmpty(skin.SecondaryTexture))
		{
			if (!this.LoadDefaultShader)
			{
				material.SetTexture("_NDIS", Resources.Load(skin.SecondaryTexture) as Texture);
			}
			else
			{
				material.SetTexture("_MatCap", Resources.Load(skin.SecondaryTexture) as Texture);
			}
		}
		if (!this.LoadDefaultShader)
		{
			material.SetFloat("_Overbright", skin.OverBright);
			material.SetFloat("_ReflectionAmount", skin.ReflectionAmount);
		}
		return material;
	}

	// Token: 0x06004C84 RID: 19588 RVA: 0x001576A0 File Offset: 0x001558A0
	public override void OnAssetLoaded(UnityEngine.Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null && this._skinMaterial != null)
		{
			if (!this.LoadDefaultShader)
			{
				this._skinMaterial.SetTexture("_DF", loadedAsset as Texture);
			}
			else
			{
				this._skinMaterial.mainTexture = (loadedAsset as Texture);
			}
			this._skinMaterial.color = Color.white;
		}
		this.ApplySkinToRenderers();
	}

	// Token: 0x06004C85 RID: 19589 RVA: 0x00157720 File Offset: 0x00155920
	private void ApplySkinToRenderers()
	{
		if (this._skinMaterial == null)
		{
			return;
		}
		if (this._renderers == null || this._renderers.Length.Equals(0) || (this._renderers.Length == 1 && this._renderers[0].material != null && this._renderers[0].material.name.Contains("Stencil")))
		{
			this.LoadRenderers();
		}
		for (int i = 0; i < this._renderers.Length; i++)
		{
			if (this._renderers[i] != null && (!this._renderers[i].material || !this._renderers[i].material.name.Contains("Stencil")))
			{
				this._renderers[i].material = this._skinMaterial;
			}
		}
		this._skinApplied = true;
		if (!this.LoadDefaultShader && !this._destroyEyes)
		{
			this._destroyEyes = true;
			CreatureBlink component = base.GetComponent<CreatureBlink>();
			if (component)
			{
				component.DestroyEyes();
			}
		}
	}

	// Token: 0x06004C86 RID: 19590 RVA: 0x00157860 File Offset: 0x00155A60
	private void OnPrefabLoaded()
	{
		this.ApplySkinToRenderers();
	}

	// Token: 0x04003BEC RID: 15340
	public int ForceSkinId = -1;

	// Token: 0x04003BED RID: 15341
	private Renderer[] _renderers;

	// Token: 0x04003BEE RID: 15342
	public int DragonID;

	// Token: 0x04003BEF RID: 15343
	private bool _skinApplied;

	// Token: 0x04003BF0 RID: 15344
	private Material _skinMaterial;

	// Token: 0x04003BF1 RID: 15345
	private int _skinId = -1;

	// Token: 0x04003BF2 RID: 15346
	public bool LoadDefaultShader;

	// Token: 0x04003BF3 RID: 15347
	private bool _destroyEyes;
}
