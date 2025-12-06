using System;
using UnityEngine;

// Token: 0x02000AE3 RID: 2787
public class ContainerDropDown : MonoBehaviour
{
	// Token: 0x17000912 RID: 2322
	// (get) Token: 0x06005273 RID: 21107 RVA: 0x0017C134 File Offset: 0x0017A334
	// (set) Token: 0x06005274 RID: 21108 RVA: 0x0017C13C File Offset: 0x0017A33C
	public string Key { get; private set; }

	// Token: 0x17000913 RID: 2323
	// (get) Token: 0x06005275 RID: 21109 RVA: 0x0017C148 File Offset: 0x0017A348
	// (set) Token: 0x06005276 RID: 21110 RVA: 0x0017C150 File Offset: 0x0017A350
	public string Value { get; private set; }

	// Token: 0x06005277 RID: 21111 RVA: 0x0017C15C File Offset: 0x0017A35C
	public void Init(string key, string value, bool selected, DropDownScroll baseScroll)
	{
		this._baseScroll = baseScroll;
		this.Key = key;
		this.Value = value;
		if (this.label != null)
		{
			this.label.SetKey(value, false);
			this.label.bitmapFont = ServiceLocator.Instance.LocalizationManager.GetLanguageNameFont(key);
			this.label.SetLocalizedLabel(false);
		}
		this.highlightSprite.gameObject.SetActive(selected);
	}

	// Token: 0x06005278 RID: 21112 RVA: 0x0017C1D8 File Offset: 0x0017A3D8
	public void OnClick()
	{
		if (this._baseScroll != null)
		{
			this._baseScroll.Highlight(this);
			this._baseScroll.SelectValue(this);
		}
	}

	// Token: 0x040042FF RID: 17151
	public UILabel label;

	// Token: 0x04004300 RID: 17152
	public UISprite highlightSprite;

	// Token: 0x04004301 RID: 17153
	private DropDownScroll _baseScroll;
}
