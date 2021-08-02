IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ListingEnhancement
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_ListingEnhancement (
		[IdWebsite]
		,[Default]
		,PocketListing
		)
	VALUES (
		0
		,'{
	"rows": [ {
		"columns": [ {
			"columnClass": "col-lg-12",
			"groups": [ {
				"label": "Comments",
				"input": {
					"textarea": true,
					"class": "listing-enhancement__textarea",
					"name": "CommentsLong"
				}
			} ]
		} ]
	}, {
		"columns": [ {
			"columnClass": "col-lg-6",
			"groups": [ {
				"label": "Virtual tour URL",
				"input": {
					"text": true,
					"name": "VirtualTour",
					"placeholder": "Url"
				}
			} ]
		}, {
			"columnClass": "col-lg-6", 
			"groups": [{
				"label": "Video tour URL",
				"input": {
					"text": true,
					"name": "VideoTour",
					"placeholder": "Url"
				}
			} ]
		} ]
	} ]
}'
		,
		'{
	"rows": [ {
		"columns": [ {
			"columnClass": "col-lg-3",
			"groups": [ {
				"label": "Address",
				"id": "Address",
				"input": {
					"text": true,
					"name": "Address"
				},
				"validation": {
					"flag": "enableComingSoonWebsite",
					"message": "Address is required!"
				}
			}, {
				"label": "Neighborhood",
				"id": "AddrNeighborhood",
				"input": {
					"text": true,
					"name": "AddrNeighborhood"
				},
				"validation": {
					"message": "Neighborhood is required!"
				}
			}, {
				"label": "City",
				"id": "AddrCity",
				"input": {
					"text": true,
					"name": "AddrCity"
				},
				"validation": {
					"flag": "enableComingSoonWebsite",
					"message": "City is required!"
				}
			}, {
				"label": "State (abbreviation)",
				"id": "AddrState",
				"input": {
					"text": true,
					"name": "AddrState"
				},
				"validation": {
					"flag": "enableComingSoonWebsite",
					"message": "State is required!"
				}
			}, {
				"label": "Country",
				"id": "AddrCounty",
				"input": {
					"text": true,
					"name": "AddrCounty"
				}
			}, {
				"label": "Zip",
				"id": "AddrZip",
				"input": {
					"text": true,
					"name": "AddrZip"
				},
				"validation": {
					"flag": "enableComingSoonWebsite",
					"message": "Zip is required!"
				}
			}, {
				"label": "Country (abbreviation)",
				"id": "AddrCountry",
				"input": {
					"text": true,
					"name": "AddrCountry"
				},
				"validation": {
					"flag": "enableComingSoonWebsite",
					"message": "Country is required!"
				}
			},  {
				"label": "Expiration date",
				"class": "js-date-picker",
				"id": "ExpirationDate",
				"input": {
					"text": true,
					"name": "ExpirationDate",
					"placeholder": "Date",
					"autocomplete": "off"
				}
			}, {
				"label": "Contact name",
				"id": "ContactName",
				"input": {
					"text": true,
					"name": "ContactName"
				},
				"validation": {
					"message": "Contact name is required!"
				}
			}, {
				"label": "Contact phone",
				"id": "ContactPhone",
				"input": {
					"text": true,
					"name": "ContactPhone"
				},
				"validation": {
					"message": "Contact phone is required!"
				}
			} ]
		}, {
			"columnClass": "col-lg-3",
			"groups": [ {
				"label": "Address display",
				"id": "AddrDisplay",
				"input": {
					"text": true,
					"name": "AddrDisplay"
				},
				"validation": {
					"message": "Address Display is required!"
				}
			}, {
				"label": "Channel",
				"id": "Channel",
				"input": {
					"options": "Channel",
					"defaultOption": "Select Channel",
					"placeholder": "Channel",
					"select": true,
					"name": "Channel"
				},
				"validation": {
					"message": "Channel is required!"
				}
			}, {
				"label": "Property Type",
				"id": "DecodePropertyType",
				"input": {
					"options": "PropertyType",
					"defaultOption": "Select Property Type",
					"select": true,
					"name": "DecodePropertyType"
				}
			} ],
			"subrows": [ {
				"columns": [ {
					"columnClass": "col-lg-6",
					"groups": [ {
						"label": "Bedrooms",
						"id": "Bedroom",
						"input": {
							"options": [
								{ "Key": "Studio", 	"Value": 0 },
								{ "Key": 1, 		"Value": 1 },
								{ "Key": 2, 		"Value": 2 },
								{ "Key": 3, 		"Value": 3 },
								{ "Key": 4, 		"Value": 4 },
								{ "Key": 5, 		"Value": 5 },
								{ "Key": 6, 		"Value": 6 }
							],
							"defaultOption": "Select Bedrooms",
							"placeholder": "Bedroom",
							"select": true,
							"name": "Bedroom"
						}
					} ]
				}, {
					"columnClass": "col-lg-6",
					"groups": [ {
						"label": "Bathrooms",
						"id": "BathsFull",
						"input": {
							"options": [
								{ "Key": 1, "Value": 1 },
								{ "Key": 2, "Value": 2 },
								{ "Key": 3, "Value": 3 },
								{ "Key": 4, "Value": 4 },
								{ "Key": 5, "Value": 5 },
								{ "Key": 6, "Value": 6 }
							],
							"defaultOption": "Select Bathrooms",
							"defaultOptionValue": 0,
							"placeholder": "BathsFull",
							"select": true,
							"name": "BathsFull"
						}
					} ]
				} ]
			}, {
				"columns": [ {
					"columnClass": "col-lg-6",
					"groups": [ {
						"label": "Bathrooms partial",
						"id": "BathsPartial",
						"input": {
							"options": [
								{ "Key": 0, "Value": 0 },
								{ "Key": 1, "Value": 1 },
								{ "Key": 2, "Value": 2 },
								{ "Key": 3, "Value": 3 },
								{ "Key": 4, "Value": 4 },
								{ "Key": 5, "Value": 5 },
								{ "Key": 6, "Value": 6 }
							],
							"defaultOption": "Select Bathrooms Partial",
							"placeholder": "BathsPartial",
							"select": true,
							"name": "BathsPartial"
						}
					} ]
				}, {
					"columnClass": "col-lg-6",
					"groups": [ {
						"label": "Price Suffix",
						"id": "PricePer",
						"input": {
							"options": [
								{ "Key": " Per Month ",	"Value": "month" },
								{ "Key": " Per Week ",	"Value": "week" },
								{ "Key": " Per Day ",	"Value": "day" }
							],
							"defaultOption": "Select Price Suffix",
							"select": true,
							"name": "PricePer"
						}
					} ]
				} ]
			}, {
				"columns": [ {
					"columnClass": "col-lg-12",
					"groups": [ {
						"label": "Price ($)",
						"id": "Price",
						"input": {
							"text": true,
							"name": "Price"
						}
					}, {
						"label": "Sq.Ft. Interior",
						"id": "SqFeetInteriorDisplay",
						"input": {
							"text": true,
							"name": "SqFeetInteriorDisplay"
						}
					}, {
						"label": "Lot size",
						"id": "LotSizeDisplay",
						"input": {
							"text": true,
							"name": "LotSizeDisplay"
						}
					}, {
						"label": "Category",
						"id": "Category",
						"input": {
							"options": [
								{ "Key": "Listing / No Listing Agreement",	"Value": "Listing / No Listing Agreement" },
								{ "Key": "Buyer Need",	"Value": "Buyer Need" }
							],
							"defaultOption": "Select Category",
							"placeholder": "Category",
							"select": true,
							"name": "Category"
						}
					}, {
						"label": "Contact email",
						"id": "ContactEmail",
						"input": {
							"text": true,
							"name": "ContactEmail"
						},
						"validation": {
							"message": "Contact email is required!"
						}
					} ]
				} ]
			} ] 
		}, {
			"columnClass": "col-lg-6",
			"groups": [ {
				"label": "Comments",
				"input": {
					"textarea": true,
					"class": "listing-enhancement__textarea",
					"name": "CommentsLong"
				}
			}, {
				"label": "Comments alternative",
				"input": {
					"textarea": true,
					"class": "listing-enhancement__textarea",
					"name": "CommentsAlternative"
				}
			} ],
			"subrows": [ {
				"columns": [ {
					"columnClass": "col-lg-6",
					"groups": [ {
						"label": "Open house dates",
						"class": "input--double js-date-picker",
						"input": [ {
							"text": true,
							"name": "OpenHouseDate",
							"placeholder": "Date",
							"autocomplete": "off"
						}, {
							"text": true,
							"name": "OpenHouseDate2",
							"placeholder": "Date",
							"autocomplete": "off"
						} ]
					}, {
						"label": "Advertiser name",
						"input": {
							"text": true,
							"name": "AdvertiserName",
							"placeholder": "Name"
						}
					}, {
						"label": "Built year",
						"input": {
							"text": true,
							"name": "BuiltYear",
							"placeholder": "Year"
						}
					} ]
				}, {
					"columnClass": "col-lg-6",
					"groups": [ {
						"label": "Virtual tour URL",
						"input": {
							"text": true,
							"name": "VirtualTour",
							"placeholder": "Url"
						}
					}, {
						"label": "Video tour URL",
						"input": {
							"text": true,
							"name": "VideoTour",
							"placeholder": "Url"
						}
					}, {
						"label": "Unit apartment id",
						"input": {
							"text": true,
							"name": "UnitAptId",
							"placeholder": "Id"
						}
					} ]
				} ]
			} ]
		} ]
	} ]
}
'
		)
END
GO