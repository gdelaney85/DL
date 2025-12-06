using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020008EB RID: 2283
public static class CameraHelper
{
	// Token: 0x0600404B RID: 16459 RVA: 0x00115790 File Offset: 0x00113990
	public static void CameraThirdPersonWithoutRefresh()
	{
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.DesactivateOrientative();
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
	}

	// Token: 0x0600404C RID: 16460 RVA: 0x001157E4 File Offset: 0x001139E4
	public static void CameraFixedOrientationTriggerWithoutRefresh()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.UpdateTriggersCamera(true);
	}

	// Token: 0x0600404D RID: 16461 RVA: 0x00115828 File Offset: 0x00113A28
	public static void CameraThirdPerson()
	{
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.DesactivateOrientative();
		CameraHelper.DesactivateSplineCamera();
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
		GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>().LevelStart();
	}

	// Token: 0x0600404E RID: 16462 RVA: 0x00115894 File Offset: 0x00113A94
	public static void ChangeCameraToThirdCamera()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.UpdateTriggersCamera(false);
	}

	// Token: 0x0600404F RID: 16463 RVA: 0x001158D8 File Offset: 0x00113AD8
	public static void CameraThirdPerson2()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.DesactivateOrientative();
		CameraHelper.DesactivateSplineCamera();
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = true;
	}

	// Token: 0x06004050 RID: 16464 RVA: 0x00115920 File Offset: 0x00113B20
	public static void CameraSpline()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		CameraHelper.DesactivateOrientative();
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		Camera.main.GetComponent<SplineCamera>().enabled = true;
	}

	// Token: 0x06004051 RID: 16465 RVA: 0x00115974 File Offset: 0x00113B74
	public static void CameraFixedOrientation()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		CameraHelper.DesactivateOrientative();
		CameraHelper.DesactivateSplineCamera();
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = true;
	}

	// Token: 0x06004052 RID: 16466 RVA: 0x001159BC File Offset: 0x00113BBC
	public static void CameraFixedOrientationTrigger()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		CameraHelper.DesactivateSplineCamera();
		CameraHelper.UpdateTriggersCamera(true);
	}

	// Token: 0x06004053 RID: 16467 RVA: 0x00115A04 File Offset: 0x00113C04
	private static void DesactivateSplineCamera()
	{
		if (SceneManager.GetActiveScene().name == "Level0Tutorial")
		{
			Camera.main.GetComponent<SplineCamera>().enabled = false;
		}
	}

	// Token: 0x06004054 RID: 16468 RVA: 0x00115A40 File Offset: 0x00113C40
	private static void DesactivateOrientative()
	{
		if (UnityEngine.Object.FindObjectOfType<NetworkGameController>())
		{
			Camera.main.GetComponent<CameraOrientativeTrigger>().ActivateTriggers = false;
			Camera.main.GetComponent<CameraOrientativeTrigger>().enabled = false;
			CameraHelper.UpdateTriggersCamera(false);
		}
	}

	// Token: 0x06004055 RID: 16469 RVA: 0x00115A84 File Offset: 0x00113C84
	public static void UpdateTriggersCamera(bool active)
	{
		CameraOrientativeThirdPerson[] array = UnityEngine.Object.FindObjectsOfType<CameraOrientativeThirdPerson>();
		foreach (CameraOrientativeThirdPerson cameraOrientativeThirdPerson in array)
		{
			Collider collider = CameraHelper.GetCollider(cameraOrientativeThirdPerson.transform);
			if (collider != null)
			{
				collider.enabled = active;
			}
		}
		CameraRailTrigger[] array3 = UnityEngine.Object.FindObjectsOfType<CameraRailTrigger>();
		foreach (CameraRailTrigger cameraRailTrigger in array3)
		{
			Collider collider2 = CameraHelper.GetCollider(cameraRailTrigger.transform);
			if (collider2 != null)
			{
				collider2.enabled = active;
			}
		}
		if (CameraController.Instance)
		{
			CameraController.Instance.EnabledTriggersCamera(active);
		}
	}

	// Token: 0x06004056 RID: 16470 RVA: 0x00115B3C File Offset: 0x00113D3C
	private static Collider GetCollider(Transform child)
	{
		if (child == null)
		{
			return null;
		}
		if (child.GetComponent<Collider>() != null)
		{
			return child.GetComponent<Collider>();
		}
		if (child.childCount > 0 && child.GetChild(0) != null)
		{
			return child.GetChild(0).GetComponent<Collider>();
		}
		return null;
	}

	// Token: 0x06004057 RID: 16471 RVA: 0x00115B9C File Offset: 0x00113D9C
	public static void PrepareWaterCamera(ProxyPlayer player, bool enabled)
	{
		if (Camera.main.transform.GetComponent<CameraOrientativeTrigger>())
		{
			Camera.main.transform.GetComponent<CameraOrientativeTrigger>().SetWaterCamera(player, enabled);
		}
	}

	// Token: 0x06004058 RID: 16472 RVA: 0x00115BD8 File Offset: 0x00113DD8
	public static void PrepareCamerasByWaterDead(ProxyPlayer player, bool needChangeCamera)
	{
		if (CameraController.Instance && CameraController.Instance.IsCameraScroll())
		{
			CameraController.Instance.SetDeadByCamera();
		}
		if (CameraController.Instance && needChangeCamera)
		{
			CameraController.Instance.PrepareCameraDead(player);
		}
	}

	// Token: 0x06004059 RID: 16473 RVA: 0x00115C30 File Offset: 0x00113E30
	public static void RestoreKinematicCamera(bool needChangeCamera)
	{
		if (needChangeCamera && !CameraController.Instance && Camera.main.transform.GetComponent<CameraOrientativeTrigger>())
		{
			Camera.main.transform.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = false;
		}
	}

	// Token: 0x0600405A RID: 16474 RVA: 0x00115C80 File Offset: 0x00113E80
	public static void RestoreTriggerCameraOld(bool needChangeCamera)
	{
		bool flag = !CameraController.Instance;
		if (needChangeCamera && Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled && flag)
		{
			CameraHelper.CameraFixedOrientationTriggerWithoutRefresh();
		}
		else if (CameraController.Instance)
		{
			CameraController.Instance.SwitchToBoundedCameraTrigger();
		}
	}

	// Token: 0x0600405B RID: 16475 RVA: 0x00115CF4 File Offset: 0x00113EF4
	public static void RestoreTriggerCameraRevive()
	{
	}

	// Token: 0x0600405C RID: 16476 RVA: 0x00115CF8 File Offset: 0x00113EF8
	public static void RestoreParametersCameraScrolling()
	{
		if (CameraController.Instance)
		{
			CameraController.Instance.RestoreParameters();
			bool flag = CameraController.Instance.IsCameraScroll();
			if (flag)
			{
				CameraController.Instance.SetCameraDead(false, null);
			}
		}
	}

	// Token: 0x0600405D RID: 16477 RVA: 0x00115D40 File Offset: 0x00113F40
	public static bool IsCameraScroll()
	{
		bool result = false;
		if (CameraController.Instance)
		{
			return CameraController.Instance.IsCameraScroll();
		}
		return result;
	}
}
