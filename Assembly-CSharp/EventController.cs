using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200090B RID: 2315
public class EventController : MonoBehaviour
{
	// Token: 0x0600412D RID: 16685 RVA: 0x0011C7B0 File Offset: 0x0011A9B0
	private void Awake()
	{
		EventController.instance = this;
		this.CameraPosPlatform = new Dictionary<string, Vector3>();
		this.CameraPosPlatform["moving_03"] = new Vector3(55f, 29f, 12f);
		this.CameraPosPlatform["moving_04"] = new Vector3(-2f, 22f, 19f);
		this.CameraPosPlatform["moving_05"] = new Vector3(-15f, 24f, -8f);
	}

	// Token: 0x0600412E RID: 16686 RVA: 0x0011C83C File Offset: 0x0011AA3C
	public void EventPlatformActivate(MovingPlatform platform)
	{
		this.DisableAllCameraModes();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		BasicCinematic basicCinematic = Camera.main.gameObject.AddComponent<BasicCinematic>();
		basicCinematic.position = this.CameraPosPlatform[platform.gameObject.name];
		basicCinematic.orientation = platform.gameObject.transform;
		base.StartCoroutine(this.ReturnCameraToNormalAfter(3f));
	}

	// Token: 0x0600412F RID: 16687 RVA: 0x0011C8B8 File Offset: 0x0011AAB8
	private IEnumerator ReturnCameraToNormalAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		BasicCinematic component = Camera.main.GetComponent<BasicCinematic>();
		if (component)
		{
			component.enabled = false;
			UnityEngine.Object.Destroy(component);
		}
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		yield break;
	}

	// Token: 0x06004130 RID: 16688 RVA: 0x0011C8DC File Offset: 0x0011AADC
	public void LevelComplete(ProxyPlayer player)
	{
		if (MultiplayerGameController.instance != null)
		{
			if (NetworkGameController.instance != null)
			{
				this.LevelCompleteMultiplayer(player);
			}
			else
			{
				this.LevelCompleteSinglePlayer(player);
			}
		}
		else
		{
			this.LevelCompleteSinglePlayer(player);
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
	}

	// Token: 0x06004131 RID: 16689 RVA: 0x0011C944 File Offset: 0x0011AB44
	private void LevelCompleteSinglePlayer(ProxyPlayer player)
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		this.DisableAllCameraModes();
		if (CameraController.Instance)
		{
			CameraController.Instance.DisableCamera();
		}
		GameObject gameObject = new GameObject("FinalCamDest");
		gameObject.transform.parent = player.GetDragon().transform;
		gameObject.transform.position = player.GetDragon().transform.position + player.GetDragon().transform.forward * 4f + Vector3.up * 1.5f;
		RotateAroundCinematic rotateAroundCinematic = Camera.main.gameObject.AddComponent<RotateAroundCinematic>();
		rotateAroundCinematic.Pivot = player.GetDragon().transform;
		rotateAroundCinematic.Destination = gameObject.transform;
		rotateAroundCinematic.Orientation = player.GetDragon().transform;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DisableShadow();
		base.StartCoroutine(this.PlayerFinishesLevelAfter(1f));
	}

	// Token: 0x06004132 RID: 16690 RVA: 0x0011CA60 File Offset: 0x0011AC60
	private void LevelCompleteMultiplayer(ProxyPlayer winnerPlayer)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.GetInputController().IgnoreInput = true;
		this.DisableAllCameraModes();
		if (CameraController.Instance)
		{
			CameraController.Instance.DisableCamera();
		}
		GameObject gameObject = new GameObject("FinalCamDest");
		gameObject.transform.position = dragon.transform.position + dragon.transform.forward * 4f + Vector3.up * 1.5f;
		RotateAroundCinematic rotateAroundCinematic = Camera.main.gameObject.AddComponent<RotateAroundCinematic>();
		rotateAroundCinematic.Pivot = dragon.transform;
		rotateAroundCinematic.Destination = gameObject.transform;
		rotateAroundCinematic.Orientation = dragon.transform;
		bool flag = IGameController.IGCInstance.Is2DLevel || Camera.main.GetComponent<CameraRailAutomatic>();
		if (GameController.instance && flag)
		{
			rotateAroundCinematic.HorizontalDeltaIncrement = 10f;
		}
		IGameController.IGCInstance.LevelEnd(true);
	}

	// Token: 0x06004133 RID: 16691 RVA: 0x0011CB78 File Offset: 0x0011AD78
	private IEnumerator PlayerFinishesLevelAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().SetAnimatorTrigger("LevelUp");
		yield break;
	}

	// Token: 0x06004134 RID: 16692 RVA: 0x0011CB9C File Offset: 0x0011AD9C
	private void DisableAllCameraModes()
	{
		CameraThirdPerson component = Camera.main.GetComponent<CameraThirdPerson>();
		if (component)
		{
			component.enabled = false;
		}
		SecondCameraThirdPerson component2 = Camera.main.GetComponent<SecondCameraThirdPerson>();
		if (component2)
		{
			component2.enabled = false;
		}
		CameraFixedOrientation component3 = Camera.main.GetComponent<CameraFixedOrientation>();
		if (component3)
		{
			component3.enabled = false;
		}
		CameraOrientativeTrigger component4 = Camera.main.GetComponent<CameraOrientativeTrigger>();
		if (component4)
		{
			component4.enabled = false;
		}
	}

	// Token: 0x04003407 RID: 13319
	public static EventController instance;

	// Token: 0x04003408 RID: 13320
	private Dictionary<string, Vector3> CameraPosPlatform;
}
