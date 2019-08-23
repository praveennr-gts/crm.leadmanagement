using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Deals;


namespace Gabriels.CRM.BusinessLayer.Deals.Processsors
{
	public interface IDealCollectionProcessor
	{
		Task ProcessAsync(IEnumerable<Deal> deals);		
	}
	
}