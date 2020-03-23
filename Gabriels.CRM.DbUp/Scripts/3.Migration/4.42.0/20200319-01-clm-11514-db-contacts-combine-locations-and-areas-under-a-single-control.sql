
Insert Into ContactLocation(Idcontact,Name,Region)
Select a.Idcontact,a.Name,a.Region
From ContactArea a
Left Join ContactLocation b
On a.IdContact=b.idcontact AND a.Name=b.Name
Where b.IdContact IS NULL

GO

IF OBJECT_ID('ContactArea') IS NOT NULL
Drop Table ContactArea