using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Reflection;

namespace Gabriels.CRM.Services.MediaCarouselSync.Tests.Support
{
	/// <summary>
	/// Temporarily overrides appSettings values so the configuration parsing can be tested.
	/// </summary>
	/// <remarks>
	/// SyncServiceSettings.Load reads ConfigurationManager directly, which is right for production -
	/// it fails at startup rather than half way through a run - but leaves no seam for a test. The
	/// collection ConfigurationManager hands back is read-only, so this flips the flag by reflection,
	/// applies the overrides, and puts everything back on Dispose.
	///
	/// Test-only, and deliberately confined to this class: nothing in the service was changed to
	/// make its configuration testable.
	/// </remarks>
	public sealed class AppSettingsScope : IDisposable
	{
		private static readonly FieldInfo ReadOnlyField =
			typeof(NameObjectCollectionBase).GetField("_readOnly", BindingFlags.Instance | BindingFlags.NonPublic);

		private readonly NameValueCollection _appSettings;
		private readonly Dictionary<string, string> _originalValues = new Dictionary<string, string>();

		public AppSettingsScope()
		{
			_appSettings = ConfigurationManager.AppSettings;
			SetReadOnly(false);
		}

		/// <summary>Sets a value for the lifetime of the scope.</summary>
		public AppSettingsScope With(string key, string value)
		{
			Remember(key);
			_appSettings.Set(key, value);
			return this;
		}

		/// <summary>Removes a key for the lifetime of the scope, to test a missing setting.</summary>
		public AppSettingsScope Without(string key)
		{
			Remember(key);
			_appSettings.Remove(key);
			return this;
		}

		public void Dispose()
		{
			foreach (var original in _originalValues)
			{
				if (original.Value == null)
				{
					_appSettings.Remove(original.Key);
				}
				else
				{
					_appSettings.Set(original.Key, original.Value);
				}
			}

			SetReadOnly(true);
		}

		private void Remember(string key)
		{
			if (!_originalValues.ContainsKey(key))
			{
				_originalValues.Add(key, _appSettings[key]);
			}
		}

		private void SetReadOnly(bool readOnly)
		{
			if (ReadOnlyField == null)
			{
				throw new InvalidOperationException(
					"NameObjectCollectionBase._readOnly was not found - the runtime's internals have " +
					"changed and AppSettingsScope needs updating.");
			}

			ReadOnlyField.SetValue(_appSettings, readOnly);
		}
	}
}
