using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D12 RID: 3346
public class PopUpEffectInboxMessageCenter : ViewController
{
	// Token: 0x06006307 RID: 25351 RVA: 0x001CEEE0 File Offset: 0x001CD0E0
	public static PopUpEffectInboxMessageCenter Create()
	{
		GameObject original = Resources.Load("Popups/PopUpInboxMessageCenter") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpEffectInboxMessageCenter component = gameObject.GetComponent<PopUpEffectInboxMessageCenter>();
		component.Init();
		return component;
	}

	// Token: 0x06006308 RID: 25352 RVA: 0x001CEF14 File Offset: 0x001CD114
	public override void Init()
	{
		base.Init();
		InboxMessageCenter.Instance.PopUpEffectInboxMessageCenter = this;
		InboxMessageCenter.Instance.ForceGetMessagesFromServer();
	}

	// Token: 0x06006309 RID: 25353 RVA: 0x001CEF34 File Offset: 0x001CD134
	public void ActivateSpinner(bool activate)
	{
		this.Spinner.SetActive(activate);
	}

	// Token: 0x0600630A RID: 25354 RVA: 0x001CEF44 File Offset: 0x001CD144
	public void AddMessage(MessageElement element, GameObject prefab)
	{
		GameObject gameObject = NGUITools.AddChild(this.Grid.gameObject, prefab);
		element.visualGO = gameObject;
		InboxMessage component = gameObject.GetComponent<InboxMessage>();
		if (component != null)
		{
			component.Init(element);
		}
		this.Grid.Reposition();
	}

	// Token: 0x0600630B RID: 25355 RVA: 0x001CEF90 File Offset: 0x001CD190
	public void RemoveMessage(MessageElement element, PopUpEffectInboxMessageCenter.CloseWithResult closeWithResult)
	{
		base.StartCoroutine(this.RemoveMessageAnim(element, closeWithResult));
	}

	// Token: 0x0600630C RID: 25356 RVA: 0x001CEFA4 File Offset: 0x001CD1A4
	private IEnumerator RemoveMessageAnim(MessageElement element, PopUpEffectInboxMessageCenter.CloseWithResult closeWithResult)
	{
		if (element != null && element.visualGO != null)
		{
			element.visualGO.transform.parent = null;
			TweenAlpha.Begin(element.visualGO, 0.15f, 0f);
			TweenPosition.Begin(element.visualGO, 0.3f, element.visualGO.transform.position + Vector3.left * 5f);
			int messageNumber = GameData.Instance.GetMessageData().TotalMessages();
			if (messageNumber > 0)
			{
				messageNumber--;
			}
			this.UpdateMessagesNumber(messageNumber, false);
			InboxMessageCenter.Instance.UpdateMessagesInScreen(messageNumber, false);
			yield return new WaitForSeconds(0.3f);
			NGUITools.Destroy(element.visualGO);
			this.Grid.Reposition();
		}
		if (element != null)
		{
			if (element.IsRewardedMessage)
			{
				this._resourcesMessagesClaimed = true;
			}
			GameData.Instance.GetMessageData().RemoveMessage(element);
			GameData.Instance.GetMessageData().RemoveNotificationMessage(element);
		}
		if (closeWithResult != null)
		{
			this.OnClose(closeWithResult());
		}
		else if (GameData.Instance.GetMessageData().TotalMessages() == 0)
		{
			this.OnClose(PopUpEffectInboxMessageCenter.CloseResult.Null);
		}
		yield break;
	}

	// Token: 0x0600630D RID: 25357 RVA: 0x001CEFDC File Offset: 0x001CD1DC
	public void OnClose(PopUpEffectInboxMessageCenter.CloseResult result)
	{
		this.OnClose();
		if (this.CloseResultCallback != null)
		{
			this.CloseResultCallback(result);
		}
	}

	// Token: 0x0600630E RID: 25358 RVA: 0x001CEFFC File Offset: 0x001CD1FC
	public void ShowAcceptElementEffect(InboxMessage message)
	{
		this.PanelEffect.transform.position = message.ParticleSpawnPoint.transform.position;
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load("PanelFeedDragon")) as GameObject;
		gameObject.transform.parent = InboxMessageCenter.Instance.PopUpEffectInboxMessageCenter.PanelEffect.transform;
		gameObject.transform.localPosition = Vector3.zero + Vector3.forward;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer4);
		gameObject.GetComponentInChildren<UILabel>().SetText("+" + PrototypeHelper.FormatValueWithPoints(message.ElementNumber), false);
		gameObject.GetComponentInChildren<UISprite>().spriteName = message.ElementSpriteName;
		UnityEngine.Object.Destroy(gameObject, 0.5f);
	}

	// Token: 0x0600630F RID: 25359 RVA: 0x001CF0D4 File Offset: 0x001CD2D4
	public void UpdateMessagesNumber(int number, bool isAdding)
	{
		this.MessageNumber.SetText(number.ToString(), false);
		if (isAdding)
		{
			base.StartCoroutine(this.ShowUpdateMessageNumber());
		}
	}

	// Token: 0x06006310 RID: 25360 RVA: 0x001CF108 File Offset: 0x001CD308
	private IEnumerator ShowUpdateMessageNumber()
	{
		if (this.MessageNumber.parent.gameObject != null)
		{
			iTween.ScaleTo(this.MessageNumber.parent.gameObject, iTween.Hash(new object[]
			{
				"scale",
				new Vector3(1.5f, 1.5f, 1f),
				"time",
				0.3f,
				"easetype",
				"EaseOutQuad",
				"ignoretimescale",
				true
			}));
		}
		yield return new WaitForSeconds(0.3f);
		if (this.MessageNumber.parent.gameObject != null)
		{
			iTween.ScaleTo(this.MessageNumber.parent.gameObject, iTween.Hash(new object[]
			{
				"scale",
				new Vector3(1f, 1f, 1f),
				"time",
				0.3f,
				"easetype",
				"EaseOutQuad",
				"ignoretimescale",
				true
			}));
		}
		yield break;
	}

	// Token: 0x06006311 RID: 25361 RVA: 0x001CF124 File Offset: 0x001CD324
	public override void Close()
	{
		if (this._resourcesMessagesClaimed)
		{
			CommandHelper.Send();
		}
		if (InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.RemoveAllMessages(true);
			InboxMessageCenter.Instance.UpdateMessagesInScreen(false);
		}
		base.Close();
	}

	// Token: 0x06006312 RID: 25362 RVA: 0x001CF170 File Offset: 0x001CD370
	private void OnEnable()
	{
		if (InboxMessageCenter.Instance.NewsMessage != null)
		{
			InboxMessageCenter.Instance.RemoveNewsMessage();
		}
		List<Transform> childList = this.Grid.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			if (childList[i] != null)
			{
				InboxMessage component = childList[i].GetComponent<InboxMessage>();
				if (component != null)
				{
					component.EnableButtons();
				}
			}
		}
	}

	// Token: 0x04005496 RID: 21654
	private const float _messageRemoveTime = 0.3f;

	// Token: 0x04005497 RID: 21655
	public UIGrid Grid;

	// Token: 0x04005498 RID: 21656
	public UIPanel PanelEffect;

	// Token: 0x04005499 RID: 21657
	public UILabel MessageNumber;

	// Token: 0x0400549A RID: 21658
	public GameObject Spinner;

	// Token: 0x0400549B RID: 21659
	public Action<PopUpEffectInboxMessageCenter.CloseResult> CloseResultCallback;

	// Token: 0x0400549C RID: 21660
	private bool _resourcesMessagesClaimed;

	// Token: 0x02000D13 RID: 3347
	public enum CloseResult
	{
		// Token: 0x0400549E RID: 21662
		Null,
		// Token: 0x0400549F RID: 21663
		LobbyProgressiveInvite
	}

	// Token: 0x02000EA1 RID: 3745
	// (Invoke) Token: 0x06007042 RID: 28738
	public delegate PopUpEffectInboxMessageCenter.CloseResult CloseWithResult();
}
