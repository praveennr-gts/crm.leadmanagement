IF NOT EXISTS(Select 1 FROM EmailTemplateListingAlertSubject WHERE IdEmailTemplate=21631)
Insert Into EmailTemplateListingAlertSubject Values(21631,'New to Market: {{{ListingsCount}}} Recommended {{{HomeNoun}}} For You')

