using System;
using UnityEngine;

// Token: 0x02000A95 RID: 2709
public class HighScoreCheckPoint : MonoBehaviour
{
	// Token: 0x0600500D RID: 20493 RVA: 0x0016CB5C File Offset: 0x0016AD5C
	public void Init(int wayPoint, bool doAnimation = false)
	{
		this._wayPoint = wayPoint;
		this._state = HighScoreCheckPoint.AnimationState.OUT;
		this.ReachedLabel.SetKey("tid_high_score_reach_next_waypoint", false, new string[]
		{
			PrototypeHelper.FormatValueWithPoints(wayPoint)
		});
		this.GemSprite.spriteName = GameData.Instance.GetWayPointSprite(wayPoint);
		if (doAnimation)
		{
			this.GemSprite.gameObject.SetActive(true);
			this.CheckSprite.gameObject.SetActive(false);
		}
		else if (UserState.Instance.IsWaypointCleared(wayPoint))
		{
			this.GemSprite.gameObject.SetActive(false);
			this.CheckSprite.gameObject.SetActive(true);
		}
		else
		{
			this.GemSprite.gameObject.SetActive(true);
			this.CheckSprite.gameObject.SetActive(false);
			this.ScoreLabel.gameObject.SetActive(true);
			this.ScoreLabel.SetText("+" + PrototypeHelper.FormatValueWithPoints(GameData.Instance.GetGoldRewardFastTrack(this._wayPoint)), false);
		}
	}

	// Token: 0x0600500E RID: 20494 RVA: 0x0016CC70 File Offset: 0x0016AE70
	public void AnimateWayPoint(int i, Action<int> callback)
	{
		this._index = i;
		this._callback = callback;
		this._time = 0f;
		this._state = HighScoreCheckPoint.AnimationState.START;
	}

	// Token: 0x0600500F RID: 20495 RVA: 0x0016CCA0 File Offset: 0x0016AEA0
	private void Update()
	{
		switch (this._state)
		{
		case HighScoreCheckPoint.AnimationState.START:
			this._time += Time.deltaTime;
			if (this._time >= this._timeToShowParticles)
			{
				this._state = HighScoreCheckPoint.AnimationState.PARTICLES;
			}
			break;
		case HighScoreCheckPoint.AnimationState.PARTICLES:
		{
			this.GemSprite.gameObject.SetActive(false);
			this.CheckSprite.gameObject.SetActive(true);
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FRUIT_GUI, this.CheckSprite.transform.position, -1);
			if (gameObject != null)
			{
				gameObject.transform.parent = this.CheckSprite.transform;
				gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
			}
			this._time = 0f;
			this._state = HighScoreCheckPoint.AnimationState.SHOW_INFO;
			break;
		}
		case HighScoreCheckPoint.AnimationState.SHOW_INFO:
			this._time += Time.deltaTime;
			if (this._time >= this._timeToWaitChangeImages)
			{
				this.ShowInfoParticleInfo();
				this._time = 0f;
				this._state = HighScoreCheckPoint.AnimationState.FINISH;
			}
			break;
		case HighScoreCheckPoint.AnimationState.FINISH:
			this._time += Time.deltaTime;
			if (this._time >= this._timeToWaitNextPoint)
			{
				if (this._callback != null)
				{
					this._callback(this._index);
				}
				this._time = 0f;
				this._state = HighScoreCheckPoint.AnimationState.OUT;
			}
			break;
		}
	}

	// Token: 0x06005010 RID: 20496 RVA: 0x0016CE28 File Offset: 0x0016B028
	public void ShowInfoParticleInfo()
	{
		Vector3 position = this.CheckSprite.transform.position;
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load("PanelFeedDragon2"), position, Quaternion.identity) as GameObject;
		gameObject.transform.parent = this.rootGO.transform;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer4);
		gameObject.GetComponentInChildren<UILabel>().SetText("+" + GameData.Instance.GetWayPointReward(this._wayPoint), false);
		gameObject.GetComponentInChildren<UISprite>().spriteName = GameData.Instance.GetWayPointSprite(this._wayPoint);
		UnityEngine.Object.Destroy(gameObject, this._timeToWaitNextPoint);
	}

	// Token: 0x04003FCA RID: 16330
	public GameObject rootGO;

	// Token: 0x04003FCB RID: 16331
	public UILabel ReachedLabel;

	// Token: 0x04003FCC RID: 16332
	public UILabel ScoreLabel;

	// Token: 0x04003FCD RID: 16333
	public UISprite GemSprite;

	// Token: 0x04003FCE RID: 16334
	public UISprite CheckSprite;

	// Token: 0x04003FCF RID: 16335
	private HighScoreCheckPoint.AnimationState _state;

	// Token: 0x04003FD0 RID: 16336
	private float _time;

	// Token: 0x04003FD1 RID: 16337
	private float _timeToShowParticles = 0.4f;

	// Token: 0x04003FD2 RID: 16338
	private float _timeToWaitChangeImages = 0.2f;

	// Token: 0x04003FD3 RID: 16339
	private float _timeToWaitNextPoint = 0.4f;

	// Token: 0x04003FD4 RID: 16340
	private Action<int> _callback;

	// Token: 0x04003FD5 RID: 16341
	private int _index;

	// Token: 0x04003FD6 RID: 16342
	private int _wayPoint;

	// Token: 0x02000A96 RID: 2710
	private enum AnimationState
	{
		// Token: 0x04003FD8 RID: 16344
		START,
		// Token: 0x04003FD9 RID: 16345
		PARTICLES,
		// Token: 0x04003FDA RID: 16346
		SHOW_INFO,
		// Token: 0x04003FDB RID: 16347
		FINISH,
		// Token: 0x04003FDC RID: 16348
		OUT
	}
}
