SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetBulkContactsByIdContact] @IdContact intTVP READONLY
AS
BEGIN
	DECLARE @ExternalSync AS TABLE (
		IdContact INT
		,ExchangeOffice365 VARCHAR(200)
		,Google VARCHAR(200)
		,ExchangeServer VARCHAR(200)
		,[ReSource] VARCHAR(200)
		)

	-- insert a new line for every idContact
	INSERT INTO @ExternalSync
	SELECT IdContact
		,[1] AS ExchangeOffice365
		,[2] AS Google
		,[3] AS ExchangeServer
		,[4] AS [ReSource]
	FROM (
		SELECT ExternalSyncId
			,SyncProviderType
			,c.IdContact
		FROM contact_externalsync c
		INNER JOIN @IdContact A ON A.[VALUE] = C.IDCONTACT
		) d
	PIVOT(MAX(ExternalSyncId) FOR SyncProviderType IN (
				[1]
				,[2]
				,[3]
				,[4]
				)) PIV

	------ To Satisfy Code side. Code side except a row to be returned
	IF (
			NOT EXISTS (
				SELECT *
				FROM @ExternalSync
				)
			)
	BEGIN
		INSERT INTO @ExternalSync
		SELECT ''
			,''
			,''
			,''
			,''
	END

	SELECT IdContact = c.IdContact
		,IdAgent = IdAgent
		,SharedIdAppUsers = ISNULL(string_agg(SharedIdAppUser, ','), '')  
		,[ReSource] = ISNULL([ReSource], '')
	FROM Contact c
	INNER JOIN @IdContact A ON A.[VALUE] = C.IDCONTACT
	LEFT JOIN Contact_Users cu ON c.IdContact = cu.IdContact
	LEFT JOIN @ExternalSync es ON c.IdContact = es.IdContact
	GROUP BY c.IdContact
		,IdAgent
		,[ReSource]

END

GO
GRANT EXEC
	ON [dbo].[usp_CRM_GetBulkContactsByIdContact]
	TO [crm]