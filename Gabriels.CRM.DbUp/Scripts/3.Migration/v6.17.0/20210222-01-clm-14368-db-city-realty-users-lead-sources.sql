

INSERT INTO Configuration_LeadTypes_Roles (
	IdRole
	,IdLeadType
	)
SELECT DISTINCT r.IdRole
	,a.IdLeadType
FROM Configuration_Website_LeadTypes a
INNER JOIN Roles r ON RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		)
	AND r.IdWebsite = 526
	AND [Name] IN (
		'elliman.com'
		,'1800 Elliman'
		,'My Elliman'
		)
LEFT JOIN Configuration_LeadTypes_Roles cl ON cl.IdLeadType = a.IdLeadType
	AND cl.IdRole = r.IdRole
WHERE CL.IdRole IS NULL

GO