
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_AppendLeadActivityByEmailDetails') IS NOT NULL
	DROP PROCEDURE usp_Utility_AppendLeadActivityByEmailDetails
GO

CREATE PROCEDURE [dbo].[usp_Utility_AppendLeadActivityByEmailDetails]
	@IdAccountGroup INT,
	@IdAccount INT,
	@FromAddress VARCHAR(150),
	@ToAddress VARCHAR(MAX),		--Comma separated email addresses
	@Body VARCHAR(MAX)
AS
BEGIN

	--Purpose: Used for automated logging of "Email" Lead Activity when an Agent sends an email to Lead(s) through the GTS mail service


	--------------------------------------------------------------------------------------------------------------------
	-- Temp Variables
	--------------------------------------------------------------------------------------------------------------------

	DECLARE @IdAgent VARCHAR(50),
			@IdContact INT,
			@IdLead INT,
			@IdLeadActivity INT,
			@IsAdminEmail BIT = 0,
			@UseLeadAgent BIT = 0,
			@CheckChildrenContacts BIT = 0,
			@Message VARCHAR(MAX) = 'FROM: ' + @FromAddress + '<br/>' + 'TO: ' + @ToAddress + '<br/><br/>' + @Body


	--------------------------------------------------------------------------------------------------------------------
	-- Temp Tables
	--------------------------------------------------------------------------------------------------------------------

	CREATE TABLE #Leads
	(
		Email VARCHAR(150),
		IdContact INT,
		IdLead INT,
		IdAgent VARCHAR(50)
	)
	
	
	CREATE TABLE #IdLeadActivities
	(
		IdLeadActivity INT
	)


	--------------------------------------------------------------------------------------------------------------------
	-- Identify Agent
	--------------------------------------------------------------------------------------------------------------------

	SELECT TOP 1
		@IdAgent = IdAgent
	FROM dbo.Cache_Agent
	WHERE IdAccountGroup = @IdAccountGroup
		AND [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) = @IdAccount
		AND LTRIM(RTRIM(AgentEmail)) = LTRIM(RTRIM(@FromAddress))


	--------------------------------------------------------------------------------------------------------------------
	-- Check Agent Against Admin Email Table
	--------------------------------------------------------------------------------------------------------------------
	
	IF ISNULL(@IdAgent,'') = ''
		BEGIN
			SELECT
				@IsAdminEmail	= 1,
				@UseLeadAgent	= ISNULL(UseLeadAgent,0)		--0 (Leave IdAgent Blank) or 1 (Use Lead's IdAgent)
			FROM dbo.LeadActivityAdminEmails
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND LTRIM(RTRIM(Email)) = LTRIM(RTRIM(@FromAddress))
		END
	

	--------------------------------------------------------------------------------------------------------------------
	-- Identify Whether to Check Children Contacts
	--------------------------------------------------------------------------------------------------------------------

	IF @IdAccountGroup = 434 AND @IdAccount = 435
		BEGIN
			SET @CheckChildrenContacts = 1
		END


	--------------------------------------------------------------------------------------------------------------------
	-- Identify Leads
	--------------------------------------------------------------------------------------------------------------------

	INSERT INTO #Leads
	(
		Email, IdContact, IdLead, IdAgent
	)
	SELECT DISTINCT
		Email		= a.Value,
		IdContact	= b.IdContact,
		IdLead		= c.IdLead,
		IdAgent		= ISNULL(b.IdAgent,'')
	FROM dbo.Split(@ToAddress,',') a
		Left Join ContactEmails ce
			ON LTRIM(RTRIM(a.Value)) = LTRIM(RTRIM(ce.Email)) AND  ce.[Primary] =1
		Left JOIN dbo.Contact b
			ON b.idcontact=ce.IdContact
		LEFT JOIN dbo.Contact d
			ON b.IdParentContact = d.IdContact
		INNER JOIN dbo.Lead c
			ON (b.IdContact = c.IdContact
					OR (@CheckChildrenContacts = 1
							AND ISNULL(b.IdParentContact,0) > 0
							AND d.IdContact = c.IdContact))
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount = @IdAccount
		AND LTRIM(RTRIM(a.Value)) <> ''
		AND (d.IdContactStatus>0 OR b.IdContactStatus>0)


	--------------------------------------------------------------------------------------------------------------------
	-- Generate and Append Lead Activities
	--------------------------------------------------------------------------------------------------------------------

	--Note: Each Lead should only have activity appended once, even if an email was sent to multiple children

	IF (ISNULL(@IdAgent,'') = '' AND @IsAdminEmail = 0)
			OR NOT EXISTS (SELECT * FROM #Leads)
		BEGIN

			SELECT 0 AS IdLeadActivity

		END
	
	ELSE
		BEGIN

			--For "Admin" emails, the IdAgent can be null
			SET @IdAgent = ISNULL(@IdAgent,'')


			--Identify first Lead
			SELECT @IdLead = MIN(IdLead)
			FROM #Leads


			--Iterate through each Lead and append Lead Activity 
			WHILE @IdLead IS NOT NULL
				BEGIN
				
					--Get the Contact of the Lead (first Contact if is sent to multiple children of the lead)
					SELECT
						@IdLead		= IdLead,
						@IdContact	= IdContact,
						@IdAgent	= CASE WHEN @UseLeadAgent = 1 THEN ISNULL(IdAgent,'') ELSE @IdAgent END
					FROM #Leads
					WHERE IdLead = @IdLead

				
					--Append Email Activity and get IdLeadActivity
					EXEC @IdLeadActivity = usp_CRM_AppendLeadActivity
												@IdLead = @IdLead,
												@IdLeadContact = @IdContact,
												@ActivityType = 10,
												@IdAgent = @IdAgent,
												@IdRecord = '',
												@Comments = @Message,
												@IdContact = @IdContact
					
					
					--Record IdLeadActivity
					INSERT INTO #IdLeadActivities (IdLeadActivity) VALUES (@IdLeadActivity)
					
				
					--Identify next Lead
					SELECT @IdLead = MIN(IdLead)
					FROM #Leads
					WHERE IdLead > @IdLead
				END


			--Return all IdLeadActivity
			SELECT IdLeadActivity
			FROM #IdLeadActivities
			WHERE IdLeadActivity > 0
			ORDER BY IdLeadActivity
			
		END

END

GO

GRANT EXEC
	ON [dbo].usp_Utility_AppendLeadActivityByEmailDetails
	TO [crm]