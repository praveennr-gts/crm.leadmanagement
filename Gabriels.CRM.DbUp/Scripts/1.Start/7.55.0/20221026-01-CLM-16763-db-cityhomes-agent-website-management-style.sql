IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_StyleManagement'
		)
BEGIN
	CREATE TABLE AgentWebsite_StyleManagement (
		IdAppUser INT
		,ColorSet NVARCHAR(500)
		,Fonts NVARCHAR(500)
		)
END
GO

