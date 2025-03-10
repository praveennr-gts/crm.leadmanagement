UPDATE a
SET IdType = b.IdType, Title = b.Title
from EnterListings_ManuallyEntered_Amenities a
inner join CRM_AffinityData.dbo.vw_Switchboard_Amenities b
on a.IdCode = b.Code