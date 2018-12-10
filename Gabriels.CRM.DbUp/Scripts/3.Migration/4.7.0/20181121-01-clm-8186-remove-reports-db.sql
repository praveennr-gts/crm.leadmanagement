USE CRM_GTS
GO
UPDATE A SET A.Active = 'N'
from Report_Configuration A where ReportName in ('Lead Management Report','Sales Agent Activity Report','Sales Agent Activity Summary Report')