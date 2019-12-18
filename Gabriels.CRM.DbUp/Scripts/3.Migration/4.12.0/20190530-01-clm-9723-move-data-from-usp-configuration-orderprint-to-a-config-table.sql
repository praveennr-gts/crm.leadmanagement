IF OBJECT_ID('Configuration_OrderPrint') IS NULL
BEGIN
	CREATE TABLE Configuration_OrderPrint (
		IdWebsite INT NOT NULL
		,Environment NVARCHAR(100) NOT NULL
		,AuthNetLoginId NVARCHAR(100) NOT NULL
		,AuthNetTransKey NVARCHAR(100) NOT NULL
		)

	IF (DB_NAME() = 'CRM_DEV')
	BEGIN
		INSERT INTO Configuration_OrderPrint
		SELECT 0
			,'Sandbox'
			,'8S59Bgzm'
			,'5gc2B8Yu59HJbd26'
	END
	ELSE
	BEGIN
		INSERT INTO Configuration_OrderPrint
		SELECT 0
			,'Production'
			,'62s2nXDS'
			,'2ZZ677yrrgN6C3HL'
	END
END