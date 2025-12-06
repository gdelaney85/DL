using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000CA4 RID: 3236
public class TentacleTriggerSpawn : MonoBehaviour
{
	// Token: 0x06006002 RID: 24578 RVA: 0x001BD0C4 File Offset: 0x001BB2C4
	private void Start()
	{
		if (this.ObjectsToDestroy != null && this.ObjectsToDestroy.objectsToDestroy.Count > 0)
		{
			this._typeTriggerSpawn = TentacleTriggerSpawn.TypeTriggerSpawn.DESTRUCTION;
		}
	}

	// Token: 0x06006003 RID: 24579 RVA: 0x001BD0FC File Offset: 0x001BB2FC
	private void Update()
	{
		if (this._typeTriggerSpawn == TentacleTriggerSpawn.TypeTriggerSpawn.DESTRUCTION && !this._firstEnter)
		{
			for (int i = 0; i < this.ObjectsToDestroy.objectsToDestroy.Count; i++)
			{
				if (!this.ObjectsToDestroy.objectsToDestroy[i])
				{
					this.ObjectsToDestroy.objectsToDestroy.RemoveAt(i);
					this._numObjectsDestroyed++;
				}
			}
			if (this.IsDestroyed())
			{
				this._firstEnter = true;
				this.CheckTravel();
				if (this.DisableInputs)
				{
					GameController.instance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				}
			}
		}
	}

	// Token: 0x06006004 RID: 24580 RVA: 0x001BD1B8 File Offset: 0x001BB3B8
	private bool IsDestroyed()
	{
		return (this.ObjectsToDestroy.allObjectsToDestroy && this.ObjectsToDestroy.objectsToDestroy.Count == 0) || (!this.ObjectsToDestroy.allObjectsToDestroy && this.ObjectsToDestroy.numObjToDestroy <= this._numObjectsDestroyed);
	}

	// Token: 0x06006005 RID: 24581 RVA: 0x001BD218 File Offset: 0x001BB418
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && !this._firstEnter && this._typeTriggerSpawn == TentacleTriggerSpawn.TypeTriggerSpawn.ACTIVATION)
		{
			this._firstEnter = true;
			if (this.DisableInputs)
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				UnityEngine.Object.FindObjectOfType<CircleButtonController>().ResetButtons();
			}
			this.CheckTravel();
		}
	}

	// Token: 0x06006006 RID: 24582 RVA: 0x001BD2B0 File Offset: 0x001BB4B0
	private void FinishMovement()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = true;
		if (this.CinematicMode)
		{
			GameController.instance.GuiMain.DisableKinematic(false);
			GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(true);
		}
		if (this._soundResult != null && this._soundResult.ActingVariation.IsPlaying)
		{
			this._soundResult.ActingVariation.Stop(false);
		}
		this.EnableDragon();
	}

	// Token: 0x06006007 RID: 24583 RVA: 0x001BD33C File Offset: 0x001BB53C
	private void EnableDragon()
	{
		if (this.DisableInputs)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		}
	}

	// Token: 0x06006008 RID: 24584 RVA: 0x001BD370 File Offset: 0x001BB570
	private void CheckTravel()
	{
		if (this.CinematicMode)
		{
			GameController.instance.GuiMain.EnableKinematic(false);
			GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(false);
		}
		MasterAudio.PlaySoundAndForget("GPTentacleRise", 1f, null, 0f, null);
		this.Spawn();
		if (this.ApplyShake)
		{
			Camera main = Camera.main;
			iTween.ShakePosition(main.gameObject, iTween.Hash(new object[]
			{
				"amount",
				Vector3.one * 0.05f,
				"time",
				this.TimeShake * 0.9f
			}));
		}
		if (this.travelCamera != null && this.travelCamera.EndPositionTravelCamera != null)
		{
			Vector3 eulerAngles = this.travelCamera.EndPositionTravelCamera.rotation.eulerAngles;
			eulerAngles.z = 0f;
			this.travelCamera.EndPositionTravelCamera.rotation = Quaternion.Euler(eulerAngles);
			this.TravelCam();
		}
	}

	// Token: 0x06006009 RID: 24585 RVA: 0x001BD4A0 File Offset: 0x001BB6A0
	private void TravelCam()
	{
		Camera main = Camera.main;
		CameraTravelSpawner cameraTravelSpawner = main.gameObject.AddComponent<CameraTravelSpawner>();
		SharedDataDragon.Instance.CanOpenPopUpPause = false;
		if (cameraTravelSpawner)
		{
			cameraTravelSpawner.TimeMovement = this.travelCamera.TimeTravelCamera;
			cameraTravelSpawner.EndPoint = this.travelCamera.EndPositionTravelCamera.position;
			cameraTravelSpawner.EndRotation = this.travelCamera.EndPositionTravelCamera.rotation;
			cameraTravelSpawner.TimeWaiting = Mathf.Max(0f, this.TimeWaiting);
			cameraTravelSpawner.OnEndCallback = new Action(this.FinishMovement);
			cameraTravelSpawner.CanApplyShake = false;
		}
	}

	// Token: 0x0600600A RID: 24586 RVA: 0x001BD544 File Offset: 0x001BB744
	private void Spawn()
	{
		this._soundResult = MasterAudio.PlaySound3DAtTransform("GPTentacleRise", null, 1f, null, 0f, null, false, false);
		for (int i = 0; i < this.objectsToSpawn.Count; i++)
		{
			if (this.objectsToSpawn[i].spawner != null)
			{
				for (int j = 0; j < this.objectsToSpawn[i].spawner.transform.childCount; j++)
				{
					Tentacle component = this.objectsToSpawn[i].spawner.transform.GetChild(j).transform.GetComponent<Tentacle>();
					if (component)
					{
						component.SpawnTentacle();
					}
				}
			}
			else
			{
				Debug.Log("Errorrrr falta asignar spawner ");
			}
		}
	}

	// Token: 0x0600600B RID: 24587 RVA: 0x001BD624 File Offset: 0x001BB824
	private void OnDrawGizmosSelected()
	{
		int num = 0;
		while (this.objectsToSpawn != null && num < this.objectsToSpawn.Count)
		{
			if (this.objectsToSpawn[num].spawner)
			{
				this.OndrawElementVisibility(this.objectsToSpawn[num].spawner.transform);
			}
			num++;
		}
	}

	// Token: 0x0600600C RID: 24588 RVA: 0x001BD690 File Offset: 0x001BB890
	private void OndrawElementVisibility(Transform t)
	{
		if (t && t.childCount == 0)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(t.transform.position, 0.5f);
		}
		else
		{
			int num = 0;
			while (t && num < t.childCount)
			{
				this.OndrawElementVisibility(t.GetChild(num));
				num++;
			}
		}
	}

	// Token: 0x04005121 RID: 20769
	private bool _firstEnter;

	// Token: 0x04005122 RID: 20770
	public bool DisableInputs = true;

	// Token: 0x04005123 RID: 20771
	public TentacleTriggerSpawn.ObjectToDestroy ObjectsToDestroy;

	// Token: 0x04005124 RID: 20772
	public List<TentacleTriggerSpawn.SpawnObjectWithTime> objectsToSpawn = new List<TentacleTriggerSpawn.SpawnObjectWithTime>();

	// Token: 0x04005125 RID: 20773
	public TentacleTriggerSpawn.TravelCamera travelCamera;

	// Token: 0x04005126 RID: 20774
	public bool CinematicMode;

	// Token: 0x04005127 RID: 20775
	public bool ApplyShake = true;

	// Token: 0x04005128 RID: 20776
	public float TimeShake = 1f;

	// Token: 0x04005129 RID: 20777
	public float TimeWaiting = 1f;

	// Token: 0x0400512A RID: 20778
	private TentacleTriggerSpawn.TypeTriggerSpawn _typeTriggerSpawn;

	// Token: 0x0400512B RID: 20779
	private int _numObjectsDestroyed;

	// Token: 0x0400512C RID: 20780
	private PlaySoundResult _soundResult;

	// Token: 0x02000CA5 RID: 3237
	[Serializable]
	public class SpawnObjectWithTime
	{
		// Token: 0x0400512D RID: 20781
		public GameObject spawner;
	}

	// Token: 0x02000CA6 RID: 3238
	[Serializable]
	public class ObjectToDestroy
	{
		// Token: 0x0400512E RID: 20782
		public bool allObjectsToDestroy = true;

		// Token: 0x0400512F RID: 20783
		public int numObjToDestroy = 1;

		// Token: 0x04005130 RID: 20784
		public List<GameObject> objectsToDestroy = new List<GameObject>();
	}

	// Token: 0x02000CA7 RID: 3239
	[Serializable]
	public class TravelCamera
	{
		// Token: 0x04005131 RID: 20785
		public float TimeTravelCamera = 2f;

		// Token: 0x04005132 RID: 20786
		public Transform EndPositionTravelCamera;
	}

	// Token: 0x02000CA8 RID: 3240
	public enum TypeTriggerSpawn
	{
		// Token: 0x04005134 RID: 20788
		ACTIVATION,
		// Token: 0x04005135 RID: 20789
		DESTRUCTION
	}
}
