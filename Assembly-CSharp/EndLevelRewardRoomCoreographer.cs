using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000A64 RID: 2660
public class EndLevelRewardRoomCoreographer : MonoBehaviour
{
	// Token: 0x06004E4C RID: 20044 RVA: 0x001612A4 File Offset: 0x0015F4A4
	private void Reset()
	{
		this.tapSkipLabel.gameObject.SetActive(false);
		this.wellDoneParent.GetComponent<TweenScale>().ResetToBeginning();
		this.wellDoneParent.GetComponent<TweenPosition>().ResetToBeginning();
		this.wellDoneLabel.GetComponent<TweenPosition>().ResetToBeginning();
		this.wellDoneLabel.GetComponent<TweenScale>().ResetToBeginning();
		this.wonLabel.gameObject.SetActive(false);
		this.particle.GetComponent<ParticleSystem>().Stop();
		this.particleConfeti.GetComponent<ParticleSystem>().Stop();
		this.wellDoneParent.GetComponent<TweenScale>().PlayForward();
		this._rewards.Clear();
		for (int i = 0; i < this.grid.transform.childCount; i++)
		{
			if (this.grid.transform.GetChild(i) != this.cell.transform)
			{
				UnityEngine.Object.Destroy(this.grid.transform.GetChild(i).gameObject);
			}
		}
	}

	// Token: 0x06004E4D RID: 20045 RVA: 0x001613B0 File Offset: 0x0015F5B0
	private void Start()
	{
		UIController.Instance.LockBackButton();
		this.Reset();
		this.wellDoneParent.GetComponent<TweenScale>().PlayForward();
		base.StartCoroutine(this.AppearConfeti());
	}

	// Token: 0x06004E4E RID: 20046 RVA: 0x001613EC File Offset: 0x0015F5EC
	public void OnWellDoneDownAppearFinish()
	{
		this.wellDoneParent.GetComponent<TweenRelativePosition>().SetInfo();
		this.wellDoneParent.GetComponent<TweenPosition>().PlayForward();
		this.wellDoneLabel.GetComponent<TweenScale>().PlayForward();
	}

	// Token: 0x06004E4F RID: 20047 RVA: 0x0016142C File Offset: 0x0015F62C
	public void OnWellDownInPosition()
	{
		this.particle.gameObject.SetActive(true);
		this.particleConfeti.gameObject.SetActive(true);
		this.particleConfeti.GetComponent<ParticleSystem>().Play();
		this.particle.GetComponent<ParticleSystem>().Play();
		base.StartCoroutine(this.WaitAndAppear());
	}

	// Token: 0x06004E50 RID: 20048 RVA: 0x00161488 File Offset: 0x0015F688
	public void OnAppearRewards()
	{
		this.AppearGridRewards();
	}

	// Token: 0x06004E51 RID: 20049 RVA: 0x00161490 File Offset: 0x0015F690
	private IEnumerator WaitAndAppear()
	{
		yield return new WaitForSeconds(1f);
		this.wonLabel.gameObject.SetActive(true);
		this.OnAppearRewards();
		yield break;
	}

	// Token: 0x06004E52 RID: 20050 RVA: 0x001614AC File Offset: 0x0015F6AC
	private IEnumerator AppearConfeti()
	{
		yield return new WaitForSeconds(0.5f);
		for (int i = this.confetiParent.childCount - 1; i >= 0; i--)
		{
			this.confetiParent.GetChild(i).gameObject.SetActive(true);
			yield return new WaitForSeconds(0.5f);
		}
		yield return new WaitForSeconds(1.5f);
		UnityEngine.Object.Destroy(this.confetiParent.gameObject);
		yield break;
	}

	// Token: 0x06004E53 RID: 20051 RVA: 0x001614C8 File Offset: 0x0015F6C8
	private IEnumerator WaitAndPopReward()
	{
		yield return new WaitForSeconds(0.5f);
		if (this._rewards[0] != null)
		{
			this._rewards[0].GetComponent<RewardCellController>().EndPosition = this._rewards[0].transform.localPosition;
			this._rewards[0].transform.position = this.DummyAppearReward.transform.position;
			this._rewards[0].GetComponent<RewardCellController>().Init(0.5f * (float)this._rewards.Count);
			MasterAudio.PlaySoundAndForget("EpisodeReward", 1f, null, 0f, null);
			yield return new WaitForSeconds(0.45f * (float)this._rewards.Count * 1.5f);
		}
		for (int i = this._rewards.Count - 1; i > 0; i--)
		{
			if (this._rewards[i] != null)
			{
				this._rewards[i].GetComponent<RewardCellController>().EndPosition = this._rewards[i].transform.localPosition;
				this._rewards[i].transform.position = this.DummyAppearReward.transform.position;
				this._rewards[i].GetComponent<RewardCellController>().Init(0.5f * (float)this._rewards.Count);
				MasterAudio.PlaySoundAndForget("EpisodeReward", 1f, null, 0f, null);
				yield return new WaitForSeconds(0.45f * (float)this._rewards.Count * 1.5f);
			}
		}
		yield break;
	}

	// Token: 0x06004E54 RID: 20052 RVA: 0x001614E4 File Offset: 0x0015F6E4
	private IEnumerator OnEnableTap(float time)
	{
		yield return new WaitForSeconds(time);
		this.tapScreen.enabled = true;
		this.tapSkipLabel.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.TapEndLevel), true);
		}
		yield break;
	}

	// Token: 0x06004E55 RID: 20053 RVA: 0x00161510 File Offset: 0x0015F710
	private void AppearGridRewards()
	{
		for (int i = 0; i < GameRoomRewardController.instance.RewardToOpen; i++)
		{
			GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.cell);
			gameObject.SetActive(true);
			this.grid.Reposition();
			this._rewards.Add(gameObject);
			gameObject.GetComponent<RewardCellController>().reward = GameRoomRewardController.instance.RewardRoom.GetResourceById(i);
			gameObject.transform.localScale = Vector3.zero;
		}
		base.StartCoroutine(this.OnEnableTap((float)this._rewards.Count * 2f));
		base.StartCoroutine(this.WaitAndPopReward());
	}

	// Token: 0x06004E56 RID: 20054 RVA: 0x001615C4 File Offset: 0x0015F7C4
	public void TapEndLevel()
	{
		ServiceLocator.Instance.AllowSync(true);
		DLTrackerHelper.StageCompletedDragons(GameRoomRewardController.instance.GetUsedDragons());
		UserState.Instance.LevelCompleteRewardRoom(GameRoomRewardController.instance.RewardRoom, (int)GameRoomRewardController.instance.GetTime(), GameRoomRewardController.instance.CurrentLife);
		HttpConnectionManager.Instance.UpdateCoinsScore(UserState.Instance.ScoreCoins);
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x06004E57 RID: 20055 RVA: 0x00161634 File Offset: 0x0015F834
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.A))
		{
			this.Reset();
		}
	}

	// Token: 0x04003DAE RID: 15790
	private const float kTimeCoreoReward = 0.5f;

	// Token: 0x04003DAF RID: 15791
	private const float kOffsetTime = 1.5f;

	// Token: 0x04003DB0 RID: 15792
	private const float kTimeMovement = 0.05f;

	// Token: 0x04003DB1 RID: 15793
	public GameObject wellDoneParent;

	// Token: 0x04003DB2 RID: 15794
	public GameObject wellDoneLabel;

	// Token: 0x04003DB3 RID: 15795
	public GameObject wonLabel;

	// Token: 0x04003DB4 RID: 15796
	public GameObject DummyAppearReward;

	// Token: 0x04003DB5 RID: 15797
	public UIGrid grid;

	// Token: 0x04003DB6 RID: 15798
	public GameObject cell;

	// Token: 0x04003DB7 RID: 15799
	public GameObject particle;

	// Token: 0x04003DB8 RID: 15800
	public GameObject particleConfeti;

	// Token: 0x04003DB9 RID: 15801
	public Collider tapScreen;

	// Token: 0x04003DBA RID: 15802
	public UILabel tapSkipLabel;

	// Token: 0x04003DBB RID: 15803
	public Transform confetiParent;

	// Token: 0x04003DBC RID: 15804
	private List<GameObject> _rewards = new List<GameObject>();
}
