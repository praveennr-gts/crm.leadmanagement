UPDATE AF
SET Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableViewTeamMembersListings', 'true')
FROM AppUser_Features AF
INNER JOIN AppUser A ON AF.IdAppUser = A.IdAppUser
WHERE A.Email = 'aazoulay@elliman.com'
GO