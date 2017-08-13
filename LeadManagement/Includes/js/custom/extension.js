//extending the render menu - categories
(function( $){
    
    $.widget( "custom.catcomplete", $.ui.autocomplete, {
        _create: function () {
            this._super();
            this.widget().menu("option", "items", "> :not(.ui-autocomplete-category)");
        },
        _renderMenu: function (ul, items) {
            var that = this,
              currentCategory = "";
            $.each(items, function (index, item) {
                var li;
                if (item.category != currentCategory) {
                    ul.append("<li class='ui-autocomplete-category'>" + item.category + "</li>");
                    currentCategory = item.category;
                }
                li = that._renderItemData(ul, item);
                if (item.category) {
                    li.attr("aria-label", item.category + " : " + item.label);
                }
                
            });
        }
    });
}(jQuery));

String.prototype.toProperCase = function () {
    return this.replace(/\w\S*/g, function (txt) { return txt.charAt(0).toUpperCase() + txt.substr(1).toLowerCase(); });
};

$.fn.serializeObject = function () {
    var o = {};
    var a = this.serializeArray();
    
    $.each(a, function () {
        if (o[this.name] !== undefined) {
            if (!o[this.name].push) {
                o[this.name] = [o[this.name]];
            }
            o[this.name].push(this.value || '');
        } else {
            o[this.name] = this.value || '';
        }
    });
    return o;
};

$.fn.serializeObjectById = function () {
    var o = {};
    var a = this.find("input, select, textarea");
    $.each(a, function () {
        var id = $(this).data("sid");
        if (id)
            o[id] = $.trim($(this).val()) || '';
    });
    return o;
};

$.fn.deserializeJSON = function (json) {
    for (var key in json) {
        var o = this.find("[name='" + key + "']");
        if (o.attr("type") == "radio") {
            $.each(o, function (i, v) {
                if ($(v).val() == json[key]) {                  
                    $(v).prop("checked", true).trigger("change");  
                }
            });
        } else {
            if (o) o.val(json[key]);
            if (o.attr("type") == "checkbox") o.prop("checked", true).trigger("change");
        }
    }
};

$.urlParam = function(name) {
    var results = new RegExp('[\?&]' + name + '=([^#]*)').exec(window.location.href);
    if (results == null) {
        return null;
    } else {
        return results[1] || 0;
    }
};
var IdEmailTemplateTypeEnum = {
    "general": 20,
    "listing_marketing": 25,
    "xcelerate_library": 1000,
    "sir_branding": 1010
};
var ListingShowingTypeEnum = { LISTINGSHOWING: 10, OPENHOUSE: 20 };
var CacheTypeEnum = { LEADSTATUSTYPE:1100,
                      CUSTOMERSTATUSTYPE: 2100,
                      LEADTYPE: 1200,
                      LEADFLAG: 4200,
                      AGENTS:3000,
                      BROKERAGENTS:3100
                  };
var ListingTypeEnum = { ACTIVE: 1, EXPIRED: 2, POCKET: 3, OFFLINE:4 };
var FileTypeEnum = {
    UPLOADONLY:0, 
    LISTING:1,
    LEAD: 2,
    DEAL: 3,
    ATTACHMENT:4,
    MEDIA:10,
    DOCUMENT:11,
    POCKETLISTINGPHOTO: 1000,
    CSV: 2000    
};

var ActivityTypeEnum = {
    REASSIGNLEAD: 1,
    EMAILSENT: 10,
    CALLED: 20,
    ADDNOTE: 30,
    STATUSCHANGED: 40
};

var CampaignTypeEnum = {
    LISTINGSEARCH: 10,
    MASSEMAIL:1000,
    DRIPMARKETING: 50
};

var EmailTemplateTypeEnum = { 
    LISTINGS: 10,
    CUSTOMIZED: 20
};

var PermissionsEnum = {
    
    FULL:1,
    READONLY:2,
    NONE:0
};



//add the number of zeros as parameter?
function paddingWithZeros(value) {
    return ("1000000" + value).slice(-5);
}

var TIME = [{ "key": "12:00am", "value": "12:00 AM" }, { "key": "12:30am", "value": "12:30 AM" }, { "key": "1:00am", "value": "1:00 AM" }, { "key": "1:30am", "value": "1:30 AM" }, { "key": "2:00am", "value": "2:00 AM" }, { "key": "2:30am", "value": "2:30 AM" }, { "key": "3:00am", "value": "3:00 AM" }, { "key": "3:30am", "value": "3:30 AM" }, { "key": "4:00am", "value": "4:00 AM" }, { "key": "4:30am", "value": "4:30 AM" }, { "key": "5:00am", "value": "5:00 AM" }, { "key": "5:30am", "value": "5:30 AM" }, { "key": "6:00am", "value": "6:00 AM" }, { "key": "6:30am", "value": "6:30 AM" }, { "key": "7:00am", "value": "7:00 AM" }, { "key": "7:30am", "value": "7:30 AM" }, { "key": "8:00am", "value": "8:00 AM" }, { "key": "8:30am", "value": "8:30 AM" }, { "key": "9:00am", "value": "9:00 AM" }, { "key": "9:30am", "value": "9:30 AM" }, { "key": "10:00am", "value": "10:00 AM" }, { "key": "10:30am", "value": "10:30 AM" }, { "key": "11:00am", "value": "11:00 AM" }, { "key": "11:30am", "value": "11:30 AM" }, { "key": "12:00pm", "value": "12:00 PM" }, { "key": "12:30pm", "value": "12:30 PM" }, { "key": "1:00pm", "value": "1:00 PM" }, { "key": "1:30pm", "value": "1:30 PM" }, { "key": "2:00pm", "value": "2:00 PM" }, { "key": "2:30pm", "value": "2:30 PM" }, { "key": "3:00pm", "value": "3:00 PM" }, { "key": "3:30pm", "value": "3:30 PM" }, { "key": "4:00pm", "value": "4:00 PM" }, { "key": "4:30pm", "value": "4:30 PM" }, { "key": "5:00pm", "value": "5:00 PM" }, { "key": "5:30pm", "value": "5:30 PM" }, { "key": "6:00pm", "value": "6:00 PM" }, { "key": "6:30pm", "value": "6:30 PM" }, { "key": "7:00pm", "value": "7:00 PM" }, { "key": "7:30pm", "value": "7:30 PM" }, { "key": "8:00pm", "value": "8:00 PM" }, { "key": "8:30pm", "value": "8:30 PM" }, { "key": "9:00pm", "value": "9:00 PM" }, { "key": "9:30pm", "value": "9:30 PM" }, { "key": "10:00pm", "value": "10:00 PM" }, { "key": "10:30pm", "value": "10:30 PM" }, { "key": "11:00pm", "value": "11:00 PM" }, { "key": "11:30pm", "value": "11:30 PM" }];
var COUNTRIES = [{ "name": "Afghanistan", "value": "AFG" }, { "name": "Aland Islands", "value": "ALA" }, { "name": "Albania", "value": "ALB" }, { "name": "Algeria", "value": "DZA" }, { "name": "American Samoa", "value": "ASM" }, { "name": "Andorra", "value": "AND" }, { "name": "Angola", "value": "AGO" }, { "name": "Anguilla", "value": "AIA" }, { "name": "Antarctica", "value": "ATA" }, { "name": "Antigua and Barbuda", "value": "ATG" }, { "name": "Argentina", "value": "ARG" }, { "name": "Armenia", "value": "ARM" }, { "name": "Aruba", "value": "ABW" }, { "name": "Australia", "value": "AUS" }, { "name": "Austria", "value": "AUT" }, { "name": "Azerbaijan", "value": "AZE" }, { "name": "Bahamas", "value": "BHS" }, { "name": "Bahrain", "value": "BHR" }, { "name": "Bangladesh", "value": "BGD" }, { "name": "Barbados", "value": "BRB" }, { "name": "Belarus", "value": "BLR" }, { "name": "Belgium", "value": "BEL" }, { "name": "Belize", "value": "BLZ" }, { "name": "Benin", "value": "BEN" }, { "name": "Bermuda", "value": "BMU" }, { "name": "Bhutan", "value": "BTN" }, { "name": "Bolivia (Plurinational State of)", "value": "BOL" }, { "name": "Bonaire, Sint Eustatius and Saba", "value": "BES" }, { "name": "Bosnia and Herzegovina", "value": "BIH" }, { "name": "Botswana", "value": "BWA" }, { "name": "Bouvet Island", "value": "BVT" }, { "name": "Brazil", "value": "BRA" }, { "name": "British Indian Ocean Territory", "value": "IOT" }, { "name": "Brunei Darussalam", "value": "BRN" }, { "name": "Bulgaria", "value": "BGR" }, { "name": "Burkina Faso", "value": "BFA" }, { "name": "Burundi", "value": "BDI" }, { "name": "Cabo Verde", "value": "CPV" }, { "name": "Cambodia", "value": "KHM" }, { "name": "Cameroon", "value": "CMR" }, { "name": "Canada", "value": "CAN" }, { "name": "Cayman Islands", "value": "CYM" }, { "name": "Central African Republic", "value": "CAF" }, { "name": "Chad", "value": "TCD" }, { "name": "Chile", "value": "CHL" }, { "name": "China", "value": "CHN" }, { "name": "Christmas Island", "value": "CXR" }, { "name": "Cocos (Keeling) Islands", "value": "CCK" }, { "name": "Colombia", "value": "COL" }, { "name": "Comoros", "value": "COM" }, { "name": "Congo", "value": "COG" }, { "name": "Congo (Democratic Republic of the)", "value": "COD" }, { "name": "Cook Islands", "value": "COK" }, { "name": "Costa Rica", "value": "CRI" }, { "name": "Cote d'Ivoire !Côte d'Ivoire", "value": "CIV" }, { "name": "Croatia", "value": "HRV" }, { "name": "Cuba", "value": "CUB" }, { "name": "Curacao !Curaçao", "value": "CUW" }, { "name": "Cyprus", "value": "CYP" }, { "name": "Czech Republic", "value": "CZE" }, { "name": "Denmark", "value": "DNK" }, { "name": "Djibouti", "value": "DJI" }, { "name": "Dominica", "value": "DMA" }, { "name": "Dominican Republic", "value": "DOM" }, { "name": "Ecuador", "value": "ECU" }, { "name": "Egypt", "value": "EGY" }, { "name": "El Salvador", "value": "SLV" }, { "name": "Equatorial Guinea", "value": "GNQ" }, { "name": "Eritrea", "value": "ERI" }, { "name": "Estonia", "value": "EST" }, { "name": "Ethiopia", "value": "ETH" }, { "name": "Falkland Islands (Malvinas)", "value": "FLK" }, { "name": "Faroe Islands", "value": "FRO" }, { "name": "Fiji", "value": "FJI" }, { "name": "Finland", "value": "FIN" }, { "name": "France", "value": "FRA" }, { "name": "French Guiana", "value": "GUF" }, { "name": "French Polynesia", "value": "PYF" }, { "name": "French Southern Territories", "value": "ATF" }, { "name": "Gabon", "value": "GAB" }, { "name": "Gambia", "value": "GMB" }, { "name": "Georgia", "value": "GEO" }, { "name": "Germany", "value": "DEU" }, { "name": "Ghana", "value": "GHA" }, { "name": "Gibraltar", "value": "GIB" }, { "name": "Greece", "value": "GRC" }, { "name": "Greenland", "value": "GRL" }, { "name": "Grenada", "value": "GRD" }, { "name": "Guadeloupe", "value": "GLP" }, { "name": "Guam", "value": "GUM" }, { "name": "Guatemala", "value": "GTM" }, { "name": "Guernsey", "value": "GGY" }, { "name": "Guinea", "value": "GIN" }, { "name": "Guinea-Bissau", "value": "GNB" }, { "name": "Guyana", "value": "GUY" }, { "name": "Haiti", "value": "HTI" }, { "name": "Heard Island and McDonald Islands", "value": "HMD" }, { "name": "Holy See", "value": "VAT" }, { "name": "Honduras", "value": "HND" }, { "name": "Hong Kong", "value": "HKG" }, { "name": "Hungary", "value": "HUN" }, { "name": "Iceland", "value": "ISL" }, { "name": "India", "value": "IND" }, { "name": "Indonesia", "value": "IDN" }, { "name": "Iran (Islamic Republic of)", "value": "IRN" }, { "name": "Iraq", "value": "IRQ" }, { "name": "Ireland", "value": "IRL" }, { "name": "Isle of Man", "value": "IMN" }, { "name": "Israel", "value": "ISR" }, { "name": "Italy", "value": "ITA" }, { "name": "Jamaica", "value": "JAM" }, { "name": "Japan", "value": "JPN" }, { "name": "Jersey", "value": "JEY" }, { "name": "Jordan", "value": "JOR" }, { "name": "Kazakhstan", "value": "KAZ" }, { "name": "Kenya", "value": "KEN" }, { "name": "Kiribati", "value": "KIR" }, { "name": "Korea (Democratic People's Republic of)", "value": "PRK" }, { "name": "Korea (Republic of)", "value": "KOR" }, { "name": "Kuwait", "value": "KWT" }, { "name": "Kyrgyzstan", "value": "KGZ" }, { "name": "Lao People's Democratic Republic", "value": "LAO" }, { "name": "Latvia", "value": "LVA" }, { "name": "Lebanon", "value": "LBN" }, { "name": "Lesotho", "value": "LSO" }, { "name": "Liberia", "value": "LBR" }, { "name": "Libya", "value": "LBY" }, { "name": "Liechtenstein", "value": "LIE" }, { "name": "Lithuania", "value": "LTU" }, { "name": "Luxembourg", "value": "LUX" }, { "name": "Macao", "value": "MAC" }, { "name": "Macedonia", "value": "MKD" }, { "name": "Madagascar", "value": "MDG" }, { "name": "Malawi", "value": "MWI" }, { "name": "Malaysia", "value": "MYS" }, { "name": "Maldives", "value": "MDV" }, { "name": "Mali", "value": "MLI" }, { "name": "Malta", "value": "MLT" }, { "name": "Marshall Islands", "value": "MHL" }, { "name": "Martinique", "value": "MTQ" }, { "name": "Mauritania", "value": "MRT" }, { "name": "Mauritius", "value": "MUS" }, { "name": "Mayotte", "value": "MYT" }, { "name": "Mexico", "value": "MEX" }, { "name": "Micronesia (Federated States of)", "value": "FSM" }, { "name": "Moldova (Republic of)", "value": "MDA" }, { "name": "Monaco", "value": "MCO" }, { "name": "Mongolia", "value": "MNG" }, { "name": "Montenegro", "value": "MNE" }, { "name": "Montserrat", "value": "MSR" }, { "name": "Morocco", "value": "MAR" }, { "name": "Mozambique", "value": "MOZ" }, { "name": "Myanmar", "value": "MMR" }, { "name": "Namibia", "value": "NAM" }, { "name": "Nauru", "value": "NRU" }, { "name": "Nepal", "value": "NPL" }, { "name": "Netherlands", "value": "NLD" }, { "name": "New Caledonia", "value": "NCL" }, { "name": "New Zealand", "value": "NZL" }, { "name": "Nicaragua", "value": "NIC" }, { "name": "Niger", "value": "NER" }, { "name": "Nigeria", "value": "NGA" }, { "name": "Niue", "value": "NIU" }, { "name": "Norfolk Island", "value": "NFK" }, { "name": "Northern Mariana Islands", "value": "MNP" }, { "name": "Norway", "value": "NOR" }, { "name": "Oman", "value": "OMN" }, { "name": "Pakistan", "value": "PAK" }, { "name": "Palau", "value": "PLW" }, { "name": "Palestine, State of", "value": "PSE" }, { "name": "Panama", "value": "PAN" }, { "name": "Papua New Guinea", "value": "PNG" }, { "name": "Paraguay", "value": "PRY" }, { "name": "Peru", "value": "PER" }, { "name": "Philippines", "value": "PHL" }, { "name": "Pitcairn", "value": "PCN" }, { "name": "Poland", "value": "POL" }, { "name": "Portugal", "value": "PRT" }, { "name": "Puerto Rico", "value": "PRI" }, { "name": "Qatar", "value": "QAT" }, { "name": "Reunion !Réunion", "value": "REU" }, { "name": "Romania", "value": "ROU" }, { "name": "Russian Federation", "value": "RUS" }, { "name": "Rwanda", "value": "RWA" }, { "name": "Saint Barthelemy !Saint Barthélemy", "value": "BLM" }, { "name": "Saint Helena, Ascension and Tristan da Cunha", "value": "SHN" }, { "name": "Saint Kitts and Nevis", "value": "KNA" }, { "name": "Saint Lucia", "value": "LCA" }, { "name": "Saint Martin (French part)", "value": "MAF" }, { "name": "Saint Pierre and Miquelon", "value": "SPM" }, { "name": "Saint Vincent and the Grenadines", "value": "VCT" }, { "name": "Samoa", "value": "WSM" }, { "name": "San Marino", "value": "SMR" }, { "name": "Sao Tome and Principe", "value": "STP" }, { "name": "Saudi Arabia", "value": "SAU" }, { "name": "Senegal", "value": "SEN" }, { "name": "Serbia", "value": "SRB" }, { "name": "Seychelles", "value": "SYC" }, { "name": "Sierra Leone", "value": "SLE" }, { "name": "Singapore", "value": "SGP" }, { "name": "Sint Maarten (Dutch part)", "value": "SXM" }, { "name": "Slovakia", "value": "SVK" }, { "name": "Slovenia", "value": "SVN" }, { "name": "Solomon Islands", "value": "SLB" }, { "name": "Somalia", "value": "SOM" }, { "name": "South Africa", "value": "ZAF" }, { "name": "South Georgia and the South Sandwich Islands", "value": "SGS" }, { "name": "South Sudan", "value": "SSD" }, { "name": "Spain", "value": "ESP" }, { "name": "Sri Lanka", "value": "LKA" }, { "name": "Sudan", "value": "SDN" }, { "name": "Suriname", "value": "SUR" }, { "name": "Svalbard and Jan Mayen", "value": "SJM" }, { "name": "Swaziland", "value": "SWZ" }, { "name": "Sweden", "value": "SWE" }, { "name": "Switzerland", "value": "CHE" }, { "name": "Syrian Arab Republic", "value": "SYR" }, { "name": "Taiwan, Province of China", "value": "TWN" }, { "name": "Tajikistan", "value": "TJK" }, { "name": "Tanzania, United Republic of", "value": "TZA" }, { "name": "Thailand", "value": "THA" }, { "name": "Timor-Leste", "value": "TLS" }, { "name": "Togo", "value": "TGO" }, { "name": "Tokelau", "value": "TKL" }, { "name": "Tonga", "value": "TON" }, { "name": "Trinidad and Tobago", "value": "TTO" }, { "name": "Tunisia", "value": "TUN" }, { "name": "Turkey", "value": "TUR" }, { "name": "Turkmenistan", "value": "TKM" }, { "name": "Turks and Caicos Islands", "value": "TCA" }, { "name": "Tuvalu", "value": "TUV" }, { "name": "Uganda", "value": "UGA" }, { "name": "Ukraine", "value": "UKR" }, { "name": "United Arab Emirates", "value": "ARE" }, { "name": "United Kingdom of Great Britain and Northern Ireland", "value": "GBR" }, { "name": "United States of America", "value": "USA" }, { "name": "United States Minor Outlying Islands", "value": "UMI" }, { "name": "Uruguay", "value": "URY" }, { "name": "Uzbekistan", "value": "UZB" }, { "name": "Vanuatu", "value": "VUT" }, { "name": "Venezuela (Bolivarian Republic of)", "value": "VEN" }, { "name": "Viet Nam", "value": "VNM" }, { "name": "Virgin Islands (British)", "value": "VGB" }, { "name": "Virgin Islands (U.S.)", "value": "VIR" }, { "name": "Wallis and Futuna", "value": "WLF" }, { "name": "Western Sahara", "value": "ESH" }, { "name": "Yemen", "value": "YEM" }, { "name": "Zambia", "value": "ZMB" }, { "name": "Zimbabwe", "value": "ZWE" }];
var US_STATES = [
    {
        "name": "Alabama",
        "value": "AL"
    },
    {
        "name": "Alaska",
        "value": "AK"
    },
    {
        "name": "American Samoa",
        "value": "AS"
    },
    {
        "name": "Arizona",
        "value": "AZ"
    },
    {
        "name": "Arkansas",
        "value": "AR"
    },
    {
        "name": "California",
        "value": "CA"
    },
    {
        "name": "Colorado",
        "value": "CO"
    },
    {
        "name": "Connecticut",
        "value": "CT"
    },
    {
        "name": "Delaware",
        "value": "DE"
    },
    {
        "name": "District Of Columbia",
        "value": "DC"
    },
    {
        "name": "Federated States Of Micronesia",
        "value": "FM"
    },
    {
        "name": "Florida",
        "value": "FL"
    },
    {
        "name": "Georgia",
        "value": "GA"
    },
    {
        "name": "Guam",
        "value": "GU"
    },
    {
        "name": "Hawaii",
        "value": "HI"
    },
    {
        "name": "Idaho",
        "value": "ID"
    },
    {
        "name": "Illinois",
        "value": "IL"
    },
    {
        "name": "Indiana",
        "value": "IN"
    },
    {
        "name": "Iowa",
        "value": "IA"
    },
    {
        "name": "Kansas",
        "value": "KS"
    },
    {
        "name": "Kentucky",
        "value": "KY"
    },
    {
        "name": "Louisiana",
        "value": "LA"
    },
    {
        "name": "Maine",
        "value": "ME"
    },
    {
        "name": "Marshall Islands",
        "value": "MH"
    },
    {
        "name": "Maryland",
        "value": "MD"
    },
    {
        "name": "Massachusetts",
        "value": "MA"
    },
    {
        "name": "Michigan",
        "value": "MI"
    },
    {
        "name": "Minnesota",
        "value": "MN"
    },
    {
        "name": "Mississippi",
        "value": "MS"
    },
    {
        "name": "Missouri",
        "value": "MO"
    },
    {
        "name": "Montana",
        "value": "MT"
    },
    {
        "name": "Nebraska",
        "value": "NE"
    },
    {
        "name": "Nevada",
        "value": "NV"
    },
    {
        "name": "New Hampshire",
        "value": "NH"
    },
    {
        "name": "New Jersey",
        "value": "NJ"
    },
    {
        "name": "New Mexico",
        "value": "NM"
    },
    {
        "name": "New York",
        "value": "NY"
    },
    {
        "name": "North Carolina",
        "value": "NC"
    },
    {
        "name": "North Dakota",
        "value": "ND"
    },
    {
        "name": "Northern Mariana Islands",
        "value": "MP"
    },
    {
        "name": "Ohio",
        "value": "OH"
    },
    {
        "name": "Oklahoma",
        "value": "OK"
    },
    {
        "name": "Oregon",
        "value": "OR"
    },
    {
        "name": "Palau",
        "value": "PW"
    },
    {
        "name": "Pennsylvania",
        "value": "PA"
    },
    {
        "name": "Puerto Rico",
        "value": "PR"
    },
    {
        "name": "Rhode Island",
        "value": "RI"
    },
    {
        "name": "South Carolina",
        "value": "SC"
    },
    {
        "name": "South Dakota",
        "value": "SD"
    },
    {
        "name": "Tennessee",
        "value": "TN"
    },
    {
        "name": "Texas",
        "value": "TX"
    },
    {
        "name": "Utah",
        "value": "UT"
    },
    {
        "name": "Vermont",
        "value": "VT"
    },
    {
        "name": "Virgin Islands",
        "value": "VI"
    },
    {
        "name": "Virginia",
        "value": "VA"
    },
    {
        "name": "Washington",
        "value": "WA"
    },
    {
        "name": "West Virginia",
        "value": "WV"
    },
    {
        "name": "Wisconsin",
        "value": "WI"
    },
    {
        "name": "Wyoming",
        "value": "WY"
    }
];

function getObjectById(array, id){
    array.filter(function (object) {
        if (object.id == id){
            result = object;
            return false;
        };
    });
    if (typeof(result) != "undefined"){
        return result; 
    } else {
        return false;
    }
};

function getKeyByValue(arrKvpLookup, value) {
    var result = "";
    $.each(arrKvpLookup, function (ind, kvp) {
        if (value == kvp.Value) {
            result = kvp.Key;
            return false; 
        }
    });
    return result; 
};

function getValueByKey(arrKvpLookup, value) {
    var result = 0;
    $.each(arrKvpLookup, function (ind, kvp) {
        if (value == kvp.Key) {
            result = kvp.Value;
            return false; 
        }
    });

    return result;
};

function getShortDateString(date, format, removePadding) {
    format = format || "mm/dd/yyyy";
    removePadding = removePadding || false;
    var padding = (removePadding) ? "" : "0";
    var dd = date.getDate() < 10 ? padding + date.getDate() : date.getDate();
    var mm = (date.getMonth() + 1) < 10 ? padding + (date.getMonth() + 1) : date.getMonth() + 1; //January is 0!
    var yyyy = date.getFullYear();
    return format.replace("mm", mm).replace("dd", dd).replace("yyyy", yyyy);
};

function getShortTimeString(date) {
    var hh = date.getHours();
    var period = "AM";
    if (hh > 12) {
        period = "PM";
        hh = hh - 12;
    }
    var mm = date.getMinutes();
    if (mm < 10) mm = "0" + mm;
    return (hh + ":" + mm + " " + period);
};

function getTodayDate(format) {
    return getShortDateString(new Date(), format);
};

function getCurrentTime() {
    return getShortTimeString(new Date());
};

function ordinal_suffix_of(i) {
    var j = i % 10,
        k = i % 100;
    if (j == 1 && k != 11) {
        return i + "st";
    }
    if (j == 2 && k != 12) {
        return i + "nd";
    }
    if (j == 3 && k != 13) {
        return i + "rd";
    }
    return i + "th";
};

function nFormatter(num, curSymbol) {
    curSymbol = curSymbol || "$";
    if (Number(num) == NaN) return num;
    if (num == 0) return curSymbol + "0";
    //console.log(num);
    if (num >= 999000000) return curSymbol + "Max";
    if (num >= 1000000) return curSymbol + (num / 1000000).toFixed(1) + 'M';
    if (num >= 1000) return curSymbol + (num / 1000).toFixed(1) + 'K';
    return curSymbol + num;
};

function formatSqFt(n) {
    var d = "",
    t = ",",
    s = n < 0 ? "-" : "",
    i = parseInt(n = Math.abs(+n || 0).toFixed(0)) + "",
    j = (j = i.length) > 3 ? j % 3 : 0;
    if (n == 999000000) {
        return "Max sq.ft.";
    }

    var formatted = s + (j ? i.substr(0, j) + t : "") + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + t) + (d + Math.abs(n - i).toFixed(0).slice(2));
    return formatted + " sq.ft.";
};
 function formatSqMeter(n) {
    var d = "" ,
    t = "," ,
    s = n < 0 ? "-" : "",
    i = parseInt(n = Math.abs(+n || 0).toFixed(0)) + "",
    j = (j = i.length) > 3 ? j % 3 : 0;
    if (n == 92810097) {
        return "Max sq.m.";
    }

    var formatted = s + (j ? i.substr(0, j) + t : "") + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + t) + (d + Math.abs(n - i).toFixed(0).slice(2));
    return formatted + " sq.m.";
};

function formatMoney(n, c, d, t, prefix) {
    //n - the number to format
    //c - number of decimal points
    //d - decimal sep.
    //t - thousands sep.
    //prefix - currencysign
    prefix = prefix == undefined ? "" : prefix,
    c = isNaN(c = Math.abs(c)) ? 2 : c,
    d = d == undefined ? "." : d,
    t = t == undefined ? "," : t,
    s = n < 0 ? "-" : "",
    i = parseInt(n = Math.abs(+n || 0).toFixed(c)) + "",
    j = (j = i.length) > 3 ? j % 3 : 0;
    return prefix + s + (j ? i.substr(0, j) + t : "") + i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + t) + (c ? d + Math.abs(n - i).toFixed(c).slice(2) : "");
};

function displayPhoneFormatter(phone) {
    if(phone) {
        var onlydigits = phone.replace(/\D/g, '');
        if (phone.length == 0) return "";
        return (onlydigits.length == 10) ? onlydigits.replace(/(\d{3})(\d{3})(\d{4})/, '$1-$2-$3') : onlydigits;
    }
    return "";
   
};

/*!
* jQuery Cookie Plugin v1.4.0
* https://github.com/carhartl/jquery-cookie
*
* Copyright 2013 Klaus Hartl
* Released under the MIT license
*/
(function (factory) {
    factory(jQuery);
} (function ($) {

    var pluses = /\+/g;

    function encode(s) {
        return config.raw ? s : encodeURIComponent(s);
    }

    function decode(s) {
        return config.raw ? s : decodeURIComponent(s);
    }

    function stringifyCookieValue(value) {
        return encode(config.json ? JSON.stringify(value) : String(value));
    }

    function parseCookieValue(s) {
        if (s.indexOf('"') === 0) {
            // This is a quoted cookie as according to RFC2068, unescape...
            s = s.slice(1, -1).replace(/\\"/g, '"').replace(/\\\\/g, '\\');
        }

        try {
            // Replace server-side written pluses with spaces.
            // If we can't decode the cookie, ignore it, it's unusable.
            // If we can't parse the cookie, ignore it, it's unusable.
            s = decodeURIComponent(s.replace(pluses, ' '));
            return config.json ? JSON.parse(s) : s;
        } catch (e) { }
    }

    function read(s, converter) {
        var value = config.raw ? s : parseCookieValue(s);
        return $.isFunction(converter) ? converter(value) : value;
    }

    var config = $.cookie = function (key, value, options) {

        // Write

        if (value !== undefined && !$.isFunction(value)) {
            options = $.extend({}, config.defaults, options);

            if (typeof options.expires === 'number') {
                var days = options.expires, t = options.expires = new Date();
                t.setTime(+t + days * 864e+5);
            }

            return (document.cookie = [
				encode(key), '=', stringifyCookieValue(value),
				options.expires ? '; expires=' + options.expires.toUTCString() : '', // use expires attribute, max-age is not supported by IE
				options.path ? '; path=' + options.path : '',
				options.domain ? '; domain=' + options.domain : '',
				options.secure ? '; secure' : ''
			].join(''));
        }

        // Read

        var result = key ? undefined : {};

        // To prevent the for loop in the first place assign an empty array
        // in case there are no cookies at all. Also prevents odd result when
        // calling $.cookie().
        var cookies = document.cookie ? document.cookie.split('; ') : [];

        for (var i = 0, l = cookies.length; i < l; i++) {
            var parts = cookies[i].split('=');
            var name = decode(parts.shift());
            var cookie = parts.join('=');

            if (key && key === name) {
                // If second argument (value) is a function it's a converter...
                result = read(cookie, value);
                break;
            }

            // Prevent storing a cookie that we couldn't decode.
            if (!key && (cookie = read(cookie)) !== undefined) {
                result[name] = cookie;
            }
        }

        return result;
    };

    config.defaults = {};

    $.removeCookie = function (key, options) {
        if ($.cookie(key) === undefined) {
            return false;
        }

        // Must not alter options, thus extending a fresh object...
        $.cookie(key, '', $.extend({}, options, { expires: -1 }));
        return !$.cookie(key);
    };

}));

$.extend(jQuery.fn.dataTableExt.oSort, {
    "currency-pre": function (a) {
        if (a == "Price Upon Request") return parseFloat(Number.MAX_VALUE);
        a = (a === "-") ? 0 : a.replace(/[^\d\-\.]/g, "");
        return parseFloat(a);
    },

    "currency-asc": function (a, b) {
        return a - b;
    },

    "currency-desc": function (a, b) {
        return b - a;
    }
});

$.fn.dataTableExt.oApi.fnReloadAjax = function (oSettings, sNewSource, fnCallback, bStandingRedraw) {
    // DataTables 1.10 compatibility - if 1.10 then versionCheck exists.
    // 1.10s API has ajax reloading built in, so we use those abilities
    // directly.
    if ($.fn.dataTable.versionCheck) {
        var api = new $.fn.dataTable.Api(oSettings);

        if (sNewSource) {
            api.ajax.url(sNewSource).load(fnCallback, !bStandingRedraw);
        }
        else {
            api.ajax.reload(fnCallback, !bStandingRedraw);
        }
        return;
    }

    if (sNewSource !== undefined && sNewSource !== null) {
        oSettings.sAjaxSource = sNewSource;
    }

    // Server-side processing should just call fnDraw
    if (oSettings.oFeatures.bServerSide) {
        this.fnDraw();
        return;
    }

    this.oApi._fnProcessingDisplay(oSettings, true);
    var that = this;
    var iStart = oSettings._iDisplayStart;
    var aData = [];

    this.oApi._fnServerParams(oSettings, aData);

    oSettings.fnServerData.call(oSettings.oInstance, oSettings.sAjaxSource, aData, function (json) {
        /* Clear the old information from the table */
        that.oApi._fnClearTable(oSettings);

        /* Got the data - add it to the table */
        var aData = (oSettings.sAjaxDataProp !== "") ?
        that.oApi._fnGetObjectDataFn(oSettings.sAjaxDataProp)(json) : json;

        for (var i = 0; i < aData.length; i++) {
            that.oApi._fnAddData(oSettings, aData[i]);
        }

        oSettings.aiDisplay = oSettings.aiDisplayMaster.slice();

        that.fnDraw();

        if (bStandingRedraw === true) {
            oSettings._iDisplayStart = iStart;
            that.oApi._fnCalculateEnd(oSettings);
            that.fnDraw(false);
        }

        that.oApi._fnProcessingDisplay(oSettings, false);

        /* Callback user function - for event handlers etc */
        if (typeof fnCallback == 'function' && fnCallback !== null) {
            fnCallback(oSettings);
        }
    }, oSettings);
};

/**
* Copyright (c) 2010 Conrad Irwin <conrad@rapportive.com> MIT license.
* Based loosely on original: Copyright (c) 2008 mkmanning MIT license.
* https://github.com/rapportive-oss/jquery-parsequery/blob/master/jquery.parsequery.js
* Parses CGI query strings into javascript objects.
*
**/
(function ($) {
    $.parseQuery = function (options) {

        var config = { query: window.location.search || "" },
            params = {};

        if (typeof options === 'string') {
            options = { query: options };
        }
        $.extend(config, $.parseQuery, options);
        config.query = config.query.replace(/^\?/, '');

        if (config.query.length > 0) {
            $.each(config.query.split(config.separator), function (i, param) {
                var pair = param.split('='),
                    key = config.decode(pair.shift(), null).toString(),
                    value = config.decode(pair.length ? pair.join('=') : null, key);

                if (config.array_keys.test ? config.array_keys.test(key) : config.array_keys(key)) {
                    params[key] = params[key] || [];
                    params[key].push(value);
                } else {
                    params[key] = value;
                }
            });
        }
        return params;
    };
    $.parseQuery.decode = $.parseQuery.default_decode = function (string) {
        return decodeURIComponent((string || "").replace(/\+/g, ' '));
    };
    $.parseQuery.array_keys = function () {
        return false;
    };
    $.parseQuery.separator = "&";
} (jQuery));



/**
* @preserve FastClick: polyfill to remove click delays on browsers with touch UIs.
*
* @version 0.6.11
* @codingstandard ftlabs-jsv2
* @copyright The Financial Times Limited [All Rights Reserved]
* @license MIT License (see LICENSE.txt)
*/

/*jslint browser:true, node:true*/
/*global define, Event, Node*/


/**
* Instantiate fast-clicking listeners on the specificed layer.
*
* @constructor
* @param {Element} layer The layer to listen on
*/
function FastClick(layer) {
    'use strict';
    var oldOnClick, self = this;


    /**
    * Whether a click is currently being tracked.
    *
    * @type boolean
    */
    this.trackingClick = false;


    /**
    * Timestamp for when when click tracking started.
    *
    * @type number
    */
    this.trackingClickStart = 0;


    /**
    * The element being tracked for a click.
    *
    * @type EventTarget
    */
    this.targetElement = null;


    /**
    * X-coordinate of touch start event.
    *
    * @type number
    */
    this.touchStartX = 0;


    /**
    * Y-coordinate of touch start event.
    *
    * @type number
    */
    this.touchStartY = 0;


    /**
    * ID of the last touch, retrieved from Touch.identifier.
    *
    * @type number
    */
    this.lastTouchIdentifier = 0;


    /**
    * Touchmove boundary, beyond which a click will be cancelled.
    *
    * @type number
    */
    this.touchBoundary = 10;


    /**
    * The FastClick layer.
    *
    * @type Element
    */
    this.layer = layer;

    if (!layer || !layer.nodeType) {
        throw new TypeError('Layer must be a document node');
    }

    /** @type function() */
    this.onClick = function () { return FastClick.prototype.onClick.apply(self, arguments); };

    /** @type function() */
    this.onMouse = function () { return FastClick.prototype.onMouse.apply(self, arguments); };

    /** @type function() */
    this.onTouchStart = function () { return FastClick.prototype.onTouchStart.apply(self, arguments); };

    /** @type function() */
    this.onTouchMove = function () { return FastClick.prototype.onTouchMove.apply(self, arguments); };

    /** @type function() */
    this.onTouchEnd = function () { return FastClick.prototype.onTouchEnd.apply(self, arguments); };

    /** @type function() */
    this.onTouchCancel = function () { return FastClick.prototype.onTouchCancel.apply(self, arguments); };

    if (FastClick.notNeeded(layer)) {
        return;
    }

    // Set up event handlers as required
    if (this.deviceIsAndroid) {
        layer.addEventListener('mouseover', this.onMouse, true);
        layer.addEventListener('mousedown', this.onMouse, true);
        layer.addEventListener('mouseup', this.onMouse, true);
    }

    layer.addEventListener('click', this.onClick, true);
    layer.addEventListener('touchstart', this.onTouchStart, false);
    layer.addEventListener('touchmove', this.onTouchMove, false);
    layer.addEventListener('touchend', this.onTouchEnd, false);
    layer.addEventListener('touchcancel', this.onTouchCancel, false);

    // Hack is required for browsers that don't support Event#stopImmediatePropagation (e.g. Android 2)
    // which is how FastClick normally stops click events bubbling to callbacks registered on the FastClick
    // layer when they are cancelled.
    if (!Event.prototype.stopImmediatePropagation) {
        layer.removeEventListener = function (type, callback, capture) {
            var rmv = Node.prototype.removeEventListener;
            if (type === 'click') {
                rmv.call(layer, type, callback.hijacked || callback, capture);
            } else {
                rmv.call(layer, type, callback, capture);
            }
        };

        layer.addEventListener = function (type, callback, capture) {
            var adv = Node.prototype.addEventListener;
            if (type === 'click') {
                adv.call(layer, type, callback.hijacked || (callback.hijacked = function (event) {
                    if (!event.propagationStopped) {
                        callback(event);
                    }
                }), capture);
            } else {
                adv.call(layer, type, callback, capture);
            }
        };
    }

    // If a handler is already declared in the element's onclick attribute, it will be fired before
    // FastClick's onClick handler. Fix this by pulling out the user-defined handler function and
    // adding it as listener.
    if (typeof layer.onclick === 'function') {

        // Android browser on at least 3.2 requires a new reference to the function in layer.onclick
        // - the old one won't work if passed to addEventListener directly.
        oldOnClick = layer.onclick;
        layer.addEventListener('click', function (event) {
            oldOnClick(event);
        }, false);
        layer.onclick = null;
    }
}


/**
* Android requires exceptions.
*
* @type boolean
*/
FastClick.prototype.deviceIsAndroid = navigator.userAgent.indexOf('Android') > 0;


/**
* iOS requires exceptions.
*
* @type boolean
*/
FastClick.prototype.deviceIsIOS = /iP(ad|hone|od)/.test(navigator.userAgent);


/**
* iOS 4 requires an exception for select elements.
*
* @type boolean
*/
FastClick.prototype.deviceIsIOS4 = FastClick.prototype.deviceIsIOS && (/OS 4_\d(_\d)?/).test(navigator.userAgent);


/**
* iOS 6.0(+?) requires the target element to be manually derived
*
* @type boolean
*/
FastClick.prototype.deviceIsIOSWithBadTarget = FastClick.prototype.deviceIsIOS && (/OS ([6-9]|\d{2})_\d/).test(navigator.userAgent);


/**
* Determine whether a given element requires a native click.
*
* @param {EventTarget|Element} target Target DOM element
* @returns {boolean} Returns true if the element needs a native click
*/
FastClick.prototype.needsClick = function (target) {
    'use strict';
    switch (target.nodeName.toLowerCase()) {

        // Don't send a synthetic click to disabled inputs (issue #62) 
        case 'button':
        case 'select':
        case 'textarea':
            if (target.disabled) {
                return true;
            }

            break;
        case 'input':

            // File inputs need real clicks on iOS 6 due to a browser bug (issue #68)
            if ((this.deviceIsIOS && target.type === 'file') || target.disabled) {
                return true;
            }

            break;
        case 'label':
        case 'video':
            return true;
    }

    return (/\bneedsclick\b/).test(target.className);
};


/**
* Determine whether a given element requires a call to focus to simulate click into element.
*
* @param {EventTarget|Element} target Target DOM element
* @returns {boolean} Returns true if the element requires a call to focus to simulate native click.
*/
FastClick.prototype.needsFocus = function (target) {
    'use strict';
    switch (target.nodeName.toLowerCase()) {
        case 'textarea':
            return true;
        case 'select':
            return !this.deviceIsAndroid;
        case 'input':
            switch (target.type) {
                case 'button':
                case 'checkbox':
                case 'file':
                case 'image':
                case 'radio':
                case 'submit':
                    return false;
            }

            // No point in attempting to focus disabled inputs
            return !target.disabled && !target.readOnly;
        default:
            return (/\bneedsfocus\b/).test(target.className);
    }
};


/**
* Send a click event to the specified element.
*
* @param {EventTarget|Element} targetElement
* @param {Event} event
*/
FastClick.prototype.sendClick = function (targetElement, event) {
    'use strict';
    var clickEvent, touch;

    // On some Android devices activeElement needs to be blurred otherwise the synthetic click will have no effect (#24)
    if (document.activeElement && document.activeElement !== targetElement) {
        document.activeElement.blur();
    }

    touch = event.changedTouches[0];

    // Synthesise a click event, with an extra attribute so it can be tracked
    clickEvent = document.createEvent('MouseEvents');
    clickEvent.initMouseEvent(this.determineEventType(targetElement), true, true, window, 1, touch.screenX, touch.screenY, touch.clientX, touch.clientY, false, false, false, false, 0, null);
    clickEvent.forwardedTouchEvent = true;
    targetElement.dispatchEvent(clickEvent);
};

FastClick.prototype.determineEventType = function (targetElement) {
    'use strict';

    //Issue #159: Android Chrome Select Box does not open with a synthetic click event
    if (this.deviceIsAndroid && targetElement.tagName.toLowerCase() === 'select') {
        return 'mousedown';
    }

    return 'click';
};


/**
* @param {EventTarget|Element} targetElement
*/
FastClick.prototype.focus = function (targetElement) {
    'use strict';
    var length;

    // Issue #160: on iOS 7, some input elements (e.g. date datetime) throw a vague TypeError on setSelectionRange. These elements don't have an integer value for the selectionStart and selectionEnd properties, but unfortunately that can't be used for detection because accessing the properties also throws a TypeError. Just check the type instead. Filed as Apple bug #15122724.
    if (this.deviceIsIOS && targetElement.setSelectionRange && targetElement.type.indexOf('date') !== 0 && targetElement.type !== 'time') {
        length = targetElement.value.length;
        targetElement.setSelectionRange(length, length);
    } else {
        targetElement.focus();
    }
};


/**
* Check whether the given target element is a child of a scrollable layer and if so, set a flag on it.
*
* @param {EventTarget|Element} targetElement
*/
FastClick.prototype.updateScrollParent = function (targetElement) {
    'use strict';
    var scrollParent, parentElement;

    scrollParent = targetElement.fastClickScrollParent;

    // Attempt to discover whether the target element is contained within a scrollable layer. Re-check if the
    // target element was moved to another parent.
    if (!scrollParent || !scrollParent.contains(targetElement)) {
        parentElement = targetElement;
        do {
            if (parentElement.scrollHeight > parentElement.offsetHeight) {
                scrollParent = parentElement;
                targetElement.fastClickScrollParent = parentElement;
                break;
            }

            parentElement = parentElement.parentElement;
        } while (parentElement);
    }

    // Always update the scroll top tracker if possible.
    if (scrollParent) {
        scrollParent.fastClickLastScrollTop = scrollParent.scrollTop;
    }
};


/**
* @param {EventTarget} targetElement
* @returns {Element|EventTarget}
*/
FastClick.prototype.getTargetElementFromEventTarget = function (eventTarget) {
    'use strict';

    // On some older browsers (notably Safari on iOS 4.1 - see issue #56) the event target may be a text node.
    if (eventTarget.nodeType === Node.TEXT_NODE) {
        return eventTarget.parentNode;
    }

    return eventTarget;
};


/**
* On touch start, record the position and scroll offset.
*
* @param {Event} event
* @returns {boolean}
*/
FastClick.prototype.onTouchStart = function (event) {
    'use strict';
    var targetElement, touch, selection;

    // Ignore multiple touches, otherwise pinch-to-zoom is prevented if both fingers are on the FastClick element (issue #111).
    if (event.targetTouches.length > 1) {
        return true;
    }

    targetElement = this.getTargetElementFromEventTarget(event.target);
    touch = event.targetTouches[0];

    if (this.deviceIsIOS) {

        // Only trusted events will deselect text on iOS (issue #49)
        selection = window.getSelection();
        if (selection.rangeCount && !selection.isCollapsed) {
            return true;
        }

        if (!this.deviceIsIOS4) {

            // Weird things happen on iOS when an alert or confirm dialog is opened from a click event callback (issue #23):
            // when the user next taps anywhere else on the page, new touchstart and touchend events are dispatched
            // with the same identifier as the touch event that previously triggered the click that triggered the alert.
            // Sadly, there is an issue on iOS 4 that causes some normal touch events to have the same identifier as an
            // immediately preceeding touch event (issue #52), so this fix is unavailable on that platform.
            if (touch.identifier === this.lastTouchIdentifier) {
                event.preventDefault();
                return false;
            }

            this.lastTouchIdentifier = touch.identifier;

            // If the target element is a child of a scrollable layer (using -webkit-overflow-scrolling: touch) and:
            // 1) the user does a fling scroll on the scrollable layer
            // 2) the user stops the fling scroll with another tap
            // then the event.target of the last 'touchend' event will be the element that was under the user's finger
            // when the fling scroll was started, causing FastClick to send a click event to that layer - unless a check
            // is made to ensure that a parent layer was not scrolled before sending a synthetic click (issue #42).
            this.updateScrollParent(targetElement);
        }
    }

    this.trackingClick = true;
    this.trackingClickStart = event.timeStamp;
    this.targetElement = targetElement;

    this.touchStartX = touch.pageX;
    this.touchStartY = touch.pageY;

    // Prevent phantom clicks on fast double-tap (issue #36)
    if ((event.timeStamp - this.lastClickTime) < 200) {
        event.preventDefault();
    }

    return true;
};


/**
* Based on a touchmove event object, check whether the touch has moved past a boundary since it started.
*
* @param {Event} event
* @returns {boolean}
*/
FastClick.prototype.touchHasMoved = function (event) {
    'use strict';
    var touch = event.changedTouches[0], boundary = this.touchBoundary;

    if (Math.abs(touch.pageX - this.touchStartX) > boundary || Math.abs(touch.pageY - this.touchStartY) > boundary) {
        return true;
    }

    return false;
};


/**
* Update the last position.
*
* @param {Event} event
* @returns {boolean}
*/
FastClick.prototype.onTouchMove = function (event) {
    'use strict';
    if (!this.trackingClick) {
        return true;
    }

    // If the touch has moved, cancel the click tracking
    if (this.targetElement !== this.getTargetElementFromEventTarget(event.target) || this.touchHasMoved(event)) {
        this.trackingClick = false;
        this.targetElement = null;
    }

    return true;
};


/**
* Attempt to find the labelled control for the given label element.
*
* @param {EventTarget|HTMLLabelElement} labelElement
* @returns {Element|null}
*/
FastClick.prototype.findControl = function (labelElement) {
    'use strict';

    // Fast path for newer browsers supporting the HTML5 control attribute
    if (labelElement.control !== undefined) {
        return labelElement.control;
    }

    // All browsers under test that support touch events also support the HTML5 htmlFor attribute
    if (labelElement.htmlFor) {
        return document.getElementById(labelElement.htmlFor);
    }

    // If no for attribute exists, attempt to retrieve the first labellable descendant element
    // the list of which is defined here: http://www.w3.org/TR/html5/forms.html#category-label
    return labelElement.querySelector('button, input:not([type=hidden]), keygen, meter, output, progress, select, textarea');
};


/**
* On touch end, determine whether to send a click event at once.
*
* @param {Event} event
* @returns {boolean}
*/
FastClick.prototype.onTouchEnd = function (event) {
    'use strict';
    var forElement, trackingClickStart, targetTagName, scrollParent, touch, targetElement = this.targetElement;

    if (!this.trackingClick) {
        return true;
    }

    // Prevent phantom clicks on fast double-tap (issue #36)
    if ((event.timeStamp - this.lastClickTime) < 200) {
        this.cancelNextClick = true;
        return true;
    }

    // Reset to prevent wrong click cancel on input (issue #156).
    this.cancelNextClick = false;

    this.lastClickTime = event.timeStamp;

    trackingClickStart = this.trackingClickStart;
    this.trackingClick = false;
    this.trackingClickStart = 0;

    // On some iOS devices, the targetElement supplied with the event is invalid if the layer
    // is performing a transition or scroll, and has to be re-detected manually. Note that
    // for this to function correctly, it must be called *after* the event target is checked!
    // See issue #57; also filed as rdar://13048589 .
    if (this.deviceIsIOSWithBadTarget) {
        touch = event.changedTouches[0];

        // In certain cases arguments of elementFromPoint can be negative, so prevent setting targetElement to null
        targetElement = document.elementFromPoint(touch.pageX - window.pageXOffset, touch.pageY - window.pageYOffset) || targetElement;
        targetElement.fastClickScrollParent = this.targetElement.fastClickScrollParent;
    }

    targetTagName = targetElement.tagName.toLowerCase();
    if (targetTagName === 'label') {
        forElement = this.findControl(targetElement);
        if (forElement) {
            this.focus(targetElement);
            if (this.deviceIsAndroid) {
                return false;
            }

            targetElement = forElement;
        }
    } else if (this.needsFocus(targetElement)) {

        // Case 1: If the touch started a while ago (best guess is 100ms based on tests for issue #36) then focus will be triggered anyway. Return early and unset the target element reference so that the subsequent click will be allowed through.
        // Case 2: Without this exception for input elements tapped when the document is contained in an iframe, then any inputted text won't be visible even though the value attribute is updated as the user types (issue #37).
        if ((event.timeStamp - trackingClickStart) > 100 || (this.deviceIsIOS && window.top !== window && targetTagName === 'input')) {
            this.targetElement = null;
            return false;
        }

        this.focus(targetElement);

        // Select elements need the event to go through on iOS 4, otherwise the selector menu won't open.
        if (!this.deviceIsIOS4 || targetTagName !== 'select') {
            this.targetElement = null;
            event.preventDefault();
        }

        return false;
    }

    if (this.deviceIsIOS && !this.deviceIsIOS4) {

        // Don't send a synthetic click event if the target element is contained within a parent layer that was scrolled
        // and this tap is being used to stop the scrolling (usually initiated by a fling - issue #42).
        scrollParent = targetElement.fastClickScrollParent;
        if (scrollParent && scrollParent.fastClickLastScrollTop !== scrollParent.scrollTop) {
            return true;
        }
    }

    // Prevent the actual click from going though - unless the target node is marked as requiring
    // real clicks or if it is in the whitelist in which case only non-programmatic clicks are permitted.
    if (!this.needsClick(targetElement)) {
        event.preventDefault();
        this.sendClick(targetElement, event);
    }

    return false;
};


/**
* On touch cancel, stop tracking the click.
*
* @returns {void}
*/
FastClick.prototype.onTouchCancel = function () {
    'use strict';
    this.trackingClick = false;
    this.targetElement = null;
};


/**
* Determine mouse events which should be permitted.
*
* @param {Event} event
* @returns {boolean}
*/
FastClick.prototype.onMouse = function (event) {
    'use strict';

    // If a target element was never set (because a touch event was never fired) allow the event
    if (!this.targetElement) {
        return true;
    }

    if (event.forwardedTouchEvent) {
        return true;
    }

    // Programmatically generated events targeting a specific element should be permitted
    if (!event.cancelable) {
        return true;
    }

    // Derive and check the target element to see whether the mouse event needs to be permitted;
    // unless explicitly enabled, prevent non-touch click events from triggering actions,
    // to prevent ghost/doubleclicks.
    if (!this.needsClick(this.targetElement) || this.cancelNextClick) {

        // Prevent any user-added listeners declared on FastClick element from being fired.
        if (event.stopImmediatePropagation) {
            event.stopImmediatePropagation();
        } else {

            // Part of the hack for browsers that don't support Event#stopImmediatePropagation (e.g. Android 2)
            event.propagationStopped = true;
        }

        // Cancel the event
        
        event.stopPropagation();
        event.preventDefault();

        return false;
    }

    // If the mouse event is permitted, return true for the action to go through.
    return true;
};


/**
* On actual clicks, determine whether this is a touch-generated click, a click action occurring
* naturally after a delay after a touch (which needs to be cancelled to avoid duplication), or
* an actual click which should be permitted.
*
* @param {Event} event
* @returns {boolean}
*/
FastClick.prototype.onClick = function (event) {
    'use strict';
    var permitted;

    // It's possible for another FastClick-like library delivered with third-party code to fire a click event before FastClick does (issue #44). In that case, set the click-tracking flag back to false and return early. This will cause onTouchEnd to return early.
    if (this.trackingClick) {
        this.targetElement = null;
        this.trackingClick = false;
        return true;
    }

    // Very odd behaviour on iOS (issue #18): if a submit element is present inside a form and the user hits enter in the iOS simulator or clicks the Go button on the pop-up OS keyboard the a kind of 'fake' click event will be triggered with the submit-type input element as the target.
    if (event.target.type === 'submit' && event.detail === 0) {
        return true;
    }

    permitted = this.onMouse(event);

    // Only unset targetElement if the click is not permitted. This will ensure that the check for !targetElement in onMouse fails and the browser's click doesn't go through.
    if (!permitted) {
        this.targetElement = null;
    }

    // If clicks are permitted, return true for the action to go through.
    return permitted;
};


/**
* Remove all FastClick's event listeners.
*
* @returns {void}
*/
FastClick.prototype.destroy = function () {
    'use strict';
    var layer = this.layer;

    if (this.deviceIsAndroid) {
        layer.removeEventListener('mouseover', this.onMouse, true);
        layer.removeEventListener('mousedown', this.onMouse, true);
        layer.removeEventListener('mouseup', this.onMouse, true);
    }

    layer.removeEventListener('click', this.onClick, true);
    layer.removeEventListener('touchstart', this.onTouchStart, false);
    layer.removeEventListener('touchmove', this.onTouchMove, false);
    layer.removeEventListener('touchend', this.onTouchEnd, false);
    layer.removeEventListener('touchcancel', this.onTouchCancel, false);
};


/**
* Check whether FastClick is needed.
*
* @param {Element} layer The layer to listen on
*/
FastClick.notNeeded = function (layer) {
    'use strict';
    var metaViewport;
    var chromeVersion;

    // Devices that don't support touch don't need FastClick
    if (typeof window.ontouchstart === 'undefined') {
        return true;
    }

    // Chrome version - zero for other browsers
    chromeVersion = +(/Chrome\/([0-9]+)/.exec(navigator.userAgent) || [, 0])[1];

    if (chromeVersion) {

        if (FastClick.prototype.deviceIsAndroid) {
            metaViewport = document.querySelector('meta[name=viewport]');

            if (metaViewport) {
                // Chrome on Android with user-scalable="no" doesn't need FastClick (issue #89)
                if (metaViewport.content.indexOf('user-scalable=no') !== -1) {
                    return true;
                }
                // Chrome 32 and above with width=device-width or less don't need FastClick
                if (chromeVersion > 31 && window.innerWidth <= window.screen.width) {
                    return true;
                }
            }

            // Chrome desktop doesn't need FastClick (issue #15)
        } else {
            return true;
        }
    }

    // IE10 with -ms-touch-action: none, which disables double-tap-to-zoom (issue #97)
    if (layer.style.msTouchAction === 'none') {
        return true;
    }

    return false;
};


/**
* Factory method for creating a FastClick object
*
* @param {Element} layer The layer to listen on
*/
FastClick.attach = function (layer) {
    'use strict';
    return new FastClick(layer);
};


if (typeof define !== 'undefined' && define.amd) {

    // AMD. Register as an anonymous module.
    define(function () {
        'use strict';
        return FastClick;
    });
} else if (typeof module !== 'undefined' && module.exports) {
    module.exports = FastClick.attach;
    module.exports.FastClick = FastClick;
} else {
    window.FastClick = FastClick;
}



/* d3.tip.v0.6.3.js */
// d3.tip
// Copyright (c) 2013 Justin Palmer
//
// Tooltips for d3.js SVG visualizations

// Public - contructs a new tooltip
//
// Returns a tip
d3.tip = function () {
    var direction = d3_tip_direction,
      offset = d3_tip_offset,
      html = d3_tip_html,
      node = initNode(),
      svg = null,
      point = null,
      target = null

    function tip(vis) {
        svg = getSVGNode(vis)
        point = svg.createSVGPoint()
        document.body.appendChild(node)
    }

    // Public - show the tooltip on the screen
    //
    // Returns a tip
    tip.show = function () {
        var args = Array.prototype.slice.call(arguments)
        if (args[args.length - 1] instanceof SVGElement) target = args.pop()

        var content = html.apply(this, args),
        poffset = offset.apply(this, args),
        dir = direction.apply(this, args),
        nodel = d3.select(node), i = 0,
        coords

        nodel.html(content)
      .style({ opacity: 1, 'pointer-events': 'all' })

        while (i--) nodel.classed(directions[i], false)
        coords = direction_callbacks.get(dir).apply(this)
        nodel.classed(dir, true).style({
            top: (coords.top + poffset[0]) + 'px',
            left: (coords.left + poffset[1]) + 'px'
        })

        return tip
    }

    // Public - hide the tooltip
    //
    // Returns a tip
    tip.hide = function () {
        nodel = d3.select(node)
        nodel.style({ opacity: 0, 'pointer-events': 'none' })
        return tip
    }

    // Public: Proxy attr calls to the d3 tip container.  Sets or gets attribute value.
    //
    // n - name of the attribute
    // v - value of the attribute
    //
    // Returns tip or attribute value
    tip.attr = function (n, v) {
        if (arguments.length < 2 && typeof n === 'string') {
            return d3.select(node).attr(n)
        } else {
            var args = Array.prototype.slice.call(arguments)
            d3.selection.prototype.attr.apply(d3.select(node), args)
        }

        return tip
    }

    // Public: Proxy style calls to the d3 tip container.  Sets or gets a style value.
    //
    // n - name of the property
    // v - value of the property
    //
    // Returns tip or style property value
    tip.style = function (n, v) {
        if (arguments.length < 2 && typeof n === 'string') {
            return d3.select(node).style(n)
        } else {
            var args = Array.prototype.slice.call(arguments)
            d3.selection.prototype.style.apply(d3.select(node), args)
        }

        return tip
    }

    // Public: Set or get the direction of the tooltip
    //
    // v - One of n(north), s(south), e(east), or w(west), nw(northwest),
    //     sw(southwest), ne(northeast) or se(southeast)
    //
    // Returns tip or direction
    tip.direction = function (v) {
        if (!arguments.length) return direction
        direction = v == null ? v : d3.functor(v)

        return tip
    }

    // Public: Sets or gets the offset of the tip
    //
    // v - Array of [x, y] offset
    //
    // Returns offset or
    tip.offset = function (v) {
        if (!arguments.length) return offset
        offset = v == null ? v : d3.functor(v)

        return tip
    }

    // Public: sets or gets the html value of the tooltip
    //
    // v - String value of the tip
    //
    // Returns html value or tip
    tip.html = function (v) {
        if (!arguments.length) return html
        html = v == null ? v : d3.functor(v)

        return tip
    }

    function d3_tip_direction() { return 'n' }
    function d3_tip_offset() { return [0, 0] }
    function d3_tip_html() { return ' ' }

    var direction_callbacks = d3.map({
        n: direction_n,
        s: direction_s,
        e: direction_e,
        w: direction_w,
        nw: direction_nw,
        ne: direction_ne,
        sw: direction_sw,
        se: direction_se
    }),

  directions = direction_callbacks.keys()

    function direction_n() {
        var bbox = getScreenBBox()
        return {
            top: bbox.n.y - node.offsetHeight,
            left: bbox.n.x - node.offsetWidth / 2
        }
    }

    function direction_s() {
        var bbox = getScreenBBox()
        return {
            top: bbox.s.y,
            left: bbox.s.x - node.offsetWidth / 2
        }
    }

    function direction_e() {
        var bbox = getScreenBBox()
        return {
            top: bbox.e.y - node.offsetHeight / 2,
            left: bbox.e.x
        }
    }

    function direction_w() {
        var bbox = getScreenBBox()
        return {
            top: bbox.w.y - node.offsetHeight / 2,
            left: bbox.w.x - node.offsetWidth
        }
    }

    function direction_nw() {
        var bbox = getScreenBBox()
        return {
            top: bbox.nw.y - node.offsetHeight,
            left: bbox.nw.x - node.offsetWidth
        }
    }

    function direction_ne() {
        var bbox = getScreenBBox()
        return {
            top: bbox.ne.y - node.offsetHeight,
            left: bbox.ne.x
        }
    }

    function direction_sw() {
        var bbox = getScreenBBox()
        return {
            top: bbox.sw.y,
            left: bbox.sw.x - node.offsetWidth
        }
    }

    function direction_se() {
        var bbox = getScreenBBox()
        return {
            top: bbox.se.y,
            left: bbox.e.x
        }
    }

    function initNode() {
        var node = d3.select(document.createElement('div'))
        node.style({
            position: 'absolute',
            opacity: 0,
            pointerEvents: 'none',
            boxSizing: 'border-box'
        })

        return node.node()
    }

    function getSVGNode(el) {
        el = el.node()
        if (el.tagName.toLowerCase() == 'svg')
            return el

        return el.ownerSVGElement
    }

    // Private - gets the screen coordinates of a shape
    //
    // Given a shape on the screen, will return an SVGPoint for the directions
    // n(north), s(south), e(east), w(west), ne(northeast), se(southeast), nw(northwest),
    // sw(southwest).
    //
    //    +-+-+
    //    |   |
    //    +   +
    //    |   |
    //    +-+-+
    //
    // Returns an Object {n, s, e, w, nw, sw, ne, se}
    function getScreenBBox() {
        var targetel = target || d3.event.target,
        bbox = {},
        matrix = targetel.getScreenCTM(),
        tbbox = targetel.getBBox(),
        width = tbbox.width,
        height = tbbox.height,
        x = tbbox.x,
        y = tbbox.y,
        scrollTop = document.documentElement.scrollTop || document.body.scrollTop,
        scrollLeft = document.documentElement.scrollLeft || document.body.scrollLeft


        point.x = x + scrollLeft
        point.y = y + scrollTop
        bbox.nw = point.matrixTransform(matrix)
        point.x += width
        bbox.ne = point.matrixTransform(matrix)
        point.y += height
        bbox.se = point.matrixTransform(matrix)
        point.x -= width
        bbox.sw = point.matrixTransform(matrix)
        point.y -= height / 2
        bbox.w = point.matrixTransform(matrix)
        point.x += width
        bbox.e = point.matrixTransform(matrix)
        point.x -= width / 2
        point.y -= height / 2
        bbox.n = point.matrixTransform(matrix)
        point.y += height
        bbox.s = point.matrixTransform(matrix)

        return bbox
    }

    return tip
};
