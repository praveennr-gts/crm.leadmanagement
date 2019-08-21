SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadReferralsById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadReferralsById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadReferralsById]
@IdReferral INT,
@IdAppUser INT

AS
BEGIN

SET NOCOUNT ON;

SELECT
	IdReferral,	
	Date,
	ReferralSource,
	ReferringAgent,
	ReceivingBroker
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
	E.Name as Status,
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
	CASE WHEN a.Registered=0 THEN 'No' 
				WHEN a.Registered=1 THEN 'Yes'
				 ELSE NULL END as 'Registered',	
	a.Active
FROM Lead_ReferralInfo a
	LEFT JOIN Lead b
		ON a.Idlead=b.Idlead
	LEFT JOIN Contact c
		ON b.IdContact=c.IdContact
	LEFT JOIN Cache_Agent d
		ON a.IdAgent=d.IdAgent AND d.IdWebsite=258
	LEFT JOIN Lead_ReferralStatuses e ON a.[Status] = CAST(e.IdStatus AS VARCHAR)	
WHERE a.Active=1 AND a.IdReferral=@IdReferral

END

	GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadReferralsById
	TO [crm]
