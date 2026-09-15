using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using Gabriels.CRM.Services.MediaCarouselSync.Core;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.Hosting
{
	/// <summary>
	/// Minimal HTTP control surface for the service. Three routes:
	///   POST /trigger  → kick a manual run (202 on start, 409 if already running)
	///   GET  /status   → current run state (200)
	///   GET  /health   → liveness probe (200)
	/// </summary>
	/// <remarks>
	/// Localhost-only by default. No auth — if the prefix is ever changed to a
	/// non-loopback address, add an API-key check at minimum.
	/// </remarks>
	public class TriggerHttpListener : IDisposable
	{
		private readonly JobRunner _jobRunner;
		private readonly string _prefix;
		private readonly HttpListener _listener = new HttpListener();
		private CancellationTokenSource _cts;
		private Task _acceptLoop;
		private bool _disposed;

		public TriggerHttpListener(JobRunner jobRunner, string prefix)
		{
			_jobRunner = jobRunner;
			_prefix = prefix;
			_listener.Prefixes.Add(_prefix);
		}

		public void Start()
		{
			_cts = new CancellationTokenSource();
			_listener.Start();
			ExceptionLogger.LogInfo(new CRMException(
				$"TriggerHttpListener: listening on {_prefix}"));
			_acceptLoop = Task.Run(() => AcceptLoopAsync(_cts.Token));
		}

		public void Stop()
		{
			try
			{
				_cts?.Cancel();
				_listener?.Stop();
				_acceptLoop?.Wait(TimeSpan.FromSeconds(5));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogInfo(new CRMException(
					$"TriggerHttpListener: error during stop (ignored): {ex.Message}"));
			}
			finally
			{
				try { _listener?.Close(); } catch { /* ignore */ }
			}
		}

		public void Dispose()
		{
			if (_disposed) return;
			_disposed = true;
			Stop();
			_cts?.Dispose();
		}

		// ----------------------------------------------------------------------

		private async Task AcceptLoopAsync(CancellationToken ct)
		{
			while (!ct.IsCancellationRequested)
			{
				HttpListenerContext context;
				try
				{
					context = await _listener.GetContextAsync().ConfigureAwait(false);
				}
				catch (HttpListenerException) when (ct.IsCancellationRequested) { return; }
				catch (ObjectDisposedException) { return; }
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(
						"TriggerHttpListener: accept-loop error.", ex));
					continue;
				}

				// Fire-and-forget request handling. Each request handles its own errors.
				_ = Task.Run(() => HandleRequestAsync(context));
			}
		}

		private async Task HandleRequestAsync(HttpListenerContext context)
		{
			try
			{
				var method = context.Request.HttpMethod;
				var path = (context.Request.Url?.AbsolutePath ?? "/").TrimEnd('/');
				if (path.Length == 0)
				{
					path = "/";
				}

				if (method == "POST" && path == "/trigger")
				{
					await HandleTriggerAsync(context).ConfigureAwait(false);
				}
				else if (method == "GET" && path == "/status")
				{
					HandleStatus(context);
				}
				else if (method == "GET" && path == "/health")
				{
					WriteJson(context, 200, new { status = "healthy" });
				}
				else
				{
					WriteJson(context, 404, new { error = "not_found" });
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					"TriggerHttpListener: request handler error.", ex));
				try { WriteJson(context, 500, new { error = "internal_error" }); }
				catch { /* ignore */ }
			}
			finally
			{
				try { context.Response.Close(); } catch { /* ignore */ }
			}
		}

		private async Task HandleTriggerAsync(HttpListenerContext context)
		{
			// Fire-and-forget so the HTTP response returns immediately with 202.
			// The actual run happens in the background; clients can poll /status.
			var triggerTask = Task.Run(async () =>
			{
				try
				{
					await _jobRunner.TryRunAsync(TriggerTypes.Manual).ConfigureAwait(false);
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(
						"TriggerHttpListener: background trigger run failed.", ex));
				}
			});

			// Give the runner a tick to grab (or fail to grab) the gate so the
			// 202/409 decision is based on actual state, not a race.
			await Task.Delay(50).ConfigureAwait(false);

			if (_jobRunner.IsRunning && _jobRunner.CurrentRunTriggerType == TriggerTypes.Manual)
			{
				WriteJson(context, 202, new
				{
					status = "started",
					message = "Sync job triggered."
				});
			}
			else if (_jobRunner.IsRunning)
			{
				// Another (scheduled) run is in progress
				WriteJson(context, 409, new
				{
					status = "already_running",
					message = "A sync run is already in progress.",
					startedAtUtc = _jobRunner.CurrentRunStartedAtUtc,
					triggerType = _jobRunner.CurrentRunTriggerType
				});
			}
			else
			{
				// The trigger task may have completed extremely fast (e.g., zero users
				// to process). Report as started; clients can verify via /status.
				WriteJson(context, 202, new
				{
					status = "started",
					message = "Sync job triggered (may have completed already; check /status)."
				});
			}
		}

		private void HandleStatus(HttpListenerContext context)
		{
			WriteJson(context, 200, new
			{
				isRunning = _jobRunner.IsRunning,
				startedAtUtc = _jobRunner.CurrentRunStartedAtUtc,
				triggerType = _jobRunner.CurrentRunTriggerType
			});
		}

		private static void WriteJson(HttpListenerContext ctx, int statusCode, object payload)
		{
			var json = JsonConvert.SerializeObject(payload);
			var bytes = Encoding.UTF8.GetBytes(json);
			ctx.Response.StatusCode = statusCode;
			ctx.Response.ContentType = "application/json; charset=utf-8";
			ctx.Response.ContentLength64 = bytes.Length;
			ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
		}
	}
}
