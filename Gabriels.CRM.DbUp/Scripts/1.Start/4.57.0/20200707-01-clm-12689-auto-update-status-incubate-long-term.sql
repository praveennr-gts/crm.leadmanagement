IF OBJECT_ID('Log_CampaignContactsUpdated') IS NULL
BEGIN
	CREATE TABLE Log_CampaignContactsUpdated (
		IdCampaign INT
		,DateProcessed DATETIME
		)

	EXEC (
			'INSERT INTO Log_CampaignContactsUpdated
SELECT C.IdCampaign,GETDATE()
FROM Campaign C INNER JOIN Queue_DripEmail Q ON C.IdCampaign = Q.IdCampaign
WHERE C.AccountHierarchy = ''526/526/1'' AND C.Active = ''Y'' AND Q.ProcessStatus = 1 AND C.[Name] LIKE ''General Registration%'' AND C.DateCreated < = ''2020-06-17 07:50:19.250'''
			)
END
GO
