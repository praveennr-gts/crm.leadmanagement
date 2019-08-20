SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadReferrals') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadReferrals
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadReferrals] @ReferralType INT
	,@IdAppUser INT
	,@SearchTerm VARCHAR(128) = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@Service VARCHAR(50) = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @MaxAllowedRecords INT = 100
		,@SQL NVARCHAR(MAX)
		,@Order VARCHAR(10)
		,@IdWebsite INT

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)

	SELECT @IdWebsite = CP.IdWebsite
	FROM AppUser_Contexts AC
	INNER JOIN Cache_ParentAccounts CP ON AC.IdAccountGroup = CP.IdAccountGroup
		AND AC.IdAccount = CP.IdAccount
	WHERE AC.IdAppUser = @IdAppUser

	SELECT @Order = CASE 
			WHEN @OrderAscending = 1
				THEN 'ASC'
			ELSE 'DESC'
			END

	SELECT @OrderBy = CASE 
			WHEN @OrderBy = 'ReferralSource'
				THEN 'a.[ReferralSource]'
			WHEN @OrderBy = 'ReceivingBroker'
				THEN 'a.[ReceivingBroker]'
			WHEN @OrderBy = 'ClientName'
				THEN 'a.[ClientName]'
			WHEN @OrderBy = 'Service'
				THEN 'a.[Service]'
			WHEN @OrderBy = 'AgentFee'
				THEN 'a.[AgentFee]'
			WHEN @OrderBy = 'FollowUp'
				THEN 'a.[FollowUp]'
			WHEN @OrderBy = 'ReferralDueOut'
				THEN 'a.[ReferralDueOut]'
			WHEN @OrderBy = 'Status'
				THEN 'e.[Name]'
			ELSE 'CONVERT(char(20),a.[Date],120)'
			END

	SET @SQL = N';WITH CTEResults AS
		(

	SELECT
		IdReferral,	
		Date,
		ReferralSource,
		ReferringAgent,
		ReceivingBroker,
		BrokerContact,
		PhoneNo,
		ClientName,
		ClientPhoneNo,
		Service,
		Address,
		Category,
		AgentFee,
		FollowUp,
		ReferralDueOut,
		a.Notes,
		e.NAME as Status,
		ContractPrice,
		ClosingDate,
		SalePrice,
		ActionCommission,
		ReferralReceived,
		ReferralPaidOut,
		Property,
		PaidToCartus,
		PaidToAgent,
		CheckMailed,
		CASE WHEN ReferralType=1 THEN ''InComing''
			WHEN ReferralType=2 THEN ''OutGoing''
			ELSE '''' END as ''ReferralType'',
		a.IdLead,
		ISNULL(c.Firstname,'''')+'' ''+ISNULL(c.LastName,'''') as LeadName,
		d.IdAgent,
		d.AgentNameFirst as AgentName,	
		a.Active,
		CASE WHEN a.Registered=0 THEN ''No''
				WHEN a.Registered=1 THEN ''Yes''
				 ELSE NULL END as ''Registered'' ,
		ROW_NUMBER() OVER (ORDER BY ' + @OrderBy + ' ' + @Order + 
		'					
			) AS RowNumber
	FROM Lead_ReferralInfo a WITH (NOLOCK)
		LEFT JOIN Lead b WITH (NOLOCK)
			ON a.Idlead=b.Idlead
		LEFT JOIN Contact c WITH (NOLOCK)
			ON b.IdContact=c.IdContact
		LEFT JOIN Cache_Agent d WITH (NOLOCK)
			ON a.IdAgent=d.IdAgent AND d.IdWebsite= @IdWebsite
			LEFT JOIN Lead_ReferralStatuses e WITH (NOLOCK)
			ON a.[Status] = CAST(e.IdStatus AS VARCHAR)	
	WHERE a.Active=1

		AND ReferralType=@ReferralType

		AND a.Service=ISNULL(@Service,a.Service)


		AND 1=CASE WHEN ISNULL(@StartDate,'''')='''' THEN 1
						WHEN a.[Date]>=@StartDate THEN 1
						ELSE 0 END

		AND 1=CASE WHEN ISNULL(@EndDate,'''')='''' THEN 1
						WHEN a.[Date]<=@EndDate THEN 1
						ELSE 0 END


		AND 1=CASE WHEN ISNULL(@SearchTerm,'''')='''' THEN 1
						WHEN @ReferralType=1 AND ((a.ReceivingBroker LIKE ''%''+@SearchTerm+''%'') OR (a.ReferralSource LIKE ''%''+@SearchTerm+''%'') OR (a.ClientName LIKE ''%''+@SearchTerm+''%'') OR (a.Address LIKE ''%''+@SearchTerm+''%'')) THEN 1
						WHEN @ReferralType=2 AND ((a.ReceivingBroker LIKE ''%''+@SearchTerm+''%'') OR (a.ReferringAgent LIKE ''%''+@SearchTerm+''%'') OR (a.ClientName LIKE ''%''+@SearchTerm+''%'') OR (a.Address LIKE ''%''+@SearchTerm+''%'')) THEN 1
						ELSE 0 END	
		
		)

		SELECT IdReferral,Date,ReferralSource,ReferringAgent,ReceivingBroker,BrokerContact,PhoneNo,ClientName,ClientPhoneNo,
				Service,Address,Category,AgentFee,FollowUp,ReferralDueOut,Notes,Status,ContractPrice,ClosingDate,SalePrice,
				ActionCommission,ReferralReceived,ReferralPaidOut,Property,PaidToCartus,PaidToAgent,CheckMailed,ReferralType,
				IdLead,LeadName,IdAgent,AgentName,Active,RowNumber,Registered, (SELECT COUNT(*) FROM CTEResults) AS TotalResults
	FROM CTEResults WITH (NOLOCK) 
	WHERE RowNumber BETWEEN @RecordsFrom AND @RecordsTo '

	EXECUTE SP_EXECUTESQL @SQL
		,N'@ReferralType INT,@Service VARCHAR(50),@StartDate DATETIME,@EndDate DATETIME,@SearchTerm VARCHAR(128),@RecordsFrom INT, @RecordsTo INT, @IdWebsite INT'
		,@ReferralType = @ReferralType
		,@Service = @Service
		,@StartDate = @StartDate
		,@EndDate = @EndDate
		,@SearchTerm = @SearchTerm
		,@RecordsFrom = @RecordsFrom
		,@RecordsTo = @RecordsTo
		,@IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadReferrals
	TO [crm]