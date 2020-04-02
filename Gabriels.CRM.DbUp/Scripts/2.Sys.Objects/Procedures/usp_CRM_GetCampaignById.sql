SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCampaignById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCampaignById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCampaignById] @IdCampaign INT
	,@AuthenticationToken VARCHAR(500) = NULL
	,@Status INT = NULL
AS
BEGIN
	---------------------------------------------------------------
	-- Temporary Variables
	---------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdCampaignType INT
		,@AccountHierarchy NVARCHAR(255)

	---------------------------------------------------------------
	-- User & Account Details
	---------------------------------------------------------------	
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	---------------------------------------------------------------
	-- Campaign Details
	---------------------------------------------------------------	
	IF @IdAccount IS NOT NULL
	BEGIN
		IF @IdCampaignType IS NULL
		BEGIN
			SELECT @IdCampaignType = IdCampaignType
			FROM dbo.Campaign
			WHERE IdCampaign = @IdCampaign
		END

		-- 10 - Listing Search Drip
		-- 50 - Drip Marketing
		-- 100 - Automated Association
		-- 1000 - Customer Mass Email
		IF @IdCampaignType = 10
		BEGIN
			SELECT a.IdCampaign
				,a.ValidationStatus
				,CNT = COUNT(*)
				,LastDateValidated = MAX(a.DateValidated)
			INTO #T
			FROM dbo.CampaignEmail a
			INNER JOIN [ext].[vw_ListingAlert_ListingAlerts] b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
			WHERE a.DateCreated > ISNULL(b.DateReset, '1/1/1900')
				AND a.IdCampaign = @IdCampaign
			GROUP BY a.IdCampaign
				,ValidationStatus

			SELECT IdCampaign = a.IdCampaign
				,CampaignName = a.Name
				,IdLead = b.IdLead
				,IdContact = c.IdContact
				,LeadName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
				,Email = ce.Email
				,Phone = cp.Phone
				,Frequency = a.Frequency
				,SerializedFilters = a.SerializedFilters
				,Active = a.active
				,DateCreated = a.DateCreated
				,CreatedBy = a.CreatedBy
				,EmailSent = ISNULL(d.CNT, 0) + ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0) + ISNULL(g.CNT, 0)
				,EmailOpened = ISNULL(e.CNT, 0) + ISNULL(f.CNT, 0) + ISNULL(g.CNT, 0)
				,EmailClicked = ISNULL(g.CNT, 0)
				,DateUnsubscribed = f.LastDateValidated
				,EmailBounced = ISNULL(i.CNT, 0)
				,a.SerializedSearchParameters
				,a.AlertType
				,a.IdTemplate
				,TemplateName=et.Name
			FROM [ext].[vw_ListingAlert_ListingAlerts] a WITH (NOLOCK)
			LEFT JOIN dbo.Lead b ON a.IdLead = b.IdLead
			LEFT JOIN dbo.Contact c ON b.IdContact = c.IdContact
				AND (
					c.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR c.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND c.IdAccountGroup = @IdAccountGroup
				AND c.IdAgent = ISNULL(@IdAgent, c.IdAgent)
			LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
				AND ce.[Primary] = 1
			LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
				AND cp.[Primary] = 1
			LEFT JOIN #T d ON a.IdCampaign = d.IdCampaign
				AND d.ValidationStatus = 0
			LEFT JOIN #T e ON a.IdCampaign = e.IdCampaign
				AND e.ValidationStatus = 1
			LEFT JOIN #T f ON a.IdCampaign = f.IdCampaign
				AND f.ValidationStatus = - 1
			LEFT JOIN #T g ON a.IdCampaign = g.IdCampaign
				AND g.ValidationStatus = 10
			LEFT JOIN #T i ON a.IdCampaign = i.IdCampaign
				AND i.ValidationStatus = - 100
			LEFT JOIN EmailTemplate et ON a.IdTemplate=et.IdEmailTemplate
			WHERE a.IdCampaign = @IdCampaign
		END

		IF @IdCampaignType = 1000
		BEGIN
			SELECT DISTINCT a.IdContact
				,IdLead = COALESCE(c.IdLead, L.IdLead, 0)
				,ISNULL(b.FirstName, '') + ' ' + ISNULL(b.LastName, '') AS Name
				,ce.Email
				,cp.Phone
				,a.ValidationStatus
			FROM dbo.CampaignEmail a
			INNER JOIN dbo.Campaign e ON a.IdCampaign = e.IdCampaign
			LEFT JOIN dbo.Contact b ON a.IdContact = b.IdContact
				AND (
					b.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR b.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND b.IdAccountGroup = @IdAccountGroup
			LEFT JOIN dbo.Lead c ON b.IdContact = c.IdContact
				AND b.IdContactStatus > 0
			LEFT JOIN dbo.Contact d ON b.IdParentContact = d.IdContact
				AND d.IdContactStatus > 0
				AND b.IdParentContact <> 0
			LEFT JOIN dbo.Lead L ON d.IdContact = L.IdContact
			LEFT JOIN ContactEmails ce ON b.IdContact = ce.IdContact
				AND ce.[Primary] = 1
			LEFT JOIN ContactPhones cp ON b.IdContact = cp.IdContact
				AND cp.[Primary] = 1
			WHERE e.IdCampaign = @IdCampaign
				AND (
					a.ValidationStatus = ISNULL(@Status, a.ValidationStatus)
					OR (
						@Status = 1
						AND a.ValidationStatus = 10
						)
					)
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCampaignById
	TO [crm]