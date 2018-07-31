
GO 

UPDATE [$ListingsAlertLinkedServer$].[CRM_ListingAlert].[dbo].[ListingAlerts] set SerializedSearchParameters=REPLACE(REPLACE(SerializedSearchParameters, 'd1p1:',''), 'xmlns:d1p1="http://schemas.datacontract.org/2004/07/Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters"', '')
WHERE
SerializedSearchParameters like '%xmlns:d1p1="http://schemas.datacontract.org/2004/07/Gabriels.CRM.BusinessLayer.Entities.ListingSearchFilters"%'
OR
SerializedSearchParameters like '%d1p1:%'

GO

