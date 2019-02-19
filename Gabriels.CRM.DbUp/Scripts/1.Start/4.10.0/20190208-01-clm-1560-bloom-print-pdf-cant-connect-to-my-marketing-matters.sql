INSERT INTO MyMarketingMattersConfig (
	IdAccountGroup
	,IdAccount
	,MarketingMattersConfig
	)
SELECT CA.IdAccountGroup
	,CA.IdAccount
	,'{Url:''https://ttrsso.mymarketingmatters.com/PunchoutGabriels.asp'', Identity:''fg9S64oCmOls'', Secret:''4yqurFVL1zfD'',DeploymentMode:''production'',Operation:''create'',Version: ''1.0'',CostCenter:''TTRBLM'',Domain:''DUNS'',TestMode:false }'
FROM Cache_ParentAccounts CA
LEFT JOIN MyMarketingMattersConfig MC ON CA.IdAccountGroup = MC.IdAccountGroup
	AND CA.IdAccount = MC.IdAccount
WHERE CA.IdAccountGroup = 279
	AND MC.IdAccount IS NULL
GO