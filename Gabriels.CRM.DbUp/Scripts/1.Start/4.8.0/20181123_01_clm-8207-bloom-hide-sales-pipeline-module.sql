UPDATE
  Configuration_Feature
SET
  Configuration = dbo.[fn_UpdateConfiguration](
    Configuration,
    'enableSalesPipelineWidget',
    'true'
  )
GO
UPDATE
  Configuration_Feature
SET
  Configuration = REPLACE(
    Configuration,
    '"enableSalesPipelineWidget":true',
    '"enableSalesPipelineWidget":false'
  )
FROM
  Configuration_Feature
WHERE
  IdAccountGroup = 279