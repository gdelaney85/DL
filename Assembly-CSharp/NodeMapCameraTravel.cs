using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000C30 RID: 3120
public class NodeMapCameraTravel : MonoBehaviour
{
	// Token: 0x06005D70 RID: 23920 RVA: 0x001AC67C File Offset: 0x001AA87C
	private void Start()
	{
		if (this.OnPreviousMovement != null)
		{
			this.OnPreviousMovement();
			this.OnPreviousMovement = null;
		}
		UIController.Instance.LockCamera(true, false);
		UIController.Instance.EnableBlockScreen(true, PopUpNewWorld.isActive);
		Vector3 vector = base.transform.position;
		if (this.Instant)
		{
			vector = this.PositionGlobal;
		}
		iTween.MoveTo(Camera.main.gameObject, iTween.Hash(new object[]
		{
			"position",
			vector,
			"time",
			0.5f,
			"oncomplete",
			"OnReturn",
			"oncompletetarget",
			base.gameObject
		}));
	}

	// Token: 0x06005D71 RID: 23921 RVA: 0x001AC744 File Offset: 0x001AA944
	private void OnReturn()
	{
		base.StartCoroutine(this.OnReturnToDragon());
	}

	// Token: 0x06005D72 RID: 23922 RVA: 0x001AC754 File Offset: 0x001AA954
	private IEnumerator OnReturnToDragon()
	{
		GameObject particle = UnityEngine.Object.Instantiate(Resources.Load("PFX_Building_Construct"), base.transform.position, Quaternion.identity) as GameObject;
		particle.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
		particle.layer = DLUIController.GUILayer2Dynamic;
		float time = (!this.Instant) ? 2f : 0f;
		yield return new WaitForSeconds(time);
		UnityEngine.Object.Destroy(particle);
		this.OnFinish();
		yield break;
	}

	// Token: 0x06005D73 RID: 23923 RVA: 0x001AC770 File Offset: 0x001AA970
	private void OnFinish()
	{
		if (this.OnFinishMovement != null)
		{
			this.OnFinishMovement();
			this.OnFinishMovement = null;
		}
		if (!PopUpNewWorld.isActive)
		{
			UIController.Instance.EnableBlockScreen(false, true);
		}
		if (TutorialManager.Instance && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL))
		{
			UIController.Instance.UnlockCamera(false);
		}
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x04004E31 RID: 20017
	public NodeMapCameraTravel.Callback OnPreviousMovement;

	// Token: 0x04004E32 RID: 20018
	public NodeMapCameraTravel.Callback OnFinishMovement;

	// Token: 0x04004E33 RID: 20019
	public Vector3 PositionGlobal = Vector3.zero * -1000f;

	// Token: 0x04004E34 RID: 20020
	public bool Instant;

	// Token: 0x02000E99 RID: 3737
	// (Invoke) Token: 0x06007022 RID: 28706
	public delegate void Callback();
}
