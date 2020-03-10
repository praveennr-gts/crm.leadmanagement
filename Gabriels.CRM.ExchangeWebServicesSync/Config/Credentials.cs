using Microsoft.Exchange.WebServices.Data;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security;

namespace Gabriels.CRM.ExchangeWebServicesSync
{
	//this class is used to get exchange settings per account from app.config file - serializes into custom collection
	public class CredentialElement : ConfigurationElement
	{
		[ConfigurationProperty("IdAccount", IsRequired = true)]
		public int IdAccount
		{
			get { return (int)base["IdAccount"]; }
			set { base["IdAccount"] = value; }
		}

		[ConfigurationProperty("IdAccountGroup", IsRequired = true)]
		public int IdAccountGroup
		{
			get { return (int)base["IdAccountGroup"]; }
			set { base["IdAccountGroup"] = value; }
		}

		[ConfigurationProperty("Version", IsRequired = true)]
		public string Version
		{
			set { base["Version"] = value; }
		}

		public ExchangeVersion ExchangeVersion
		{
			get
			{
				string version = (string)base["Version"];

				if (version == "Exchange2013_SP1")
				{
					return ExchangeVersion.Exchange2013_SP1;
				}
				else if (version == "Exchange2010_SP2")
				{
					return ExchangeVersion.Exchange2010_SP2;
				}
				else
				{
					return ExchangeVersion.Exchange2010_SP2;
				}
			}

		}

		[ConfigurationProperty("EmailAddress", IsRequired = true)]
		public string EmailAddress
		{
			get { return (string)base["EmailAddress"]; }
			set { base["EmailAddress"] = value; }
		}

		[ConfigurationProperty("UseNetworkCredentials", DefaultValue = true)]
		public bool UseNetworkCredentials
		{
			get { return (bool)base["UseNetworkCredentials"]; }
			set { base["UseNetworkCredentials"] = value; }
		}

		[ConfigurationProperty("TimeZoneName", DefaultValue = "Eastern Standard Time")]
		public string TimeZoneName
		{
			get { return (string)base["TimeZoneName"]; }
			set { base["TimeZoneName"] = value; }
		}

		[ConfigurationProperty("Password", IsRequired = true)]
		public String Password
		{
			set { base["Password"] = value; }
		}

		public SecureString SecurePassword
		{
			get
			{
				string pwd = (string)base["Password"];
				pwd = Encrypt.DecryptString(pwd);

				SecureString sec = new SecureString();
				foreach (char c in pwd)
					sec.AppendChar(c);
				sec.MakeReadOnly();
				return sec;
			}

		}
		public String DecryptedPassword
		{
			get
			{
				string pwd = (string)base["Password"];
				pwd = Encrypt.DecryptString(pwd);
				return pwd;
			}

		}

		[ConfigurationProperty("Url", IsRequired = true)]
		public String Url
		{
			set { base["Url"] = value; }
		}
		public Uri AutodiscoverUrl
		{
			get { return new Uri((string)base["Url"]); }

		}

		[ConfigurationProperty("ServerName")]
		public string ServerName
		{
			get { return (string)base["ServerName"]; }
			set { base["ServerName"] = value; }
		}

		internal string Key
		{
			get { return string.Format("{0}|{1}", IdAccount, IdAccountGroup); }
		}
	}
	[ConfigurationCollection(typeof(CredentialElement))]
	public class CredentialElementCollection : ConfigurationElementCollection, IEnumerable<CredentialElement>
	{
		internal const string PropertyName = "credential";
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMapAlternate;
			}
		}
		protected override string ElementName
		{
			get
			{
				return PropertyName;
			}
		}
		protected override bool IsElementName(string elementName)
		{
			if (elementName == null) throw new ArgumentNullException("elementName");
			return elementName.Equals(PropertyName,
				StringComparison.InvariantCultureIgnoreCase);
		}

		public override bool IsReadOnly()
		{
			return false;
		}
		protected override ConfigurationElement CreateNewElement()
		{
			return new CredentialElement();
		}
		protected override object GetElementKey(ConfigurationElement Element)
		{
			return ((CredentialElement)(Element)).Key;
		}

		public CredentialElement this[int Idx]
		{
			get { return (CredentialElement)BaseGet(Idx); }
		}

		public new IEnumerator<CredentialElement> GetEnumerator()
		{
			return this.BaseGetAllKeys().Select(Key => (CredentialElement)BaseGet(Key)).GetEnumerator();
		}
	}
	public class CredentialSection : ConfigurationSection
	{
		[ConfigurationProperty("credentials")]
		public CredentialElementCollection Credentials
		{
			get { return ((CredentialElementCollection)(base["credentials"])); }

		}
	}
}


