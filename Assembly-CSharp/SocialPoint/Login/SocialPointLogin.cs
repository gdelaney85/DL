using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Hardware;
using SocialPoint.Network;
using SocialPoint.Utils;

namespace SocialPoint.Login
{
	// Token: 0x0200051D RID: 1309
	public class SocialPointLogin : IDisposable, ILogin
	{
		// Token: 0x06002BC6 RID: 11206 RVA: 0x000C7DA0 File Offset: 0x000C5FA0
		public SocialPointLogin(IHttpClient client, UserAgreementService userAgreementService, string baseUrl = null)
		{
			this.Init();
			this._httpClient = client;
			this._userAgreementService = userAgreementService;
			this.BaseUrl = baseUrl;
		}

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06002BC7 RID: 11207 RVA: 0x000C7F0C File Offset: 0x000C610C
		// (remove) Token: 0x06002BC8 RID: 11208 RVA: 0x000C7F28 File Offset: 0x000C6128
		public event LoginHttpRequestDelegate HttpRequestEvent = delegate(HttpRequest A_0)
		{
		};

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06002BC9 RID: 11209 RVA: 0x000C7F44 File Offset: 0x000C6144
		// (remove) Token: 0x06002BCA RID: 11210 RVA: 0x000C7F60 File Offset: 0x000C6160
		public event LoginNewUserDelegate NewUserEvent = delegate(Attr A_0)
		{
		};

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x06002BCB RID: 11211 RVA: 0x000C7F7C File Offset: 0x000C617C
		// (remove) Token: 0x06002BCC RID: 11212 RVA: 0x000C7F98 File Offset: 0x000C6198
		public event LoginUpdateUserDelegate UpdateUserEvent = delegate(Attr A_0)
		{
		};

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06002BCD RID: 11213 RVA: 0x000C7FB4 File Offset: 0x000C61B4
		// (remove) Token: 0x06002BCE RID: 11214 RVA: 0x000C7FD0 File Offset: 0x000C61D0
		public event NewGenericDataDelegate NewGenericDataEvent = delegate(Attr A_0)
		{
		};

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x06002BCF RID: 11215 RVA: 0x000C7FEC File Offset: 0x000C61EC
		// (remove) Token: 0x06002BD0 RID: 11216 RVA: 0x000C8008 File Offset: 0x000C6208
		public event LoginNewLinkDelegate NewLinkBeforeFriendsEvent = delegate(ILink A_0)
		{
		};

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x06002BD1 RID: 11217 RVA: 0x000C8024 File Offset: 0x000C6224
		// (remove) Token: 0x06002BD2 RID: 11218 RVA: 0x000C8040 File Offset: 0x000C6240
		public event LoginNewLinkDelegate NewLinkAfterFriendsEvent = delegate(ILink A_0)
		{
		};

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06002BD3 RID: 11219 RVA: 0x000C805C File Offset: 0x000C625C
		// (remove) Token: 0x06002BD4 RID: 11220 RVA: 0x000C8078 File Offset: 0x000C6278
		public event LoginConfirmLinkDelegate ConfirmLinkEvent = delegate(ILink A_0, LinkConfirmType A_1, Attr A_2, LoginConfirmBackLinkDelegate A_3)
		{
		};

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06002BD5 RID: 11221 RVA: 0x000C8094 File Offset: 0x000C6294
		// (remove) Token: 0x06002BD6 RID: 11222 RVA: 0x000C80B0 File Offset: 0x000C62B0
		public event LoginErrorDelegate ErrorEvent = delegate(ErrorType A_0, string A_1, Attr A_2)
		{
		};

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06002BD7 RID: 11223 RVA: 0x000C80CC File Offset: 0x000C62CC
		// (remove) Token: 0x06002BD8 RID: 11224 RVA: 0x000C80E8 File Offset: 0x000C62E8
		public event RestartDelegate RestartEvent = delegate()
		{
		};

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x000C8104 File Offset: 0x000C6304
		// (set) Token: 0x06002BDA RID: 11226 RVA: 0x000C810C File Offset: 0x000C630C
		public LocalUser User
		{
			get
			{
				return this._user;
			}
			private set
			{
				this._user = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002BDB RID: 11227 RVA: 0x000C8118 File Offset: 0x000C6318
		// (set) Token: 0x06002BDC RID: 11228 RVA: 0x000C8120 File Offset: 0x000C6320
		public List<User> Friends { get; private set; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x000C812C File Offset: 0x000C632C
		// (set) Token: 0x06002BDE RID: 11230 RVA: 0x000C8134 File Offset: 0x000C6334
		public IDeviceInfo DeviceInfo { private get; set; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x000C8140 File Offset: 0x000C6340
		// (set) Token: 0x06002BE0 RID: 11232 RVA: 0x000C8148 File Offset: 0x000C6348
		public IAttrStorage Storage { private get; set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x000C8154 File Offset: 0x000C6354
		// (set) Token: 0x06002BE2 RID: 11234 RVA: 0x000C815C File Offset: 0x000C635C
		public float Timeout { get; set; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x000C8168 File Offset: 0x000C6368
		// (set) Token: 0x06002BE4 RID: 11236 RVA: 0x000C8170 File Offset: 0x000C6370
		public float ActivityTimeout { private get; set; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002BE5 RID: 11237 RVA: 0x000C817C File Offset: 0x000C637C
		// (set) Token: 0x06002BE6 RID: 11238 RVA: 0x000C8184 File Offset: 0x000C6384
		public bool AutoUpdateFriends { private get; set; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x000C8190 File Offset: 0x000C6390
		// (set) Token: 0x06002BE8 RID: 11240 RVA: 0x000C8198 File Offset: 0x000C6398
		public uint AutoUpdateFriendsPhotosSize { private get; set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x000C81A4 File Offset: 0x000C63A4
		// (set) Token: 0x06002BEA RID: 11242 RVA: 0x000C81AC File Offset: 0x000C63AC
		public uint MaxLoginRetries { private get; set; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06002BEB RID: 11243 RVA: 0x000C81B8 File Offset: 0x000C63B8
		// (set) Token: 0x06002BEC RID: 11244 RVA: 0x000C81C0 File Offset: 0x000C63C0
		public uint UserMappingsBlock { private get; set; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x000C81CC File Offset: 0x000C63CC
		// (set) Token: 0x06002BEE RID: 11246 RVA: 0x000C81D4 File Offset: 0x000C63D4
		public string Language { private get; set; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06002BEF RID: 11247 RVA: 0x000C81E0 File Offset: 0x000C63E0
		// (set) Token: 0x06002BF0 RID: 11248 RVA: 0x000C81E8 File Offset: 0x000C63E8
		public LoginGenericData GenericData { get; private set; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06002BF1 RID: 11249 RVA: 0x000C81F4 File Offset: 0x000C63F4
		// (set) Token: 0x06002BF2 RID: 11250 RVA: 0x000C81FC File Offset: 0x000C63FC
		public string PrivilegeToken { get; set; }

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000C8208 File Offset: 0x000C6408
		public int Session
		{
			get
			{
				return this._session;
			}
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000C8210 File Offset: 0x000C6410
		public void SetSession(int value)
		{
			this._session = value;
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x000C821C File Offset: 0x000C641C
		// (set) Token: 0x06002BF6 RID: 11254 RVA: 0x000C82D0 File Offset: 0x000C64D0
		public ulong UserId
		{
			get
			{
				if (this.ImpersonatedUserId != 0UL)
				{
					return this.ImpersonatedUserId;
				}
				if (this._userId == 0UL && this.Storage != null)
				{
					try
					{
						Attr attr = this.Storage.Load("SocialPointLoginUserId");
						if (attr != null)
						{
							ulong.TryParse(attr.ToString(), out this._userId);
						}
					}
					catch (Exception)
					{
					}
				}
				if (this._userId == 0UL)
				{
					this._userId = RandomUtils.GenerateUserId();
					this.UserHasRegistered = false;
					this.StoreUserId();
				}
				return this._userId;
			}
			set
			{
				this._userId = value;
				this.UserHasRegistered = (this._userId != 0UL);
				this.StoreUserId();
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x000C8300 File Offset: 0x000C6500
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x000C83BC File Offset: 0x000C65BC
		public bool UserHasRegistered
		{
			get
			{
				if (!this._userHasRegisteredLoaded)
				{
					this._userHasRegisteredLoaded = true;
					if (this.Storage != null)
					{
						try
						{
							Attr attr = this.Storage.Load("SocialPointLoginHasRegistered");
							this._userHasRegistered = (attr != null && attr.AsValue.ToBool());
						}
						catch (Exception)
						{
							this._userHasRegistered = this.Storage.Has("SocialPointLoginUserId");
							this.Storage.Save("SocialPointLoginHasRegistered", new AttrBool(this._userHasRegistered));
						}
					}
				}
				return this._userHasRegistered;
			}
			private set
			{
				this._userHasRegisteredLoaded = true;
				this._userHasRegistered = value;
				if (this.Storage != null)
				{
					this.Storage.Save("SocialPointLoginHasRegistered", new AttrBool(this._userHasRegistered));
				}
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x000C8400 File Offset: 0x000C6600
		// (set) Token: 0x06002BFA RID: 11258 RVA: 0x000C8408 File Offset: 0x000C6608
		public TrackEventDelegate TrackEvent { private get; set; }

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x000C8414 File Offset: 0x000C6614
		// (set) Token: 0x06002BFC RID: 11260 RVA: 0x000C84B0 File Offset: 0x000C66B0
		public string SecurityToken
		{
			get
			{
				if (string.IsNullOrEmpty(this._securityToken) && this.Storage != null)
				{
					try
					{
						Attr attr = this.Storage.Load("SocialPointLoginClientToken");
						if (attr.AttrType == AttrType.VALUE)
						{
							this._securityToken = attr.ToString();
						}
					}
					catch (Exception)
					{
					}
				}
				if (string.IsNullOrEmpty(this._securityToken))
				{
					this.SecurityToken = RandomUtils.GenerateSecurityToken();
				}
				return this._securityToken;
			}
			set
			{
				this._securityToken = value;
				if (this.Storage != null)
				{
					this.Storage.Save("SocialPointLoginClientToken", new AttrString(this._securityToken));
				}
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x000C84E0 File Offset: 0x000C66E0
		public string SessionId
		{
			get
			{
				if (this.User != null)
				{
					return this.User.SessionId;
				}
				return null;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x000C8554 File Offset: 0x000C6754
		// (set) Token: 0x06002BFE RID: 11262 RVA: 0x000C850C File Offset: 0x000C670C
		public string BaseUrl
		{
			get
			{
				return this._baseUrl;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this._baseUrl = ((!value.EndsWith('/'.ToString())) ? (value + '/') : value);
			}
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x000C855C File Offset: 0x000C675C
		[Conditional("DEBUG_SPGUI")]
		private void DebugLog(string msg)
		{
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x000C8560 File Offset: 0x000C6760
		private void Init()
		{
			this._userId = 0UL;
			this.ImpersonatedUserId = 0UL;
			this._userHasRegistered = false;
			this._userHasRegisteredLoaded = false;
			this.Friends = new List<User>();
			this.User = new LocalUser();
			this.Timeout = 30f;
			this.ActivityTimeout = 15f;
			this.AutoUpdateFriends = true;
			this.AutoUpdateFriendsPhotosSize = 0U;
			this.MaxLoginRetries = 5U;
			this.UserMappingsBlock = 50U;
			this.SecurityToken = string.Empty;
			this.Language = null;
			this._user = new LocalUser();
			this._users = new List<User>();
			this._links = new List<LinkInfo>();
			this._pendingLinkConfirms = new List<LinkInfo>();
			this._restartLogin = true;
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06002C02 RID: 11266 RVA: 0x000C861C File Offset: 0x000C681C
		public bool IsLogged
		{
			get
			{
				return this.User.Id != 0UL;
			}
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x000C8630 File Offset: 0x000C6830
		public void Dispose()
		{
			this.ClearUsersCache();
			this._links.Clear();
			this.Friends.Clear();
			this._pendingLinkConfirms.Clear();
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x000C8664 File Offset: 0x000C6864
		private void AddLinkInfo(LinkInfo info)
		{
			if (!this._links.Contains(info))
			{
				info.Link.AddStateChangeDelegate(delegate(LinkState state)
				{
					this._linkInfo = info;
					this._linkState = state;
					this.OnLinkStateChanged(this._linkInfo, this._linkState);
				});
				this._links.Add(info);
			}
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x000C86C8 File Offset: 0x000C68C8
		private Error HandleResponseErrors(HttpResponse resp, ErrorType def)
		{
			ErrorType type = def;
			Error error = null;
			if (resp.StatusCode == 485)
			{
				error = new Error("The game needs to be upgraded.");
				type = ErrorType.ForceUpgrade;
			}
			else if (resp.StatusCode == 503)
			{
				error = new Error("Game is under maintenance.");
				type = ErrorType.MaintenanceMode;
			}
			else if (resp.StatusCode == 482)
			{
				error = new Error("Session is invalid.");
				type = ErrorType.InvalidSession;
			}
			else if (resp.StatusCode == 483)
			{
				error = new Error("Link data is invalid.");
				type = ErrorType.InvalidLinkData;
			}
			else if (resp.StatusCode == 484)
			{
				error = new Error("Provider token is invalid.");
				type = ErrorType.InvalidProviderToken;
			}
			else if (resp.StatusCode == 480)
			{
				error = new Error("The user cannot be recovered.");
				type = ErrorType.InvalidSecurityToken;
			}
			else if (resp.StatusCode == 486)
			{
				error = new Error("Privilege token is invalid.");
				type = ErrorType.InvalidPrivilegeToken;
			}
			else if (resp.HasConnectionError)
			{
				if (resp.StatusCode == 408)
				{
					error = new Error("The connection timed out.");
				}
				else
				{
					error = new Error("The connection could not be established.");
				}
				type = ErrorType.Connection;
			}
			if (Error.IsNullOrEmpty(error) && resp.HasError)
			{
				error = resp.Error;
			}
			if (!Error.IsNullOrEmpty(error))
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				AttrDic attrDic = new AttrDic(null);
				try
				{
					Attr data = jsonAttrParser.Parse(resp.Body);
					Error error2 = AttrUtils.GetError(data);
					if (!Error.IsNullOrEmpty(error2))
					{
						error = error2;
					}
				}
				catch (Exception)
				{
				}
				attrDic.SetValue("http_code", resp.StatusCode);
				this.NotifyError(type, error, attrDic);
			}
			return error;
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x000C88A4 File Offset: 0x000C6AA4
		public string GetUrl(string uri)
		{
			string format = string.Concat(new object[]
			{
				this._baseUrl,
				"{0}/{1}",
				'/',
				uri.TrimStart(new char[]
				{
					'/'
				})
			});
			string arg = "0";
			if (this.DeviceInfo != null)
			{
				arg = this.DeviceInfo.Uid;
			}
			return string.Format(format, this.UserId.ToString(), arg);
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x000C8920 File Offset: 0x000C6B20
		private void DoLogin(ErrorDelegate cbk, uint retry, LinkFilter filter)
		{
			this._pendingLinkConfirms.Clear();
			if (retry > this.MaxLoginRetries)
			{
				Error err = new Error("Max amount of login retries reached.");
				this.NotifyError(ErrorType.LoginMaxRetries, err, null);
				this.OnLoginEnd(err, cbk);
			}
			else
			{
				HttpRequest httpRequest = new HttpRequest(this.GetUrl("user/login"), HttpRequest.MethodType.POST);
				this.SetupLoginHttpRequest(httpRequest);
				if (this.HttpRequestEvent != null)
				{
					this.HttpRequestEvent(httpRequest);
				}
				this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
				{
					this.OnLogin(resp, cbk, retry, filter);
				});
			}
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000C89DC File Offset: 0x000C6BDC
		private void OnLogin(HttpResponse resp, ErrorDelegate cbk, uint retry, LinkFilter filter)
		{
			if (resp.StatusCode == 480 && !this.UserHasRegistered)
			{
				this.ClearUserId();
				this.DoLogin(cbk, retry + 1U, filter);
			}
			else
			{
				Error err = this.HandleResponseErrors(resp, ErrorType.Login);
				if (!Error.IsNullOrEmpty(err))
				{
					this.OnLoginEnd(err, cbk);
				}
				else
				{
					this.OnNewLocalUser(resp);
					if (this.ImpersonatedUserId == 0UL)
					{
						this.NextLinkLogin(null, cbk, filter);
					}
					else
					{
						this.OnLoginEnd(err, cbk);
					}
				}
			}
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x000C8A68 File Offset: 0x000C6C68
		private void OnLoginEnd(Error err, ErrorDelegate cbk)
		{
			if (Error.IsNullOrEmpty(err))
			{
				this._linkChange = false;
				this._linkChangeCode = 0;
			}
			if (Error.IsNullOrEmpty(err) && this.AutoUpdateFriends && this.AutoUpdateFriendsPhotosSize > 0U)
			{
				this.GetUsersPhotos(new List<User>
				{
					this.User
				}, this.AutoUpdateFriendsPhotosSize, delegate(List<User> users, Error err2)
				{
					if (cbk != null)
					{
						cbk(err2);
					}
				});
			}
			else if (cbk != null)
			{
				cbk(err);
			}
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x000C8B04 File Offset: 0x000C6D04
		private void OnLinkLogin(LinkInfo info, Error err, ErrorDelegate cbk, LinkFilter filter)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				AttrDic attrDic = new AttrDic(null);
				attrDic.SetValue("provider_type", info.Link.Name);
				this.NotifyError(ErrorType.LinkLogin, err, attrDic);
			}
			this.NextLinkLogin(info, cbk, filter);
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x000C8B64 File Offset: 0x000C6D64
		private LinkInfo GetNextLinkInfo(LinkInfo info, LinkFilter filter)
		{
			if (info != null)
			{
				int num = this._links.IndexOf(info);
				if (num == -1)
				{
					return null;
				}
				num++;
				if (this._links.Count > num)
				{
					return this._links.GetRange(num, this._links.Count - num).FirstOrDefault((LinkInfo item) => item.MatchesFilter(filter));
				}
				return null;
			}
			else
			{
				if (this._links.Count == 0)
				{
					return null;
				}
				return null;
			}
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000C8BF0 File Offset: 0x000C6DF0
		private void NextLinkLogin(LinkInfo info, ErrorDelegate cbk, LinkFilter filter)
		{
			info = this.GetNextLinkInfo(info, filter);
			if (info == null)
			{
				this.OnLoginEnd(null, cbk);
			}
			else
			{
				this.DoLinkLogin(info, cbk, filter);
			}
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x000C8C24 File Offset: 0x000C6E24
		private void DoLinkLogin(LinkInfo info, ErrorDelegate cbk, LinkFilter filter)
		{
			info.Link.Login(delegate(Error err)
			{
				this.OnLinkLogin(info, err, cbk, filter);
			});
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x000C8C70 File Offset: 0x000C6E70
		private void OnLinkStateChanged(LinkInfo info, LinkState state)
		{
			if (this.ImpersonatedUserId != 0UL)
			{
				return;
			}
			if (state == LinkState.Disconnected)
			{
				this.CleanOldFriends();
			}
			else if (state == LinkState.Connected)
			{
				LocalUser localUser = (!(this._user != null)) ? new LocalUser() : new LocalUser(this._user);
				info.Link.UpdateLocalUser(localUser);
				if (localUser != null && this._user != null && localUser.Links.SequenceEqual(this._user.Links))
				{
					this.UpdateLinkData(info, false);
				}
				else
				{
					info.LinkData = info.Link.GetLinkData();
					HttpRequest httpRequest = new HttpRequest();
					this.SetupHttpRequest(httpRequest, "user/link");
					httpRequest.AddParam("security_token", this.SecurityToken);
					httpRequest.AddParam("provider_type", info.Link.Name);
					using (IEnumerator<KeyValuePair<string, Attr>> enumerator = info.LinkData.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							HttpRequest httpRequest2 = httpRequest;
							KeyValuePair<string, Attr> keyValuePair = enumerator.Current;
							string key = keyValuePair.Key;
							KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
							httpRequest2.AddParam(key, keyValuePair2.Value);
						}
					}
					this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
					{
						this.OnNewLinkResponse(info, resp);
					});
				}
			}
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x000C8E1C File Offset: 0x000C701C
		private void OnNewLinkResponse(LinkInfo info, HttpResponse resp)
		{
			LinkConfirmType linkConfirmType = LinkConfirmType.None;
			switch (resp.StatusCode)
			{
			case 264:
				linkConfirmType = LinkConfirmType.LooseToLinked;
				break;
			case 265:
				linkConfirmType = LinkConfirmType.LinkedToLoose;
				break;
			case 266:
				resp.StatusCode = 200;
				break;
			case 267:
				linkConfirmType = LinkConfirmType.LinkedToLinked;
				break;
			}
			if (!resp.HasError && linkConfirmType != LinkConfirmType.None)
			{
				Attr attr = null;
				try
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					attr = jsonAttrParser.Parse(resp.Body);
				}
				catch (Exception ex)
				{
					Error err = new Error(ex.ToString());
					this.NotifyError(ErrorType.LinkParse, err, info.LinkData);
				}
				if (attr != null)
				{
					AttrDic asDic = attr.AsDic;
					string text = asDic.GetValue("confirm_link_token").AsValue.ToString();
					info.Token = text;
					info.ConfirmType = linkConfirmType;
					this.NotifyConfirmLink(info, linkConfirmType, text, attr);
				}
			}
			else
			{
				Error err2 = this.HandleResponseErrors(resp, ErrorType.Link);
				if (Error.IsNullOrEmpty(err2))
				{
					this.UpdateLinkData(info, false);
				}
			}
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x000C8F80 File Offset: 0x000C7180
		private void NotifyConfirmLink(LinkInfo info, LinkConfirmType type, string linkToken, Attr data)
		{
			bool flag = this._pendingLinkConfirms.Count != 0;
			this._pendingLinkConfirms.Add(info);
			if (!flag)
			{
				if (this.ConfirmLinkEvent != null)
				{
					this.ConfirmLinkEvent(info.Link, type, data, delegate(LinkConfirmDecision decision)
					{
						this.OnConfirmLinkNotifyBack(info, type, linkToken, decision);
					});
				}
				else
				{
					this.CancelLink(info);
				}
			}
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x000C9020 File Offset: 0x000C7220
		private void OnConfirmLinkNotifyBack(LinkInfo info, LinkConfirmType type, string linkToken, LinkConfirmDecision decision)
		{
			if (info.Token == linkToken)
			{
				this.ConfirmLink(linkToken, decision, delegate(Error err)
				{
					this.OnConfirmLinkNotifyBackEnd(info);
				});
			}
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x000C906C File Offset: 0x000C726C
		private void OnConfirmLinkNotifyBackEnd(LinkInfo info)
		{
			this._pendingLinkConfirms.Remove(info);
			if (this._pendingLinkConfirms.Count > 0)
			{
				LinkInfo linkInfo = this._pendingLinkConfirms.First<LinkInfo>();
				this._pendingLinkConfirms.Remove(linkInfo);
				this.NotifyConfirmLink(linkInfo, linkInfo.ConfirmType, linkInfo.Token, linkInfo.LinkData);
			}
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x000C90CC File Offset: 0x000C72CC
		private void CancelLink(LinkInfo info)
		{
			info.Link.Logout();
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x000C90DC File Offset: 0x000C72DC
		private List<UserMapping> LoadUserLinks(Attr data)
		{
			List<UserMapping> list = new List<UserMapping>();
			if (data.AttrType == AttrType.LIST)
			{
				AttrList asList = data.AsList;
				foreach (Attr attr in asList)
				{
					AttrDic asDic = attr.AsDic;
					string provider = asDic.GetValue("provider_type").AsValue.ToString();
					string id = asDic.GetValue("external_id").AsValue.ToString();
					list.Add(new UserMapping(id, provider));
				}
			}
			else if (data.AttrType == AttrType.DICTIONARY)
			{
				AttrDic asDic2 = data.AsDic;
				foreach (KeyValuePair<string, Attr> keyValuePair in asDic2)
				{
					string key = keyValuePair.Key;
					IEnumerator<KeyValuePair<string, Attr>> enumerator2;
					KeyValuePair<string, Attr> keyValuePair2 = enumerator2.Current;
					string id2 = keyValuePair2.Value.AsValue.ToString();
					list.Add(new UserMapping(id2, key));
				}
			}
			return list;
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x000C91D4 File Offset: 0x000C73D4
		private User LoadUser(Attr data)
		{
			if (data.AttrType != AttrType.DICTIONARY)
			{
				return null;
			}
			AttrDic asDic = data.AsDic;
			if (!asDic.ContainsKey("user_id"))
			{
				return null;
			}
			ulong num = 0UL;
			ulong.TryParse(asDic.GetValue("user_id").ToString(), out num);
			if (num == 0UL)
			{
				return null;
			}
			List<UserMapping> links = this.LoadUserLinks(asDic.Get("linked_accounts"));
			return new User(num, links, null);
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x000C9248 File Offset: 0x000C7448
		private LocalUser LoadLocalUser(Attr data)
		{
			User user = this.LoadUser(data);
			if (user == null)
			{
				return null;
			}
			return new LocalUser(user.Id, user.Links, data);
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x000C9280 File Offset: 0x000C7480
		private void OnNewLocalUser(HttpResponse resp)
		{
			Attr attr = null;
			try
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				attr = jsonAttrParser.Parse(resp.Body);
			}
			catch (Exception ex)
			{
				Error err = new Error(ex.ToString());
				this.NotifyError(ErrorType.UserParse, err, null);
				return;
			}
			ulong id = this.User.Id;
			AttrDic asDic = attr.AsDic;
			Attr data = null;
			if (asDic != null)
			{
				data = asDic.Get("login_data");
				this._user = this.LoadLocalUser(data);
			}
			this.GenericData = null;
			if (asDic.ContainsKey("generic_data"))
			{
				this.GenericData = new LoginGenericData(asDic.Get("generic_data"));
				if (this.GenericData.Upgrade.Type == UpgradeType.Forced)
				{
					Error err2 = new Error(this.GenericData.Upgrade.Message);
					this.NotifyError(ErrorType.ForceUpgrade, err2, asDic);
					return;
				}
				TimeUtils.Offset = this.GenericData.DeltaTime;
				if (this.NewGenericDataEvent != null)
				{
					this.NewGenericDataEvent(asDic.Get("generic_data"));
				}
			}
			if (this._user != null)
			{
				if (this.UserId != this._user.Id)
				{
					this.UserId = this._user.Id;
				}
				this.UserHasRegistered = true;
				foreach (LinkInfo linkInfo in this._links)
				{
					linkInfo.Link.OnNewLocalUser(this._user);
				}
				this._userAgreementService.LoadUserData(data);
				if (id != this.User.Id)
				{
					this.NotifyNewUser(attr);
				}
				else
				{
					this.NotifyUpdateUser(attr);
				}
			}
			else
			{
				Error err3 = new Error("Could not load the user.");
				AttrDic attrDic = new AttrDic(null);
				attrDic.Set("data", attr);
				this.NotifyError(ErrorType.UserParse, err3, attrDic);
			}
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x000C9498 File Offset: 0x000C7698
		private static int GetLinkConfirmTypeCode(LinkConfirmType type)
		{
			switch (type)
			{
			case LinkConfirmType.LinkedToLoose:
				return 265;
			case LinkConfirmType.LinkedToLinked:
				return 267;
			case LinkConfirmType.LooseToLinked:
				return 264;
			default:
				return 0;
			}
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x000C94D4 File Offset: 0x000C76D4
		private void OnLinkConfirmResponse(LinkInfo info, LinkConfirmDecision decision, HttpResponse resp, ErrorDelegate cbk)
		{
			Error err = this.HandleResponseErrors(resp, ErrorType.Link);
			bool flag = false;
			int linkChangeCode = 0;
			if (info != null)
			{
				linkChangeCode = SocialPointLogin.GetLinkConfirmTypeCode(info.ConfirmType);
				info.Token = string.Empty;
				info.ConfirmType = LinkConfirmType.None;
			}
			if (Error.IsNullOrEmpty(err))
			{
				if (decision == LinkConfirmDecision.Change)
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					Attr attr = null;
					try
					{
						attr = jsonAttrParser.Parse(resp.Body);
						if (attr != null)
						{
							ulong num = 0UL;
							ulong.TryParse(attr.ToString(), out num);
							if (num != 0UL)
							{
								if (num != this.UserId)
								{
									this._linkChangeCode = linkChangeCode;
									this._linkChange = true;
									this.UserId = num;
									flag = true;
								}
							}
							else
							{
								this.ClearUserId();
								flag = true;
							}
						}
						err = new Error("Confirm response did no contain a valid user id.");
					}
					catch (Exception ex)
					{
						err = new Error(ex.ToString());
					}
					if (!Error.IsNullOrEmpty(err))
					{
						AttrDic attrDic = new AttrDic(null);
						attrDic.Set("data", attr);
						this.NotifyError(ErrorType.LinkConfirmParse, err, attrDic);
					}
				}
				if (info != null)
				{
					if (decision == LinkConfirmDecision.Cancel)
					{
						this.CancelLink(info);
					}
					else
					{
						this.UpdateLinkData(info, flag);
					}
				}
			}
			if (cbk != null)
			{
				cbk(err);
			}
			if (flag)
			{
				info.Pending = true;
				this.restart();
			}
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000C9644 File Offset: 0x000C7844
		private void restart()
		{
			this.RestartEvent();
			if (this._restartLogin)
			{
				this.Login(null, LinkFilter.Auto);
			}
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x000C9664 File Offset: 0x000C7864
		private void NotifyNewUser(Attr data)
		{
			this.NewUserEvent(data);
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x000C9674 File Offset: 0x000C7874
		private void NotifyUpdateUser(Attr data)
		{
			this.UpdateUserEvent(data);
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x000C9684 File Offset: 0x000C7884
		private void NotifyNewLink(LinkInfo info, bool beforeFriends)
		{
			if (beforeFriends)
			{
				this.NewLinkBeforeFriendsEvent(info.Link);
			}
			else
			{
				this.NewLinkAfterFriendsEvent(info.Link);
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06002C1E RID: 11294 RVA: 0x000C96D8 File Offset: 0x000C78D8
		private string SignatureSuffix
		{
			get
			{
				string text = string.Empty;
				if (this.UserId != 0UL)
				{
					text = this.UserId.ToString("X");
					if (this.DeviceInfo != null)
					{
						string text2 = this.DeviceInfo.Uid;
						text2 = ((text2 == null || text2.Length <= 7) ? string.Empty : text2.Substring(0, 8));
						text = text + ":" + text2;
					}
				}
				else if (this.DeviceInfo != null)
				{
					text = this.DeviceInfo.Uid;
				}
				return text;
			}
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x000C9770 File Offset: 0x000C7970
		public void NotifyError(ErrorType type, Error err, AttrDic data = null)
		{
			if (data == null)
			{
				data = new AttrDic(null);
			}
			string text = string.Empty + (int)type;
			if (data.ContainsKey("http_code"))
			{
				text = text + "-" + data.GetValue("http_code");
			}
			string val = text + ":" + this.SignatureSuffix;
			data.SetValue("signature", val);
			if (this.TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic(null);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic.Set("error", attrDic2);
				AttrDic attrDic3 = new AttrDic(null);
				attrDic2.Set("login", attrDic3);
				attrDic3.SetValue("error_type", (int)type);
				attrDic3.SetValue("error_code", err.Code);
				attrDic3.SetValue("error_desc", err.Msg);
				int val2 = 0;
				if (data.AsDic.ContainsKey("http_code"))
				{
					val2 = data.AsDic.GetValue("http_code").ToInt();
				}
				attrDic3.SetValue("error_code", val2);
				attrDic3.Set("data", data);
				if (type != ErrorType.LinkLogin)
				{
					this.TrackEvent("errors.login_error", attrDic, null);
				}
			}
			if (this.ErrorEvent != null)
			{
				this.ErrorEvent(type, err.ToString(), data);
			}
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x000C98DC File Offset: 0x000C7ADC
		private void OnAppRequestResponse(HttpResponse resp, AppRequest req, ErrorDelegate cbk)
		{
			Error err = this.HandleResponseErrors(resp, ErrorType.AppRequest);
			if (Error.IsNullOrEmpty(err))
			{
				this.OnAppRequestLinkNotified(null, req, null, cbk);
				return;
			}
			this.OnAppRequestEnd(req, err, cbk);
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x000C9914 File Offset: 0x000C7B14
		private void OnAppRequestLinkNotified(LinkInfo info, AppRequest req, Error err, ErrorDelegate cbk)
		{
			if (Error.IsNullOrEmpty(err))
			{
				info = this.GetNextLinkInfo(info, LinkFilter.All);
				if (info != null)
				{
					info.Link.NotifyAppRequestRecipients(req, delegate(Error err2)
					{
						this.OnAppRequestLinkNotified(info, req, err2, cbk);
					});
					return;
				}
			}
			this.OnAppRequestEnd(req, err, cbk);
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x000C99A4 File Offset: 0x000C7BA4
		private void OnAppRequestEnd(AppRequest req, Error err, ErrorDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(err);
			}
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x000C99B4 File Offset: 0x000C7BB4
		private void UpdateLinkData(LinkInfo info, bool disableUpdatingFriends)
		{
			info.Link.UpdateLocalUser(this._user);
			this.NotifyNewLink(info, true);
			if (!disableUpdatingFriends && this.AutoUpdateFriends)
			{
				List<UserMapping> mappings = new List<UserMapping>();
				info.Link.GetFriendsData(ref mappings);
				this.UpdateFriends(mappings, delegate(List<User> users, Error err)
				{
					this.NotifyNewLink(info, false);
				});
			}
			else
			{
				this.NotifyNewLink(info, false);
			}
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000C9A48 File Offset: 0x000C7C48
		private void OnUpdateFriendsResponse(HttpResponse resp, List<UserMapping> mappings, uint block, LoginUsersDelegate cbk)
		{
			if (block > 0U)
			{
				Error err = this.HandleResponseErrors(resp, ErrorType.Friends);
				if (!Error.IsNullOrEmpty(err))
				{
					this.OnUpdateFriendsEnd(mappings, err, cbk);
					return;
				}
				List<User> friends = this.Friends;
				err = this.ParseUsersResponse(resp, ref friends);
				if (!Error.IsNullOrEmpty(err))
				{
					this.OnUpdateFriendsEnd(mappings, err, cbk);
					return;
				}
				this.Friends = friends;
			}
			HttpRequest httpRequest = new HttpRequest();
			this.SetupHttpRequest(httpRequest, "user/link/mapping");
			if (this.SetupUserMappingsHttpRequest(httpRequest, mappings, block))
			{
				this._httpClient.Send(httpRequest, delegate(HttpResponse resp2)
				{
					this.OnUpdateFriendsResponse(resp2, mappings, block + 1U, cbk);
				});
			}
			else
			{
				this.OnUpdateFriendsEnd(mappings, null, cbk);
			}
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000C9B40 File Offset: 0x000C7D40
		private void OnUpdateFriendsEnd(List<UserMapping> mappings, Error err, LoginUsersDelegate cbk)
		{
			List<User> list = (from u in this.Friends
			where (from map in mappings
			where u.HasLink(map.Id, null)
			select map).Count<UserMapping>() > 0
			select u).ToList<User>();
			if (this.AutoUpdateFriendsPhotosSize > 0U && list.Count > 0)
			{
				this.GetUsersPhotos(list, this.AutoUpdateFriendsPhotosSize, cbk);
			}
			else if (cbk != null)
			{
				this.UpdateUsersCache(list);
				cbk(this.Friends, err);
			}
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x000C9BBC File Offset: 0x000C7DBC
		private void OnUserPhotoLink(LinkInfo info, User user, List<User> users, uint photoSize, Error err, LoginUsersDelegate cbk)
		{
			if (user == null)
			{
				if (users.Count > 0)
				{
					this.OnUserPhotoLink(info, users.First<User>(), users, photoSize, err, cbk);
				}
				else
				{
					this.OnUsersPhotosEnd(users, err, cbk);
				}
			}
			else
			{
				if (user.AppInstalled)
				{
					this.GetCachedUserById(user.Id, ref user);
				}
				info = this.GetNextLinkInfo(info, LinkFilter.All);
				if (info != null)
				{
					info.Link.UpdateUserPhoto(user, photoSize, delegate(Error err2)
					{
						this.OnUserPhotoLink(info, user, users, photoSize, err2, cbk);
					});
				}
				else
				{
					int num = users.IndexOf(user);
					if (num != -1)
					{
						num++;
						if (users.Count > num)
						{
							user = users[num];
						}
						else
						{
							user = null;
						}
					}
					else
					{
						user = null;
					}
					if (user != null)
					{
						this.OnUserPhotoLink(null, user, users, photoSize, err, cbk);
					}
					else
					{
						this.OnUsersPhotosEnd(users, err, cbk);
					}
				}
			}
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x000C9D7C File Offset: 0x000C7F7C
		private void OnUsersPhotosEnd(List<User> users, Error err, LoginUsersDelegate cbk)
		{
			this.UpdateUsersCache(users);
			this.OnUsersEnd(users, err, cbk);
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x000C9D90 File Offset: 0x000C7F90
		private void OnUsersEnd(List<User> users, Error err, LoginUsersDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(users, err);
			}
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x000C9DA0 File Offset: 0x000C7FA0
		private void OnGetUsersByIdResponse(HttpResponse resp, List<UserMapping> mappings, uint block, uint photoSize, List<User> users, LoginUsersDelegate cbk)
		{
			Error err = resp.Error;
			if (Error.IsNullOrEmpty(err) && block > 0U)
			{
				err = this.HandleResponseErrors(resp, ErrorType.Users);
			}
			if (Error.IsNullOrEmpty(err) && block > 0U)
			{
				err = this.ParseUsersResponse(resp, ref users);
			}
			if (Error.IsNullOrEmpty(err))
			{
				HttpRequest httpRequest = new HttpRequest();
				this.SetupHttpRequest(httpRequest, "user/link/mapping");
				if (this.SetupUserMappingsHttpRequest(httpRequest, mappings, block))
				{
					httpRequest.AddQueryParam("session_id", this.User.SessionId);
					this._httpClient.Send(httpRequest, delegate(HttpResponse resp2)
					{
						this.OnGetUsersByIdResponse(resp2, mappings, block + 1U, photoSize, users, cbk);
					});
					return;
				}
			}
			this.OnGetUsersByIdEnd(photoSize, users, err, cbk);
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000C9EAC File Offset: 0x000C80AC
		private void OnGetUsersByIdEnd(uint photoSize, List<User> users, Error err, LoginUsersDelegate cbk)
		{
			this.UpdateUsersCache(users);
			if (Error.IsNullOrEmpty(err) && photoSize > 0U)
			{
				this.GetUsersPhotos(users, photoSize, delegate(List<User> u, Error err2)
				{
					this.OnUsersEnd(u, err2, cbk);
				});
			}
			else
			{
				this.OnUsersEnd(users, err, cbk);
			}
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x000C9F10 File Offset: 0x000C8110
		private Error ParseUsersResponse(HttpResponse resp, ref List<User> users)
		{
			if (resp.Body.Length > 0)
			{
				AttrList attrList = new AttrList(null);
				try
				{
					JsonAttrParser jsonAttrParser = new JsonAttrParser();
					attrList = jsonAttrParser.Parse(resp.Body).AsList;
				}
				catch (Exception ex)
				{
					this.NotifyError(ErrorType.UsersParse, new Error(ex.ToString()), null);
					return new Error(ex.ToString());
				}
				IEnumerator<Attr> enumerator = attrList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					AttrDic asDic = enumerator.Current.AsDic;
					User tmpUser = this.LoadUser(asDic);
					if (tmpUser != null)
					{
						foreach (LinkInfo linkInfo in this._links)
						{
							linkInfo.Link.UpdateUser(tmpUser);
						}
						users.RemoveAll((User u) => u == tmpUser);
						users.Add(tmpUser);
					}
				}
			}
			return null;
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000CA040 File Offset: 0x000C8240
		private bool GetCachedUserById(ulong userId, ref User user)
		{
			if (this.User.Id == userId)
			{
				user.Combine(this.User);
				return true;
			}
			User user2 = this._users.FirstOrDefault((User item) => item.Id == userId);
			if (user2 != null)
			{
				user.Combine(user2);
			}
			return user2 != null;
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x000CA0B4 File Offset: 0x000C82B4
		private bool GetCachedUserByTempId(string tempId, ref User user)
		{
			if (this.User.TempId == tempId)
			{
				user.Combine(this.User);
				return true;
			}
			User user2 = this._users.FirstOrDefault((User item) => item.TempId == tempId);
			if (user2 != null)
			{
				user.Combine(user2);
			}
			return user2 != null;
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x000CA130 File Offset: 0x000C8330
		private void UpdateUsersCache(List<User> tmpUsers)
		{
			List<User>.Enumerator enumerator = tmpUsers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (this.User == enumerator.Current)
				{
					this.User.Combine(enumerator.Current);
				}
				User user = this.Friends.FirstOrDefault((User item) => item == enumerator.Current);
				if (user != null)
				{
					user.Combine(enumerator.Current);
				}
				User user2 = this._users.FirstOrDefault((User item) => item == enumerator.Current);
				if (user2 != null)
				{
					user2.Combine(enumerator.Current);
				}
				else
				{
					this._users.Add(enumerator.Current);
				}
			}
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x000CA220 File Offset: 0x000C8420
		private void CleanOldFriends()
		{
			this.Friends.RemoveAll((User u) => this._links.FirstOrDefault((LinkInfo lInfo) => lInfo.Link.IsFriend(u)) == null);
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x000CA23C File Offset: 0x000C843C
		private void StoreUserId()
		{
			if (this.Storage != null)
			{
				this.Storage.Save("SocialPointLoginUserId", new AttrString(this.UserId.ToString()));
			}
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x000CA278 File Offset: 0x000C8478
		private bool SetupUserMappingsHttpRequest(HttpRequest req, List<UserMapping> mappings, uint block)
		{
			if (this.UserMappingsBlock == 0U && block > 0U)
			{
				return false;
			}
			int num = (int)(block * this.UserMappingsBlock);
			if (mappings.Count <= num)
			{
				return false;
			}
			AttrDic attrDic = new AttrDic(null);
			int num2 = (this.UserMappingsBlock != 0U) ? ((int)((long)num + (long)((ulong)this.UserMappingsBlock))) : mappings.Count;
			if (num2 > mappings.Count)
			{
				num2 = mappings.Count;
			}
			foreach (UserMapping userMapping in mappings)
			{
				if (!attrDic.ContainsKey(userMapping.Provider))
				{
					attrDic.Set(userMapping.Provider, new AttrList(null));
				}
				attrDic.Get(userMapping.Provider).AsList.AddValue(userMapping.Id);
			}
			JsonAttrSerializer jsonAttrSerializer = new JsonAttrSerializer();
			req.AddParam("ids", jsonAttrSerializer.SerializeString(attrDic));
			return true;
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x000CA370 File Offset: 0x000C8570
		private void SetupLoginHttpRequest(HttpRequest req)
		{
			req.AddHeader("Accept", "application/json");
			req.AcceptCompressed = true;
			if (req.Timeout == 0f)
			{
				req.Timeout = this.Timeout;
			}
			if (req.ActivityTimeout == 0f)
			{
				req.ActivityTimeout = this.ActivityTimeout;
			}
			string securityToken = this.SecurityToken;
			if (!req.HasParam("security_token") && !string.IsNullOrEmpty(securityToken))
			{
				req.AddParam("security_token", securityToken);
			}
			if (!req.HasParam("ts"))
			{
				req.AddParam("ts", TimeUtils.GetTimestamp(DateTime.UtcNow).ToString());
			}
			if (this.DeviceInfo != null)
			{
				if (!req.HasParam("device_model"))
				{
					req.AddParam("device_model", this.DeviceInfo.String);
				}
				if (!req.HasParam("client_version"))
				{
					req.AddParam("client_version", this.DeviceInfo.AppInfo.ShortVersion);
				}
				if (!req.HasParam("platform"))
				{
					req.AddParam("platform", this.DeviceInfo.Platform);
				}
				if (!req.HasParam("client_language"))
				{
					req.AddParam("client_language", this.Language);
				}
				if (!req.HasParam("device_language"))
				{
					req.AddParam("device_language", this.DeviceInfo.AppInfo.Language);
				}
				if (!req.HasParam("client_build"))
				{
					req.AddParam("client_build", this.DeviceInfo.AppInfo.Version);
				}
				if (!req.HasParam("client_appid"))
				{
					req.AddParam("client_appid", this.DeviceInfo.AppInfo.Id);
				}
				if (!req.HasParam("device_os"))
				{
					req.AddParam("device_os", this.DeviceInfo.PlatformVersion);
				}
				if (!req.HasParam("device_adid"))
				{
					req.AddParam("device_adid", this.DeviceInfo.AdvertisingId);
				}
				if (!req.HasParam("device_adid_enabled"))
				{
					req.AddParam("device_adid_enabled", (!this.DeviceInfo.AdvertisingIdEnabled) ? "0" : "1");
				}
				if (!req.HasParam("device_rooted"))
				{
					req.AddParam("device_rooted", (!this.DeviceInfo.Rooted) ? "0" : "1");
				}
				if (!req.HasParam("privileged_session_token") && !string.IsNullOrEmpty(this.PrivilegeToken))
				{
					req.AddParam("privileged_session_token", this.PrivilegeToken);
				}
			}
			if (!req.HasParam("link_change"))
			{
				req.AddParam("link_change", (!this._linkChange) ? "0" : "1");
			}
			if (!req.HasParam("link_change_code"))
			{
				req.AddParam("link_change_code", new AttrInt(this._linkChangeCode));
			}
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x000CA698 File Offset: 0x000C8898
		public void Login(ErrorDelegate cbk = null, LinkFilter filter = LinkFilter.Auto)
		{
			if (this.TrackEvent != null)
			{
				this.TrackEvent("game.loading", new AttrDic(null), null);
			}
			this.DoLogin(cbk, 0U, filter);
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x000CA6D0 File Offset: 0x000C88D0
		public void LoginLinks(ErrorDelegate cbk = null)
		{
			this.NextLinkLogin(null, cbk, LinkFilter.Normal);
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x000CA6DC File Offset: 0x000C88DC
		public void LoginLink(ILink link, ErrorDelegate cbk = null, LinkFilter linkFilter = LinkFilter.Auto)
		{
			LinkInfo info = this._links.FirstOrDefault((LinkInfo item) => item.Link == link);
			this.DoLinkLogin(info, cbk, linkFilter);
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x000CA718 File Offset: 0x000C8918
		public void AddLink(ILink link, LinkMode mode = LinkMode.Auto)
		{
			this.AddLinkInfo(new LinkInfo(link, mode));
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000CA728 File Offset: 0x000C8928
		public bool RemoveLink(ILink link)
		{
			LinkInfo linkInfo = this._links.FirstOrDefault((LinkInfo item) => item.Link == link);
			return linkInfo != null && this._links.Remove(linkInfo);
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x000CA770 File Offset: 0x000C8970
		public void ConfirmLink(string linkToken, LinkConfirmDecision decision, ErrorDelegate cbk = null)
		{
			LinkInfo linkInfo = this._links.FirstOrDefault((LinkInfo item) => item.Token == linkToken);
			HttpRequest httpRequest = new HttpRequest();
			this.SetupHttpRequest(httpRequest, "user/link/confirm");
			httpRequest.AddParam("security_token", this.SecurityToken);
			httpRequest.AddParam("confirm_link_token", linkToken);
			httpRequest.AddParam("decision", decision.ToString().ToLower());
			if (linkInfo != null)
			{
				linkInfo.Token = string.Empty;
			}
			this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				this.OnLinkConfirmResponse(linkInfo, decision, resp, cbk);
			});
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x000CA844 File Offset: 0x000C8A44
		public void ClearClientToken()
		{
			this._securityToken = null;
			if (this.Storage != null)
			{
				this.Storage.Remove("SocialPointLoginClientToken");
			}
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x000CA874 File Offset: 0x000C8A74
		public void ClearUserId()
		{
			this._userId = 0UL;
			this._userHasRegistered = false;
			this._userHasRegisteredLoaded = true;
			if (this.Storage != null)
			{
				this.Storage.Remove("SocialPointLoginUserId");
				this.Storage.Remove("SocialPointLoginHasRegistered");
			}
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x000CA8C4 File Offset: 0x000C8AC4
		public void ClearUser()
		{
			this.User = new LocalUser();
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x000CA8D4 File Offset: 0x000C8AD4
		public void ClearUsersCache()
		{
			this._users.Clear();
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x000CA8E4 File Offset: 0x000C8AE4
		public void GetFriendsByTempId(List<string> userIds, List<User> users)
		{
			List<User>.Enumerator enumerator = this.Friends.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string value = userIds.FirstOrDefault((string tmpId) => tmpId == enumerator.Current.TempId);
				if (!string.IsNullOrEmpty(value))
				{
					users.Add(enumerator.Current);
				}
			}
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x000CA94C File Offset: 0x000C8B4C
		public void SetupHttpRequest(HttpRequest req, string Uri)
		{
			if (req.Timeout == 0f)
			{
				req.Timeout = this.Timeout;
			}
			if (req.ActivityTimeout == 0f)
			{
				req.ActivityTimeout = this.ActivityTimeout;
			}
			req.Method = HttpRequest.MethodType.POST;
			req.Url = new Uri(this.GetUrl(Uri));
			this.SetupSessionParameter(req);
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000CA9B4 File Offset: 0x000C8BB4
		public void SetupSessionParameter(HttpRequest req)
		{
			if (this.User != null && !string.IsNullOrEmpty(this.User.SessionId))
			{
				req.AddQueryParam("session_id", this.User.SessionId);
			}
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000CAA00 File Offset: 0x000C8C00
		public void UpdateFriends(LoginUsersDelegate cbk = null)
		{
			List<UserMapping> mappings = new List<UserMapping>();
			foreach (LinkInfo linkInfo in this._links)
			{
				linkInfo.Link.GetFriendsData(ref mappings);
			}
			this.UpdateFriends(mappings, cbk);
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x000CAA4C File Offset: 0x000C8C4C
		public void UpdateFriends(List<UserMapping> mappings, LoginUsersDelegate cbk = null)
		{
			if (mappings.Count > 0)
			{
				HttpResponse resp = new HttpResponse(0);
				this.OnUpdateFriendsResponse(resp, mappings, 0U, cbk);
			}
			else if (cbk != null)
			{
				cbk(this.Friends, null);
			}
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x000CAA90 File Offset: 0x000C8C90
		public void GetUsersPhotos(List<User> users, uint photoSize, LoginUsersDelegate cbk = null)
		{
			if (users.Count == 0)
			{
				this.OnUsersPhotosEnd(users, null, cbk);
			}
			else
			{
				this.OnUserPhotoLink(null, null, users, photoSize, null, cbk);
			}
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000CAAC4 File Offset: 0x000C8CC4
		public void GetUsersPhotosById(List<ulong> userIds, uint photoSize, LoginUsersDelegate cbk = null)
		{
			this.GetUsersById(userIds, photoSize, cbk);
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000CAAD0 File Offset: 0x000C8CD0
		public void GetUsersPhotosByTempId(List<string> userIds, uint photoSize, LoginUsersDelegate cbk = null)
		{
			List<User> list = new List<User>();
			List<string>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User item = new User();
				if (this.GetCachedUserByTempId(enumerator.Current, ref item))
				{
					list.Add(item);
				}
			}
			this.GetUsersPhotos(list, photoSize, cbk);
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000CAB28 File Offset: 0x000C8D28
		public void GetUsersById(List<ulong> userIds, LoginUsersDelegate cbk = null)
		{
			this.GetUsersById(userIds, 0U, cbk);
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x000CAB34 File Offset: 0x000C8D34
		public void GetUsersById(List<ulong> userIds, uint photoSize, LoginUsersDelegate cbk = null)
		{
			List<User> list = new List<User>();
			List<UserMapping> list2 = new List<UserMapping>();
			List<ulong>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User item = new User();
				if (this.GetCachedUserById(enumerator.Current, ref item))
				{
					list.Add(item);
				}
				else
				{
					List<UserMapping> list3 = list2;
					ulong num = enumerator.Current;
					list3.Add(new UserMapping(num.ToString(), "sp"));
				}
			}
			HttpResponse resp = new HttpResponse(0);
			this.OnGetUsersByIdResponse(resp, list2, 0U, photoSize, list, cbk);
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x000CABC0 File Offset: 0x000C8DC0
		public void GetCachedUsersById(List<ulong> userIds, ref List<User> users)
		{
			List<ulong>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User item = new User();
				if (this.GetCachedUserById(enumerator.Current, ref item))
				{
					users.Add(item);
				}
			}
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x000CAC08 File Offset: 0x000C8E08
		public void GetCachedUsersByTempId(List<string> userIds, ref List<User> users)
		{
			List<string>.Enumerator enumerator = userIds.GetEnumerator();
			while (enumerator.MoveNext())
			{
				User item = new User();
				if (this.GetCachedUserByTempId(enumerator.Current, ref item))
				{
					users.Add(item);
				}
			}
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x000CAC50 File Offset: 0x000C8E50
		public void SendAppRequest(AppRequest req, ErrorDelegate cbk = null)
		{
			HttpRequest httpRequest = new HttpRequest();
			this.SetupHttpRequest(httpRequest, "requests");
			AttrDic attrDic = new AttrDic(null);
			attrDic.Set("type", new AttrString(req.Type));
			AttrDic attrDic2 = new AttrDic(null);
			foreach (User user in req.Recipients)
			{
				UserMapping appRequestRecipient = user.AppRequestRecipient;
				if (appRequestRecipient.Id != null)
				{
					if (appRequestRecipient.Provider == null)
					{
						appRequestRecipient.Provider = "sp";
					}
					if (!attrDic2.ContainsKey(appRequestRecipient.Provider))
					{
						attrDic2.Set(appRequestRecipient.Provider, new AttrList(null));
					}
					attrDic2.Get(appRequestRecipient.Provider).AsList.AddValue(appRequestRecipient.Id);
				}
			}
			attrDic.Set("to", attrDic2);
			httpRequest.Body = new JsonAttrSerializer().Serialize(attrDic);
			this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				this.OnAppRequestResponse(resp, req, cbk);
			});
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x000CAD8C File Offset: 0x000C8F8C
		public void GetReceivedAppRequests(AppRequestDelegate cbk = null)
		{
			HttpRequest httpRequest = new HttpRequest();
			this.SetupHttpRequest(httpRequest, "requests");
			httpRequest.Method = HttpRequest.MethodType.GET;
			this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				this.OnReceivedAppRequestResponse(resp, cbk);
			});
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x000CADE0 File Offset: 0x000C8FE0
		public void OnReceivedAppRequestResponse(HttpResponse resp, AppRequestDelegate cbk)
		{
			Error err = this.HandleResponseErrors(resp, ErrorType.ReceiveAppRequests);
			List<AppRequest> list = new List<AppRequest>();
			if (Error.IsNullOrEmpty(err))
			{
				JsonAttrParser jsonAttrParser = new JsonAttrParser();
				Attr attr = null;
				try
				{
					attr = jsonAttrParser.Parse(resp.Body);
					if (attr != null)
					{
						if (attr.AttrType == AttrType.DICTIONARY)
						{
							AttrDic asDic = attr.AsDic;
							foreach (KeyValuePair<string, Attr> keyValuePair in asDic)
							{
								AttrDic asDic2 = keyValuePair.Value.AsDic;
								AttrDic attrDic = asDic2;
								string key = "id";
								IEnumerator<KeyValuePair<string, Attr>> enumerator;
								KeyValuePair<string, Attr> keyValuePair2 = enumerator.Current;
								attrDic[key] = new AttrString(keyValuePair2.Key);
								AppRequest item = new AppRequest(asDic2["type"].AsValue.ToString(), asDic2);
								list.Add(item);
							}
						}
						else if (attr.AttrType == AttrType.LIST)
						{
							AttrList asList = attr.AsList;
							foreach (Attr attr2 in asList)
							{
								AttrDic asDic3 = attr2.AsDic;
								string type = asDic3.GetValue("type").AsValue.ToString();
								list.Add(new AppRequest(type, asDic3));
							}
						}
					}
				}
				catch (Exception ex)
				{
					err = new Error(ex.ToString());
				}
				if (!Error.IsNullOrEmpty(err))
				{
					AttrDic attrDic2 = new AttrDic(null);
					attrDic2.Set("data", attr);
					this.NotifyError(ErrorType.ReceiveAppRequests, err, attrDic2);
				}
			}
			if (cbk != null)
			{
				cbk(list, err);
			}
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x000CAF90 File Offset: 0x000C9190
		public void DeleteAppRequest(List<string> ids, ErrorDelegate cbk)
		{
			HttpRequest httpRequest = new HttpRequest();
			this.SetupHttpRequest(httpRequest, "requests");
			httpRequest.Method = HttpRequest.MethodType.DELETE;
			httpRequest.AddQueryParam("request_ids", string.Join(",", ids.ToArray()));
			this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				this.OnDeleteAppRequestResponse(resp, cbk);
			});
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x000CB000 File Offset: 0x000C9200
		public void OnDeleteAppRequestResponse(HttpResponse resp, ErrorDelegate cbk)
		{
			Error err = this.HandleResponseErrors(resp, ErrorType.ReceiveAppRequests);
			if (cbk != null)
			{
				cbk(err);
			}
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x000CB024 File Offset: 0x000C9224
		public ulong ForceLoadUserId()
		{
			return this.UserId;
		}

		// Token: 0x04001F08 RID: 7944
		private const string BaseUri = "{0}/{1}";

		// Token: 0x04001F09 RID: 7945
		private const string LoginUri = "user/login";

		// Token: 0x04001F0A RID: 7946
		private const string LinkUri = "user/link";

		// Token: 0x04001F0B RID: 7947
		private const string LinkConfirmUri = "user/link/confirm";

		// Token: 0x04001F0C RID: 7948
		private const string UserMappingUri = "user/link/mapping";

		// Token: 0x04001F0D RID: 7949
		private const string AppRequestsUri = "requests";

		// Token: 0x04001F0E RID: 7950
		private const char UriSeparator = '/';

		// Token: 0x04001F0F RID: 7951
		private const string SecurityTokenStorageKey = "SocialPointLoginClientToken";

		// Token: 0x04001F10 RID: 7952
		private const string UserIdStorageKey = "SocialPointLoginUserId";

		// Token: 0x04001F11 RID: 7953
		private const string UserHasRegisteredStorageKey = "SocialPointLoginHasRegistered";

		// Token: 0x04001F12 RID: 7954
		private const string HttpParamSessionId = "session_id";

		// Token: 0x04001F13 RID: 7955
		private const string HttpParamDeviceModel = "device_model";

		// Token: 0x04001F14 RID: 7956
		private const string HttpParamSecurityToken = "security_token";

		// Token: 0x04001F15 RID: 7957
		private const string HttpParamClientVersion = "client_version";

		// Token: 0x04001F16 RID: 7958
		private const string HttpParamPlatform = "platform";

		// Token: 0x04001F17 RID: 7959
		private const string HttpParamClientLanguage = "client_language";

		// Token: 0x04001F18 RID: 7960
		private const string HttpParamDeviceLanguage = "device_language";

		// Token: 0x04001F19 RID: 7961
		private const string HttpParamUserIds = "ids";

		// Token: 0x04001F1A RID: 7962
		private const string HttpParamSocialPointUserIds = "sp";

		// Token: 0x04001F1B RID: 7963
		private const string HttpParamAppRequestUserIds = "to";

		// Token: 0x04001F1C RID: 7964
		private const string HttpParamAppRequestType = "type";

		// Token: 0x04001F1D RID: 7965
		private const string HttpParamTimestamp = "ts";

		// Token: 0x04001F1E RID: 7966
		private const string HttpParamPlatformVersion = "device_os";

		// Token: 0x04001F1F RID: 7967
		private const string HttpParamDeviceAid = "device_adid";

		// Token: 0x04001F20 RID: 7968
		private const string HttpParamDeviceAidEnabled = "device_adid_enabled";

		// Token: 0x04001F21 RID: 7969
		private const string HttpParamDeviceRooted = "device_rooted";

		// Token: 0x04001F22 RID: 7970
		private const string HttpParamClientBuild = "client_build";

		// Token: 0x04001F23 RID: 7971
		private const string HttpParamClientAppId = "client_appid";

		// Token: 0x04001F24 RID: 7972
		private const string HttpParamLinkConfirmToken = "confirm_link_token";

		// Token: 0x04001F25 RID: 7973
		private const string HttpParamPrivilegeToken = "privileged_session_token";

		// Token: 0x04001F26 RID: 7974
		private const string HttpParamLinkChange = "link_change";

		// Token: 0x04001F27 RID: 7975
		private const string HttpParamLinkChangeCode = "link_change_code";

		// Token: 0x04001F28 RID: 7976
		private const string HttpParamLinkDecision = "decision";

		// Token: 0x04001F29 RID: 7977
		private const string HttpParamLinkType = "provider_type";

		// Token: 0x04001F2A RID: 7978
		private const string HttpParamRequestIds = "request_ids";

		// Token: 0x04001F2B RID: 7979
		private const string AttrKeyLinksData = "linked_accounts";

		// Token: 0x04001F2C RID: 7980
		private const string AttrKeyUserId = "user_id";

		// Token: 0x04001F2D RID: 7981
		private const string AttrKeyLinkProvider = "provider_type";

		// Token: 0x04001F2E RID: 7982
		private const string AttrKeyLinkExternalId = "external_id";

		// Token: 0x04001F2F RID: 7983
		private const string AttrKeyConfirmLinkToken = "confirm_link_token";

		// Token: 0x04001F30 RID: 7984
		private const string AttrKeyLoginData = "login_data";

		// Token: 0x04001F31 RID: 7985
		private const string AttrKeyGameData = "game_data";

		// Token: 0x04001F32 RID: 7986
		private const string AttrKeyGenericData = "generic_data";

		// Token: 0x04001F33 RID: 7987
		public const string AttrKeyData = "data";

		// Token: 0x04001F34 RID: 7988
		public const string AttrKeyHttpCode = "http_code";

		// Token: 0x04001F35 RID: 7989
		public const string AttrKeySignature = "signature";

		// Token: 0x04001F36 RID: 7990
		private const string EventNameLoading = "game.loading";

		// Token: 0x04001F37 RID: 7991
		private const string EventNameError = "errors.login_error";

		// Token: 0x04001F38 RID: 7992
		private const string AttrKeyEventError = "error";

		// Token: 0x04001F39 RID: 7993
		private const string AttrKeyEventLogin = "login";

		// Token: 0x04001F3A RID: 7994
		private const string AttrKeyEventErrorType = "error_type";

		// Token: 0x04001F3B RID: 7995
		private const string AttrKeyEventErrorCode = "error_code";

		// Token: 0x04001F3C RID: 7996
		private const string AttrKeyEventErrorMessage = "error_desc";

		// Token: 0x04001F3D RID: 7997
		private const string AttrKeyEventErrorHttpCode = "error_code";

		// Token: 0x04001F3E RID: 7998
		private const string AttrKeyEventErrorData = "data";

		// Token: 0x04001F3F RID: 7999
		private const string SignatureSeparator = ":";

		// Token: 0x04001F40 RID: 8000
		private const string SignatureCodeSeparator = "-";

		// Token: 0x04001F41 RID: 8001
		private const int InvalidSecurityTokenError = 480;

		// Token: 0x04001F42 RID: 8002
		private const int InvalidSessionError = 482;

		// Token: 0x04001F43 RID: 8003
		private const int InvalidLinkDataError = 483;

		// Token: 0x04001F44 RID: 8004
		private const int InvalidProviderTokenError = 484;

		// Token: 0x04001F45 RID: 8005
		private const int InvalidPrivilegeTokenError = 486;

		// Token: 0x04001F46 RID: 8006
		private const int MaintenanceMode = 503;

		// Token: 0x04001F47 RID: 8007
		private const int LooseToLinkedError = 264;

		// Token: 0x04001F48 RID: 8008
		private const int LinkedToLooseError = 265;

		// Token: 0x04001F49 RID: 8009
		private const int LinkedToSameError = 266;

		// Token: 0x04001F4A RID: 8010
		private const int LinkedToLinkedError = 267;

		// Token: 0x04001F4B RID: 8011
		private const int ForceUpgradeError = 485;

		// Token: 0x04001F4C RID: 8012
		public const uint DefaultMaxLoginRetries = 5U;

		// Token: 0x04001F4D RID: 8013
		public const float DefaultTimeout = 30f;

		// Token: 0x04001F4E RID: 8014
		public const float DefaultActivityTimeout = 15f;

		// Token: 0x04001F4F RID: 8015
		public const bool DefaultAutoUpdateFriends = true;

		// Token: 0x04001F50 RID: 8016
		public const uint DefaultAutoUpdateFriendsPhotoSize = 0U;

		// Token: 0x04001F51 RID: 8017
		public const uint DefaultUserMappingsBlock = 50U;

		// Token: 0x04001F52 RID: 8018
		private LocalUser _user;

		// Token: 0x04001F53 RID: 8019
		private int _session;

		// Token: 0x04001F54 RID: 8020
		public ulong ImpersonatedUserId;

		// Token: 0x04001F55 RID: 8021
		private IHttpClient _httpClient;

		// Token: 0x04001F56 RID: 8022
		private string _baseUrl;

		// Token: 0x04001F57 RID: 8023
		private List<LinkInfo> _links;

		// Token: 0x04001F58 RID: 8024
		private List<LinkInfo> _pendingLinkConfirms;

		// Token: 0x04001F59 RID: 8025
		private List<User> _users;

		// Token: 0x04001F5A RID: 8026
		private bool _restartLogin;

		// Token: 0x04001F5B RID: 8027
		private ulong _userId;

		// Token: 0x04001F5C RID: 8028
		private bool _userHasRegistered;

		// Token: 0x04001F5D RID: 8029
		private bool _userHasRegisteredLoaded;

		// Token: 0x04001F5E RID: 8030
		private string _securityToken;

		// Token: 0x04001F5F RID: 8031
		private bool _linkChange;

		// Token: 0x04001F60 RID: 8032
		private int _linkChangeCode;

		// Token: 0x04001F61 RID: 8033
		private LinkInfo _linkInfo;

		// Token: 0x04001F62 RID: 8034
		private LinkState _linkState;

		// Token: 0x04001F63 RID: 8035
		private UserAgreementService _userAgreementService;
	}
}
