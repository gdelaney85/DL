using System;
using UnityEngine;

// Token: 0x020008EC RID: 2284
public class CameraOrientativeThirdPerson : CameraDragonLandVolume
{
	// Token: 0x0600405F RID: 16479 RVA: 0x00115DC4 File Offset: 0x00113FC4
	private void Start()
	{
		this._cOT = Camera.main.GetComponent<CameraOrientativeTrigger>();
		this._cR = Camera.main.GetComponent<CameraRail>();
		this._cRA = Camera.main.GetComponent<CameraRailAutomatic>();
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.Is2DLevel)
		{
			GameObject gameObject = new GameObject("dummyOrientation");
			Vector3 zero = Vector3.zero;
			zero.x = 1f;
			gameObject.transform.rotation = Quaternion.Euler(zero);
			gameObject.transform.SetParent(base.transform);
		}
	}

	// Token: 0x06004060 RID: 16480 RVA: 0x00115E60 File Offset: 0x00114060
	public void OnActivateTrigger()
	{
		IRestartController restartController = IGameController.IGCInstance.RestartController;
		if (restartController != null)
		{
			if (base.transform.childCount > 0)
			{
				restartController.RotationDefaultCamera = base.transform.rotation;
			}
			else
			{
				restartController.RotationDefaultCamera = base.transform.parent.rotation;
			}
		}
		if (this._cOT != null && CameraController.Instance != null)
		{
			this._cOT = (CameraController.Instance.GetCamera(CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED) as CameraOrientativeTrigger);
		}
		if (this._cOT != null)
		{
			this._cOT.ConfigureParameters(this.zoom, this.Elasticity, this.ElasticityTransition, this.offsetCamera, this.speed, this.speedX, base.transform, this.TimeZoom, this.Pivot, this.PivotOffset, this);
		}
	}

	// Token: 0x06004061 RID: 16481 RVA: 0x00115F54 File Offset: 0x00114154
	public void PlayerEntersTrigger()
	{
		if (Camera.main.GetComponent<CameraController>() && Camera.main.GetComponent<CameraController>().enabled)
		{
			this._cOT = (CameraController.Instance.SwitchCamera(CameraController.TypeCamera.CAMERA_THIRD_PERSON_FIXED) as CameraOrientativeTrigger);
		}
		else
		{
			if (this._cRA)
			{
				this._cRA.enabled = false;
			}
			if (this._cR)
			{
				this._cR.enabled = false;
			}
			if (this._cOT)
			{
				this._cOT.enabled = false;
			}
			if (this._cOT && !this._cOT.enabled)
			{
				this._cOT.enabled = true;
			}
		}
		this.OnActivateTrigger();
	}

	// Token: 0x06004062 RID: 16482 RVA: 0x0011602C File Offset: 0x0011422C
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && base.GetDragon().gameObject == other.gameObject)
		{
			this.PlayerEntersTrigger();
		}
	}

	// Token: 0x040032E5 RID: 13029
	public float zoom;

	// Token: 0x040032E6 RID: 13030
	public float speed;

	// Token: 0x040032E7 RID: 13031
	public float speedX = 8f;

	// Token: 0x040032E8 RID: 13032
	public Vector3 offsetCamera = Vector3.zero;

	// Token: 0x040032E9 RID: 13033
	public float TimeZoom = 2f;

	// Token: 0x040032EA RID: 13034
	public float Elasticity = 0.1f;

	// Token: 0x040032EB RID: 13035
	public float ElasticityTransition = 0.1f;

	// Token: 0x040032EC RID: 13036
	private CameraOrientativeTrigger _cOT;

	// Token: 0x040032ED RID: 13037
	private CameraRail _cR;

	// Token: 0x040032EE RID: 13038
	private CameraRailAutomatic _cRA;

	// Token: 0x040032EF RID: 13039
	public GameObject Pivot;

	// Token: 0x040032F0 RID: 13040
	public Vector3 PivotOffset = Vector3.zero;
}
