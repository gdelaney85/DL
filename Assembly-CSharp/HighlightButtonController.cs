using System;
using UnityEngine;

// Token: 0x020004B3 RID: 1203
public class HighlightButtonController : MonoBehaviour
{
	// Token: 0x170005CF RID: 1487
	// (get) Token: 0x06002765 RID: 10085 RVA: 0x000BA6D4 File Offset: 0x000B88D4
	public TypeHightLightEnum TypeHightLight
	{
		get
		{
			return this._currentType;
		}
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x000BA6DC File Offset: 0x000B88DC
	private void Start()
	{
		this.DisableHighlights();
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x000BA6E4 File Offset: 0x000B88E4
	public void CheckIsConnectedGamePad()
	{
		if (this.focusButton && !ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			this.focusButton = null;
			this.DisableHighlights();
		}
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x000BA718 File Offset: 0x000B8918
	public void DisableHighlights()
	{
		this.HightLightCard.gameObject.SetActive(false);
		this.HightLightButtomMedium.gameObject.SetActive(false);
		this.HightLightButtonSmall.gameObject.SetActive(false);
		this.HightLightButtonNode.gameObject.SetActive(false);
	}

	// Token: 0x06002769 RID: 10089 RVA: 0x000BA76C File Offset: 0x000B896C
	public void ReloadHightLight(TypeHightLightEnum type, UIButton button, float scaleFactor)
	{
		this.DisableHighlights();
		this.focusButton = button;
		this._currentType = type;
		switch (type)
		{
		case TypeHightLightEnum.CARD:
		{
			this.HightLightCard.gameObject.SetActive(true);
			UIWidget component = this.HightLightCard.GetComponent<UIWidget>();
			component.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			component.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		}
		case TypeHightLightEnum.SMALL_BUTTON:
		{
			this.HightLightButtonSmall.gameObject.SetActive(true);
			UIWidget component = this.HightLightButtonSmall.GetComponent<UIWidget>();
			component.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			component.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		}
		case TypeHightLightEnum.MEDIUM_BUTTON:
		{
			this.HightLightButtomMedium.gameObject.SetActive(true);
			UIWidget component = this.HightLightButtomMedium.GetComponent<UIWidget>();
			component.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			component.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		}
		case TypeHightLightEnum.NODE:
		{
			this.HightLightButtonNode.gameObject.SetActive(true);
			UIWidget component = this.HightLightButtonNode.GetComponent<UIWidget>();
			component.width = (int)((float)button.GetComponent<UIWidget>().width * scaleFactor);
			component.height = (int)((float)button.GetComponent<UIWidget>().height * scaleFactor);
			base.transform.ChangeLayerAndChildrens(button.gameObject.layer);
			break;
		}
		}
	}

	// Token: 0x0600276A RID: 10090 RVA: 0x000BA938 File Offset: 0x000B8B38
	private void UpdateHightLight()
	{
		if (this.focusButton && this._currentType != TypeHightLightEnum.NO_HIGHLIGHT)
		{
			switch (this._currentType)
			{
			case TypeHightLightEnum.CARD:
				this.HightLightCard.gameObject.transform.position = this.focusButton.transform.position;
				break;
			case TypeHightLightEnum.SMALL_BUTTON:
				this.HightLightButtonSmall.gameObject.transform.position = this.focusButton.transform.position;
				break;
			case TypeHightLightEnum.MEDIUM_BUTTON:
				this.HightLightButtomMedium.gameObject.transform.position = this.focusButton.transform.position;
				break;
			case TypeHightLightEnum.NODE:
				this.HightLightButtonNode.gameObject.transform.position = this.focusButton.transform.position;
				break;
			}
		}
	}

	// Token: 0x0600276B RID: 10091 RVA: 0x000BAA2C File Offset: 0x000B8C2C
	private void Update()
	{
		this.UpdateHightLight();
	}

	// Token: 0x04001C46 RID: 7238
	public GameObject HightLightCard;

	// Token: 0x04001C47 RID: 7239
	public GameObject HightLightButtonSmall;

	// Token: 0x04001C48 RID: 7240
	public GameObject HightLightButtomMedium;

	// Token: 0x04001C49 RID: 7241
	public GameObject HightLightButtonNode;

	// Token: 0x04001C4A RID: 7242
	private UIButton focusButton;

	// Token: 0x04001C4B RID: 7243
	private TypeHightLightEnum _currentType;
}
