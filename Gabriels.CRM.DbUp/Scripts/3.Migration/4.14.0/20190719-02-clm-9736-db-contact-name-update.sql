Update Contact
		SET FirstName = left(Name, len(Name)-CHARINDEX(' ', REVERSE(Name))) 
		,LastName = substring(Name, len(Name)-CHARINDEX(' ', REVERSE(Name))+1, len(Name))
Where ISNULL(Name,'')<>'' AND Active=1