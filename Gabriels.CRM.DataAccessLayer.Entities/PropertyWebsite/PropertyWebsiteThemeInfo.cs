using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite
{
	public class PropertyWebsiteThemeInfo : IEntity
	{
		public int IdPropertyWebsiteTheme { get; set; }
		public string ThemeName { get; set; }
	}
}
