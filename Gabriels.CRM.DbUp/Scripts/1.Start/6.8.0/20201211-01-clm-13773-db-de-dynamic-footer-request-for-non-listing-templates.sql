IF OBJECT_ID(N'Configuration_TemplateFooter', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_TemplateFooter (
		IdWebsite INT
		,AccountHierarchy NVARCHAR(400)
		,TemplateFooterHtml VARCHAR(MAX)
		)

	INSERT INTO Configuration_TemplateFooter (
		IdWebsite
		,AccountHierarchy
		,TemplateFooterHtml
		)
	VALUES (
		526
		,'526/526/1'
		,
		'<table border="0" cellspacing="0" width="100%">
	<tbody>
		<tr class="js-text">
			<td style="font-family: NewsGothicCondRegularBT, sans-serif;text-align: justify;line-height: 7px;" valign="top"><span style="font-size: 7px;color: #333740;text-transform:uppercase;">575 MADISON AVENUE, NY, NY 10022. 212.891.7000 © 2020 DOUGLAS ELLIMAN REAL ESTATE. ALL MATERIAL PRESENTED HEREIN IS INTENDED FOR INFORMATION PURPOSES ONLY. WHILE, THIS INFORMATION IS BELIEVED TO BE CORRECT, IT IS REPRESENTED SUBJECT TO ERRORS, OMISSIONS, CHANGES OR WITHDRAWAL WITHOUT NOTICE. ALL PROPERTY INFORMATION, INCLUDING, BUT NOT LIMITED TO SQUARE FOOTAGE, ROOM COUNT, NUMBER OF BEDROOMS AND THE SCHOOL DISTRICT IN PROPERTY LISTINGS SHOULD BE VERIFIED BY YOUR OWN ATTORNEY, ARCHITECT OR ZONING EXPERT. IF YOUR PROPERTY IS CURRENTLY LISTED WITH ANOTHER REAL ESTATE BROKER, PLEASE DISREGARD THIS OFFER. IT IS NOT OUR INTENTION TO SOLICIT THE OFFERINGS OF OTHER REAL ESTATE BROKERS. WE COOPERATE WITH THEM FULLY. EQUAL HOUSING OPPORTUNITY. <img alt="" height="7" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/Equal_Housing_BlackV2.png" /></span></td>
		</tr>
	</tbody>
</table>'
		)
END
GO