DROP TABLE IF EXISTS dbo.Billing_ContractTerms;
DROP TABLE IF EXISTS dbo.Archive_Billing_ContractTerms;

DROP PROCEDURE IF EXISTS dbo.usp_GTS_Billing_GetContractTerms;
DROP PROCEDURE IF EXISTS dbo.usp_GTS_Billing_PurgeContractTerms;
DROP PROCEDURE IF EXISTS dbo.usp_GTS_Billing_AppendContractTerms;