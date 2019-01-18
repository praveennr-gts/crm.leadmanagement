IF NOT EXISTS (
		SELECT 1
		FROM MyMarketingMattersConfig
		WHERE IdAccountGroup = 279
			AND IdAccount = 559
		)
	INSERT INTO MyMarketingMattersConfig
	SELECT 279
		,559
		,'{Url:''https://ttrsso.mymarketingmatters.com/PunchoutGabriels.asp'', Identity:''fg9S64oCmOls'', Secret:''4yqurFVL1zfD'',DeploymentMode:''production'',Operation:''create'',Version: ''1.0'',CostCenter:''TTRBLM'',Domain:''DUNS'',TestMode:false }'
GO

IF NOT EXISTS (
		SELECT 1
		FROM MyMarketingMattersConfig
		WHERE IdAccountGroup = 279
			AND IdAccount = 83010
		)
	INSERT INTO MyMarketingMattersConfig
	SELECT 279
		,83010
		,'{Url:''https://ttrsso.mymarketingmatters.com/PunchoutGabriels.asp'', Identity:''fg9S64oCmOls'', Secret:''4yqurFVL1zfD'',DeploymentMode:''production'',Operation:''create'',Version: ''1.0'',CostCenter:''TTRBLM'',Domain:''DUNS'',TestMode:false }'
GO
