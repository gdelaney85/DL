using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A97 RID: 2711
public class HighScoreCheckPointsController : MonoBehaviour
{
	// Token: 0x06005012 RID: 20498 RVA: 0x0016CF0C File Offset: 0x0016B10C
	public void DestroyCheckPoints()
	{
		for (int i = 0; i < this._objects.Count; i++)
		{
			NGUITools.Destroy(this._objects[i]);
		}
		this._objects.Clear();
		this._wayPointsGOList.Clear();
	}

	// Token: 0x06005013 RID: 20499 RVA: 0x0016CF5C File Offset: 0x0016B15C
	public void Init()
	{
		this._needToBeCentered = false;
		this._canBeCentered = false;
		this._objects.Clear();
		this._wayPointsGOList.Clear();
		this._objectToCenter = null;
		this._msus = UserState.Instance.GetCurrentMicroSerie();
		this._grid = this.parentGO.GetComponent<UIGrid>();
		this._center = this.parentGO.GetComponent<UICenterOnChild>();
		if (this._center != null)
		{
			this._center.enabled = false;
		}
		if (this._grid != null)
		{
			List<int> microLevelWaypoints = UserState.Instance.GetMicroLevelWaypoints();
			for (int i = 0; i < microLevelWaypoints.Count; i++)
			{
				this.CreateNewWayPoint(microLevelWaypoints[i]);
			}
			this._grid.repositionNow = true;
			this._grid.Reposition();
			this.scrollView.ResetPosition();
			if (this._msus.WaypointsCleared > 0)
			{
				this.AnimateClearedWayPoints(-1);
			}
			else if (this._needToBeCentered)
			{
				this._canBeCentered = true;
			}
		}
	}

	// Token: 0x06005014 RID: 20500 RVA: 0x0016D074 File Offset: 0x0016B274
	private void Update()
	{
		if (this._canBeCentered && this._center != null && this._objectToCenter != null)
		{
			this._center.enabled = true;
			this._center.CenterOn(this._objectToCenter.transform);
			this._center.onFinished = new SpringPanel.OnFinished(this.DisableCenterOnChild);
		}
	}

	// Token: 0x06005015 RID: 20501 RVA: 0x0016D0E8 File Offset: 0x0016B2E8
	private void DisableCenterOnChild()
	{
		this._center.enabled = false;
		this._canBeCentered = false;
	}

	// Token: 0x06005016 RID: 20502 RVA: 0x0016D100 File Offset: 0x0016B300
	private void CreateNewWayPoint(int wayPoint)
	{
		GameObject gameObject = NGUITools.AddChild(this.parentGO, this.checkPoingGO);
		if (gameObject != null)
		{
			this._objects.Add(gameObject);
			gameObject.name = "Checkpoint " + wayPoint;
			gameObject.SetActive(true);
			HighScoreCheckPoint component = gameObject.GetComponent<HighScoreCheckPoint>();
			if (this._msus.WaypointsCleared > 0)
			{
				if (this._msus.WhichWaypointsCleared.Contains(wayPoint))
				{
					component.Init(wayPoint, true);
					this._wayPointsGOList.Add(component);
					if (this.CheckIfNeedToBeCentered(wayPoint))
					{
						this._needToBeCentered = true;
					}
					return;
				}
			}
			else if (UserState.Instance.IsWaypointCleared(wayPoint) && this.CheckIfNeedToBeCentered(wayPoint))
			{
				this._objectToCenter = gameObject;
				this._needToBeCentered = true;
			}
			component.Init(wayPoint, false);
		}
	}

	// Token: 0x06005017 RID: 20503 RVA: 0x0016D1E4 File Offset: 0x0016B3E4
	private bool CheckIfNeedToBeCentered(int i)
	{
		int num = UserState.Instance.GetMicroLevelWaypoints().IndexOf(i);
		return num > 2;
	}

	// Token: 0x06005018 RID: 20504 RVA: 0x0016D208 File Offset: 0x0016B408
	private void AnimateClearedWayPoints(int currentAnimatedWayPoint = -1)
	{
		if (this == null)
		{
			return;
		}
		currentAnimatedWayPoint++;
		if (currentAnimatedWayPoint < this._wayPointsGOList.Count)
		{
			if (this._center != null && this._wayPointsGOList[currentAnimatedWayPoint] != null && this._needToBeCentered)
			{
				this._center.enabled = true;
				this._center.CenterOn(this._wayPointsGOList[currentAnimatedWayPoint].transform);
				this._center.onFinished = new SpringPanel.OnFinished(this.DisableCenterOnChild);
			}
			this._wayPointsGOList[currentAnimatedWayPoint].AnimateWayPoint(currentAnimatedWayPoint, new Action<int>(this.AnimateClearedWayPoints));
		}
	}

	// Token: 0x04003FDD RID: 16349
	public UIScrollView scrollView;

	// Token: 0x04003FDE RID: 16350
	public GameObject checkPoingGO;

	// Token: 0x04003FDF RID: 16351
	public GameObject parentGO;

	// Token: 0x04003FE0 RID: 16352
	private bool _needToBeCentered;

	// Token: 0x04003FE1 RID: 16353
	private bool _canBeCentered;

	// Token: 0x04003FE2 RID: 16354
	private GameObject _objectToCenter;

	// Token: 0x04003FE3 RID: 16355
	private MicroSeriesUserState _msus;

	// Token: 0x04003FE4 RID: 16356
	private List<GameObject> _objects = new List<GameObject>();

	// Token: 0x04003FE5 RID: 16357
	private List<HighScoreCheckPoint> _wayPointsGOList = new List<HighScoreCheckPoint>();

	// Token: 0x04003FE6 RID: 16358
	private UICenterOnChild _center;

	// Token: 0x04003FE7 RID: 16359
	private UIGrid _grid;
}
