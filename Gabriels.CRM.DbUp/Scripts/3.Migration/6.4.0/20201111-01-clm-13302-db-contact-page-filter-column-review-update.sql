INSERT INTO Configuration_ContactManagerColumns(IdWebsite, [Configuration])
SELECT A.IdWebsite,A.[Configuration] FROM (
SELECT 0 IdWebsite,'[
   {
      "specificClient": false,
      "allContacts":[
         {
            "columnHeader":[
               {
                  "data":null,
                  "name":"checkbox",
                  "title":"<input class=\"js-check-all\" type=\"checkbox\" />",
                  "width":"40px",
                  "orderable":false,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"FristName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>First Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"LastName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>Last Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"ContactInfo",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-info''>Contact Info</div>",
                  "width":"300px",
                  "orderable":false,
                  "className":"tablet-p tablet-l desktop col-contact-info"
               },
               {
                  "className":"center tablet-l desktop",
                  "data":"ContactStatusName",
                  "name":"ContactStatusName",
                  "title":"<div class=''js-help-target'' data-tooltip=''status''>Status</div>",
                  "width":"78px",
                  "orderable":true
               },
               {
                  "data":"LastActive",
                  "name":"LastActive",
                  "title":"<div class=''js-help-target'' data-tooltip=''last-active''>Last Active</div>",
                  "width":"103px",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"ContactTypes",
                  "name":"ContactTypes",
                  "title":"<div class=''js-help-target'' data-tooltip=''user-types''>Contact Type</div>",
                  "width":"250px",
                  "orderable":true,
                  "className":"tablet-l desktop"
               },
               {
                  "data":"AgentName",
                  "name":"AgentName",
                  "width":"150px",
                  "title":"<div class=''js-help-target'' data-tooltip=''agent-name''>Agent Name</div>",
                  "orderable":true,
                  "className":"desktop"
               },
                {
                "data": "LeadTypeName",
                "name": "LeadTypeName",
                "title": "<div class=''js-help-target'' data-tooltip=''lead-type''>Lead Source</div>",
                "width": "110px",
                "orderable": false,
                "className": "desktop"
              },
               {
                "data": "DateCreated",
                "name": "DateCreated",
                "title": "<div class=''js-help-target'' data-tooltip=''all-contacts-date-created''>Date Created</div>",
                "width": "150px",
                "orderable": true,
                "className": "desktop"
              },
               {
                  "data":null,
                  "name":"actions",
                  "title":"<div>Action</div>",
                  "width":"200px",
                  "className":"center all",
                  "orderable":false
               },
               {
                  "data":null,
                  "defaultContent":"",
                  "name":"Details",
                  "className":"mobile control",
                  "title":"<div>Details</div>",
                  "width":"40px",
                  "mData":null,
                  "sName":"Details",
                  "sTitle":"<div>Details</div>",
                  "orderable":false
               }
            ],
            "filterOption":[
               {
                  "contactType":true,
                  "search":true,
                  "agents":true,
                  "selectTag":true,
                  "selectConsultant":false,
                  "selectLeadSource":true,
                  "resource":false,
                  "status":true,
                  "selectLeadFlag": false
               }
            ]
         }
      ],
      "otherContacts":[
        {
            "columnHeader":[
               {
                  "data":null,
                  "name":"checkbox",
                  "title":"<input class=\"js-check-all\" type=\"checkbox\" />",
                  "width":"40px",
                  "orderable":false,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"FristName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>First Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"LastName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>Last Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"ContactInfo",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-info''>Contact Info</div>",
                  "width":"300px",
                  "orderable":false,
                  "className":"tablet-p tablet-l desktop col-contact-info"
               },
               {
                  "className":"center tablet-l desktop",
                  "data":"ContactStatusName",
                  "name":"ContactStatusName",
                  "title":"<div class=''js-help-target'' data-tooltip=''status''>Status</div>",
                  "width":"78px",
                  "orderable":true
               },
               {
                  "data":"LastActive",
                  "name":"LastActive",
                  "title":"<div class=''js-help-target'' data-tooltip=''last-active''>Last Active</div>",
                  "width":"103px",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"ContactTypes",
                  "name":"ContactTypes",
                  "title":"<div class=''js-help-target'' data-tooltip=''user-types''>Contact Type</div>",
                  "width":"250px",
                  "orderable":true,
                  "className":"tablet-l desktop"
               },
               {
                  "data":"AgentName",
                  "name":"AgentName",
                  "width":"150px",
                  "title":"<div class=''js-help-target'' data-tooltip=''agent-name''>Agent Name</div>",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                "data": "LeadTypeName",
                "name": "LeadTypeName",
                "title": "<div class=''js-help-target'' data-tooltip=''lead-type''>Lead Source</div>",
                "width": "110px",
                "orderable": false,
                "className": "desktop"
              },
               {
                  "data":null,
                  "name":"actions",
                  "title":"<div>Action</div>",
                  "width":"200px",
                  "className":"center all",
                  "orderable":false
               },
               {
                  "data":null,
                  "defaultContent":"",
                  "name":"Details",
                  "className":"mobile control",
                  "title":"<div>Details</div>",
                  "width":"40px",
                  "mData":null,
                  "sName":"Details",
                  "sTitle":"<div>Details</div>",
                  "orderable":false
               }
            ],
            "filterOption":[
                {
                  "contactType":false,
                  "search":true,
                  "agents":true,
                  "selectTag":true,
                  "selectConsultant":false,
                  "resource":false,
                  "selectLeadSource":true,
                  "selectLeadFlag": true,
                  "status":true
               }
            ]
         }
      ]
   }
]' [Configuration]
UNION ALL
SELECT 434,'[
   {
      "specificClient": true,
      "allContacts":[
         {
            "columnHeader":[
               {
                  "data":null,
                  "name":"checkbox",
                  "title":"<input class=\"js-check-all\" type=\"checkbox\" />",
                  "width":"40px",
                  "orderable":false,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"FristName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>First Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"LastName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>Last Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"ParentContact",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-info''>Parent Contact</div>",
                  "width":"200px",
                  "orderable":false,
                  "className":"tablet-p tablet-l desktop"
               },
               {
                  "data":null,
                  "name":"ContactInfo",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-info''>Contact Info</div>",
                  "width":"300px",
                  "orderable":false,
                  "className":"tablet-p tablet-l desktop col-contact-info"
               },
               {
                  "className":"center tablet-l desktop",
                  "data":"ContactStatusName",
                  "name":"ContactStatusName",
                  "title":"<div class=''js-help-target'' data-tooltip=''status''>Status</div>",
                  "width":"78px",
                  "orderable":true
               },
               {
                  "data":"LastActive",
                  "name":"LastActive",
                  "title":"<div class=''js-help-target'' data-tooltip=''last-active''>Last Active</div>",
                  "width":"103px",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"ContactTypes",
                  "name":"ContactTypes",
                  "title":"<div class=''js-help-target'' data-tooltip=''user-types''>Contact Type</div>",
                  "width":"250px",
                  "orderable":true,
                  "className":"tablet-l desktop"
               },
               {
                  "data":"AgentName",
                  "name":"AgentName",
                  "width":"150px",
                  "title":"<div class=''js-help-target'' data-tooltip=''agent-name''>Agent Name</div>",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"Consultant",
                  "name":"Consultant",
                  "width":"150px",
                  "title":"<div>Consultant</div>",
                  "orderable":false,
                  "className":"desktop"
               },
               {
                "data": "DateCreated",
                "name": "DateCreated",
                "title": "<div class=''js-help-target'' data-tooltip=''all-contacts-date-created''>Date Created</div>",
                "width": "150px",
                "orderable": true,
                "className": "desktop"
              },
               {
                  "data":null,
                  "name":"actions",
                  "title":"<div>Action</div>",
                  "width":"200px",
                  "className":"center all",
                  "orderable":false
               },
               {
                  "data":null,
                  "defaultContent":"",
                  "name":"Details",
                  "className":"mobile control",
                  "title":"<div>Details</div>",
                  "width":"40px",
                  "mData":null,
                  "sName":"Details",
                  "sTitle":"<div>Details</div>",
                  "orderable":false
               }
            ],
            "filterOption":[
               {
                  "contactType":true,
                  "search":true,
                  "agents":true,
                  "selectTag":true,
                  "selectConsultant":true,
                  "selectLeadSource":false,
                  "resource":false,
                  "status":false,
                  "selectLeadFlag": false
               }
            ]
         }
      ]
   }
]'
UNION ALL
SELECT 526, '[
   {
      "specificClient": true,
      "allContacts":[
         {
            "columnHeader":[
               {
                  "data":null,
                  "name":"checkbox",
                  "title":"<input class=\"js-check-all\" type=\"checkbox\" />",
                  "width":"40px",
                  "orderable":false,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"FristName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>First Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"LastName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>Last Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"ContactInfo",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-info''>Contact Info</div>",
                  "width":"300px",
                  "orderable":false,
                  "className":"tablet-p tablet-l desktop col-contact-info"
               },
               {
                  "className":"center tablet-l desktop",
                  "data":"ContactStatusName",
                  "name":"ContactStatusName",
                  "title":"<div class=''js-help-target'' data-tooltip=''status''>Status</div>",
                  "width":"78px",
                  "orderable":true
               },
               {
                  "data":"LastActive",
                  "name":"LastActive",
                  "title":"<div class=''js-help-target'' data-tooltip=''last-active''>Last Active</div>",
                  "width":"103px",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"ContactTypes",
                  "name":"ContactTypes",
                  "title":"<div class=''js-help-target'' data-tooltip=''user-types''>Contact Type</div>",
                  "width":"250px",
                  "orderable":true,
                  "className":"tablet-l desktop"
               },
               {
                  "data":"AgentName",
                  "name":"AgentName",
                  "width":"150px",
                  "title":"<div class=''js-help-target'' data-tooltip=''agent-name''>Agent Name</div>",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"Consultant",
                  "name":"Consultant",
                  "width":"150px",
                  "title":"<div>Consultant</div>",
                  "orderable":true,
                  "className":"desktop"
               },
                {
                "data": "LeadTypeName",
                "name": "LeadTypeName",
                "title": "<div class=''js-help-target'' data-tooltip=''lead-type''>Lead Source</div>",
                "width": "110px",
                "orderable": false,
                "className": "desktop"
              },
               {
                "data": "DateCreated",
                "name": "DateCreated",
                "title": "<div class=''js-help-target'' data-tooltip=''all-contacts-date-created''>Date Created</div>",
                "width": "150px",
                "orderable": true,
                "className": "desktop"
              },
               {
                  "data":null,
                  "name":"actions",
                  "title":"<div>Action</div>",
                  "width":"200px",
                  "className":"center all",
                  "orderable":false
               },
               {
                  "data":null,
                  "defaultContent":"",
                  "name":"Details",
                  "className":"mobile control",
                  "title":"<div>Details</div>",
                  "width":"40px",
                  "mData":null,
                  "sName":"Details",
                  "sTitle":"<div>Details</div>",
                  "orderable":false
               }
            ],
            "filterOption":[
               {
                  "contactType":true,
                  "search":true,
                  "agents":true,
                  "selectTag":true,
                  "selectConsultant":true,
                  "selectLeadSource":true,
                  "resource":true,
                  "status":true,
                  "selectLeadFlag": false
               }
            ]
         }
      ],
      "otherContacts":[
        {
            "columnHeader":[
               {
                  "data":null,
                  "name":"checkbox",
                  "title":"<input class=\"js-check-all\" type=\"checkbox\" />",
                  "width":"40px",
                  "orderable":false,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"FristName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>First Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"LastName",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-name''>Last Name</div>",
                  "width":"160px",
                  "orderable":true,
                  "className":"all"
               },
               {
                  "data":null,
                  "name":"ContactInfo",
                  "title":"<div class=''js-help-target'' data-tooltip=''contact-info''>Contact Info</div>",
                  "width":"300px",
                  "orderable":false,
                  "className":"tablet-p tablet-l desktop col-contact-info"
               },
               {
                  "className":"center tablet-l desktop",
                  "data":"ContactStatusName",
                  "name":"ContactStatusName",
                  "title":"<div class=''js-help-target'' data-tooltip=''status''>Status</div>",
                  "width":"78px",
                  "orderable":true
               },
               {
                  "data":"LastActive",
                  "name":"LastActive",
                  "title":"<div class=''js-help-target'' data-tooltip=''last-active''>Last Active</div>",
                  "width":"103px",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"ContactTypes",
                  "name":"ContactTypes",
                  "title":"<div class=''js-help-target'' data-tooltip=''user-types''>Contact Type</div>",
                  "width":"250px",
                  "orderable":true,
                  "className":"tablet-l desktop"
               },
               {
                  "data":"AgentName",
                  "name":"AgentName",
                  "width":"150px",
                  "title":"<div class=''js-help-target'' data-tooltip=''agent-name''>Agent Name</div>",
                  "orderable":true,
                  "className":"desktop"
               },
               {
                  "data":"Consultant",
                  "name":"Consultant",
                  "width":"150px",
                  "title":"<div>Consultant</div>",
                  "orderable":false,
                  "className":"desktop"
               },
               {
                "data": "LeadTypeName",
                "name": "LeadTypeName",
                "title": "<div class=''js-help-target'' data-tooltip=''lead-type''>Lead Source</div>",
                "width": "110px",
                "orderable": false,
                "className": "desktop"
              },
               {
                  "data":null,
                  "name":"actions",
                  "title":"<div>Action</div>",
                  "width":"200px",
                  "className":"center all",
                  "orderable":false
               },
               {
                  "data":null,
                  "defaultContent":"",
                  "name":"Details",
                  "className":"mobile control",
                  "title":"<div>Details</div>",
                  "width":"40px",
                  "mData":null,
                  "sName":"Details",
                  "sTitle":"<div>Details</div>",
                  "orderable":false
               }
            ],
            "filterOption":[
                {
                  "contactType":false,
                  "search":true,
                  "agents":true,
                  "selectTag":true,
                  "selectConsultant":true,
                  "resource":true,
                  "selectLeadSource":true,
                  "selectLeadFlag": true,
                  "status":true
               }
            ]
         }
      ]
   }
]'
) A LEFT JOIN Configuration_ContactManagerColumns B ON A.IdWebsite = B.IdWebsite
WHERE B.IdWebsite IS NULL
GO
