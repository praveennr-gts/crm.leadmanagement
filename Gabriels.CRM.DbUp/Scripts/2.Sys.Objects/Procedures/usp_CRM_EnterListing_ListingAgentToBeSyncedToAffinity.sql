SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_EnterListing_ListingAgentToBeSyncedToAffinity] @IdListing NVARCHAR(300)
	,@Method NVARCHAR(100)
AS
BEGIN
	DECLARE @URL NVARCHAR(MAX)
	DECLARE @Object AS INT;
	DECLARE @ResponseText AS VARCHAR(8000);
	DECLARE @Body AS NVARCHAR(MAX);
	DECLARE @Idstatus as Int;
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
	DECLARE @hr INT
		,@IdWeb NVARCHAR(300)
		,@Tst_IdListing NVARCHAR(300)
		,@IdListingStatus INT
		,@IdWebsite INT
		,@New_IdAccount INT

		
			SET @URL = 'https://api-prd.admintool.gabriels.net/api/ListingContact?idAccountGroup={{IdAccountGroup}}&idAccount={{IdAccount}}&idListing={{IdListing}}'
		



	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdListingStatus = IdListingStatus
	FROM [EnterListings_ManuallyEntered]
	WHERE IdListing = @IdListing

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountgroup = @IdAccountGroup
	AND IdAccount = @IdAccount

	IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Enterlistings_IdAccount
		WHERE IdWebsite = @IdWebsite
			AND ListingStatus_Code = @IdListingStatus
		)
		BEGIN
			SET @New_IdAccount = (
					SELECT IdAccount
					FROM Configuration_Enterlistings_IdAccount
					WHERE IdWebsite = @IdWebsite
						AND ListingStatus_Code = @IdListingStatus
					)
			SET @IdAccount = @New_IdAccount
		END

	SET @IdWeb = (
			SELECT REPLACE(SUBSTRING(REPLACE(@IdListing,LEFT(@IdListing, CHARINDEX('l', @IdListing)+1),''),
					CHARINDEX('-',REPLACE(@IdListing,LEFT(@IdListing, CHARINDEX('l', @IdListing)+1),'')), 
					LEN(REPLACE(@IdListing,LEFT(@IdListing, CHARINDEX('l', @IdListing)+1),''))),'-','')
			)

	SET @Tst_IdListing = CAST(@IdAccount AS VARCHAR)+'-'+@IdWeb

	
		SET @URL = REPLACE(@URL, '{{IdAccountGroup}}', @IdAccountGroup)
		SET @URL = REPLACE(@URL, '{{IdAccount}}', @IdAccount)
		SET @URL = REPLACE(@URL, '{{IdListing}}', @Tst_IdListing)
	


	SELECT DISTINCT IdNo
		,IdListing
		,IdAgent
		,AgentName
		,Phone1
		,Phone2
		,IdPhone1Type
		,IdPhone2Type
		,Email
		,ROW_NUMBER() OVER (
			ORDER BY a.[Primary]
			) AS SequenceNo
	,c.Name AS representedBy
	INTO #TEMP
	FROM [EnterListings_ManuallyEntered_Agents] a with(nolock)
	INNER JOIN Configuration_EnterListings_Representation c with(nolock)
	ON a.IdRepresentation = c.IdRep
	WHERE a.IdListing = @IdListing

	SELECT DISTINCT AgentEmail, COALESCE(NULLIF(AgentPhonePrimary,''),NULLIF(AgentPhoneMobile,''),AgentPhoneOffice) AS phonePrimary,
		AgentPhoneOffice AS phoneSecondary, b.IdAgent, b.IdListing,
		AgentUrl,AgentFax,AgentPhoto,AgentLogo
		INTO #AgentDetails
	FROM Cache_Agent_ContactInfo a WITH (NOLOCK)
	INNER JOIN #TEMP b
	ON a.IdAgent = b.IdAgent
	WHERE a.IdWebsite = @IdWebsite

	SET @BODY = (
			SELECT DISTINCT CONVERT(BIT, 0) AS supercedeFlag
				,JSON_QUERY('[' + ISNULL((
							SELECT ISNULL(NULLIF(c.SequenceNo, ''), 0) AS sequenceNo
								,CAST(ISNULL(b.IdAgent, '') AS NVARCHAR) AS idAgent
								,CAST(ISNULL(b.AgentName, '') AS NVARCHAR) AS agentName
								,CAST(ISNULL(ISNULL(NULLIF(b.Email,''), d.AgentEmail),'') AS NVARCHAR) AS email
								,CAST(ISNULL(ISNULL(NULLIF(b.Phone1,''), d.phonePrimary),'') AS NVARCHAR) AS phonePrimary
								,CAST(ISNULL(ISNULL(NULLIF(b.Phone2,''), d.phoneSecondary),'') AS NVARCHAR) AS phoneSecondary
								,ISNULL(d.AgentUrl, '')AS [url]
								,ISNULL(d.AgentFax, '')  AS fax
								,ISNULL(d.AgentPhoto, '') AS photo
								,ISNULL(d.AgentLogo, '')  AS logo
							,CAST(ISNULL(c.representedBy, '') AS NVARCHAR) AS representedBy
							FROM [EnterListings_ManuallyEntered_Agents] b
							INNER JOIN #TEMP c ON b.IdListing = c.IdListing  AND b.IdNo = c.idno
							LEFT JOIN #AgentDetails d ON c.IdAgent = d.IdAgent AND c.Idlisting = d.IdListing
							WHERE b.IdListing = @IdListing
							FOR JSON PATH
								,WITHOUT_ARRAY_WRAPPER
							), '') + ']') agents
			FOR JSON PATH
				,WITHOUT_ARRAY_WRAPPER
			)

	SELECT @Body AS body
		,@Object AS OBJECT
		,@Method AS method
		,@URL AS url

	EXEC sp_OACreate 'MSXML2.XMLHTTP'
		,@Object OUT;

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	EXEC sp_OAMethod @Object
		,'open'
		,NULL
		,@Method
		,@URL
		,'false'

	IF @hr <> 0
		EXEC sp_OAGetErrorInfo @Object

	EXEC sp_OAMethod @Object
		,'setRequestHeader'
		,NULL
		,'Content-Type'
		,'application/json'

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	EXEC sp_OAMethod @Object
		,'send'
		,NULL
		,@body

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	EXEC sp_OAMethod @Object
		,'responseText'
		,@ResponseText OUTPUT

		Exec  sp_OAGetProperty @Object, 'status', @Idstatus OUT

	---IF @hr <> 0 EXEC sp_OAGetErrorInfo @Object
	SELECT @ResponseText AS ResponseText,@Idstatus AS Idstatus
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListing_ListingAgentToBeSyncedToAffinity
	TO [crm]
