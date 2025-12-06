using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

// Token: 0x02000C1B RID: 3099
public class Podium : MonoBehaviour
{
	// Token: 0x06005CC3 RID: 23747 RVA: 0x001A76E8 File Offset: 0x001A58E8
	private void Start()
	{
		PodiumCreator podiumCreator = UnityEngine.Object.FindObjectOfType<PodiumCreator>();
		this.CharactersLocator = new GameObject[4];
		this.CharactersLocator[0] = podiumCreator.GoldMedalLocator;
		this.CharactersLocator[1] = podiumCreator.SilverMedalLocator;
		this.CharactersLocator[2] = podiumCreator.BronzeMedalLocator;
		this.CharactersLocator[3] = podiumCreator.WoodMedalLocator;
		this.box = podiumCreator.Box;
		if (NetworkGameInfo.Instance != null && !GameData.Instance.IsAnyTournamentActive() && this.ButtonPlayAgain != null)
		{
			this.ButtonPlayAgain.isEnabled = false;
		}
		this.SetupInfo();
		List<Pair<int, int>> ranking = NetworkGameInfo.Instance.Ranking;
		if (ranking == null || ranking.Count.Equals(0))
		{
			return;
		}
		ranking.Sort((Pair<int, int> p1, Pair<int, int> p2) => p1.Second.CompareTo(p2.Second));
		this._characters = new GameObject[ranking.Count];
		for (int i = 0; i < this._characters.Length; i++)
		{
			int num = NetworkGameInfo.Instance.Dragons[ranking[i].First];
			int selectedSkin = NetworkGameInfo.Instance.Skins[ranking[i].First];
			DragonPrefabReferenceHelper.SetupDragonAndSkin(ref num, ref selectedSkin);
			this._characters[i] = (UnityEngine.Object.Instantiate(Resources.Load(GameData.Instance.GetDragonById(num).PrefabGUIName)) as GameObject);
			this._characters[i].GetComponent<SkinEffect>().LoadDefaultShader = true;
			this._characters[i].GetComponent<SkinEffect>().ApplySkin(num, selectedSkin, 1);
			this._characters[i].transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("Default"));
		}
		this._characters[0].tag = "Player";
		this.PlaceCharacters();
		this.AnimateCharacters();
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.25f);
		MasterAudio.StartPlaylist("MultiplayerPodium");
		this.playerName = HttpConnectionManager.Instance.GetUserName();
		this.nameLabel.SetText(this.playerName, false);
	}

	// Token: 0x06005CC4 RID: 23748 RVA: 0x001A7908 File Offset: 0x001A5B08
	public void EnableButtons(bool enable)
	{
		if (this.ButtonFriend1 != null)
		{
			this.ButtonFriend1.isEnabled = enable;
		}
		if (this.ButtonFriend2 != null)
		{
			this.ButtonFriend2.isEnabled = enable;
		}
		if (this.ButtonFriend3 != null)
		{
			this.ButtonFriend3.isEnabled = enable;
		}
		if (this.ButtonFriend4 != null)
		{
			this.ButtonFriend4.isEnabled = enable;
		}
		if (this.ButtonPlayAgain != null)
		{
			this.ButtonPlayAgain.isEnabled = enable;
		}
		if (this.CloseButton != null)
		{
			this.CloseButton.isEnabled = enable;
		}
		if (this.ButtonNext != null)
		{
			this.ButtonNext.isEnabled = enable;
		}
	}

	// Token: 0x06005CC5 RID: 23749 RVA: 0x001A79E0 File Offset: 0x001A5BE0
	private void SetupInfo()
	{
		int num = (NetworkGameInfo.Instance.RankingPos == -1) ? 4 : NetworkGameInfo.Instance.RankingPos;
		this.positionLabel.SetKey(DLUtils.GetPositionString(num), false);
		this.SetMedalSprite(num);
		MultiplayerRewardData multiplayerRewardData = UserState.Instance.SetupTournamentRewardData(num);
		this.goldLabel.GetComponent<UILabel>().SetText("+" + PrototypeHelper.FormatValueWithPoints(multiplayerRewardData.RewardResource.Value), false);
		this.pointsLabel.SetText("+" + PrototypeHelper.FormatValueWithPoints(multiplayerRewardData.Points), false);
		bool winnerReceivedGem = NetworkGameInfo.Instance.WinnerReceivedGem;
		this.gemsLabel.SetText((!winnerReceivedGem) ? "0" : "1", false);
		base.StartCoroutine(this.StartGemAnimation(winnerReceivedGem, num));
		foreach (Pair<int, int> pair in NetworkGameInfo.Instance.Ranking)
		{
			bool user = pair.Second == num;
			if (pair.Second == 1)
			{
				this.first.SetInfoAndColor(pair.First, user);
				this.first.playerName = NetworkGameInfo.Instance.NameByID[pair.First];
				this.first.playerID = NetworkGameInfo.Instance.BackendByID[pair.First];
				this.first.levelPlayer = NetworkGameInfo.Instance.Levels[pair.First];
			}
			if (pair.Second == 2)
			{
				this.second.SetInfoAndColor(pair.First, user);
				this.second.playerName = NetworkGameInfo.Instance.NameByID[pair.First];
				this.second.playerID = NetworkGameInfo.Instance.BackendByID[pair.First];
				this.second.levelPlayer = NetworkGameInfo.Instance.Levels[pair.First];
			}
			if (pair.Second == 3)
			{
				this.third.SetInfoAndColor(pair.First, user);
				this.third.playerName = NetworkGameInfo.Instance.NameByID[pair.First];
				this.third.playerID = NetworkGameInfo.Instance.BackendByID[pair.First];
				this.third.levelPlayer = NetworkGameInfo.Instance.Levels[pair.First];
			}
			if (pair.Second == 4)
			{
				this.fourth.SetInfoAndColor(pair.First, user);
				this.fourth.playerName = NetworkGameInfo.Instance.NameByID[pair.First];
				this.fourth.playerID = NetworkGameInfo.Instance.BackendByID[pair.First];
				this.fourth.levelPlayer = NetworkGameInfo.Instance.Levels[pair.First];
			}
			else if (pair.Second == 5)
			{
			}
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(new Action(this.GoToNodeMap), true);
		}
	}

	// Token: 0x06005CC6 RID: 23750 RVA: 0x001A7D54 File Offset: 0x001A5F54
	private void SetUIAnimation()
	{
		this.frameGems.GetComponent<UISprite>().alpha = 0f;
		this.MoveUIAnimation(this.frameName, 0.4f, 2.5f);
		this.MoveUIAnimation(this.framePosition, 0.4f, 2.6f);
		this.MoveUIAnimation(this.framePoints, 0.4f, 2.7f);
		this.MoveUIAnimation(this.frameGold, 0.4f, 2.8f);
	}

	// Token: 0x06005CC7 RID: 23751 RVA: 0x001A7DD0 File Offset: 0x001A5FD0
	private void SetGemsAnimation()
	{
		TweenAlpha tweenAlpha = TweenAlpha.Begin(this.frameGems, 0.05f, 1f);
		tweenAlpha.method = UITweener.Method.EaseOut;
		tweenAlpha.from = 0f;
		tweenAlpha.delay = 0.1f;
		this.MoveUIAnimation(this.frameGems, 0.4f, 0.1f);
	}

	// Token: 0x06005CC8 RID: 23752 RVA: 0x001A7E28 File Offset: 0x001A6028
	private void MoveUIAnimation(GameObject frame, float time, float delay)
	{
		frame.transform.localPosition = new Vector3((float)this.frameName.GetComponent<UISprite>().width, frame.transform.localPosition.y);
		TweenPosition tweenPosition = TweenPosition.Begin(frame, time, new Vector3(0f, frame.transform.localPosition.y));
		tweenPosition.method = UITweener.Method.EaseOut;
		tweenPosition.from = new Vector3((float)this.frameName.GetComponent<UISprite>().width, frame.transform.localPosition.y);
		tweenPosition.delay = delay;
	}

	// Token: 0x06005CC9 RID: 23753 RVA: 0x001A7ECC File Offset: 0x001A60CC
	private void SetMedalSprite(int ranking)
	{
		switch (ranking)
		{
		case 1:
			this.medalSprite.spriteName = "ic-medal1-gold";
			break;
		case 2:
			this.medalSprite.spriteName = "ic-medal2-silver";
			break;
		case 3:
			this.medalSprite.spriteName = "ic-medal3-bronze";
			break;
		default:
			this.medalSprite.spriteName = "ic-medal4-wood";
			break;
		}
	}

	// Token: 0x06005CCA RID: 23754 RVA: 0x001A7F48 File Offset: 0x001A6148
	public void ShowAddFriends()
	{
		this.showed = !this.showed;
		if (!this.first.playerName.Equals(this.playerName))
		{
			this.first.gameObject.SetActive(this.showed);
			this.first.Init();
		}
		if (!this.second.playerName.Equals(this.playerName))
		{
			this.second.gameObject.SetActive(this.showed);
			this.second.Init();
		}
		if (!this.third.playerName.Equals(this.playerName))
		{
			this.third.gameObject.SetActive(this.showed);
			this.third.Init();
		}
		if (!this.fourth.playerName.Equals(this.playerName))
		{
			this.fourth.gameObject.SetActive(this.showed);
			this.fourth.Init();
		}
	}

	// Token: 0x06005CCB RID: 23755 RVA: 0x001A8054 File Offset: 0x001A6254
	private void PlaceCharacters()
	{
		int num = 0;
		while (num < this._characters.Length && num < this.CharactersLocator.Length)
		{
			if (this._characters[num] != null && this.CharactersLocator[num] != null)
			{
				this._characters[num].transform.position = this.CharactersLocator[num].transform.position;
				this._characters[num].transform.rotation = this.CharactersLocator[num].transform.rotation;
			}
			num++;
		}
	}

	// Token: 0x06005CCC RID: 23756 RVA: 0x001A80F8 File Offset: 0x001A62F8
	private void AnimateCharacters()
	{
		int num = 0;
		while (num < this._characters.Length && num < this.AnimationTimes.Length)
		{
			if (this.AnimationTimes[num] > 0f)
			{
				base.StartCoroutine(this.AnimateCharacter(this._characters[num], this.AnimationTimes[num]));
			}
			num++;
		}
	}

	// Token: 0x06005CCD RID: 23757 RVA: 0x001A815C File Offset: 0x001A635C
	private IEnumerator AnimateCharacter(GameObject character, float time)
	{
		if (character != null)
		{
			Animator animator = character.GetComponentInChildren<Animator>();
			if (animator != null)
			{
				for (;;)
				{
					yield return new WaitForSeconds(UnityEngine.Random.Range(time, time * 2f));
					animator.SetTrigger("LevelUp");
				}
			}
		}
		yield break;
	}

	// Token: 0x06005CCE RID: 23758 RVA: 0x001A818C File Offset: 0x001A638C
	private IEnumerator StartGemAnimation(bool hasGem, int rankingPos)
	{
		this.SetUIAnimation();
		yield return new WaitForSeconds(4f);
		this.DestroyBox(hasGem);
		if (hasGem && rankingPos == 1)
		{
			this.SetGemsAnimation();
		}
		yield break;
	}

	// Token: 0x06005CCF RID: 23759 RVA: 0x001A81C4 File Offset: 0x001A63C4
	public void PlayAgain()
	{
		if (UserState.Instance.HasNoLives)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives(new Action(this.GoToNodeMap));
		}
		else
		{
			this.EnableButtons(false);
			UIController.Instance.UnRegisterBackButton();
			MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
			NetworkGameInfo.Instance.ClearGameObjects();
			base.StartCoroutine(this.onReplayClicked(true));
		}
	}

	// Token: 0x06005CD0 RID: 23760 RVA: 0x001A8238 File Offset: 0x001A6438
	public void PlayNext()
	{
		UIController.Instance.UnRegisterBackButton();
		this.EnableButtons(false);
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		NetworkGameInfo.Instance.ClearGameObjects();
		SharedDataDragon.Instance.OpenPopupAfterEvent(true);
		SharedDataDragon.Instance.OpenMultiplayerLobby();
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x06005CD1 RID: 23761 RVA: 0x001A8290 File Offset: 0x001A6490
	public void GoToNodeMap()
	{
		UIController.Instance.LockBackButton();
		this.EnableButtons(false);
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		NetworkGameInfo.Instance.ClearGameObjects();
		SharedDataDragon.Instance.OpenPopupAfterEvent(true);
		ServiceLocator.Instance.LoadInitScreen(false);
	}

	// Token: 0x06005CD2 RID: 23762 RVA: 0x001A82E0 File Offset: 0x001A64E0
	private void DestroyBox(bool giveGem)
	{
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle box break"), this.box.transform.position, Quaternion.LookRotation(Vector3.up)), 3f);
		this.SpawnSmoke();
		if (giveGem)
		{
			this.SpawnGem();
		}
		UnityEngine.Object.Destroy(this.box);
	}

	// Token: 0x06005CD3 RID: 23763 RVA: 0x001A8340 File Offset: 0x001A6540
	private void SpawnSmoke()
	{
		UnityEngine.Object.Instantiate(Resources.Load("PFX_CartoonSpawn_small"), this.box.transform.position, Quaternion.identity);
	}

	// Token: 0x06005CD4 RID: 23764 RVA: 0x001A8374 File Offset: 0x001A6574
	private void SpawnGem()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("Collectable_Gem", ResourcesFolderPathHelper.COLLECTABLES))) as GameObject;
		gameObject.name = "FakeGem";
		gameObject.GetComponent<CollectableGem>().enabled = false;
		gameObject.transform.position = this.box.transform.position;
		gameObject.transform.localRotation = Quaternion.Euler(51.86f, -22f, 0f);
	}

	// Token: 0x06005CD5 RID: 23765 RVA: 0x001A83F4 File Offset: 0x001A65F4
	private IEnumerator onReplayClicked(bool showAnimation = true)
	{
		HeartLivesTime heartLivesTime = this.heartsGameObject.GetComponent<HeartLivesTime>();
		GameObject movingLife = heartLivesTime.GetHeartsForFade();
		yield return new WaitForSeconds(this._timeToStartHeartAnimation);
		TweenAlpha.Begin(movingLife, this._timeToFadeHeartPlusAnimation, 1f);
		yield return new WaitForSeconds(this._timeToFadeHeartPlusAnimation);
		float _timeTowait = (this._timeToMoveHeartAnimationWhileScaling <= 0f) ? 0f : Mathf.Min(this._timeToMoveHeartAnimationWhileScaling, this._timeToMoveHeartAnimation);
		iTween.ScaleTo(movingLife, iTween.Hash(new object[]
		{
			"scale",
			this._scaleHeart,
			"time",
			this._timeToMoveHeartAnimation * 0.5f,
			"easetype",
			"linear",
			"looptype",
			"pingPong"
		}));
		yield return new WaitForSeconds(_timeTowait);
		float _finalTimetoMove = this._timeToMoveHeartAnimation - _timeTowait;
		Vector3 finalPosition = this.ButtonPlayAgain.transform.position;
		iTween.MoveTo(movingLife, iTween.Hash(new object[]
		{
			"position",
			finalPosition,
			"time",
			_finalTimetoMove,
			"islocal",
			false,
			"easetype",
			"linear"
		}));
		yield return new WaitForSeconds(_finalTimetoMove);
		GameObject particle = UnityEngine.Object.Instantiate<GameObject>(this.particleToExplodeHeart);
		particle.transform.parent = movingLife.transform;
		particle.transform.ChangeLayerAndChildrens(movingLife.layer);
		particle.transform.localPosition = new Vector3(0f, 0f, -50f);
		particle.transform.localScale = new Vector3(1f, 1f, 1f);
		particle.transform.localRotation = Quaternion.identity;
		TweenAlpha.Begin(movingLife, 0.2f, 0f);
		yield return new WaitForSeconds(this._timeToExplodeHeartAnimation + 0.4f);
		heartLivesTime.ReleaseHeartsForFade();
		if (particle != null)
		{
			UnityEngine.Object.Destroy(particle);
		}
		ServiceLocator.Instance.LoadingManager.LoadLevel("MultiplayerLobbyMatchmaking4Players");
		yield break;
	}

	// Token: 0x04004D78 RID: 19832
	private const float kWaitTimeBeforeChangingScene = 0.4f;

	// Token: 0x04004D79 RID: 19833
	public GameObject[] CharactersLocator;

	// Token: 0x04004D7A RID: 19834
	public float[] AnimationTimes;

	// Token: 0x04004D7B RID: 19835
	private GameObject[] _characters;

	// Token: 0x04004D7C RID: 19836
	public GameObject frameName;

	// Token: 0x04004D7D RID: 19837
	public GameObject framePosition;

	// Token: 0x04004D7E RID: 19838
	public GameObject framePoints;

	// Token: 0x04004D7F RID: 19839
	public GameObject frameGold;

	// Token: 0x04004D80 RID: 19840
	public GameObject frameGems;

	// Token: 0x04004D81 RID: 19841
	public UILabel nameLabel;

	// Token: 0x04004D82 RID: 19842
	public UILabel positionLabel;

	// Token: 0x04004D83 RID: 19843
	public UISprite medalSprite;

	// Token: 0x04004D84 RID: 19844
	public UILabel pointsLabel;

	// Token: 0x04004D85 RID: 19845
	public UILabel goldLabel;

	// Token: 0x04004D86 RID: 19846
	public UILabel gemsLabel;

	// Token: 0x04004D87 RID: 19847
	public GameObject box;

	// Token: 0x04004D88 RID: 19848
	public UIButton ButtonNext;

	// Token: 0x04004D89 RID: 19849
	public UIButton ButtonPlayAgain;

	// Token: 0x04004D8A RID: 19850
	public UIButton CloseButton;

	// Token: 0x04004D8B RID: 19851
	public UIButton ButtonFriend1;

	// Token: 0x04004D8C RID: 19852
	public UIButton ButtonFriend2;

	// Token: 0x04004D8D RID: 19853
	public UIButton ButtonFriend3;

	// Token: 0x04004D8E RID: 19854
	public UIButton ButtonFriend4;

	// Token: 0x04004D8F RID: 19855
	public GameObject blocker;

	// Token: 0x04004D90 RID: 19856
	public PodiumAddFriend first;

	// Token: 0x04004D91 RID: 19857
	public PodiumAddFriend second;

	// Token: 0x04004D92 RID: 19858
	public PodiumAddFriend third;

	// Token: 0x04004D93 RID: 19859
	public PodiumAddFriend fourth;

	// Token: 0x04004D94 RID: 19860
	private UILabel _playerLabel;

	// Token: 0x04004D95 RID: 19861
	public string playerName;

	// Token: 0x04004D96 RID: 19862
	public GameObject particleToExplodeHeart;

	// Token: 0x04004D97 RID: 19863
	public GameObject heartsGameObject;

	// Token: 0x04004D98 RID: 19864
	private bool showed;

	// Token: 0x04004D99 RID: 19865
	public float _timeToStartHeartAnimation = 0.01f;

	// Token: 0x04004D9A RID: 19866
	public float _timeToFadeHeartPlusAnimation = 0.2f;

	// Token: 0x04004D9B RID: 19867
	public float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	// Token: 0x04004D9C RID: 19868
	public float _timeToMoveHeartAnimation = 0.5f;

	// Token: 0x04004D9D RID: 19869
	public float _timeToExplodeHeartAnimation = 0.3f;

	// Token: 0x04004D9E RID: 19870
	public Vector3 _scaleHeart = new Vector3(3f, 3f, 3f);
}
