using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Network;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000562 RID: 1378
	public class CommandQueue : IDisposable, ICommandQueue
	{
		// Token: 0x06002EF5 RID: 12021 RVA: 0x000D2088 File Offset: 0x000D0288
		public CommandQueue(MonoBehaviour behaviour, IHttpClient client)
		{
			TimeUtils.OffsetChanged += this.OnTimeOffsetChanged;
			this._behaviour = behaviour;
			this._httpClient = client;
			this._synced = true;
			this.Reset();
		}

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06002EF6 RID: 12022 RVA: 0x000D21A4 File Offset: 0x000D03A4
		// (remove) Token: 0x06002EF7 RID: 12023 RVA: 0x000D21C0 File Offset: 0x000D03C0
		[Obsolete("Use CommandError event instead")]
		public event CommandErrorDelegate CommandErrorEvent
		{
			add
			{
				this.CommandError = (CommandErrorDelegate)Delegate.Combine(this.CommandError, value);
			}
			remove
			{
				this.CommandError = (CommandErrorDelegate)Delegate.Remove(this.CommandError, value);
			}
		}

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x06002EF8 RID: 12024 RVA: 0x000D21DC File Offset: 0x000D03DC
		// (remove) Token: 0x06002EF9 RID: 12025 RVA: 0x000D21F8 File Offset: 0x000D03F8
		[Obsolete("Use SyncChange event instead")]
		public event Action ConnectionEvent
		{
			add
			{
				this.SyncChange = (Action)Delegate.Combine(this.SyncChange, value);
			}
			remove
			{
				this.SyncChange = (Action)Delegate.Remove(this.SyncChange, value);
			}
		}

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x06002EFA RID: 12026 RVA: 0x000D2214 File Offset: 0x000D0414
		// (remove) Token: 0x06002EFB RID: 12027 RVA: 0x000D2230 File Offset: 0x000D0430
		[Obsolete("Use GeneralError event instead")]
		public event CommandQueue.GeneralErrorDelegate ErrorEvent
		{
			add
			{
				this.GeneralError = (CommandQueue.GeneralErrorDelegate)Delegate.Combine(this.GeneralError, value);
			}
			remove
			{
				this.GeneralError = (CommandQueue.GeneralErrorDelegate)Delegate.Remove(this.GeneralError, value);
			}
		}

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06002EFC RID: 12028 RVA: 0x000D224C File Offset: 0x000D044C
		// (remove) Token: 0x06002EFD RID: 12029 RVA: 0x000D2268 File Offset: 0x000D0468
		public event Action SyncChange = delegate()
		{
		};

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06002EFE RID: 12030 RVA: 0x000D2284 File Offset: 0x000D0484
		// (remove) Token: 0x06002EFF RID: 12031 RVA: 0x000D22A0 File Offset: 0x000D04A0
		public event CommandQueue.GeneralErrorDelegate GeneralError = delegate(CommandQueueErrorType A_0, Error A_1)
		{
		};

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06002F00 RID: 12032 RVA: 0x000D22BC File Offset: 0x000D04BC
		// (remove) Token: 0x06002F01 RID: 12033 RVA: 0x000D22D8 File Offset: 0x000D04D8
		public event CommandErrorDelegate CommandError = delegate(Command A_0, Error A_1, Attr A_2)
		{
		};

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x06002F02 RID: 12034 RVA: 0x000D22F4 File Offset: 0x000D04F4
		// (remove) Token: 0x06002F03 RID: 12035 RVA: 0x000D2310 File Offset: 0x000D0510
		public event CommandQueue.ResponseDelegate ResponseReceive = delegate(HttpResponse A_0)
		{
		};

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06002F04 RID: 12036 RVA: 0x000D232C File Offset: 0x000D052C
		// (remove) Token: 0x06002F05 RID: 12037 RVA: 0x000D2348 File Offset: 0x000D0548
		public event CommandQueue.ResponseAttrDelegate ResponseAttrReceive = delegate(AttrDic A_0)
		{
		};

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06002F06 RID: 12038 RVA: 0x000D2364 File Offset: 0x000D0564
		public DateTime CurrentTime
		{
			get
			{
				return TimeUtils.Now;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06002F07 RID: 12039 RVA: 0x000D236C File Offset: 0x000D056C
		public long CurrentTimestamp
		{
			get
			{
				return TimeUtils.Timestamp;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x000D2374 File Offset: 0x000D0574
		public bool Synced
		{
			get
			{
				return this._synced;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002F09 RID: 12041 RVA: 0x000D237C File Offset: 0x000D057C
		public DateTime SyncTime
		{
			get
			{
				return TimeUtils.GetTime((double)this.SyncTimestamp);
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002F0A RID: 12042 RVA: 0x000D238C File Offset: 0x000D058C
		public long SyncTimestamp
		{
			get
			{
				return this._syncTimestamp;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x000D2394 File Offset: 0x000D0594
		// (set) Token: 0x06002F0C RID: 12044 RVA: 0x000D239C File Offset: 0x000D059C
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

		// Token: 0x06002F0D RID: 12045 RVA: 0x000D23D4 File Offset: 0x000D05D4
		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.RegisterWillGoBackground(-25, new Action(this.OnAppWillGoBackground));
			appEvents.RegisterGameWasLoaded(-1000, new Action(this.OnGameWasLoaded));
			appEvents.WasOnBackground += this.OnWasOnBackground;
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x000D2414 File Offset: 0x000D0614
		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.UnregisterWillGoBackground(new Action(this.OnAppWillGoBackground));
			appEvents.UnregisterGameWasLoaded(new Action(this.OnGameWasLoaded));
			appEvents.WasOnBackground -= this.OnWasOnBackground;
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x000D2458 File Offset: 0x000D0658
		private void OnGameWasLoaded()
		{
			bool synced = this._synced;
			if (this._updateCoroutine == null)
			{
				this.Start();
			}
			this.CheckChangeSync(synced);
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x000D2484 File Offset: 0x000D0684
		private void OnAppWillGoBackground()
		{
			this._goToBackgroundTS = TimeUtils.Timestamp;
			if (this._updateCoroutine != null)
			{
				this.SendUpdate();
			}
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x000D24A4 File Offset: 0x000D06A4
		private void OnWasOnBackground()
		{
			if (this._goToBackgroundTS > TimeUtils.Timestamp)
			{
				this.RaiseClockChangeError();
			}
		}

		// Token: 0x17000783 RID: 1923
		// (set) Token: 0x06002F12 RID: 12050 RVA: 0x000D24BC File Offset: 0x000D06BC
		public SyncDelegate AutoSync
		{
			set
			{
				this._autoSync = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (set) Token: 0x06002F13 RID: 12051 RVA: 0x000D24C8 File Offset: 0x000D06C8
		public bool AutoSyncEnabled
		{
			set
			{
				this._autoSyncEnabled = value;
			}
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000D24D4 File Offset: 0x000D06D4
		public void Reset()
		{
			this._lastPacketId = 1;
			this._currentPacket = null;
			this._sendingPacket = null;
			this._currentPacketFlushed = false;
			this._sending = false;
			this._sentPackets = new List<Packet>();
			this._pendingAcks = new List<string>();
			this._sendingAcks = new List<string>();
			if (this._httpConn != null)
			{
				this._httpConn.RemoveEvent();
			}
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x000D253C File Offset: 0x000D073C
		private void SetStartValues()
		{
			this._lastSendTimestamp = this.CurrentTimestamp - (long)this.SendInterval;
			this._currentTimeout = this.Timeout;
			this._currentSendInterval = (float)this.SendInterval;
			this._syncTimestamp = this.CurrentTimestamp;
			this._synced = true;
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x000D258C File Offset: 0x000D078C
		public void SetConfigValues(int sendInterval, float timeOut)
		{
			this.SendInterval = sendInterval;
			this._currentSendInterval = (float)sendInterval;
			this.Timeout = timeOut;
			this._currentTimeout = timeOut;
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x000D25AC File Offset: 0x000D07AC
		private void OnTimeOffsetChanged(TimeSpan diff)
		{
			long num = (long)diff.TotalSeconds;
			this._lastSendTimestamp += num;
			this._syncTimestamp += num;
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x000D25E0 File Offset: 0x000D07E0
		public void Add(Command cmd, Action<Error, AttrDic> callback)
		{
			this.Add(cmd, delegate(Command acmd, Error error, Attr resp)
			{
				if (callback != null)
				{
					callback(error, resp.AsDic);
				}
			});
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x000D2610 File Offset: 0x000D0810
		public void Add(Command cmd, CommandErrorDelegate callback = null)
		{
			if (this._currentPacket == null)
			{
				this._currentPacket = new Packet();
			}
			if (!this._currentPacket.Add(cmd, callback))
			{
				this.RaiseClockChangeError();
			}
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x000D264C File Offset: 0x000D084C
		public int Remove(Packet.FilterDelegate callback = null)
		{
			int result = 0;
			if (this._currentPacket != null)
			{
				result = this._currentPacket.Remove(callback);
			}
			return result;
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x000D2674 File Offset: 0x000D0874
		public void Flush(Action callback)
		{
			this.Flush(delegate(Error err)
			{
				if (callback != null)
				{
					callback();
				}
			});
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x000D26A0 File Offset: 0x000D08A0
		public void Flush(Packet.FinishDelegate callback = null)
		{
			if (this._currentPacket == null)
			{
				this._currentPacket = new Packet();
			}
			this._currentPacketFlushed = true;
			if (callback != null)
			{
				Packet currentPacket = this._currentPacket;
				currentPacket.Finished = (Packet.FinishDelegate)Delegate.Combine(currentPacket.Finished, callback);
			}
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x000D26EC File Offset: 0x000D08EC
		public void Start()
		{
			this.SetStartValues();
			if (this.RequestSetup == null)
			{
				throw new MissingComponentException("Request setup callback not assigned.");
			}
			if (this._updateCoroutine == null)
			{
				this._updateCoroutine = this._behaviour.StartCoroutine(this.UpdateCoroutine());
			}
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x000D2738 File Offset: 0x000D0938
		public void Stop()
		{
			if (this._updateCoroutine != null)
			{
				this._behaviour.StopCoroutine(this._updateCoroutine);
				this._updateCoroutine = null;
			}
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x000D2760 File Offset: 0x000D0960
		public void Dispose()
		{
			this.Stop();
			this.Reset();
			this._autoSync = null;
			this.TrackEvent = null;
			if (this._appEvents != null)
			{
				this.DisconnectAppEvents(this._appEvents);
			}
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x000D2794 File Offset: 0x000D0994
		private IEnumerator UpdateCoroutine()
		{
			for (;;)
			{
				this.Update();
				yield return true;
			}
			yield break;
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x000D27B0 File Offset: 0x000D09B0
		private void Update()
		{
			if (this._lastSendTimestamp + (long)this._currentSendInterval < this.CurrentTimestamp)
			{
				this.SendUpdate();
			}
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x000D27D4 File Offset: 0x000D09D4
		public void Send(Action finish = null)
		{
			if (this._sending)
			{
				this._pendingSend = true;
				this._sendFinish = (Action)Delegate.Combine(this._sendFinish, finish);
			}
			else
			{
				this._sending = true;
				if (this._sendingPacket != null)
				{
					this.DoSend(this._sendingPacket, delegate
					{
						if (this._sendingPacket == null)
						{
							this.SendCurrent(finish);
						}
						else
						{
							if (finish != null)
							{
								finish();
							}
							this.AfterSend();
						}
					});
				}
				else
				{
					this.SendCurrent(finish);
				}
			}
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x000D2864 File Offset: 0x000D0A64
		private void SendCurrent(Action finish = null)
		{
			Packet packet = this.PrepareNextPacket(false);
			this.DoSend(packet, delegate
			{
				if (finish != null)
				{
					finish();
				}
				this.AfterSend();
			});
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x000D28A0 File Offset: 0x000D0AA0
		private void AfterSend()
		{
			this._sending = false;
			if (this._pendingSend)
			{
				this._pendingSend = false;
				Action sendFinish = this._sendFinish;
				this._sendFinish = null;
				this.Send(sendFinish);
			}
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x000D28DC File Offset: 0x000D0ADC
		private Packet PrepareNextPacket(bool withPing)
		{
			if (this._sendingPacket != null)
			{
				return this._sendingPacket;
			}
			if (this._currentPacket != null && (this._currentPacketFlushed || this._currentPacket.Atomic))
			{
				this._sendingPacket = this._currentPacket;
				this._currentPacketFlushed = false;
				this._currentPacket = null;
				return this._sendingPacket;
			}
			if (withPing && this.PingEnabled)
			{
				this._sendingPacket = new Packet();
				return this._sendingPacket;
			}
			return null;
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000D2968 File Offset: 0x000D0B68
		private void SendUpdate()
		{
			if (this._autoSyncEnabled && this._autoSync != null)
			{
				Attr attr = null;
				try
				{
					attr = this._autoSync();
				}
				catch (Exception e)
				{
					this.CatchException(e);
				}
				if (attr != null)
				{
					int hashCode = attr.GetHashCode();
					if (hashCode != this._lastAutoSyncDataHash)
					{
						this._lastAutoSyncDataHash = hashCode;
						this.Add(new SyncCommand(attr), null);
					}
					this.Flush(null);
				}
			}
			if (!this._sending)
			{
				this._sending = true;
				Packet packet = this.PrepareNextPacket(true);
				this.DoSend(packet, new Action(this.AfterSend));
			}
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x000D2A30 File Offset: 0x000D0C30
		private void BeforePacketSent(Packet packet)
		{
			if (!packet.HasId)
			{
				packet.Id = this._lastPacketId;
				this._lastPacketId++;
			}
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x000D2A58 File Offset: 0x000D0C58
		private void AfterPacketSent(Packet packet, bool success)
		{
			if (success)
			{
				if (this._sendingPacket == packet)
				{
					this._sendingPacket = null;
				}
				this._sentPackets.Add(packet);
			}
			this.ApplyBackoff(success);
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x000D2A94 File Offset: 0x000D0C94
		private void DoSend(Packet packet, Action finish)
		{
			if (packet == null)
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			this.BeforePacketSent(packet);
			Attr attr = packet.ToRequestAttr();
			if (this._pendingAcks.Count > 0)
			{
				AttrDic asDic = attr.AsDic;
				if (asDic != null)
				{
					AttrList attrList = new AttrList(null);
					this._sendingAcks = new List<string>(this._pendingAcks);
					foreach (string val in this._sendingAcks)
					{
						attrList.AddValue(val);
					}
					asDic.Set("acks", attrList);
				}
			}
			HttpRequest httpRequest = new HttpRequest();
			httpRequest.Body = new JsonAttrSerializer().Serialize(attr);
			httpRequest.AddHeader("Content-Type", "application/json");
			httpRequest.AddHeader("Accept", "application/json");
			httpRequest.AcceptCompressed = true;
			httpRequest.CompressBody = true;
			httpRequest.Priority = HttpRequestPriority.High;
			if (Math.Abs(httpRequest.Timeout) < Mathf.Epsilon)
			{
				httpRequest.Timeout = this._currentTimeout;
			}
			if (this.RequestSetup != null)
			{
				try
				{
					this.RequestSetup(httpRequest, "packet");
				}
				catch (Exception e)
				{
					this.CatchException(e);
				}
			}
			if (!httpRequest.HasParam("session_id"))
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			this._lastSendTimestamp = this.CurrentTimestamp;
			this._httpConn = this._httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				this.ProcessResponse(resp, packet);
				if (finish != null)
				{
					finish();
				}
			});
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x000D2CBC File Offset: 0x000D0EBC
		private void ProcessResponse(HttpResponse resp, Packet packet)
		{
			this.ResponseReceive(resp);
			if (this.IgnoreResponses)
			{
				this.AfterPacketSent(packet, true);
				foreach (PackedCommand packedCommand in packet)
				{
					if (packedCommand.Finished != null)
					{
						try
						{
							packedCommand.Finished(packedCommand.Command, null, null);
						}
						catch (Exception e)
						{
							this.CatchException(e);
						}
					}
				}
				if (packet.Finished != null)
				{
					packet.Finished(null);
				}
				foreach (string item in this._sendingAcks)
				{
					this._pendingAcks.Remove(item);
				}
				this._sendingAcks.Clear();
				return;
			}
			bool flag = this.CheckSync(resp);
			this.AfterPacketSent(packet, flag);
			if (flag)
			{
				AttrDic attrDic = this.ParseResponse(resp);
				if (attrDic != null)
				{
					this.ValidateResponse(attrDic);
				}
			}
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x000D2E34 File Offset: 0x000D1034
		private void ApplyBackoff(bool success)
		{
			if (success)
			{
				long num = this.CurrentTimestamp - this._lastSendTimestamp;
				this._currentTimeout = Mathf.Max((float)num, this.Timeout);
			}
			else
			{
				this._currentTimeout *= this.BackoffMultiplier;
			}
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x000D2E80 File Offset: 0x000D1080
		private void NotifyError(CommandQueueErrorType type, Error err, int httpCode = 0)
		{
			if (err.Code == 0)
			{
				err.Code = (int)type;
			}
			if (this.TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic(null);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic.Set("error", attrDic2);
				AttrDic attrDic3 = new AttrDic(null);
				attrDic2.Set("sync", attrDic3);
				attrDic3.SetValue("error_type", (int)type);
				attrDic3.SetValue("error_desc", err.Msg);
				attrDic3.SetValue("error_code", httpCode);
				this.TrackEvent("errors.sync", attrDic, null);
			}
			if (this.GeneralError != null)
			{
				this.GeneralError(type, err);
			}
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x000D2F30 File Offset: 0x000D1130
		private void NotifySyncChange()
		{
			if (this.TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic(null);
				AttrDic attrDic2 = new AttrDic(null);
				attrDic.Set("game", attrDic2);
				attrDic2.SetValue("synced", this._synced);
				this.TrackEvent("sync.change", attrDic, null);
			}
			this.SyncChange();
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x000D2F94 File Offset: 0x000D1194
		private bool CheckSync(HttpResponse resp)
		{
			bool synced = this._synced;
			this._synced = (!resp.HasConnectionError && resp.StatusCode < 500);
			this.CheckChangeSync(synced);
			if (!this._synced && this.MaxOutOfSyncInterval > 0 && this._syncTimestamp + (long)this.MaxOutOfSyncInterval < this.CurrentTimestamp)
			{
				this.NotifyError(CommandQueueErrorType.OutOfSync, new Error("Too much time passed without sync."), 0);
			}
			return this._synced;
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x000D3018 File Offset: 0x000D1218
		private void CheckChangeSync(bool value)
		{
			if (value != this._synced)
			{
				this._syncTimestamp = this.CurrentTimestamp;
				this.NotifySyncChange();
			}
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x000D3038 File Offset: 0x000D1238
		private AttrDic ParseResponse(HttpResponse resp)
		{
			AttrDic attrDic = null;
			string msg = "Could not parse json response.";
			try
			{
				attrDic = new JsonAttrParser().Parse(resp.Body).AsDic;
			}
			catch (Exception ex)
			{
				msg = ex.ToString();
			}
			if (resp.HasError)
			{
				int statusCode = resp.StatusCode;
				if (statusCode != 472)
				{
					if (statusCode != 482)
					{
						this.NotifyError(CommandQueueErrorType.HttpResponse, resp.Error, resp.StatusCode);
					}
					else
					{
						this.NotifyError(CommandQueueErrorType.SessionLost, resp.Error, resp.StatusCode);
					}
				}
				else
				{
					this.NotifyError(CommandQueueErrorType.ClockChange, resp.Error, resp.StatusCode);
				}
				return null;
			}
			if (attrDic == null)
			{
				this.NotifyError(CommandQueueErrorType.InvalidJson, new Error(msg), 0);
			}
			return attrDic;
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x000D3124 File Offset: 0x000D1324
		private Packet GetSentPacket(string sid)
		{
			int num;
			if (int.TryParse(sid, out num))
			{
				foreach (Packet packet in this._sentPackets)
				{
					if (num == packet.Id)
					{
						return packet;
					}
				}
			}
			return null;
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x000D31A8 File Offset: 0x000D13A8
		private void ValidateResponse(Attr data, PackedCommand pcmd)
		{
			if (pcmd == null)
			{
				return;
			}
			Error error = null;
			if (error == null)
			{
				error = AttrUtils.GetError(data);
			}
			if (error == null && pcmd.Command != null)
			{
				error = pcmd.Command.Validate(data);
			}
			if (pcmd.Finished != null)
			{
				try
				{
					pcmd.Finished(pcmd.Command, error, data);
				}
				catch (Exception e)
				{
					this.CatchException(e);
				}
			}
			if (error != null)
			{
				this.CommandError(pcmd.Command, error, data);
			}
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x000D3250 File Offset: 0x000D1450
		private void ValidateResponse(Attr data, Packet packet)
		{
			if (packet == null)
			{
				return;
			}
			Error error = AttrUtils.GetError(data);
			if (error != null)
			{
				if (packet.Finished != null)
				{
					packet.Finished(error);
				}
				this.NotifyError(CommandQueueErrorType.ResponseJson, error, 0);
				foreach (PackedCommand packedCommand in packet)
				{
					if (packedCommand.Finished != null)
					{
						try
						{
							packedCommand.Finished(packedCommand.Command, error, data);
						}
						catch (Exception e)
						{
							this.CatchException(e);
						}
					}
				}
				this._sentPackets.Remove(packet);
				return;
			}
			AttrDic asDic = data.AsDic;
			if (asDic.ContainsKey("commands"))
			{
				AttrDic asDic2 = asDic.Get("commands").AsDic;
				foreach (KeyValuePair<string, Attr> keyValuePair in asDic2)
				{
					PackedCommand command = packet.GetCommand(keyValuePair.Key);
					this.ValidateResponse(keyValuePair.Value, command);
					packet.Remove(command);
					if (command.Command != null)
					{
						this._pendingAcks.Add(command.Command.Id);
					}
				}
			}
			if (packet.Count == 0)
			{
				if (packet.Finished != null)
				{
					packet.Finished(error);
				}
				this._sentPackets.Remove(packet);
			}
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x000D3424 File Offset: 0x000D1624
		private void ValidateResponse(AttrDic data)
		{
			Error error = AttrUtils.GetError(data);
			if (error != null)
			{
				this.NotifyError(CommandQueueErrorType.ResponseJson, error, 0);
				return;
			}
			AttrDic asDic = data.Get("packets").AsDic;
			this.ResponseAttrReceive(asDic);
			foreach (KeyValuePair<string, Attr> keyValuePair in asDic)
			{
				Packet sentPacket = this.GetSentPacket(keyValuePair.Key);
				this.ValidateResponse(keyValuePair.Value, sentPacket);
			}
			foreach (string item in this._sendingAcks)
			{
				this._pendingAcks.Remove(item);
			}
			this._sendingAcks.Clear();
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x000D3538 File Offset: 0x000D1738
		private void CatchException(Exception e)
		{
			Debug.LogException(e);
			this.NotifyError(CommandQueueErrorType.Exception, new Error(e.ToString()), 0);
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x000D3554 File Offset: 0x000D1754
		private void RaiseClockChangeError()
		{
			if (this.GeneralError != null)
			{
				this.GeneralError(CommandQueueErrorType.ClockChange, new Error("Clock changed to the past"));
			}
		}

		// Token: 0x04002151 RID: 8529
		private const string Uri = "packet";

		// Token: 0x04002152 RID: 8530
		private const string AttrKeyPackets = "packets";

		// Token: 0x04002153 RID: 8531
		private const string AttrKeyCommands = "commands";

		// Token: 0x04002154 RID: 8532
		private const string AttrKeyAcks = "acks";

		// Token: 0x04002155 RID: 8533
		private const string ErrorEventName = "errors.sync";

		// Token: 0x04002156 RID: 8534
		private const string AttrKeyEventError = "error";

		// Token: 0x04002157 RID: 8535
		private const string AttrKeyEventSync = "sync";

		// Token: 0x04002158 RID: 8536
		private const string AttrKeyEventErrorType = "error_type";

		// Token: 0x04002159 RID: 8537
		private const string AttrKeyEventErrorMessage = "error_desc";

		// Token: 0x0400215A RID: 8538
		private const string AttrKeyEventErrorHttpCode = "error_code";

		// Token: 0x0400215B RID: 8539
		private const string SyncChangeEventName = "sync.change";

		// Token: 0x0400215C RID: 8540
		private const string AttrKeyGame = "game";

		// Token: 0x0400215D RID: 8541
		private const string AttrKeySynced = "synced";

		// Token: 0x0400215E RID: 8542
		private const string HttpParamSessionId = "session_id";

		// Token: 0x0400215F RID: 8543
		private const int MinServerErrorStatusCode = 500;

		// Token: 0x04002160 RID: 8544
		private const int SessionLostErrorStatusCode = 482;

		// Token: 0x04002161 RID: 8545
		private const int FutureTimeStatusCode = 472;

		// Token: 0x04002162 RID: 8546
		private const int StartPacketId = 1;

		// Token: 0x04002163 RID: 8547
		public const bool DefaultIgnoreResponses = false;

		// Token: 0x04002164 RID: 8548
		public const int DefaultSendInterval = 20;

		// Token: 0x04002165 RID: 8549
		public const int DefaultMaxOutOfSyncInterval = 0;

		// Token: 0x04002166 RID: 8550
		public const float DefaultTimeout = 60f;

		// Token: 0x04002167 RID: 8551
		public const float DefaultBackoffMultiplier = 1.1f;

		// Token: 0x04002168 RID: 8552
		public const bool DefaultPingEnabled = true;

		// Token: 0x04002169 RID: 8553
		private IAppEvents _appEvents;

		// Token: 0x0400216A RID: 8554
		private int _lastAutoSyncDataHash;

		// Token: 0x0400216B RID: 8555
		private SyncDelegate _autoSync;

		// Token: 0x0400216C RID: 8556
		private bool _autoSyncEnabled = true;

		// Token: 0x0400216D RID: 8557
		public CommandQueue.TrackEventDelegate TrackEvent;

		// Token: 0x0400216E RID: 8558
		public CommandQueue.RequestSetupDelegate RequestSetup;

		// Token: 0x0400216F RID: 8559
		public bool IgnoreResponses;

		// Token: 0x04002170 RID: 8560
		public int SendInterval = 20;

		// Token: 0x04002171 RID: 8561
		public int MaxOutOfSyncInterval;

		// Token: 0x04002172 RID: 8562
		public float Timeout = 60f;

		// Token: 0x04002173 RID: 8563
		public float BackoffMultiplier = 1.1f;

		// Token: 0x04002174 RID: 8564
		public bool PingEnabled = true;

		// Token: 0x04002175 RID: 8565
		private IHttpClient _httpClient;

		// Token: 0x04002176 RID: 8566
		private MonoBehaviour _behaviour;

		// Token: 0x04002177 RID: 8567
		private Packet _sendingPacket;

		// Token: 0x04002178 RID: 8568
		private Packet _currentPacket;

		// Token: 0x04002179 RID: 8569
		private List<Packet> _sentPackets;

		// Token: 0x0400217A RID: 8570
		private List<string> _pendingAcks;

		// Token: 0x0400217B RID: 8571
		private List<string> _sendingAcks;

		// Token: 0x0400217C RID: 8572
		private bool _sending;

		// Token: 0x0400217D RID: 8573
		private bool _synced;

		// Token: 0x0400217E RID: 8574
		private bool _currentPacketFlushed;

		// Token: 0x0400217F RID: 8575
		private long _syncTimestamp;

		// Token: 0x04002180 RID: 8576
		private Coroutine _updateCoroutine;

		// Token: 0x04002181 RID: 8577
		private int _lastPacketId;

		// Token: 0x04002182 RID: 8578
		private long _lastSendTimestamp;

		// Token: 0x04002183 RID: 8579
		private float _currentTimeout;

		// Token: 0x04002184 RID: 8580
		private float _currentSendInterval;

		// Token: 0x04002185 RID: 8581
		private IHttpConnection _httpConn;

		// Token: 0x04002186 RID: 8582
		private Action _sendFinish;

		// Token: 0x04002187 RID: 8583
		private long _goToBackgroundTS;

		// Token: 0x04002188 RID: 8584
		private bool _pendingSend;

		// Token: 0x02000E68 RID: 3688
		// (Invoke) Token: 0x06006F5E RID: 28510
		public delegate string StringDelegate();

		// Token: 0x02000E69 RID: 3689
		// (Invoke) Token: 0x06006F62 RID: 28514
		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);

		// Token: 0x02000E6A RID: 3690
		// (Invoke) Token: 0x06006F66 RID: 28518
		public delegate void GeneralErrorDelegate(CommandQueueErrorType type, Error err);

		// Token: 0x02000E6B RID: 3691
		// (Invoke) Token: 0x06006F6A RID: 28522
		public delegate void ResponseDelegate(HttpResponse resp);

		// Token: 0x02000E6C RID: 3692
		// (Invoke) Token: 0x06006F6E RID: 28526
		public delegate void ResponseAttrDelegate(AttrDic resp);

		// Token: 0x02000E6D RID: 3693
		// (Invoke) Token: 0x06006F72 RID: 28530
		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);
	}
}
