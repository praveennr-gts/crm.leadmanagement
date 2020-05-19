SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Admin_Accounts_LocationInfo') IS NOT NULL
	DROP VIEW [vw_Admin_Accounts_LocationInfo]
GO

CREATE VIEW [dbo].[vw_Admin_Accounts_LocationInfo]
AS
SELECT CASE 
		WHEN ISNULL(a.IdAccount, '') = ''
			THEN b.IdAccount
		ELSE a.IdAccount
		END AS IdAccount
	,CASE 
		WHEN ISNULL(a.IdAccountGroup, '') = ''
			THEN b.IdAccountGroup
		ELSE a.IdAccountGroup
		END AS IdAccountGroup
	,CASE 
		WHEN ISNULL(a.AccountAddress1, '') = ''
			THEN b.BrokerAddress1
		ELSE a.AccountAddress1
		END AS AccountAddress1
	,CASE 
		WHEN ISNULL(a.AccountAddress2, '') = ''
			THEN b.BrokerAddress2
		ELSE a.AccountAddress2
		END AS AccountAddress2
	,CASE 
		WHEN ISNULL(a.AccountAddressCity, '') = ''
			THEN b.BrokerAddressCity
		ELSE a.AccountAddressCity
		END AS AccountAddressCity
	,CASE 
		WHEN ISNULL(a.AccountAddressState, '') = ''
			THEN b.BrokerAddressState
		ELSE a.AccountAddressState
		END AS AccountAddressState
	,CASE 
		WHEN ISNULL(a.AccountAddressZip, '') = ''
			THEN b.BrokerAddressZip
		ELSE a.AccountAddressZip
		END AS AccountAddressZip
	,CASE 
		WHEN ISNULL(a.AccountAddressCountry, '') = ''
			THEN b.BrokerAddressCountry
		ELSE a.AccountAddressCountry
		END AS AccountAddressCountry
	,CASE 
		WHEN ISNULL(a.AccountAddressNeighborhood, '') = ''
			THEN b.BrokerAddressNeighborhood
		ELSE a.AccountAddressNeighborhood
		END AS AccountAddressNeighborhood
	,CASE 
		WHEN ISNULL(a.CreatedBy, '') = ''
			THEN - 1
		ELSE a.CreatedBy
		END AS CreatedBy
	,CASE 
		WHEN ISNULL(a.CreatedDate, '') = ''
			THEN b.DateCreated
		ELSE a.CreatedDate
		END AS CreatedDate
	,CASE 
		WHEN ISNULL(a.LastUpdatedBy, '') = ''
			THEN - 1
		ELSE a.LastUpdatedBy
		END AS LastUpdatedBy
	,CASE 
		WHEN ISNULL(a.LastUpdated, '') = ''
			THEN b.DateLastUpdated
		ELSE a.LastUpdated
		END AS LastUpdated
FROM [ext].[vw_Accounts_LocationInfo] a
FULL JOIN [ext].[vw_Brokers_ManuallyEntered] b ON a.IdAccountGroup = b.IdAccountGroup
	AND a.IdAccount = b.IdAccount
GO