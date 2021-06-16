SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetLeadStatusCount] @IdAccountGroup INT
	,-- IdAgent is uniquely identified under each IdAccountGroup  
	@IdAgent NVARCHAR(50) = NULL
	,@IdAccount INT = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from  
	-- interfering with SELECT statements.  
	SET NOCOUNT ON;

	DECLARE @IdWebsite_Status INT = 0

	SELECT @IdWebsite_Status = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite_Status
			)
		SET @IdWebsite_Status = 0

	--DECLARE @T TABLE (IdLeadStatus INT, NAME VARCHAR(200))  
	CREATE TABLE #Result (
		IdLeadstatus INT
		,NAME VARCHAR(300)
		,CNT INT
		)

	IF @IdAccount = 948
		AND @IdAccountGroup = 10
	BEGIN
		IF ISNULL(@IdAgent, '') <> ''
		BEGIN
			DECLARE @TotalAssigned INT
			DECLARE @TotalSaleAssigned INT
			DECLARE @TotalRentalAssigned INT

			SELECT @TotalAssigned = COUNT(DISTINCT a.IdLead)
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			WHERE IdAgent = @IdAgent
				AND b.IdAccount = @IdAccount
				AND b.IdAccountGroup = @IdAccountGroup
				AND b.Active = 1

			SELECT @TotalSaleAssigned = COUNT(DISTINCT a.IdLead)
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE IdAgent = @IdAgent
				AND b.IdAccount = @IdAccount
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Sales'
				AND b.Active = 1
				AND ct.Active = 1

			SELECT @TotalRentalAssigned = COUNT(DISTINCT a.IdLead)
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE IdAgent = @IdAgent
				AND b.IdAccount = @IdAccount
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Rentals'
				AND b.Active = 1
				AND ct.Active = 1

			INSERT INTO #Result (
				IdLeadStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdLeadStatus - int  
				'Assigned'
				,@TotalAssigned
				)

			INSERT INTO #Result (
				IdLeadStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdLeadStatus - int  
				'Assigned_Sales'
				,@TotalSaleAssigned
				)

			INSERT INTO #Result (
				IdLeadStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdLeadStatus - int  
				'Assigned_Rentals'
				,@TotalRentalAssigned
				)
		END
		ELSE
		BEGIN
			---TRUNCATE TABLE #Result  
			DECLARE @TotalUnassigned INT
			DECLARE @TotalSaleUnassigned INT
			DECLARE @TotalRentalUnassigned INT

			SELECT @TotalUnassigned = COUNT(DISTINCT a.IdLead)
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			WHERE isnull(IdAgent, '') = ''
				AND b.IdAccount = @IdAccount
				AND b.IdAccountGroup = @IdAccountGroup
				AND b.Active = 1

			SELECT @TotalSaleUnassigned = COUNT(DISTINCT a.IdLead)
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE isnull(IdAgent, '') = ''
				AND b.IdAccount = @IdAccount
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Sales'
				AND b.Active = 1
				AND ct.Active = 1

			SELECT @TotalRentalUnassigned = COUNT(DISTINCT a.IdLead)
			FROM dbo.Lead a WITH (NOLOCK)
			INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
			INNER JOIN dbo.ContactTag ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
			INNER JOIN dbo.Configuration_Tags cts WITH (NOLOCK) ON cts.IdTag = ct.IdTag
			WHERE isnull(IdAgent, '') = ''
				AND b.IdAccount = @IdAccount
				AND b.IdAccountGroup = @IdAccountGroup
				AND cts.NAME = 'Rentals'
				AND b.Active = 1
				AND ct.Active = 1

			INSERT INTO #Result (
				IdLeadStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdLeadStatus - int  
				'Unassigned'
				,@TotalUnassigned
				)

			INSERT INTO #Result (
				IdLeadStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdLeadStatus - int  
				'Unassigned_Sales'
				,@TotalSaleUnassigned
				)

			INSERT INTO #Result (
				IdLeadStatus
				,NAME
				,CNT
				)
			VALUES (
				0
				,-- IdLeadStatus - int  
				'Unassigned_Rentals'
				,@TotalRentalUnassigned
				)
		END
	END
	ELSE
	BEGIN
		CREATE TABLE #TEMP (
			IdLeadStatus INT
			,[NAME] VARCHAR(200)
			,[KEY] VARCHAR(200)
			)

		INSERT INTO #TEMP
		SELECT IdContactStatus
			,[NAME]
			,[KEY]
		FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite_Status

		CREATE TABLE #TEMP1 (
			Idleadstatus INT
			,CNT INT
			)

		INSERT INTO #TEMP1
		SELECT IdLeadStatus
			,COUNT(*) AS CNT
		FROM Lead a WITH (NOLOCK)
		INNER JOIN dbo.Contact ct WITH (NOLOCK) ON a.idContact = ct.IdContact
		WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
			AND (
				IdAccount = ISNULL(@IdAccount, IdAccount)
				OR @IdAccount = 0
				)
			AND IdAccountGroup = @IdAccountGroup
			AND a.IdLeadStatus > 0
			AND ct.Active = 1
			AND 1 = CASE 
				WHEN ct.IdAccountGroup = 10
					AND ct.IdAccount = 874
					AND ISNULL(@IdAgent, '') = ''
					AND ISNULL(a.LeadFlag, '') <> 'Company Lead'
					THEN 0
				ELSE 1
				END
		GROUP BY IdLeadStatus

		INSERT INTO #Result
		SELECT a.IdLeadStatus
			,NAME
			,ISNULL(CNT, 0) AS CNT
		FROM #TEMP a
		LEFT JOIN #TEMP1 b ON a.IdLeadStatus = b.Idleadstatus
		WHERE a.IdLeadStatus > 0
			AND a.IdLeadStatus < 1000
		ORDER BY a.IdLeadStatus
	END

	IF @IdAccount = 874
		AND @IdAccountGroup = 10
		SELECT IdLeadStatus
			,NAME
			,CNT
		FROM #Result
		ORDER BY CASE IdLeadStatus
				WHEN 30
					THEN 40
				WHEN 40
					THEN 30
				ELSE IdLeadStatus
				END
			,NAME
	ELSE
		SELECT IdLeadStatus
			,NAME
			,CNT
		FROM #Result
		ORDER BY IdLeadStatus
			,NAME
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetLeadStatusCount]
	TO [crm]