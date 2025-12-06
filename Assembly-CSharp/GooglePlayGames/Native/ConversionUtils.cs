using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native
{
	// Token: 0x02000130 RID: 304
	internal static class ConversionUtils
	{
		// Token: 0x06000A6A RID: 2666 RVA: 0x00027238 File Offset: 0x00025438
		internal static ResponseStatus ConvertResponseStatus(CommonErrorStatus.ResponseStatus status)
		{
			switch (status + 5)
			{
			case (CommonErrorStatus.ResponseStatus)0:
				return ResponseStatus.Timeout;
			case CommonErrorStatus.ResponseStatus.VALID:
				return ResponseStatus.VersionUpdateRequired;
			case CommonErrorStatus.ResponseStatus.VALID_BUT_STALE:
				return ResponseStatus.NotAuthorized;
			case (CommonErrorStatus.ResponseStatus)3:
				return ResponseStatus.InternalError;
			case (CommonErrorStatus.ResponseStatus)4:
				return ResponseStatus.LicenseCheckFailed;
			case (CommonErrorStatus.ResponseStatus)6:
				return ResponseStatus.Success;
			case (CommonErrorStatus.ResponseStatus)7:
				return ResponseStatus.SuccessWithStale;
			}
			throw new InvalidOperationException("Unknown status: " + status);
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0002729C File Offset: 0x0002549C
		internal static UIStatus ConvertUIStatus(CommonErrorStatus.UIStatus status)
		{
			switch (status + 12)
			{
			case (CommonErrorStatus.UIStatus)0:
				return UIStatus.UiBusy;
			case (CommonErrorStatus.UIStatus)6:
				return UIStatus.UserClosedUI;
			case (CommonErrorStatus.UIStatus)7:
				return UIStatus.Timeout;
			case (CommonErrorStatus.UIStatus)8:
				return UIStatus.VersionUpdateRequired;
			case (CommonErrorStatus.UIStatus)9:
				return UIStatus.NotAuthorized;
			case (CommonErrorStatus.UIStatus)10:
				return UIStatus.InternalError;
			case (CommonErrorStatus.UIStatus)13:
				return UIStatus.Valid;
			}
			throw new InvalidOperationException("Unknown status: " + status);
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0002731C File Offset: 0x0002551C
		internal static Types.DataSource AsDataSource(DataSource source)
		{
			if (source == DataSource.ReadCacheOrNetwork)
			{
				return Types.DataSource.CACHE_OR_NETWORK;
			}
			if (source != DataSource.ReadNetworkOnly)
			{
				throw new InvalidOperationException("Found unhandled DataSource: " + source);
			}
			return Types.DataSource.NETWORK_ONLY;
		}
	}
}
