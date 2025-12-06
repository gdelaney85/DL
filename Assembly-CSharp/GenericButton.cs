using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000B84 RID: 2948
public class GenericButton : MonoBehaviour
{
	// Token: 0x06005901 RID: 22785 RVA: 0x001947E8 File Offset: 0x001929E8
	private void Start()
	{
		if (this.ground != null && this.ground.material != null)
		{
			this._renderMaterial = this.ground.material;
			this.ReleaseButton();
		}
		for (int i = 0; i < this.ObjectsToThrowEvents.Count; i++)
		{
			if (this.ObjectsToThrowEvents[i] != null)
			{
				this.ObjectsToThrowEvents[i].AddCallbackStateButton(new Action(this.ActivateElement));
			}
		}
	}

	// Token: 0x06005902 RID: 22786 RVA: 0x00194884 File Offset: 0x00192A84
	public void SetCallbackAllEventThrown(MoonBoss.AllEventsThrownCallback callback, MoonBoss.CancelActionsBehaviour callbackCancelActions)
	{
		this._callbackAllEventsThrown = callback;
		this._callbackCancelActions = callbackCancelActions;
	}

	// Token: 0x06005903 RID: 22787 RVA: 0x00194894 File Offset: 0x00192A94
	private void Update()
	{
		this.UpdateState();
	}

	// Token: 0x06005904 RID: 22788 RVA: 0x0019489C File Offset: 0x00192A9C
	private void UpdateState()
	{
		switch (this._state)
		{
		case GenericButton.STATE.GO:
			this.UpdateMovement(true);
			break;
		case GenericButton.STATE.WAIT:
			this.UpdateWait();
			break;
		case GenericButton.STATE.RETROCESS:
			this.UpdateMovement(false);
			break;
		}
	}

	// Token: 0x06005905 RID: 22789 RVA: 0x001948EC File Offset: 0x00192AEC
	private void UpdateWait()
	{
		this._deltaTime += Time.deltaTime;
		if (this._deltaTime >= 1f)
		{
			this._state = GenericButton.STATE.RETROCESS;
			this._deltaTime = 0f;
		}
	}

	// Token: 0x06005906 RID: 22790 RVA: 0x00194930 File Offset: 0x00192B30
	private void UpdateMovement(bool isGoing)
	{
		this._deltaTime += Time.deltaTime;
		float num = HelperEaseCurves.GetLerpEaseInOut(this._deltaTime, 1f);
		if (!isGoing)
		{
			num = 1f - num;
		}
		CameraController.Instance.transform.position = Vector3.Lerp(this._startPosition, this.DummyCamera.transform.position, num);
		CameraController.Instance.transform.rotation = Quaternion.Slerp(this._startRotation, this.DummyCamera.transform.rotation, num);
		if (this._deltaTime >= 1f)
		{
			if (isGoing)
			{
				this._state = GenericButton.STATE.WAIT;
			}
			else
			{
				this._state = GenericButton.STATE.NONE;
				CameraController.Instance.EnabledCamera();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.InfiniteInmune(false);
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = false;
				UIController.Instance.HideTopBlockScreen();
				SharedDataDragon.Instance.CanOpenPopUpPause = true;
			}
			this._deltaTime = 0f;
		}
	}

	// Token: 0x06005907 RID: 22791 RVA: 0x00194A4C File Offset: 0x00192C4C
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("Enemy"))
		{
			int num = 0;
			for (int i = 0; i < this.ObjectsToThrowEvents.Count; i++)
			{
				if (this.ObjectsToThrowEvents[i] != null && this.ObjectsToThrowEvents[i].ThrowEvent())
				{
					num++;
				}
			}
			if (num > 0)
			{
				this.DeactivateElement();
				if (this.DummyCamera != null)
				{
					this._startPosition = CameraController.Instance.transform.position;
					this._startRotation = CameraController.Instance.transform.rotation;
					CameraController.Instance.DisableCamera();
					IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.InfiniteInmune(true);
					IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = true;
					UIController.Instance.ShowTopBlockScreen();
					SharedDataDragon.Instance.CanOpenPopUpPause = false;
					this._state = GenericButton.STATE.GO;
				}
				if (this._callbackCancelActions != null)
				{
					this._callbackCancelActions();
				}
			}
			if (this._callbackAllEventsThrown != null)
			{
				this._callbackAllEventsThrown(this.ObjectsToThrowEvents.Count == num);
			}
		}
	}

	// Token: 0x06005908 RID: 22792 RVA: 0x00194BAC File Offset: 0x00192DAC
	private void ActivateElement()
	{
		this._activatedElements++;
		if (this._activatedElements >= this.ObjectsToThrowEvents.Count)
		{
			this.PressButton();
		}
		else
		{
			this.PressIncompleteButton();
		}
	}

	// Token: 0x06005909 RID: 22793 RVA: 0x00194BE4 File Offset: 0x00192DE4
	private void DeactivateElement()
	{
		MasterAudio.PlaySoundAndForget("GPEButtonSpikes", 1f, null, 0f, null);
		this._activatedElements = 0;
		this.ReleaseButton();
	}

	// Token: 0x0600590A RID: 22794 RVA: 0x00194C1C File Offset: 0x00192E1C
	private void PressButton()
	{
		if (this._renderMaterial != null)
		{
			this._renderMaterial.mainTextureOffset = Vector2.zero;
		}
	}

	// Token: 0x0600590B RID: 22795 RVA: 0x00194C40 File Offset: 0x00192E40
	private void PressIncompleteButton()
	{
		if (this._renderMaterial != null)
		{
			this._renderMaterial.mainTextureOffset = Vector2.right * 0.5f;
		}
	}

	// Token: 0x0600590C RID: 22796 RVA: 0x00194C70 File Offset: 0x00192E70
	private void ReleaseButton()
	{
		if (this._renderMaterial != null)
		{
			this._renderMaterial.mainTextureOffset = Vector2.right * 0.25f;
		}
	}

	// Token: 0x04004A35 RID: 18997
	private const float kTimeActivate = 1f;

	// Token: 0x04004A36 RID: 18998
	private const float kTimeWait = 1f;

	// Token: 0x04004A37 RID: 18999
	private float _deltaTime;

	// Token: 0x04004A38 RID: 19000
	private int _activatedElements;

	// Token: 0x04004A39 RID: 19001
	private GenericButton.STATE _state;

	// Token: 0x04004A3A RID: 19002
	public GameObject DummyCamera;

	// Token: 0x04004A3B RID: 19003
	public Renderer ground;

	// Token: 0x04004A3C RID: 19004
	public List<BaseActionTriggered> ObjectsToThrowEvents = new List<BaseActionTriggered>();

	// Token: 0x04004A3D RID: 19005
	private Material _renderMaterial;

	// Token: 0x04004A3E RID: 19006
	private Vector3 _startPosition = Vector3.zero;

	// Token: 0x04004A3F RID: 19007
	private Quaternion _startRotation = Quaternion.identity;

	// Token: 0x04004A40 RID: 19008
	private MoonBoss.AllEventsThrownCallback _callbackAllEventsThrown;

	// Token: 0x04004A41 RID: 19009
	private MoonBoss.CancelActionsBehaviour _callbackCancelActions;

	// Token: 0x02000B85 RID: 2949
	private enum STATE
	{
		// Token: 0x04004A43 RID: 19011
		NONE,
		// Token: 0x04004A44 RID: 19012
		GO,
		// Token: 0x04004A45 RID: 19013
		WAIT,
		// Token: 0x04004A46 RID: 19014
		RETROCESS
	}
}
