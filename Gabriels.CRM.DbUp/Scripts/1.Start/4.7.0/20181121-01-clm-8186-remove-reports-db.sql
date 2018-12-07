IF(db_name() = 'CRM_GTS')
BEGIN
	UPDATE A SET A.Active = 'N'
	from Report_Configuration A where ReportName in ('Lead Management Report','Sales Agent Activity Report','Sales Agent Activity Summary Report')
END