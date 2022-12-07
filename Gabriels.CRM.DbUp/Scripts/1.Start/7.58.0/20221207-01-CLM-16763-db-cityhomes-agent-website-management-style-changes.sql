IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_StyleManagement_PresetColors'
		)
BEGIN
	CREATE TABLE AgentWebsite_StyleManagement_PresetColors (
		IdWebsite INT
		,PresetColorsSet NVARCHAR(500)
		)

	INSERT INTO AgentWebsite_StyleManagement_PresetColors (
		IdWebsite
		,PresetColorsSet
		)
	SELECT 0
		,'"{ [\"#001058\", \"#f0f0f8\", \"#444444\", \"#f7f7f7\", \"#000f58\", \"#f0f0f8\"], [\"#d2071b\", \"#ff8b95\", \"#010101\", \"#ffffff\", \"#444444\", \"#ff8b95\"], [\"#007216\", \"#b5ffd5\", \"#6f6f6f\", \"#ffffff\", \"#007216\", \"#b5ffd5\"] }"'
	
	UNION
	
	SELECT 680
		,'"{ [\"#001058\", \"#f0f0f8\", \"#444444\", \"#f7f7f7\", \"#000f58\", \"#f0f0f8\"], [\"#d2071b\", \"#ff8b95\", \"#010101\", \"#ffffff\", \"#444444\", \"#ff8b95\"], [\"#007216\", \"#b5ffd5\", \"#6f6f6f\", \"#ffffff\", \"#007216\", \"#b5ffd5\"] }"'
END
GO

