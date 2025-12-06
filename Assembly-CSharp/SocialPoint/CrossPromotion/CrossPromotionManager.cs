using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.IO;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	// Token: 0x020004D8 RID: 1240
	public class CrossPromotionManager
	{
		// Token: 0x060028D7 RID: 10455 RVA: 0x000BFAB8 File Offset: 0x000BDCB8
		public CrossPromotionManager(MonoBehaviour behaviour)
		{
			this._behaviour = behaviour;
			this._storage = new PlayerPrefsAttrStorage();
			this._assetsPath = PathsManager.TemporaryCachePath;
			this.Reset();
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060028D8 RID: 10456 RVA: 0x000BFB24 File Offset: 0x000BDD24
		// (set) Token: 0x060028D9 RID: 10457 RVA: 0x000BFB2C File Offset: 0x000BDD2C
		public CrossPromotionData Data
		{
			get
			{
				return this._data;
			}
			private set
			{
				this._data = value;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x000BFB38 File Offset: 0x000BDD38
		// (set) Token: 0x060028DB RID: 10459 RVA: 0x000BFB40 File Offset: 0x000BDD40
		public IAppEvents AppEvents
		{
			get
			{
				return this._appEvents;
			}
			set
			{
				if (this._appEvents != null)
				{
					this.DisconnectAppEvents(this._appEvents);
				}
				this._appEvents = value;
				if (this._appEvents != null)
				{
					this.ConnectAppEvents(this._appEvents);
				}
			}
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000BFB78 File Offset: 0x000BDD78
		private void ConnectAppEvents(IAppEvents appEvents)
		{
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x000BFB7C File Offset: 0x000BDD7C
		private void DisconnectAppEvents(IAppEvents appEvents)
		{
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000BFB80 File Offset: 0x000BDD80
		private void Reset()
		{
			this.DisposePopupTextures();
			this.DisposeIconTexture();
			this.ResetCurrentDownloads();
			this._data = null;
			this._loginTime = 0L;
			this._startTime = 0L;
			this._canOpenPopup = false;
			this._isAutoOpened = false;
			this._assetsReadyCalled = false;
			this._assetsFailed.Clear();
			this._iconConfig = null;
			this._trackBannerClickEventTimeoutCoroutine = null;
			this._remainingAssetsToDownload = -1;
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000BFBEC File Offset: 0x000BDDEC
		private void ResetCurrentDownloads()
		{
			for (int i = 0; i < this._currentDownloadsCoroutines.Count; i++)
			{
				if (this._currentDownloadsCoroutines[i] != null)
				{
					this._behaviour.StopCoroutine(this._currentDownloadsCoroutines[i]);
				}
			}
			this._currentDownloadsCoroutines.Clear();
			for (int j = 0; j < this._currentDownloads.Count; j++)
			{
				if (this._currentDownloads[j] != null)
				{
					this._currentDownloads[j].Dispose();
				}
			}
			this._currentDownloads.Clear();
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x000BFC94 File Offset: 0x000BDE94
		public void OnGameWillRestart()
		{
			this.Reset();
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x000BFC9C File Offset: 0x000BDE9C
		public virtual bool CanOpenPopup()
		{
			return this._data != null && (this._data.showPopup && this._data.bannerInfo.Count > 0) && this.CanOpenPopupByFreq();
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x000BFCE8 File Offset: 0x000BDEE8
		public void Start()
		{
			if (this._data == null)
			{
				return;
			}
			this._startTime = TimeUtils.Timestamp;
			this._canOpenPopup = this.CanOpenPopup();
			this.DownloadAllAssets();
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x000BFD14 File Offset: 0x000BDF14
		public void Init(AttrDic config)
		{
			this._data = new CrossPromotionData(config);
			this._loginTime = TimeUtils.Timestamp;
			this.SendInitializedEvent();
			this.SaveGamesToCheck();
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x000BFD3C File Offset: 0x000BDF3C
		private bool CanOpenPopupByFreq()
		{
			bool result = true;
			if (this._storage.Has("xpromo_last_auto_show_popup"))
			{
				long num = this._storage.Load("xpromo_last_auto_show_popup").AsValue.ToLong();
				result = (this._startTime - num >= (long)this._data.popupFrequency);
			}
			return result;
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x000BFD98 File Offset: 0x000BDF98
		private bool CanOpenPopupByTimeout()
		{
			return TimeUtils.Timestamp - this._startTime < (long)this._data.popupTimeout;
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x000BFDB4 File Offset: 0x000BDFB4
		private void DownloadAllAssets()
		{
			this._assetsReadyCalled = false;
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add(this._data.iconImage);
			hashSet.Add(this._data.popupTitleImage);
			foreach (KeyValuePair<int, CrossPromotionBannerData> keyValuePair in this._data.bannerInfo)
			{
				CrossPromotionBannerData value = keyValuePair.Value;
				hashSet.Add(value.buttonTextImage);
				hashSet.Add(value.bgImage);
				hashSet.Add(value.iconImage);
			}
			this._remainingAssetsToDownload = hashSet.Count;
			foreach (string url in hashSet)
			{
				this.LoadAssetFromCacheOrDownload(url, new Action<string, bool>(this.OnAssetDownloaded));
			}
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x000BFEE4 File Offset: 0x000BE0E4
		private bool AreAssetsReady()
		{
			if (this._remainingAssetsToDownload != 0)
			{
				return false;
			}
			bool flag = true;
			flag &= FileUtils.Exists(FileUtils.Combine(this._assetsPath, Path.GetFileName(this._data.iconImage)));
			flag &= FileUtils.Exists(FileUtils.Combine(this._assetsPath, Path.GetFileName(this._data.popupTitleImage)));
			foreach (KeyValuePair<int, CrossPromotionBannerData> keyValuePair in this._data.bannerInfo)
			{
				CrossPromotionBannerData value = keyValuePair.Value;
				flag &= FileUtils.Exists(FileUtils.Combine(this._assetsPath, Path.GetFileName(value.buttonTextImage)));
				flag &= FileUtils.Exists(FileUtils.Combine(this._assetsPath, Path.GetFileName(value.bgImage)));
				flag &= FileUtils.Exists(FileUtils.Combine(this._assetsPath, Path.GetFileName(value.iconImage)));
			}
			return flag;
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x000C0000 File Offset: 0x000BE200
		private void OnAssetsReady()
		{
			if (this._assetsReadyCalled)
			{
				return;
			}
			this._assetsReadyCalled = true;
			this.ResetCurrentDownloads();
			this.TryCreateIcon();
			this.TryAutoOpenPopup();
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x000C0028 File Offset: 0x000BE228
		private void OnAssetDownloaded(string url, bool success)
		{
			this._remainingAssetsToDownload--;
			if (success)
			{
				if (this.AreAssetsReady())
				{
					this.OnAssetsReady();
				}
			}
			else if (this._assetsFailed.Count == 0)
			{
				this._assetsFailed.Add(url);
				this.SendCrossFailAssetFailedEvent();
			}
		}

		// Token: 0x060028EA RID: 10474 RVA: 0x000C0084 File Offset: 0x000BE284
		private void LoadAssetFromCacheOrDownload(string url, Action<string, bool> callback)
		{
			if (!string.IsNullOrEmpty(url))
			{
				this._currentDownloadsCoroutines.Add(this._behaviour.StartCoroutine(this.LoadAssetFromCacheOrDownloadCoroutine(url, callback)));
			}
			else
			{
				callback(url, false);
			}
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x000C00C8 File Offset: 0x000BE2C8
		private IEnumerator LoadAssetFromCacheOrDownloadCoroutine(string url, Action<string, bool> callback)
		{
			string filePath = FileUtils.Combine(this._assetsPath, Path.GetFileName(url));
			if (!FileUtils.Exists(filePath))
			{
				WWW www = new WWW(url);
				this._currentDownloads.Add(www);
				yield return www;
				this._currentDownloads.Remove(www);
				if (!string.IsNullOrEmpty(www.error) || www.bytes == null)
				{
					www.Dispose();
					callback(url, false);
					yield break;
				}
				FileUtils.WriteAllBytes(filePath, www.bytes);
				www.Dispose();
			}
			callback(url, true);
			yield break;
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x000C0100 File Offset: 0x000BE300
		private void SaveGamesToCheck()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string value in this._data.appsToCheck)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(",");
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			this._storage.Save("xpromo_check_apps", new AttrString(stringBuilder.ToString()));
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x000C01B8 File Offset: 0x000BE3B8
		public string CheckedApps()
		{
			string text = null;
			if (this._storage.Has("xpromo_check_apps"))
			{
				text = this._storage.Load("xpromo_check_apps").AsValue.ToString();
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "es.socialpoint.DragonCity,es.socialpoint.MonsterLegends,es.parrotgames.restaurantcity,es.socialpoint.dragonland";
			}
			return text;
		}

		// Token: 0x060028EE RID: 10478 RVA: 0x000C020C File Offset: 0x000BE40C
		public string InstalledApps()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = this.CheckedApps();
			string[] array = text.Split(new char[]
			{
				','
			});
			foreach (string text2 in array)
			{
				if (NativeUtils.IsInstalled(text2))
				{
					stringBuilder.Append(text2);
					stringBuilder.Append(",");
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x000C029C File Offset: 0x000BE49C
		private void TryCreateIcon()
		{
			if (this._data.showIcon)
			{
				this.CreateIcon();
			}
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x000C02BC File Offset: 0x000BE4BC
		private void TryAutoOpenPopup()
		{
			bool flag = this.CanOpenPopupByTimeout();
			if (this._canOpenPopup && !flag)
			{
				this.SendCrossFailPopupTimeoutEvent();
			}
			bool flag2 = this._canOpenPopup && flag;
			if (flag2)
			{
				this._storage.Save("xpromo_last_auto_show_popup", new AttrLong(TimeUtils.Timestamp));
				this._isAutoOpened = true;
				this.CreatePopup();
			}
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x000C032C File Offset: 0x000BE52C
		public void TryOpenPopup()
		{
			if (this.AreAssetsReady())
			{
				this._isAutoOpened = false;
				this.CreatePopup();
			}
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x000C034C File Offset: 0x000BE54C
		private AttrDic GetEventBasicInformation(bool setIconId, bool setAutoOpen)
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("xpromoid", this._data.id);
			attrDic.SetValue("init_ts", this._loginTime);
			if (setAutoOpen)
			{
				attrDic.SetValue("automatically", this._isAutoOpened);
			}
			if (setIconId)
			{
				attrDic.SetValue("id", this._data.iconId);
			}
			return attrDic;
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x000C03C0 File Offset: 0x000BE5C0
		private void AddBannerListData(AttrDic data)
		{
			AttrList attrList = new AttrList(null);
			int num = 0;
			foreach (KeyValuePair<int, CrossPromotionBannerData> keyValuePair in this._data.bannerInfo)
			{
				CrossPromotionBannerData value = keyValuePair.Value;
				AttrDic attrDic = new AttrDic(null);
				attrDic.SetValue("id", value.uid);
				attrDic.SetValue("xpromo_game", value.game);
				attrDic.SetValue("installed", NativeUtils.IsInstalled(value.appId));
				attrDic.SetValue("position", num);
				attrList.Add(attrDic);
				num++;
			}
			data.Set("banners", attrList);
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x000C04A8 File Offset: 0x000BE6A8
		private void SendInitializedEvent()
		{
			AttrDic eventBasicInformation = this.GetEventBasicInformation(false, false);
			this.AddBannerListData(eventBasicInformation);
			this.TrackSystemEvent("cross.initialized", eventBasicInformation, null);
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x000C04D8 File Offset: 0x000BE6D8
		public void SendIconImpressedEvent()
		{
			this.TrackSystemEvent("cross.icon_impressed", this.GetEventBasicInformation(true, false), null);
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x000C04F4 File Offset: 0x000BE6F4
		public void SendIconClickedEvent()
		{
			this.TrackSystemEvent("cross.icon_clicked", this.GetEventBasicInformation(true, false), null);
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x000C0510 File Offset: 0x000BE710
		public void SendPopupImpressedEvent()
		{
			AttrDic eventBasicInformation = this.GetEventBasicInformation(false, true);
			this.AddBannerListData(eventBasicInformation);
			this.TrackSystemEvent("cross.popup_impressed", eventBasicInformation, null);
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x000C0540 File Offset: 0x000BE740
		public void SendBannerImpressedEvent(int uid, int position)
		{
			AttrDic eventBasicInformation = this.GetEventBasicInformation(false, true);
			CrossPromotionBannerData crossPromotionBannerData = this._data.bannerInfo[uid];
			eventBasicInformation.SetValue("id", uid);
			eventBasicInformation.SetValue("position", position);
			eventBasicInformation.SetValue("xpromo_game", crossPromotionBannerData.game);
			eventBasicInformation.SetValue("installed", NativeUtils.IsInstalled(crossPromotionBannerData.appId));
			this.TrackSystemEvent("cross.banner_impressed", eventBasicInformation, null);
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x000C05C0 File Offset: 0x000BE7C0
		public void SendBannerClickedEvent(int uid, int position, bool urgent, bool currentGame, Action endCallback)
		{
			AttrDic eventBasicInformation = this.GetEventBasicInformation(false, true);
			CrossPromotionBannerData crossPromotionBannerData = this._data.bannerInfo[uid];
			eventBasicInformation.SetValue("id", uid);
			eventBasicInformation.SetValue("position", position);
			eventBasicInformation.SetValue("xpromo_game", crossPromotionBannerData.game);
			eventBasicInformation.SetValue("installed", NativeUtils.IsInstalled(crossPromotionBannerData.appId));
			eventBasicInformation.SetValue("urgent", urgent);
			if (urgent)
			{
				this._trackBannerClickEventTimeoutCoroutine = this._behaviour.StartCoroutine(this.TrackBannerClickEventTimeoutCoroutine(uid, position, endCallback));
				this.TrackUrgentSystemEvent("cross.banner_clicked", eventBasicInformation, delegate(Command cmd, Error error, Attr resp)
				{
					if (this._trackBannerClickEventTimeoutCoroutine != null)
					{
						this._behaviour.StopCoroutine(this._trackBannerClickEventTimeoutCoroutine);
						this._trackBannerClickEventTimeoutCoroutine = null;
						endCallback();
						this.OpenApp(uid);
					}
				});
			}
			else
			{
				this.TrackSystemEvent("cross.banner_clicked", eventBasicInformation, null);
				endCallback();
				if (!currentGame)
				{
					this.OpenApp(uid);
				}
			}
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x000C06DC File Offset: 0x000BE8DC
		private IEnumerator TrackBannerClickEventTimeoutCoroutine(int uid, int position, Action endCallback)
		{
			yield return new WaitForSeconds((float)this._data.trackTimeout);
			this._trackBannerClickEventTimeoutCoroutine = null;
			this.SendBannerClickedEvent(uid, position, false, false, endCallback);
			yield break;
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x000C0724 File Offset: 0x000BE924
		public void SendPopupClosedEvent(long timeDisplayed)
		{
			AttrDic eventBasicInformation = this.GetEventBasicInformation(false, true);
			eventBasicInformation.SetValue("time_displayed", timeDisplayed);
			this.AddBannerListData(eventBasicInformation);
			this.TrackSystemEvent("cross.popup_closed", eventBasicInformation, null);
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x000C0760 File Offset: 0x000BE960
		private void SendCrossFailAssetFailedEvent()
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("error", 1);
			AttrList attrList = new AttrList(null);
			foreach (string val in this._assetsFailed)
			{
				AttrDic attrDic2 = new AttrDic(null);
				attrDic2.SetValue("src", val);
				attrList.Add(attrDic2);
			}
			attrDic.Set("assets", attrList);
			this.TrackSystemEvent("cross.failed", attrDic, null);
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x000C0818 File Offset: 0x000BEA18
		private void SendCrossFailPopupTimeoutEvent()
		{
			AttrDic attrDic = new AttrDic(null);
			attrDic.SetValue("error", 2);
			this.TrackSystemEvent("cross.failed", attrDic, null);
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x000C084C File Offset: 0x000BEA4C
		private void OpenApp(int uid)
		{
			CrossPromotionBannerData crossPromotionBannerData = this._data.bannerInfo[uid];
			if (NativeUtils.IsInstalled(crossPromotionBannerData.appId))
			{
				NativeUtils.OpenApp(crossPromotionBannerData.appId);
			}
			else
			{
				NativeUtils.OpenStore(crossPromotionBannerData.storeId);
			}
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x000C0898 File Offset: 0x000BEA98
		private Texture2D GetTexture2DForImage(string url)
		{
			string path = FileUtils.Combine(this._assetsPath, Path.GetFileName(url));
			byte[] array = FileUtils.ReadAllBytes(path);
			if (array != null)
			{
				Texture2D texture2D = new Texture2D(0, 0);
				bool flag = texture2D.LoadImage(array);
				if (flag)
				{
					return texture2D;
				}
			}
			return null;
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x000C08E0 File Offset: 0x000BEAE0
		public Texture2D GetTexture2DForPopupImage(string url)
		{
			Texture2D texture2DForImage;
			this._textures.TryGetValue(url, out texture2DForImage);
			if (texture2DForImage == null)
			{
				texture2DForImage = this.GetTexture2DForImage(url);
				this._textures.Add(url, texture2DForImage);
			}
			return texture2DForImage;
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x000C0920 File Offset: 0x000BEB20
		public Texture2D GetIconImage()
		{
			if (this._iconTexture == null && this.IsIconAnImage())
			{
				this._iconTexture = this.GetTexture2DForImage(this._data.iconImage);
			}
			return this._iconTexture;
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x000C0968 File Offset: 0x000BEB68
		public CrossPromotionIconConfiguration GetIconConfiguration()
		{
			if (this._iconConfig == null)
			{
				string path = FileUtils.Combine(this._assetsPath, Path.GetFileName(this._data.iconImage));
				AssetBundle assetBundle = AssetBundle.LoadFromFile(path);
				if (assetBundle != null)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(assetBundle.mainAsset) as GameObject;
					if (gameObject != null)
					{
						this._iconConfig = gameObject.GetComponent<CrossPromotionIconConfiguration>();
					}
					assetBundle.Unload(false);
				}
			}
			return this._iconConfig;
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x000C09EC File Offset: 0x000BEBEC
		public void DisposePopupTextures()
		{
			foreach (KeyValuePair<string, Texture2D> keyValuePair in this._textures)
			{
				if (keyValuePair.Value != null)
				{
					keyValuePair.Value.Destroy();
				}
			}
			this._textures.Clear();
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x000C0A74 File Offset: 0x000BEC74
		private void DisposeIconTexture()
		{
			if (this._iconTexture != null)
			{
				this._iconTexture.Destroy();
				this._iconTexture = null;
			}
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x000C0A9C File Offset: 0x000BEC9C
		public bool CanShowIcon()
		{
			return this._data != null && this._data.showIcon && this.AreAssetsReady();
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x000C0AD0 File Offset: 0x000BECD0
		public bool IsIconAnImage()
		{
			return Path.GetExtension(this._data.iconImage) != ".assetBundle";
		}

		// Token: 0x04001D40 RID: 7488
		private const int kCrossFailByAssetFailedErrorCode = 1;

		// Token: 0x04001D41 RID: 7489
		private const int kCrossFailByPopupTimeOutErrorCode = 2;

		// Token: 0x04001D42 RID: 7490
		private const string kAssetBundleExtension = ".assetBundle";

		// Token: 0x04001D43 RID: 7491
		private const string kAppsChecked = "xpromo_check_apps";

		// Token: 0x04001D44 RID: 7492
		private const string kLastAutoShowPopup = "xpromo_last_auto_show_popup";

		// Token: 0x04001D45 RID: 7493
		private const string kDefaultAppsToCheck = "es.socialpoint.DragonCity,es.socialpoint.MonsterLegends,es.parrotgames.restaurantcity,es.socialpoint.dragonland";

		// Token: 0x04001D46 RID: 7494
		public CrossPromotionManager.TrackEventDelegate TrackSystemEvent;

		// Token: 0x04001D47 RID: 7495
		public CrossPromotionManager.TrackEventDelegate TrackUrgentSystemEvent;

		// Token: 0x04001D48 RID: 7496
		public CrossPromotionManager.CreateIconDelegate CreateIcon;

		// Token: 0x04001D49 RID: 7497
		public CrossPromotionManager.CreatePopupDelegate CreatePopup;

		// Token: 0x04001D4A RID: 7498
		private CrossPromotionData _data;

		// Token: 0x04001D4B RID: 7499
		private string _assetsPath;

		// Token: 0x04001D4C RID: 7500
		private long _loginTime;

		// Token: 0x04001D4D RID: 7501
		private long _startTime;

		// Token: 0x04001D4E RID: 7502
		private bool _canOpenPopup;

		// Token: 0x04001D4F RID: 7503
		private bool _isAutoOpened;

		// Token: 0x04001D50 RID: 7504
		private bool _assetsReadyCalled;

		// Token: 0x04001D51 RID: 7505
		private List<string> _assetsFailed = new List<string>();

		// Token: 0x04001D52 RID: 7506
		private MonoBehaviour _behaviour;

		// Token: 0x04001D53 RID: 7507
		private IAttrStorage _storage;

		// Token: 0x04001D54 RID: 7508
		private IAppEvents _appEvents;

		// Token: 0x04001D55 RID: 7509
		private CrossPromotionIconConfiguration _iconConfig;

		// Token: 0x04001D56 RID: 7510
		private Coroutine _trackBannerClickEventTimeoutCoroutine;

		// Token: 0x04001D57 RID: 7511
		private int _remainingAssetsToDownload = -1;

		// Token: 0x04001D58 RID: 7512
		private List<WWW> _currentDownloads = new List<WWW>();

		// Token: 0x04001D59 RID: 7513
		private List<Coroutine> _currentDownloadsCoroutines = new List<Coroutine>();

		// Token: 0x04001D5A RID: 7514
		private Dictionary<string, Texture2D> _textures = new Dictionary<string, Texture2D>();

		// Token: 0x04001D5B RID: 7515
		private Texture2D _iconTexture;

		// Token: 0x02000E5C RID: 3676
		// (Invoke) Token: 0x06006F2E RID: 28462
		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		// Token: 0x02000E5D RID: 3677
		// (Invoke) Token: 0x06006F32 RID: 28466
		public delegate void CreateIconDelegate();

		// Token: 0x02000E5E RID: 3678
		// (Invoke) Token: 0x06006F36 RID: 28470
		public delegate void CreatePopupDelegate();
	}
}
