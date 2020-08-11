UPDATE Report_Configuration
SET StoredProcedureParams = REPLACE(StoredProcedureParams, 'Country,', '')
WHERE ReportName = 'E-Team Referral Report'
GO

UPDATE Report_Configuration
SET StoredProcedureParams = StoredProcedureParams + ',City,State'
WHERE ReportName = 'E-Team Referral Report'
GO