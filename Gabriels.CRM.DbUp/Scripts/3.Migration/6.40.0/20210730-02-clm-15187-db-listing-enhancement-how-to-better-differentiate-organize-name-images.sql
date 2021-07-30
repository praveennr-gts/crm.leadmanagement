UPDATE Enhanced_ListingsMultimedia
SET Title = RIGHT([Path],CHARINDEX('/',REVERSE([Path]))-1)
WHERE ISNULL(Title,'')='' AND [Path] LIKE '%/%'