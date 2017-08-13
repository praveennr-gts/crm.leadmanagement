using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
    public class AETaskType
    {
        #region Fields and Properties
            public int IdTaskType { get; set; }
            public string GroupName { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
        #endregion
        #region Constructor
        public AETaskType(DataRow Record)
        {
            this.IdTaskType = Convert.ToInt32(Record["IDAEProject"]);
            this.GroupName = Convert.ToString(Record["GroupName"]);
            this.Name = Convert.ToString(Record["Name"]);
            this.Description = Convert.ToString(Record["Description"]);

        }
        public AETaskType()
        {

        }
        #endregion
    }

    public class AETask {


    }
}