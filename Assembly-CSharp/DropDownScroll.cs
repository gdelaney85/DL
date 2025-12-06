using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AE6 RID: 2790
public class DropDownScroll : MonoBehaviour
{
	// Token: 0x06005287 RID: 21127 RVA: 0x0017C5BC File Offset: 0x0017A7BC
	public void CreateChilds()
	{
		this.View.ResetPosition();
		foreach (KeyValuePair<string, string> keyValuePair in ServiceLocator.Instance.LocalizationManager.SupportedLanguagesList)
		{
			GameObject gameObject = NGUITools.AddChild(this.Grid.gameObject, this.BaseGameObject);
			if (gameObject != null)
			{
				ContainerDropDown component = gameObject.GetComponent<ContainerDropDown>();
				gameObject.name = "Language " + keyValuePair.Value;
				gameObject.SetActive(true);
				bool flag = keyValuePair.Value.Equals(ServiceLocator.Instance.LocalizationManager.GetCurrentLanguageLocalized());
				component.Init(keyValuePair.Value, keyValuePair.Key, flag, this);
				if (flag)
				{
					this._selectedTransform = component.transform;
				}
				this.dropDownItems.Add(component);
			}
		}
		if (this.dropDownItems.Count > 0)
		{
			this.Grid.repositionNow = true;
			this.Grid.Reposition();
			this.View.ResetPosition();
			this.View.RestrictWithinBounds(false);
		}
	}

	// Token: 0x06005288 RID: 21128 RVA: 0x0017C70C File Offset: 0x0017A90C
	public void Highlight(ContainerDropDown containerDropDown)
	{
		foreach (ContainerDropDown containerDropDown2 in this.dropDownItems)
		{
			containerDropDown2.highlightSprite.gameObject.SetActive(containerDropDown.Key == containerDropDown2.Key);
		}
	}

	// Token: 0x06005289 RID: 21129 RVA: 0x0017C78C File Offset: 0x0017A98C
	public void SelectValue(ContainerDropDown containerDropDown)
	{
		this.PopupSettings.ChangeLanguage(containerDropDown);
	}

	// Token: 0x0600528A RID: 21130 RVA: 0x0017C79C File Offset: 0x0017A99C
	public void DestroyDropDownObjects()
	{
		foreach (ContainerDropDown containerDropDown in this.dropDownItems)
		{
			UnityEngine.Object.Destroy(containerDropDown.gameObject);
		}
		this.dropDownItems.Clear();
	}

	// Token: 0x0600528B RID: 21131 RVA: 0x0017C814 File Offset: 0x0017AA14
	public void CenterOnSelected()
	{
		if (this.View.centerOnChild == null)
		{
			this.View.centerOnChild = this.Grid.GetComponent<UICenterOnChild>();
		}
		if (this.View.centerOnChild != null)
		{
			this.View.centerOnChild.CenterOn(this._selectedTransform);
		}
	}

	// Token: 0x04004314 RID: 17172
	public PopUpEffectSettings PopupSettings;

	// Token: 0x04004315 RID: 17173
	public GameObject BaseGameObject;

	// Token: 0x04004316 RID: 17174
	public UIScrollView View;

	// Token: 0x04004317 RID: 17175
	public UIGrid Grid;

	// Token: 0x04004318 RID: 17176
	private Transform _selectedTransform;

	// Token: 0x04004319 RID: 17177
	private List<ContainerDropDown> dropDownItems = new List<ContainerDropDown>();
}
