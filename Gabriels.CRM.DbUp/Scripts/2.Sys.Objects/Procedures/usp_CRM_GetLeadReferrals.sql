SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadReferrals') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadReferrals
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadReferrals]
@ReferralType INT,-------1 Incomin, 2 OutGoing
@IdAppUser INT,
@SearchTerm VARCHAR(128) = NULL,
@StartDate DATETIME= NULL,
@EndDate DATETIME=NULL,
@Service VARCHAR(50)=NULL,
@RecordsFrom INT = 0,
@RecordsTo INT = NULL,
@OrderBy NVARCHAR(64)=NULL,
@OrderAscending BIT = 0

AS
BEGIN

SET NOCOUNT ON;

	DECLARE @MaxAllowedRecords INT = 100
	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)

	;WITH CTEResults AS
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
		CASE WHEN ReferralType=1 THEN 'InComing'
			WHEN ReferralType=2 THEN 'OutGoing'
			ELSE '' END as 'ReferralType',
		a.IdLead,
		ISNULL(c.Firstname,'')+' '+ISNULL(c.LastName,'') as LeadName,
		d.IdAgent,
		d.AgentNameFirst as AgentName,	
		a.Active,
		CASE WHEN a.Registered=0 THEN 'No' 
				WHEN a.Registered=1 THEN 'Yes'
				 ELSE NULL END as 'Registered' ,
		ROW_NUMBER() OVER (ORDER BY 
								CASE WHEN @OrderAscending = 1 THEN
									CASE 
										WHEN @OrderBy = 'Name' THEN a.[ClientName]
										WHEN @OrderBy = 'ReceivingBroker' THEN a.[ReceivingBroker]
										WHEN @OrderBy = 'ReferralSource' THEN a.[ReferralSource]
										WHEN @OrderBy = 'ReferringAgent' THEN a.[ReferringAgent]

										ELSE convert(char(20),a.[Date],120)
									END END ASC,
								CASE WHEN @OrderAscending = 0 THEN
									CASE 
										WHEN @OrderBy = 'Name' THEN a.[ClientName]
										WHEN @OrderBy = 'ReceivingBroker' THEN a.[ReceivingBroker]
										WHEN @OrderBy = 'ReferralSource' THEN a.[ReferralSource]
										WHEN @OrderBy = 'ReferringAgent' THEN a.[ReferringAgent]

										ELSE convert(char(20),a.[Date],120)
									END END DESC
			) AS RowNumber
	FROM Lead_ReferralInfo a
		LEFT JOIN Lead b
			ON a.Idlead=b.Idlead
		LEFT JOIN Contact c
			ON b.IdContact=c.IdContact
		LEFT JOIN Cache_Agent d
			ON a.IdAgent=d.IdAgent AND d.IdWebsite=258
		LEFT JOIN Lead_ReferralStatuses e
			ON a.[Status] = CAST(e.IdStatus AS VARCHAR)	
	WHERE a.Active=1

		AND ReferralType=@ReferralType

		AND a.Service=ISNULL(@Service,a.Service)


		AND 1=CASE WHEN ISNULL(@StartDate,'')='' THEN 1
						WHEN a.[Date]>=@StartDate THEN 1
						ELSE 0 END

		AND 1=CASE WHEN ISNULL(@EndDate,'')='' THEN 1
						WHEN a.[Date]<=@EndDate THEN 1
						ELSE 0 END


		AND 1=CASE WHEN ISNULL(@SearchTerm,'')='' THEN 1
						WHEN @ReferralType=1 AND ((a.ReceivingBroker LIKE '%'+@SearchTerm+'%') OR (a.ReferralSource LIKE '%'+@SearchTerm+'%') OR (a.ClientName LIKE '%'+@SearchTerm+'%') OR (a.Address LIKE '%'+@SearchTerm+'%')) THEN 1
						WHEN @ReferralType=2 AND ((a.ReceivingBroker LIKE '%'+@SearchTerm+'%') OR (a.ReferringAgent LIKE '%'+@SearchTerm+'%') OR (a.ClientName LIKE '%'+@SearchTerm+'%') OR (a.Address LIKE '%'+@SearchTerm+'%')) THEN 1
						ELSE 0 END	
		
		)

		SELECT IdReferral,Date,ReferralSource,ReferringAgent,ReceivingBroker,BrokerContact,PhoneNo,ClientName,ClientPhoneNo,
				Service,Address,Category,AgentFee,FollowUp,ReferralDueOut,Notes,Status,ContractPrice,ClosingDate,SalePrice,
				ActionCommission,ReferralReceived,ReferralPaidOut,Property,PaidToCartus,PaidToAgent,CheckMailed,ReferralType,
				IdLead,LeadName,IdAgent,AgentName,Active,RowNumber,Registered, (SELECT COUNT(*) FROM CTEResults) AS TotalResults
	FROM CTEResults WITH (NOLOCK) 
	WHERE RowNumber BETWEEN @RecordsFrom AND @RecordsTo 



END


		GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadReferrals
	TO [crm]
