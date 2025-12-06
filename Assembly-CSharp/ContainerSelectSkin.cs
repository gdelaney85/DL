using System;
using UnityEngine;

// Token: 0x02000CE0 RID: 3296
public class ContainerSelectSkin : MonoBehaviour
{
	// Token: 0x140000A1 RID: 161
	// (add) Token: 0x06006137 RID: 24887 RVA: 0x001C3CE8 File Offset: 0x001C1EE8
	// (remove) Token: 0x06006138 RID: 24888 RVA: 0x001C3D04 File Offset: 0x001C1F04
	public event EventHandler<OnChangeSkin> EventChangeSkin;

	// Token: 0x17000B38 RID: 2872
	// (get) Token: 0x0600613A RID: 24890 RVA: 0x001C3D2C File Offset: 0x001C1F2C
	// (set) Token: 0x06006139 RID: 24889 RVA: 0x001C3D20 File Offset: 0x001C1F20
	public int SkinId { get; set; }

	// Token: 0x17000B39 RID: 2873
	// (get) Token: 0x0600613C RID: 24892 RVA: 0x001C3D40 File Offset: 0x001C1F40
	// (set) Token: 0x0600613B RID: 24891 RVA: 0x001C3D34 File Offset: 0x001C1F34
	public int IdDragon { get; set; }

	// Token: 0x17000B3A RID: 2874
	// (get) Token: 0x0600613E RID: 24894 RVA: 0x001C3D54 File Offset: 0x001C1F54
	// (set) Token: 0x0600613D RID: 24893 RVA: 0x001C3D48 File Offset: 0x001C1F48
	public string NameDragon { get; set; }

	// Token: 0x0600613F RID: 24895 RVA: 0x001C3D5C File Offset: 0x001C1F5C
	private void Start()
	{
		GameObject dragon = UnityEngine.Object.Instantiate(ResourcesEx.Load(this.NameDragon)) as GameObject;
		this._dragon = dragon;
		this._dragon.transform.localScale = Vector3.one * 0.39f;
		this._dragon.transform.localRotation = this.containerDragon.transform.rotation;
		SkinEffect component = this._dragon.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.ApplySkin(this.IdDragon, this.SkinId, 1);
			if (!component.IsAssetLoaded)
			{
				this.loadingSprite.SetActive(true);
				component.AssetLoadedEvent += this.SkinLoaded;
			}
		}
		this._idDragon = this.IdDragon;
		this._idDragonSkin = this.SkinId;
		this._dragon.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		this.tooltipGameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel6"));
		this.nameSkin.SetKey(GameData.Instance.GetDragonSkinsByDragonId(this.IdDragon)[this.SkinId].Name, false);
		if (this.SkinId == UserState.Instance.GetDragonOwnedById(this.IdDragon).SelectedSkin)
		{
			this.highlighted.SetActive(true);
			this.backGroundContainerGold.SetActive(true);
		}
		if (!UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(this.IdDragon), this.SkinId))
		{
			this.WidgetLabel.SetActive(true);
			this.Button.SetActive(false);
		}
		this.buttonLabel.SetKey("Use", false);
		this.gotoshopLabel.SetKey("UnlockFirstInShop", false);
	}

	// Token: 0x06006140 RID: 24896 RVA: 0x001C3F28 File Offset: 0x001C2128
	private void SkinLoaded()
	{
		this.loadingSprite.SetActive(false);
	}

	// Token: 0x06006141 RID: 24897 RVA: 0x001C3F38 File Offset: 0x001C2138
	public void ChangeSkin()
	{
		if (UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(this.IdDragon), this.SkinId))
		{
			this.EventChangeSkin(this, new OnChangeSkin(this));
		}
	}

	// Token: 0x06006142 RID: 24898 RVA: 0x001C3F7C File Offset: 0x001C217C
	private void Update()
	{
		if (this.highlighted.activeSelf)
		{
			this._deltaTime += Time.deltaTime;
			if (this._deltaTime > this._maxTime)
			{
				this._deltaTime = 0f;
				this._isInverse = !this._isInverse;
			}
			if (this._isInverse)
			{
				this.highlighted.GetComponent<UISprite>().alpha = Mathf.Lerp(1f, 0f, this._deltaTime / this._maxTime);
			}
			else
			{
				this.highlighted.GetComponent<UISprite>().alpha = Mathf.Lerp(0f, 1f, this._deltaTime / this._maxTime);
			}
		}
	}

	// Token: 0x06006143 RID: 24899 RVA: 0x001C4040 File Offset: 0x001C2240
	private void LateUpdate()
	{
		if (this._dragon)
		{
			Vector3 position = this.containerDragon.transform.position;
			this._dragon.transform.position = position;
		}
	}

	// Token: 0x06006144 RID: 24900 RVA: 0x001C4080 File Offset: 0x001C2280
	private void OnDestroy()
	{
		if (this._dragon)
		{
			UnityEngine.Object.Destroy(this._dragon);
		}
	}

	// Token: 0x040052DA RID: 21210
	public Transform containerDragon;

	// Token: 0x040052DB RID: 21211
	public GameObject highlighted;

	// Token: 0x040052DC RID: 21212
	public GameObject backGroundContainerGold;

	// Token: 0x040052DD RID: 21213
	public GameObject Button;

	// Token: 0x040052DE RID: 21214
	public GameObject WidgetLabel;

	// Token: 0x040052DF RID: 21215
	public UILabel nameSkin;

	// Token: 0x040052E0 RID: 21216
	public UILabel buttonLabel;

	// Token: 0x040052E1 RID: 21217
	public UILabel gotoshopLabel;

	// Token: 0x040052E2 RID: 21218
	public GameObject tooltipGameObject;

	// Token: 0x040052E3 RID: 21219
	public GameObject loadingSprite;

	// Token: 0x040052E4 RID: 21220
	private GameObject _dragon;

	// Token: 0x040052E5 RID: 21221
	private float _deltaTime;

	// Token: 0x040052E6 RID: 21222
	private bool _isInverse;

	// Token: 0x040052E7 RID: 21223
	private float _maxTime = 0.5f;

	// Token: 0x040052E8 RID: 21224
	[HideInInspector]
	public int _idDragon;

	// Token: 0x040052E9 RID: 21225
	[HideInInspector]
	public int _idDragonSkin;
}
