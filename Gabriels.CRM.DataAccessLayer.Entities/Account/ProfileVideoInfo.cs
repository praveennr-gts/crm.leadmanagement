using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	public class ProfileVideoInfo
	{
		public int VideoId { get; set; }

		public string IdLanguage { get; set; }

		public string Title { get; set; }

		public string PreviewImage { get; set; }

		public string VideoUrl { get; set; }
	}
}
