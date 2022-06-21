SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetCampaignMassEmailById] @IdCampaign INT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @PartialProcessStatus INT
		,@InProgressStatus INT
		,@SentStatus INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent NVARCHAR(50)
		,@IdWebsite INT
		,@AuthenticationToken VARCHAR(500) = ''
		,@AccountHierarchy NVARCHAR(255)
		,@ChildRole VARCHAR(100) = NULL
		,@HasAccess BIT = 0
		,@IsSecondaryOwners BIT = 0
	DECLARE @ChildRoles TABLE (IdAgent NVARCHAR(50))

	SELECT @IdAccount = A.IdAccount
		,@IdAccountGroup = A.IdAccountGroup
		,@AuthenticationToken = A.AuthenticationToken
		,@IdAgent = CA.IdAgent
		,@AccountHierarchy = A.AccountHierarchy
	FROM [vw_AppUser_AppUserContexts] A WITH (NOLOCK)
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = A.IdAgent
		AND CA.IdAccountGroup = A.IdAccountGroup
	WHERE A.IdAppuserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts CP WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ContactSecondaryOwners
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT @ChildRole = CASE 
				WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1
					THEN 'Clearing Center Consultant'
				ELSE CASE 
						WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1
							THEN 'City Realty Consultant'
						END
				END

		IF (@ChildRole IS NOT NULL)
		BEGIN
			SET @IsSecondaryOwners = 1

			INSERT INTO @ChildRoles
			SELECT AC.IdAgent
			FROM [vw_AppUser_AppUserContexts] AC
			INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
			INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
			WHERE AC.Active = 'Y'
				AND AC.IdAccountGroup = @IdAccountGroup
				AND R.IdWebsite = @IdWebsite
				AND R.RoleName = @ChildRole
				AND AC.DefaultContext = 1
		END
	END

	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Campaign a WITH (NOLOCK)
			LEFT JOIN dbo.AppUser_Contexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
			LEFT JOIN dbo.Queue_DripEmail qd WITH (NOLOCK) ON a.IdCampaign = qd.IdCampaign
			LEFT JOIN @ChildRoles CR ON CR.IdAgent = a.CreatedBy
			WHERE a.IdCampaign = @IdCampaign
				AND (
					(a.CreatedBy = ISNULL(@IdAgent, a.CreatedBy))
					OR qd.AuthenticationToken = @AuthenticationToken
					OR CR.IdAgent IS NOT NULL
					)
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					b.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
			)
		SET @HasAccess = 1

	SELECT @PartialProcessStatus = IdEmailProcessStatus
	FROM Configuration_EmailProcessStatus WITH (NOLOCK)
	WHERE [Name] = 'PartiallySent'

	SELECT @InProgressStatus = IdEmailProcessStatus
	FROM Configuration_EmailProcessStatus WITH (NOLOCK)
	WHERE [Name] = 'InProgress'

	SELECT @SentStatus = IdEmailProcessStatus
	FROM Configuration_EmailProcessStatus WITH (NOLOCK)
	WHERE [Name] = 'Sent'

	SELECT c.IdCampaign
		,x.IdDripEmail
		,IdContacts
		,IdStatusGroups
		,CASE 
			WHEN (IdTagGroups LIKE '%[A-Z][a-z]%')
				THEN IdTagGroups
			ELSE STUFF((
						SELECT ',' + B.NAME
						FROM dbo.Split(IdTagGroups, ',') A
						INNER JOIN Configuration_Tags B ON A.Value = B.IdTag
						FOR XML PATH('')
						), 1, 1, '')
			END AS IdTagGroups
		,IdLeadTypeGroups
		,IdContactTypeGroups
		,CASE 
			WHEN @IdWebsite = 561
				THEN CASE 
						WHEN (
								c.IdCampaign IS NOT NULL
								AND EXISTS (
									SELECT TOP 1 1
									FROM Queue_Email_GGSIR z WITH (NOLOCK)
									INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
									WHERE y.Idcampaign = c.Idcampaign
										AND ISNULL(DateSent, '') = ''
										AND RequiresReview = 0
									)
								AND NOT EXISTS (
									SELECT TOP 1 1
									FROM Queue_Email_GGSIR z WITH (NOLOCK)
									INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
									WHERE y.Idcampaign = c.Idcampaign
										AND (
											ISNULL(DateSent, '') <> ''
											OR RequiresReview = 1
											)
									)
								)
							THEN @InProgressStatus
						WHEN (
								c.IdCampaign IS NOT NULL
								AND EXISTS (
									SELECT TOP 1 1
									FROM Queue_Email_GGSIR z WITH (NOLOCK)
									INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
									WHERE y.Idcampaign = c.Idcampaign
										AND ISNULL(DateSent, '') = ''
										AND RequiresReview = 0
									)
								AND EXISTS (
									SELECT TOP 1 1
									FROM Queue_Email_GGSIR z WITH (NOLOCK)
									INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
									WHERE y.Idcampaign = c.Idcampaign
										AND ISNULL(DateSent, '') <> ''
									)
								)
							THEN @PartialProcessStatus
						WHEN (
								c.IdCampaign IS NOT NULL
								AND NOT EXISTS (
									SELECT TOP 1 1
									FROM Queue_Email_GGSIR z WITH (NOLOCK)
									INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
									WHERE y.Idcampaign = c.Idcampaign
										AND (
											ISNULL(DateSent, '') = ''
											AND RequiresReview = 0
											)
									)
								AND EXISTS (
									SELECT TOP 1 1
									FROM Queue_Email_GGSIR z WITH (NOLOCK)
									INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
									WHERE y.Idcampaign = c.Idcampaign
										AND (
											ISNULL(DateSent, '') <> ''
											OR RequiresReview = 1
											)
									)
								)
							THEN @SentStatus
						ELSE ProcessStatus
						END
			ELSE CASE 
					WHEN (
							c.IdCampaign IS NOT NULL
							AND EXISTS (
								SELECT TOP 1 1
								FROM Queue_Email z WITH (NOLOCK)
								INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
								WHERE y.Idcampaign = c.Idcampaign
									AND ISNULL(DateSent, '') = ''
									AND RequiresReview = 0
								)
							AND NOT EXISTS (
								SELECT TOP 1 1
								FROM Queue_Email z WITH (NOLOCK)
								INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
								WHERE y.Idcampaign = c.Idcampaign
									AND (
										ISNULL(DateSent, '') <> ''
										OR RequiresReview = 1
										)
								)
							)
						THEN @InProgressStatus
					WHEN (
							c.IdCampaign IS NOT NULL
							AND EXISTS (
								SELECT TOP 1 1
								FROM Queue_Email z WITH (NOLOCK)
								INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
								WHERE y.Idcampaign = c.Idcampaign
									AND ISNULL(DateSent, '') = ''
									AND RequiresReview = 0
								)
							AND EXISTS (
								SELECT TOP 1 1
								FROM Queue_Email z WITH (NOLOCK)
								INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
								WHERE y.Idcampaign = c.Idcampaign
									AND ISNULL(DateSent, '') <> ''
								)
							)
						THEN @PartialProcessStatus
					WHEN (
							c.IdCampaign IS NOT NULL
							AND NOT EXISTS (
								SELECT TOP 1 1
								FROM Queue_Email z WITH (NOLOCK)
								INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
								WHERE y.Idcampaign = c.Idcampaign
									AND (
										ISNULL(DateSent, '') = ''
										AND RequiresReview = 0
										)
								)
							AND EXISTS (
								SELECT TOP 1 1
								FROM Queue_Email z WITH (NOLOCK)
								INNER JOIN CampaignEmail y WITH (NOLOCK) ON z.IdCampaignEmail = y.IdCampaignEmail
								WHERE y.Idcampaign = c.Idcampaign
									AND (
										ISNULL(DateSent, '') <> ''
										OR RequiresReview = 1
										)
								)
							)
						THEN @SentStatus
					ELSE ProcessStatus
					END
			END AS ProcessStatus
		,ISNULL(CONVERT(VARCHAR, ScheduledDateTime, 20), '') AS ScheduledDateTime
		,c.DateCreated
		,c.NAME AS CampaignName
		,cm.PreviewEmailSubject AS CampaignEmailSubject
		,cm.PublicAccessToken AS CampaignPublicAccessToken
	FROM dbo.Queue_DripEmail x WITH (NOLOCK)
	INNER JOIN dbo.Campaign c WITH (NOLOCK) ON x.IdCampaign = c.IdCampaign
	INNER JOIN dbo.Campaign_MassEmail cm WITH (NOLOCK) ON c.IdCampaign = cm.IdCampaign
	WHERE c.IdCampaign = @IdCampaign
		AND c.IdCampaignType = 1000
		AND @HasAccess = 1
END
GO

GRANT EXEC
	ON [usp_CRM_GetCampaignMassEmailById]
	TO CRM