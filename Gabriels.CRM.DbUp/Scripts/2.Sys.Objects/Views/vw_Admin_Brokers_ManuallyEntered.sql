SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Admin_Brokers_ManuallyEntered') IS NOT NULL
	DROP VIEW [vw_Admin_Brokers_ManuallyEntered]
GO

CREATE VIEW [dbo].[vw_Admin_Brokers_ManuallyEntered]
AS
SELECT IdAccountGroup
	,IdAccount
	,BrokerAddress1
	,BrokerAddress2
	,BrokerAddressCity
	,BrokerAddressState
	,BrokerAddressZip
	,BrokerPhonePrimary
	,BrokerPhoneOffice
FROM [ext].[vw_Brokers_ManuallyEntered]
GO