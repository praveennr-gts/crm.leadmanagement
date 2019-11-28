Update a
Set a.AccountHierarchy=b.AccountHierarchy
From AppUser a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From Campaign a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From Contact a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From Cache_Agent a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From InternalProcessing_Cache_Agent a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From Configuration_Tags a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From Deal a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From File_Public a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From EmailTemplate a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From Listing_PocketListing a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From RSVPEvent a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From ServiceProvider a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From File_Protected a
Inner Join Cache_ParentAccounts b
On a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount

GO

Update a
Set a.AccountHierarchy=b.AccountHierarchy
From CalendarEvent a
Inner Join AppUser b
On a.IdAppUser=b.IdAppUser




