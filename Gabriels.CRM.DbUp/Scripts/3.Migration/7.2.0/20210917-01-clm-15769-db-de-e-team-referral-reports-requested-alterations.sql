IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE ReportName = 'ETeam Referral Report - Deals'
		)
BEGIN
	INSERT INTO Report_Configuration (
		ReportName
		,IdAccountGroup
		,IdAccount
		,AllowAgentAccess
		,StoredProcedureName
		,StoredProcedureParams
		,ReportGroupName
		,Active
		,AutoPopulate
		)
	SELECT 'ETeam Referral Report - Deals'
		,526
		,0
		,'N'
		,'usp_GetETeamReferralReportDeals'
		,'IdOffice,IdAgent,IdLeadType,IdContactType,IdPropertyType,IdContactStatus,StartDate,EndDate,IdAppUserCityRealtyMember,IdDealStatus,IdRegion,City,State,IdDealType'
		,''
		,'Y'
		,1
	
	UNION
	
	SELECT 'ETeam Referral Report - Deals'
		,526
		,0
		,'N'
		,'usp_GetETeamReferralReportDeals'
		,'IdOffice,IdAgent,IdLeadType,IdContactType,IdPropertyType,IdContactStatus,StartDate,EndDate,IdAppUserCityRealtyMember,IdDealStatus,IdRegion,IdAppUserETeamMember,City,State,IdDealType'
		,''
		,'Y'
		,1
END