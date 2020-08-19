IF OBJECT_ID(N'Configuration_AccountContactEmail', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_AccountContactEmail (
		IdAccountGroup INT
		,IdAccount INT
		,EmailAddress VARCHAR(150)
		)

	INSERT INTO Configuration_AccountContactEmail (
		IdAccountGroup
		,IdAccount
		,EmailAddress
		)
	VALUES (
		170
		,83789
		,'montclair@christiesrennj.com'
		)
		,(
		170
		,83788
		,'summit@christiesrennj.com'
		)
		,(
		170
		,83663
		,'hoboken@christiesrennj.com'
		)
		,(
		170
		,83904
		,'closter@christiesrennj.com'
		)
		,(
		170
		,83875
		,'westwood@christiesrennj.com'
		)
		,(
		170
		,83658
		,'ridgewood@christiesrennj.com'
		)
		,(
		170
		,83657
		,'hohokus@christiesrennj.com'
		)
		,(
		170
		,82532
		,'ridgewood@christiesrennj.com'
		)
		,(
		170
		,82513
		,'ramsey@christiesrennj.com'
		)
		,(
		170
		,82486
		,'franklinlakes@christiesrennj.com'
		)
		,(
		170
		,82287
		,'mahwah@christiesrennj.com'
		)
		,(
		170
		,83848
		,'scarsdale@christiesrehudsonvalley.com'
		)
		,(
		170
		,83763
		,'newcity@christiesrehudsonvalley.com'
		)
END
GO