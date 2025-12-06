using System;
using UnityEngine;

// Token: 0x02000ADF RID: 2783
public class ViewController : MonoBehaviour
{
	// Token: 0x06005258 RID: 21080 RVA: 0x0017B7A8 File Offset: 0x001799A8
	private static ViewController Create()
	{
		GameObject gameObject = new GameObject();
		ViewController viewController = gameObject.AddComponent<ViewController>();
		viewController.Init();
		return viewController;
	}

	// Token: 0x06005259 RID: 21081 RVA: 0x0017B7CC File Offset: 0x001799CC
	public virtual void Init()
	{
		base.transform.parent = UIController.Instance.popupParent.transform;
		base.transform.localPosition = Vector3.zero;
		base.transform.localScale = Vector3.one;
		base.transform.localRotation = Quaternion.identity;
	}

	// Token: 0x0600525A RID: 21082 RVA: 0x0017B824 File Offset: 0x00179A24
	public virtual void ReloadData()
	{
	}

	// Token: 0x0600525B RID: 21083 RVA: 0x0017B828 File Offset: 0x00179A28
	public virtual bool CanBeClosed()
	{
		return true;
	}

	// Token: 0x0600525C RID: 21084 RVA: 0x0017B82C File Offset: 0x00179A2C
	public virtual void Show(bool show)
	{
		base.gameObject.SetActive(show);
	}

	// Token: 0x0600525D RID: 21085 RVA: 0x0017B83C File Offset: 0x00179A3C
	public virtual void OnClose()
	{
		if (this.ThrowTutorialOnClose != null)
		{
			this.ThrowTutorialOnClose();
		}
		UIController.Instance.Pop(false);
	}

	// Token: 0x0600525E RID: 21086 RVA: 0x0017B860 File Offset: 0x00179A60
	public virtual void Close()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600525F RID: 21087 RVA: 0x0017B870 File Offset: 0x00179A70
	public void updateColliders(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		BoxCollider component = t.gameObject.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = enable;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			this.updateColliders(enable, t.GetChild(i));
		}
	}

	// Token: 0x06005260 RID: 21088 RVA: 0x0017B8D8 File Offset: 0x00179AD8
	public Camera GetCameraGivenLayer(int nameLayer)
	{
		Camera[] array = UnityEngine.Object.FindObjectsOfType<Camera>();
		int num = 1 << nameLayer;
		foreach (Camera camera in array)
		{
			if (camera.cullingMask == num)
			{
				return camera;
			}
		}
		return null;
	}

	// Token: 0x06005261 RID: 21089 RVA: 0x0017B920 File Offset: 0x00179B20
	public void SetViewPortRect(Rect viewport, int nameLayer)
	{
		Camera cameraGivenLayer = this.GetCameraGivenLayer(nameLayer);
		if (cameraGivenLayer == null)
		{
			Debug.LogError("No Camera with cullingMask:  " + LayerMask.LayerToName(nameLayer));
			return;
		}
		cameraGivenLayer.rect = viewport;
	}

	// Token: 0x06005262 RID: 21090 RVA: 0x0017B960 File Offset: 0x00179B60
	public void SetActiveButtons(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		if (t.gameObject.GetComponent<UIButton>())
		{
			t.gameObject.GetComponent<UIButton>().isEnabled = enable;
		}
		foreach (object obj in t)
		{
			Transform t2 = (Transform)obj;
			this.SetActiveButtons(enable, t2);
		}
	}

	// Token: 0x040042DA RID: 17114
	public Action ThrowTutorialOnClose;
}
