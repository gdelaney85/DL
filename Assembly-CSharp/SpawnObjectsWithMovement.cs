using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x020008CC RID: 2252
public class SpawnObjectsWithMovement : MonoBehaviour
{
	// Token: 0x06003FA0 RID: 16288 RVA: 0x001113C8 File Offset: 0x0010F5C8
	private void Start()
	{
		this._sea = UnityEngine.Object.FindObjectOfType<ResetPlayer>();
		if (this.ObjectsToDestroy != null && this.ObjectsToDestroy.objectsToDestroy.Count > 0)
		{
			this._typeTriggerSpawn = SpawnObjectsWithMovement.TypeTriggerSpawn.DESTRUCTION;
		}
		for (int i = 0; i < this.objectsToSpawn.Count; i++)
		{
			GameObject spawner = this.objectsToSpawn[i].spawner;
			Transform startPoint = this.objectsToSpawn[i].startPoint;
			if (spawner && startPoint)
			{
				Transform transform = spawner.transform;
				if (transform)
				{
					GameObject gameObject = new GameObject();
					gameObject.name = "EndPositionClone";
					gameObject.transform.position = transform.position;
					gameObject.transform.rotation = transform.rotation;
					this.objectsToSpawn[i].endPoint = gameObject.transform;
				}
				if (!spawner.activeSelf)
				{
					UnityEngine.Object.Destroy(spawner);
				}
				else
				{
					for (int j = 0; j < spawner.transform.childCount; j++)
					{
						Transform child = spawner.transform.GetChild(j);
						IEnemy component = child.GetComponent<IEnemy>();
						if (component)
						{
							component.CanAffectWater = false;
						}
					}
					spawner.transform.position = startPoint.position;
				}
			}
		}
	}

	// Token: 0x06003FA1 RID: 16289 RVA: 0x00111534 File Offset: 0x0010F734
	private void Update()
	{
		if (this._typeTriggerSpawn == SpawnObjectsWithMovement.TypeTriggerSpawn.DESTRUCTION && !this._firstEnter)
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
				if (this._sea && this._sea.GetComponent<Collider>())
				{
					this._sea.GetComponent<Collider>().enabled = false;
				}
				if (this.DisableInputs)
				{
					IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				}
			}
		}
	}

	// Token: 0x06003FA2 RID: 16290 RVA: 0x00111628 File Offset: 0x0010F828
	private bool IsDestroyed()
	{
		return (this.ObjectsToDestroy.allObjectsToDestroy && this.ObjectsToDestroy.objectsToDestroy.Count == 0) || (!this.ObjectsToDestroy.allObjectsToDestroy && this.ObjectsToDestroy.numObjToDestroy <= this._numObjectsDestroyed);
	}

	// Token: 0x06003FA3 RID: 16291 RVA: 0x00111688 File Offset: 0x0010F888
	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (other.gameObject == dragon.gameObject && !this._firstEnter && this._typeTriggerSpawn == SpawnObjectsWithMovement.TypeTriggerSpawn.ACTIVATION)
		{
			this._firstEnter = true;
			SharedDataDragon.Instance.CanOpenPopUpPause = false;
			if (this._sea && this._sea.GetComponent<Collider>())
			{
				this._sea.GetComponent<Collider>().enabled = false;
			}
			if (this.DisableInputs)
			{
				dragon.GetInputController().IgnoreInput = true;
				UnityEngine.Object.FindObjectOfType<CircleButtonController>().ResetButtons();
			}
			this.CheckTravel();
		}
	}

	// Token: 0x06003FA4 RID: 16292 RVA: 0x00111740 File Offset: 0x0010F940
	private void FinishMovement()
	{
		this._numObjectsSpawned++;
		if (this._numObjectsSpawned >= this.objectsToSpawn.Count)
		{
			if (this.CinematicMode)
			{
				SharedDataDragon.Instance.CanOpenPopUpPause = true;
				GameController.instance.GuiMain.DisableKinematic(false);
				GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(true);
			}
			MasterAudio.PlaySoundAndForget("GPStopMovementIsland", 1f, null, 0f, null);
			if (this._soundResult != null && this._soundResult.ActingVariation.IsPlaying)
			{
				this._soundResult.ActingVariation.Stop(false);
			}
			this.EnableDragon();
		}
	}

	// Token: 0x06003FA5 RID: 16293 RVA: 0x0011180C File Offset: 0x0010FA0C
	private void EnableDragon()
	{
		if (this._sea && this._sea.GetComponent<Collider>())
		{
			this._sea.GetComponent<Collider>().enabled = true;
		}
		if (this.DisableInputs)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		}
	}

	// Token: 0x06003FA6 RID: 16294 RVA: 0x00111874 File Offset: 0x0010FA74
	private void SendFunnels()
	{
		int episodeMaxLevelReached = UserState.Instance.EpisodeMaxLevelReached;
		if (episodeMaxLevelReached == 2)
		{
			if (base.transform.name.Contains("2"))
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventSecondTerrainCinematic);
			}
			else
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventFirstTerrainCinematic);
			}
		}
	}

	// Token: 0x06003FA7 RID: 16295 RVA: 0x001118DC File Offset: 0x0010FADC
	private void CheckTravel()
	{
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			this.SendFunnels();
		}
		if (this.CinematicMode)
		{
			GameController.instance.GuiMain.EnableKinematic(false);
			GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(false);
		}
		this.Spawn();
		if (this.ApplyShake)
		{
			Camera main = Camera.main;
			iTween.ShakePosition(main.gameObject, iTween.Hash(new object[]
			{
				"amount",
				Vector3.one * 0.05f,
				"time",
				this._timeShake * 0.9f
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

	// Token: 0x06003FA8 RID: 16296 RVA: 0x00111A04 File Offset: 0x0010FC04
	private void TravelCam()
	{
		Camera main = Camera.main;
		CameraTravelSpawner cameraTravelSpawner = main.gameObject.AddComponent<CameraTravelSpawner>();
		if (cameraTravelSpawner)
		{
			cameraTravelSpawner.TimeMovement = this.travelCamera.TimeTravelCamera;
			cameraTravelSpawner.EndPoint = this.travelCamera.EndPositionTravelCamera.position;
			cameraTravelSpawner.EndRotation = this.travelCamera.EndPositionTravelCamera.rotation;
			cameraTravelSpawner.TimeWaiting = Mathf.Max(0f, this._timeReturnCamera - this.travelCamera.TimeTravelCamera * 2f);
		}
	}

	// Token: 0x06003FA9 RID: 16297 RVA: 0x00111A94 File Offset: 0x0010FC94
	private void Spawn()
	{
		this._soundResult = MasterAudio.PlaySound3DAtTransform("GPAppearIsland", null, 1f, null, 0f, null, false, false);
		float num = 0f;
		bool flag = true;
		for (int i = 0; i < this.objectsToSpawn.Count; i++)
		{
			SpawnObjectsWithMovement.SpawnObjectWithTime spawnObjectWithTime = this.objectsToSpawn[i];
			if (spawnObjectWithTime.spawner != null)
			{
				MovementAfterSpawnObject movementAfterSpawnObject = spawnObjectWithTime.spawner.AddComponent<MovementAfterSpawnObject>();
				movementAfterSpawnObject.delaySpawn = spawnObjectWithTime.delaySpawn;
				movementAfterSpawnObject.timeMovement = spawnObjectWithTime.timeMovement;
				movementAfterSpawnObject.ApplyRotation = spawnObjectWithTime.ApplyRotation;
				float b = spawnObjectWithTime.timeMovement + spawnObjectWithTime.delaySpawn;
				if (flag)
				{
					flag = false;
					num = spawnObjectWithTime.timeMovement + spawnObjectWithTime.delaySpawn;
				}
				else
				{
					num = Mathf.Max(num, b);
				}
				movementAfterSpawnObject.SetCallbackFinish(new Action(this.FinishMovement));
				if (spawnObjectWithTime.startPoint != null && spawnObjectWithTime.endPoint != null)
				{
					movementAfterSpawnObject.points.Add(spawnObjectWithTime.startPoint);
					movementAfterSpawnObject.points.Add(spawnObjectWithTime.endPoint);
				}
				else
				{
					Debug.Log("Errorrrr falta asignar los puntos en " + spawnObjectWithTime.spawner.name);
				}
			}
			else
			{
				Debug.Log("Errorrrr falta asignar spawner ");
			}
		}
		this._timeReturnCamera = num;
		this._timeShake = this._timeReturnCamera;
	}

	// Token: 0x06003FAA RID: 16298 RVA: 0x00111C0C File Offset: 0x0010FE0C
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

	// Token: 0x06003FAB RID: 16299 RVA: 0x00111C78 File Offset: 0x0010FE78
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

	// Token: 0x04003213 RID: 12819
	private bool _firstEnter;

	// Token: 0x04003214 RID: 12820
	public bool DisableInputs = true;

	// Token: 0x04003215 RID: 12821
	public SpawnObjectsWithMovement.ObjectToDestroy ObjectsToDestroy;

	// Token: 0x04003216 RID: 12822
	public List<SpawnObjectsWithMovement.SpawnObjectWithTime> objectsToSpawn = new List<SpawnObjectsWithMovement.SpawnObjectWithTime>();

	// Token: 0x04003217 RID: 12823
	public SpawnObjectsWithMovement.TravelCamera travelCamera;

	// Token: 0x04003218 RID: 12824
	public bool CinematicMode;

	// Token: 0x04003219 RID: 12825
	public bool ApplyShake = true;

	// Token: 0x0400321A RID: 12826
	private SpawnObjectsWithMovement.TypeTriggerSpawn _typeTriggerSpawn;

	// Token: 0x0400321B RID: 12827
	private int _numObjectsDestroyed;

	// Token: 0x0400321C RID: 12828
	private int _numObjectsSpawned;

	// Token: 0x0400321D RID: 12829
	private float _timeShake;

	// Token: 0x0400321E RID: 12830
	private float _timeReturnCamera;

	// Token: 0x0400321F RID: 12831
	private PlaySoundResult _soundResult;

	// Token: 0x04003220 RID: 12832
	private ResetPlayer _sea;

	// Token: 0x020008CD RID: 2253
	[Serializable]
	public class SpawnObjectWithTime
	{
		// Token: 0x04003221 RID: 12833
		public GameObject spawner;

		// Token: 0x04003222 RID: 12834
		public float delaySpawn = 2f;

		// Token: 0x04003223 RID: 12835
		public float timeMovement = 2f;

		// Token: 0x04003224 RID: 12836
		public Transform startPoint;

		// Token: 0x04003225 RID: 12837
		[HideInInspector]
		public Transform endPoint;

		// Token: 0x04003226 RID: 12838
		public bool ApplyRotation;
	}

	// Token: 0x020008CE RID: 2254
	[Serializable]
	public class ObjectToDestroy
	{
		// Token: 0x04003227 RID: 12839
		public bool allObjectsToDestroy = true;

		// Token: 0x04003228 RID: 12840
		public int numObjToDestroy = 1;

		// Token: 0x04003229 RID: 12841
		public List<GameObject> objectsToDestroy = new List<GameObject>();
	}

	// Token: 0x020008CF RID: 2255
	[Serializable]
	public class TravelCamera
	{
		// Token: 0x0400322A RID: 12842
		public float TimeTravelCamera = 2f;

		// Token: 0x0400322B RID: 12843
		public Transform EndPositionTravelCamera;
	}

	// Token: 0x020008D0 RID: 2256
	public enum TypeTriggerSpawn
	{
		// Token: 0x0400322D RID: 12845
		ACTIVATION,
		// Token: 0x0400322E RID: 12846
		DESTRUCTION
	}
}
