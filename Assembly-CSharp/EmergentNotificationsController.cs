using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C2D RID: 3117
public class EmergentNotificationsController : MonoBehaviour
{
	// Token: 0x17000B1C RID: 2844
	// (get) Token: 0x06005D38 RID: 23864 RVA: 0x001AAE98 File Offset: 0x001A9098
	public static EmergentNotificationsController Instance
	{
		get
		{
			return EmergentNotificationsController._instance;
		}
	}

	// Token: 0x17000B1D RID: 2845
	// (get) Token: 0x06005D39 RID: 23865 RVA: 0x001AAEA0 File Offset: 0x001A90A0
	public static bool IsValid
	{
		get
		{
			return EmergentNotificationsController._instance != null;
		}
	}

	// Token: 0x06005D3A RID: 23866 RVA: 0x001AAEB0 File Offset: 0x001A90B0
	private void Awake()
	{
		EmergentNotificationsController._instance = this;
	}

	// Token: 0x06005D3B RID: 23867 RVA: 0x001AAEB8 File Offset: 0x001A90B8
	private void OnEnable()
	{
		if (InboxMessageCenter.Instance)
		{
			InboxMessageCenter.Instance.ResetTimerNotification();
		}
	}

	// Token: 0x06005D3C RID: 23868 RVA: 0x001AAED4 File Offset: 0x001A90D4
	public void RemoveActualNotification()
	{
		if (this.actualElement != null)
		{
			base.StartCoroutine(this.DestroyEmergentNotification(this.actualElement, false));
		}
	}

	// Token: 0x06005D3D RID: 23869 RVA: 0x001AAEF8 File Offset: 0x001A90F8
	public void RemoveEmergentNotification(MessageElement element, bool useAlpha)
	{
		base.StartCoroutine(this.DestroyEmergentNotification(element, useAlpha));
	}

	// Token: 0x06005D3E RID: 23870 RVA: 0x001AAF0C File Offset: 0x001A910C
	public void ForceRemoveVisualGO()
	{
		if (this.actualElement != null && this.actualElement.visualGO != null)
		{
			UnityEngine.Object.Destroy(this.actualElement.visualGO);
			this.actualElement = null;
		}
	}

	// Token: 0x06005D3F RID: 23871 RVA: 0x001AAF54 File Offset: 0x001A9154
	private IEnumerator DestroyEmergentNotification(MessageElement element, bool useAlpha)
	{
		if (element.visualGO != null)
		{
			if (useAlpha)
			{
				TweenAlpha.Begin(element.visualGO, 0.4f, 0f);
				yield return new WaitForSeconds(0.5f);
			}
			UnityEngine.Object.Destroy(element.visualGO);
		}
		GameData.Instance.GetMessageData().RemoveNotificationMessage(element);
		this.actualElement = null;
		yield break;
	}

	// Token: 0x06005D40 RID: 23872 RVA: 0x001AAF8C File Offset: 0x001A918C
	public void ShowEmergentNotification(MessageElement element, GameObject prefab, bool enableButtons)
	{
		this.actualElement = element;
		if (!prefab)
		{
			if (InboxMessageCenter.Instance != null)
			{
				InboxMessageCenter.Instance.RemoveEmergentNotification(element, false);
			}
			return;
		}
		element.visualGO = UnityEngine.Object.Instantiate<GameObject>(prefab);
		element.visualGO.transform.parent = this.notificationsPanel.transform;
		element.visualGO.transform.localPosition = Vector3.zero;
		element.visualGO.transform.localRotation = Quaternion.identity;
		element.visualGO.transform.localScale = Vector3.one;
		element.visualGO.transform.ChangeLayerAndChildrens(DLUIController.GUILayer6);
		InboxMessage component = element.visualGO.GetComponent<InboxMessage>();
		if (component != null)
		{
			component.IsEmergentNotification = true;
			component.Init(element);
			if (!enableButtons)
			{
				component.DisableButtons();
			}
			if (element.notificationType == MessageElement.EmergentNotifType.TOURNAMENT_GOAL)
			{
				MPTournamentGoalData tournamentsGoalsById = GameData.Instance.GetTournamentsGoalsById(element.messageId);
				LocalEmergentNotification component2 = element.visualGO.GetComponent<LocalEmergentNotification>();
				if (component2)
				{
					component2.ReloadParams(tournamentsGoalsById.NotifText, "gr-flag_notif", new Vector2(120f, 120f));
				}
			}
		}
		base.StartCoroutine(this.ShowNotification(element, this.notificationsPanel.gameObject, new Action<MessageElement>(this.CloseNotification)));
	}

	// Token: 0x06005D41 RID: 23873 RVA: 0x001AB0F0 File Offset: 0x001A92F0
	private void CloseNotification(MessageElement element)
	{
		if (this != null && InboxMessageCenter.Instance != null)
		{
			InboxMessageCenter.Instance.RemoveEmergentNotification(element, false);
		}
	}

	// Token: 0x06005D42 RID: 23874 RVA: 0x001AB128 File Offset: 0x001A9328
	private IEnumerator ShowNotification(MessageElement element, GameObject Panel, Action<MessageElement> OnComplete)
	{
		yield return new WaitForSeconds(0.1f);
		if (element.visualGO != null)
		{
			TweenPosition.Begin(element.visualGO, 0.25f, element.visualGO.transform.position + Vector3.down * 120f);
			yield return new WaitForSeconds(3f);
		}
		if (element.visualGO != null)
		{
			TweenPosition.Begin(element.visualGO, 0.25f, Panel.transform.position);
			yield return new WaitForSeconds(0.5f);
		}
		if (element.visualGO != null)
		{
			OnComplete(element);
		}
		yield break;
	}

	// Token: 0x04004DFE RID: 19966
	private const float kTimeToWaitToShowNotification = 0.1f;

	// Token: 0x04004DFF RID: 19967
	private const float kTimeToShowHideNotification = 0.25f;

	// Token: 0x04004E00 RID: 19968
	private const float kTimeToViewNotification = 3f;

	// Token: 0x04004E01 RID: 19969
	private const float kTimeToDestroyNotification = 0.5f;

	// Token: 0x04004E02 RID: 19970
	private static EmergentNotificationsController _instance;

	// Token: 0x04004E03 RID: 19971
	public UIWidget notificationsPanel;

	// Token: 0x04004E04 RID: 19972
	public MessageElement actualElement;
}
