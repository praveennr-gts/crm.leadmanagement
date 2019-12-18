SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_Spreadsheet') IS NOT NULL
	DROP PROCEDURE usp_Report_Spreadsheet
GO

CREATE PROCEDURE [dbo].[usp_Report_Spreadsheet] @IdAccountGroup int,
	@IdAccount int,
	@IdUser int,
	@StartDate datetime,
	@EndDate datetime,
	@IdAgent varchar(50) = NULL,
	@IdLeadReferralCategory varchar(100) = NULL,
	@IdLeadReferralSource varchar(100) = NULL,
	@IdLeadReferralStatus varchar(100) = NULL,
	@IdLeadReferralOffice varchar(100) = NULL

AS
BEGIN

	DECLARE	@IdAccountGroup1 INT,
	@IdAccount1 INT

	CREATE TABLE #AccountValues (
		IdNo int IDENTITY (1, 1),
		Value varchar(50)
	)

	INSERT INTO #AccountValues (Value)
		SELECT
			Value
		FROM dbo.Split(@IdLeadReferralOffice, ',')

	Select @IdAccountGroup1=Value from #AccountValues WHERE IdNo=2
	Select @IdAccount1=Value from #AccountValues WHERE IdNo=1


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
		Status,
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
		c.Firstname+' '+c.LastName as LeadName,
		d.IdAgent,
		d.AgentNameFirst as AgentName,	
		a.Active,
		CASE WHEN a.Registered=0 THEN 'No' 
				WHEN a.Registered=1 THEN 'Yes'
				 ELSE NULL END as 'Registered' 
	FROM Lead_ReferralInfo a
		LEFT JOIN Lead b
			ON a.Idlead=b.Idlead
		LEFT JOIN Contact c
			ON b.IdContact=c.IdContact
		LEFT JOIN Cache_Agent d
			ON a.IdAgent=d.IdAgent AND d.IdWebsite=258
	WHERE a.Active=1
	AND a.Date>=@StartDate
	AND a.Date<=@EndDate
	AND a.Category=ISNULL(@IdLeadReferralCategory,a.Category)
	AND a.ReferralSource=ISNULL(@IdLeadReferralSource,a.ReferralSource)
	AND a.Status=ISNULL(@IdLeadReferralStatus,a.Status)
	AND 1=CASE WHEN @IdLeadReferralOffice IS NULL THEN 1
			 WHEN d.IdAccount=@IdAccount1 THEN 1
			ELSE 0 END
	AND 1=CASE WHEN ISNULL(@IdAgent,'')='' THEN 1 
			WHEN d.IdAgent=@IdAgent THEN 1
			ELSE 0 END

END


GO

GRANT EXEC
	ON [dbo].usp_Report_Spreadsheet
	TO [crm]

