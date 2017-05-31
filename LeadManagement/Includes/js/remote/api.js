define(['config'], function (config) {
    // service url will change depending on web / mobile

    var host = config.host;
    var isMobile = config.isMobile;
    var accessToken = "";
    var api = {};
    var userDetail = null;
    var leadConfig = null;
    var projectStatus = null;
    var cache = {};
    

    //these methods are used to cache view level variables that will be cleared when user navigates to a different view/page
    api.setViewCache = function (key, value) {
        cache[key] = value;
    };
    api.resetViewCache = function () {
        cache = {};
        console.log(cache);

    };
    api.getViewCache = function (key) {
        return cache[key];
    };

    api.getChartServiceUrl = function (id, appuser, action) {
        return "https://deckerbullock-charting.crm.gabriels.net/" + id + "?IdAppUser=" + appuser + "&action=" + action;
        //return "http://localhost:8080/" + id + "?IdAppUser=" + appuser + "&action=" + action + "&env=dev";
    }
    api.getProjectUsers = function (callback) {        
       
        if (api.getViewCache("appUsers") ) {
            callback(api.getViewCache("appUsers"));
        }
        else {
            apiRequest("/ajax/projects.aspx", "ViewAllUsers", {}, function (result) {
                if (result.Status) {
                    api.setViewCache("appUsers", result.Data.users);
                    callback(result.Data.users);
                }

            });
        }
    }
    //---------------------------FORMS/Projects----------------------------------------
    api.getFormConfigData = function (formData, callback) {
        //var params = $.extend({}, formData);
        //apiRequest("/ajax/formmanager.aspx", "Detail", params, callback);
        callback({
            ConfigData: [{
                "index": 1,
                "template": "tpl_input",
                "required": true,
                "name": "",
                "description": "",
                "label": "Ad Dimensions (Please do not just write full or half page)"                
            },
            {
                "index": 2,
                "template": "tpl_input",
                "required": true,
                "description": "HINT: Digital ads (i.e. Facebook ad, banner, logo profile) do not need bleeds. Print media usually require bleeds. If you're unsure about the ad bleeds, please contact the publication before submitting the request.",
                "label": "Bleeds?",
                "label_class": "",
                "control": [{
                    "type": "radio",
                    "id": "",
                    "name": "bleeds",
                    "class": "",
                    "value": "Y",
                    "label": "Yes",
                    "label_class": "",
                    "placeholder": ""
                },
                {
                    "type": "radio",
                    "id": "",
                    "name": "bleeds",
                    "class": "",
                    "value": "N",
                    "label": "No",
                    "label_class": "",
                    "placeholder": ""
                }],
                divider: false

            },
            {
                "index": 3,
                "template": "tpl_input",
                "required": false,
                "description": "",
                "label": "If you answer Yes to bleeds, please indicate the size.",
                "label_class": "",
                "control": [{
                    "type": "text",
                    "id": "bleeds_size",
                    "name": "bleeds_size",
                    "value": "",
                    "class": "",
                    "label": "",
                    "label_class": "",
                    "placeholder": "Ex: 0.125 inch"
                }],
                divider: false

            },
            {
                "index": 4,
                "template": "tpl_input",
                "required": true,
                "description": "",
                "label": "Layout",
                "label_class": "",
                "control": [{
                    "type": "radio",
                    "id": "",
                    "name": "layout",
                    "class": "",
                    "value": "vertical",//ask for numeric value?
                    "label": "Vertical",
                    "label_class": "",
                    "placeholder": ""
                },
                {
                    "type": "radio",
                    "id": "",
                    "name": "layout",
                    "class": "",
                    "value": "horizontal",
                    "label": "Horizontal",
                    "label_class": "",
                    "placeholder": ""
                }],
                divider: false

            },
             {
                 "index": 5,
                 "template": "tpl_input",
                 "required": true,
                 "description": "",
                 "label": "Color or Black &npbs; White?",
                 "label_class": "",
                 "control": [{
                     "type": "radio",
                     "id": "",
                     "name": "color",
                     "class": "",
                     "value": "color",//ask for numeric value?
                     "label": "Color",
                     "label_class": "",
                     "placeholder": ""
                 },
                 {
                     "type": "radio",
                     "id": "",
                     "name": "color",
                     "class": "",
                     "value": "color",
                     "label": "Black &nbsp; White",
                     "label_class": "",
                     "placeholder": ""
                 }],
                 divider: true
             },
               {
                   "index": 6,
                   "template": "tpl_input",
                   "required": true,
                   "description": "",
                   "label": "Publication Name/Media Outlet ",
                   "label_class": "",
                   "control": [{
                       "type": "text",
                       "id": "",
                       "name": "publicationname",
                       "value": "",
                       "class": "",
                       "label": "",
                       "label_class": "",
                       "placeholder": ""
                   }],
                   divider: false

               },
               {
                   "index": 7,
                   "template": "tpl_input",
                   "required": true,
                   "description": "",
                   "label": "Agent Name",
                   "label_class": "",
                   "control": [{
                       "type": "text",
                       "id": "",
                       "name": "agentname",
                       "value": "",
                       "class": "",
                       "label": "",
                       "label_class": "",
                       "placeholder": ""
                   }],
                   divider: false

               },
               {
                   "index": 8,
                   "template": "tpl_input",
                   "required": true,
                   "description": "",
                   "label": "Email",
                   "label_class": "",
                   "control": [{
                       "type": "text",
                       "id": "",
                       "name": "email",
                       "value": "",
                       "class": "",
                       "label": "",
                       "label_class": "",
                       "placeholder": ""
                   }],
                   divider: false

               },
              {
                  "index": 9,
                  "template": "tpl_fieldset",
                  "required": true,
                  "description": "",
                  "id": "phone",
                  "label": "Phone",
                  "label_class": "",
                  "control": [{
                      "type": "text",
                      "id": "areacode",
                      "name": "areacode",
                      "class": "",
                      "value": "",//ask for numeric value?
                      "label": "###",
                      "label_class": "",
                      "placeholder": "###",
                      "maxlength": 3
                  },
                  {
                      "type": "text",
                      "id": "prefix",
                      "name": "prefix",
                      "class": "",
                      "value": "",//ask for numeric value?
                      "label": "###",
                      "label_class": "",
                      "placeholder": "###",
                      "maxlength": 3
                  },
                  {
                      "type": "text",
                      "id": "line",
                      "name": "line",
                      "class": "",
                      "value": "",//ask for numeric value?
                      "label": "###",
                      "label_class": "",
                      "placeholder": "###",
                      "maxlength": 4
                  }],
                  divider: false
              },
              {
                  "index": 10,
                  "template": "tpl_input",
                  "required": true,
                  "description": "",
                  "label": "Include a headshot?",
                  "label_class": "",
                  "control": [{
                      "type": "radio",
                      "id": "",
                      "name": "headshot",
                      "class": "",
                      "value": "Y",//ask for numeric value?
                      "label": "Yes",
                      "label_class": "",
                      "placeholder": ""
                  },
                  {
                      "type": "radio",
                      "id": "",
                      "name": "headshot",
                      "class": "",
                      "value": "N",
                      "label": "No",
                      "label_class": "",
                      "placeholder": ""
                  }],
                  divider: true
              },
              {
                  "index": 11,
                  "template": "tpl_input",
                  "required": false,
                  "description": "",
                  "label": "2nd Agent Name",
                  "label_class": "",
                  "control": [{
                      "type": "text",
                      "id": "",
                      "name": "2ndagentname",
                      "value": "",
                      "class": "",
                      "label": "",
                      "label_class": "",
                      "placeholder": ""
                  }],
                  divider: false

              },
               {
                   "index": 12,
                   "template": "tpl_input",
                   "required": false,
                   "description": "",
                   "label": "Email",
                   "label_class": "",
                   "control": [{
                       "type": "text",
                       "id": "",
                       "name": "2ndagentemail",
                       "value": "",
                       "class": "",
                       "label": "",
                       "label_class": "",
                       "placeholder": ""
                   }],
                   divider: false

               },
              {
                  "index": 13,
                  "template": "tpl_fieldset",
                  "id": "2ndphone",
                  "required": false,
                  "description": "",
                  "label": "Phone",
                  "label_class": "",
                  "control": [{
                      "type": "text",
                      "id": "areacode",
                      "name": "areacode",
                      "class": "",
                      "value": "",//ask for numeric value?
                      "label": "###",
                      "label_class": "",
                      "placeholder": "###",
                      "maxlength": 3
                  },
                  {
                      "type": "text",
                      "id": "prefix",
                      "name": "prefix",
                      "class": "",
                      "value": "",//ask for numeric value?
                      "label": "###",
                      "label_class": "",
                      "placeholder": "###",
                      "maxlength": 3
                  },
                  {
                      "type": "text",
                      "id": "line",
                      "name": "line",
                      "class": "",
                      "value": "",//ask for numeric value?
                      "label": "###",
                      "label_class": "",
                      "placeholder": "###",
                      "maxlength": 4
                  }],
                  divider: false
              }, {
                  "index": 14,
                  "template": "tpl_input",
                  "required": false,
                  "description": "",
                  "label": "Include a headshot?",
                  "label_class": "",
                  "control": [{
                      "type": "radio",
                      "id": "",
                      "name": "2ndheadshot",
                      "class": "",
                      "value": "Y",//ask for numeric value?
                      "label": "Yes",
                      "label_class": "",
                      "placeholder": ""
                  },
                  {
                      "type": "radio",
                      "id": "",
                      "name": "2ndheadshot",
                      "class": "",
                      "value": "N",
                      "label": "No",
                      "label_class": "",
                      "placeholder": ""
                  }],
                  divider: true
              },
              {
                  "index": 15,
                  "template": "tpl_input",
                  "required": false,
                  "description": "",
                  "label": "Property Address",
                  "label_class": "",
                  "control": [{
                      "type": "text",
                      "id": "",
                      "name": "address",
                      "value": "",
                      "class": "",
                      "label": "",
                      "label_class": "",
                      "placeholder": ""
                  }],
                  divider: false

              },
               {
                   "index": 16,
                   "template": "tpl_textarea",
                   "required": true,
                   "description": "",
                   "label": "Text you'd like to include in the ad",
                   "label_class": "",
                   "control": [{
                       "id": "",
                       "name": "ad",
                       "value": "",
                       "class": "",
                       "label": "",
                       "label_class": "",
                       "placeholder": ""
                   }],
                   divider: false

               },
               {
                   "index": 17,
                   "template": "tpl_fieldset",
                   "id": "duedate",
                   "required": true,
                   "description": "Please allow up to 3-5 business days for project completion.",
                   "label": "Due Date",
                   "label_class": "",
                   "control": [{
                       "type": "text",
                       "id": "month",
                       "name": "month",
                       "class": "",
                       "value": "",//ask for numeric value?
                       "label": "MM#",
                       "label_class": "",
                       "placeholder": "MM",
                       "maxlength": 2
                   },
                   {
                       "type": "text",
                       "id": "day",
                       "name": "day",
                       "class": "",
                       "value": "",//ask for numeric value?
                       "label": "DD",
                       "label_class": "",
                       "placeholder": "DD",
                       "maxlength": 2
                   },
                   {
                       "type": "text",
                       "id": "year",
                       "name": "year",
                       "class": "",
                       "value": "",//ask for numeric value?
                       "label": "YYYY",
                       "label_class": "",
                       "placeholder": "YYYY",
                       "maxlength": 4
                   }],
                   divider: false
               }, {
                   "index": 18,
                   "template": "tpl_input",
                   "required": true,
                   "description": "If yes, please send all images to MARKETINGCONCIERGE@TTRSIR.COM and include the project NAME in the subject line.",
                   "label": "Photo(s) to include ",
                   "label_class": "",
                   "control": [{
                       "type": "radio",
                       "id": "",
                       "name": "photos",
                       "class": "",
                       "value": "Y",//ask for numeric value?
                       "label": "Yes",
                       "label_class": "",
                       "placeholder": ""
                   },
                   {
                       "type": "radio",
                       "id": "",
                       "name": "photos",
                       "class": "",
                       "value": "N",
                       "label": "No",
                       "label_class": "",
                       "placeholder": ""
                   }],
                   divider: true
               }, {
                   "index": 19,
                   "template": "tpl_input",
                   "required": true,
                   "description": "",
                   "label": "Main point of Contact:",
                   "label_class": "",
                   "control": [{
                       "type": "text",
                       "id": "",
                       "name": "contact",
                       "value": "",
                       "class": "",
                       "label": "",
                       "label_class": "",
                       "placeholder": "For marketing to best reach you for any questions, reviewing proofs, etc."
                   }],
                   divider: false
               }


            ]
        });
     
    }
    //---------------------------END FORMS/Projects------------------------------------
    //---------------------------PROJECTS----------------------------------------------
    api.getProjects = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "ViewAll", params, callback);
    }
    api.getProjectSubtasks = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "GetProjectSubtasks", params, callback);
    }
    
    api.addProjectTask = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "AddProjectTask", params, callback);
    }
    api.updateProjectTask = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "UpdateProjectTask", params, callback);
    }
    api.updateProjectSubmission = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "UpdateProjectSubmission", params, callback);
    }
    api.getProjectStatus = function (callback) {       
      
           if (projectStatus) {
               callback(projectStatus);
           } else {
               var result = apiRequest("/ajax/projects.aspx", "GetProjectStatus", {}, function (response) {
                   if (response.Status) {
                      projectStatus =  response.Data.projectStatus;                       
                       callback(response.Data.projectStatus);
                   }
               });              
           }      
       
    }
    api.getProjectDetail = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "Detail", params, callback);
    }
    api.deleteProjectTask = function (formData, callback)
    {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "DeleteProjectTask", params, callback);
    }
    api.addProjectSubmission = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/projects.aspx", "AddProjectSubmission", params, callback);
    }
    //---------------------------END PROJECTS------------------------------------------
    
    //---------------------------QUICKSEARCH-------------------------------------------

    api.getQuickSearchResults = function (formData, callback, spinnerTarget, spinnerEl) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "GetQuickSearchResults", params, callback, false, spinnerTarget, spinnerEl);
    }

    //---------------------------END QUICKSEARCH---------------------------------------
    //---------------------------TESTIMONIAL-------------------------------------------

    api.requestTestimonial = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/dealmanager.aspx", "RequestTestimonial", params, callback);
    };
    api.getTestimonial = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/dealmanager.aspx", "GetTestimonial", params, callback);
    };
    api.resendTestimonial = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/dealmanager.aspx", "ResendTestimonial", params, callback);
    };

    //---------------------------END TESTIMONIAL---------------------------------------
    //---------------------------RSVP Events-------------------------------------------
    api.getRSVPEvents = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "ViewAllRsvpEvents", params, callback);
    };
    api.deleteRSVPEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "DeleteRsvpEvent", params, callback);
    };
    api.getRSVPEventById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "ViewRsvpEventDetail", params, callback);
    };
    api.acknowledgeRsvpEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "AcknowledgeRsvpEvent", params, callback);
    };
    api.getRsvpEventRecipientsById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "GetRsvpEventRecipientsById", params, callback);
    };
    api.updateRsvpEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "UpdateRsvpEvent", params, callback);
    };
    api.createRsvpEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "CreateRsvpEvent", params, callback);
    };
    api.requestListingSupport = function (formData, callback) {
        console.log(formData);
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "RequestListingSupport", params, callback);
    };

    //---------------------------PRINT ORDERS-------------------------------------------
    api.getPrintOrders = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/printOrders.aspx", "ViewAll", params, callback);
    };
    api.updatePrintOrderStatus = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/printOrders.aspx", "UpdatePrintOrderStatus", params, callback);
    };
    //---------------------------LISTING DOCUMENTS-------------------------------------------
    api.getCustomerPaymentProfiles = function (callback) {

        apiRequest("/ajax/processPayment.aspx", "GetCustomerPaymentProfiles", {}, callback);
    };
    api.processPrintBrochurePayment = function (formData, callback) {
        var params = $.extend({}, formData);
        console.log(params);
        apiRequest("/ajax/processPayment.aspx", "ProcessPrintBrochurePayment", params, callback);
    };
    api.calculatePrintOrderAmount = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/processPayment.aspx", "CalculatePrintOrderAmount", params, callback);
    };
    api.addListingDocument = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listingdocuments.aspx", "AddListingDocument", params, callback);
    };
    api.updateListingDocument = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listingdocuments.aspx", "UpdateListingDocument", params, callback);
    };

    api.getListingDocuments = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listingdocuments.aspx", "ViewAll", params, callback);
    };

    api.deleteListingDocument = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listingdocuments.aspx", "DeleteListingDocument", params, callback);
    };
    //adding agent documents api support
    api.addAgentDocument = function (formData, callback) {
        var params = $.extend({IdListing:'agent_document'}, formData);
        apiRequest("/ajax/listingdocuments.aspx", "AddListingDocument", params, callback);
    };
    api.updateAgentDocument = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listingdocuments.aspx", "UpdateListingDocument", params, callback);
    };

    api.getAgentDocuments = function (formData, callback) {
        var params = { "idlisting": "agent_document" };
        apiRequest("/ajax/listingdocuments.aspx", "ViewAll", params, callback);
    };

    api.deleteAgentDocument = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listingdocuments.aspx", "DeleteListingDocument", params, callback);
    };
    //---------------------------END LISTING DOCUMENTS---------------------------------------


    //---------------------------PAYMENTS-------------------------------------------
    api.getClientToken = function (callback) {
        apiRequest("/ajax/payment.aspx", "GetToken", {}, callback);
    };
    //---------------------------END PAYMENTS---------------------------------------

    //---------------------------LEADS----------------------------------------------
    api.getMPSEmailById = function (formData, callback, spinnerTarget, spinnerEle) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "GetMPSEmailById", params, callback, false, spinnerTarget, spinnerEle);
    }
    api.addLeadListingAssociation = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "AddLeadListingAssociation", params, callback);
    };
    api.getLeadEmailContext=function(idlead, callback){
        var params = {IdLead:idlead};
        apiRequest("/ajax/leads.aspx", "GetLeadEmailContext", params, function(result){
            if(result.Status){
                var leadEmailContext = $.extend({}, result.Data.leadcontext, result.Data.user);
                callback({Status:true, Data:{leadEmailContext:leadEmailContext}});
            }else{
                callback({Status:false, Data:{leadEmailContext:null}})
            }
            
        });
    }
    api.getLeads = function (formData, callback) {
        var params = $.extend({ "mode": 1 }, formData);
        apiRequest("/ajax/leads.aspx", "ViewAll", params, callback);
    };

    //    api.getLeads = function (formData, callback) {
    //        var params = $.extend({ "mode": 1 }, formData);
    //        var idCacheType = CacheTypeEnum.LEADRESULTS;

    //        if (params.mode == 0) {
    //            idCacheType = CacheTypeEnum.LEADRESULTSFULL;
    //        } else if (params.mode == 1) {
    //            idCacheType = CacheTypeEnum.LEADRESULTS;
    //        } else if (params.mode == 2) {
    //            idCacheType = CacheTypeEnum.CUSTOMERRESULTS;
    //        }

    //        var fetchData = function () {
    //            apiRequest("/ajax/leads.aspx", "ViewAll", params, function (data) {
    //                if (data.Status) {
    //                    var saved = api.saveSessionData(idCacheType, jQuery.extend(true, {}, data));
    //                    if (saved) {
    //                        var sessionData = api.loadSessionData(idCacheType);
    //                        if (sessionData) {
    //                            sessionData.Data.leads = sessionData.Data.deSerializedObjectArr;
    //                            callback(sessionData);
    //                        }
    //                    } else {
    //                        apiDeserialize(data);
    //                        data.Data.leads = data.Data.deSerializedObjectArr;
    //                        callback(data);
    //                    }
    //                }
    //            });
    //        };
    //        if (config.allowAgentAccessBrokerContacts) {
    //            fetchData();
    //        } else {
    //            var signature = api.getSessionDataSignature(idCacheType);
    //            if (signature) {
    //                apiRequest("/ajax/leads.aspx", "ValidateSignature", { "IdCacheType": idCacheType, Signature: signature }, function (result) {
    //                    if (result.Status) {
    //                        var sessionData = api.loadSessionData(idCacheType);
    //                        if (sessionData) {
    //                            sessionData.Data.leads = sessionData.Data.deSerializedObjectArr;
    //                            callback(sessionData);
    //                        } else {
    //                            fetchData();
    //                        }
    //                    } else {
    //                        fetchData();
    //                    }
    //                });
    //            } else { //first time
    //                fetchData();
    //            }
    //        }
    //    };

    api.getPortfolioUsers = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "ViewAllPortfolioUsers", params, callback);
    };
    api.convertToLead = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "ConvertPortfolioUserToLead", params, callback);
    };

    api.getWizardContext = function (formData, callback, spinnerTarget, spinnerEle) {
        var params = $.extend({ "mode": 0 }, formData);
        apiRequest("/ajax/leads.aspx", "GetWizardContext", params, callback, false, spinnerTarget, spinnerEle);
    };
    api.getLeadChildContacts = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "GetChildContacts", params, callback);
    };

    api.deleteLead = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "DeleteLead", params, callback);
    };


    api.getLeadDetail = function (idLead, callback) {
        apiRequest("/ajax/leads.aspx", "Detail", { "idlead": idLead }, callback);
    };
    api.updateCustomerInfo = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "UpdateCustomerInfo", params, callback);
    };
    api.getCustomerInfo = function (formData, callback) {
        var params = $.extend({}, formData);
        var refresh = (typeof params.forcerefresh === "undefined") ? false : params.forcerefresh;
        if (api.getViewCache("customerInfo") && !refresh) {
            callback(api.getViewCache("customerInfo"));
        }
        else {
            apiRequest("/ajax/leads.aspx", "GetCustomerInfo", params, function (result) {
                if (result.Status) {
                    api.setViewCache("customerInfo", result.Data.customerInfo);
                    callback(result.Data.customerInfo);
                }

            });
        }
    };
    api.forwardLead = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "ForwardLead", params, callback);
    };
    api.startLeadRouting = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "StartLeadRouting", params, callback);
    };
    api.getLeadRoutingMode = function (formData, callback) {
        if (api.getViewCache("leadRoutingMode")) {
            callback(api.getViewCache("leadRoutingMode"));
        }
        else {
            apiRequest("/ajax/leads.aspx", "GetLeadRoutingMode", params, function (result) {
                if (result.Status) {
                    var routing = result.Data.leadRoutingMode;
                    api.setViewCache("leadRoutingMode", routing);
                    callback(routing);
                }

            });
        }
    };
    api.getAgentsOnDuty = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "GetAgentsOnDuty", params, function (result) {
            callback(result);
        });
    };
    api.getLeadRouting = function (formData, callback) {
        var params = $.extend({}, formData);
        var refresh = (typeof params.forcerefresh === "undefined") ? false : params.forcerefresh;
        if (api.getViewCache("leadRouting") && !refresh) {
            callback(api.getViewCache("leadRouting"));
        }
        else {
            apiRequest("/ajax/leads.aspx", "GetLeadRouting", params, function (result) {
                if (result.Status) {
                    var routing = result.Data;
                    api.setViewCache("leadRouting", routing);
                    callback(routing);
                }

            });
        }
    };
    api.updateLeadRouting = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "UpdateLeadRouting", params, callback);
    };
    api.getFloorDutySchedule = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "GetFloorDutySchedule", params, callback);
    };
    api.requestFloorDuty = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "RequestFloorDuty", params, callback);
    };
    api.createLead = function (formData, callback) {
        apiRequest("/ajax/leads.aspx", "CreateLead", formData, callback);
    };
    api.importLead = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "ImportLead", params, callback);
    };
    api.updateLead = function (idLead, formData, callback) {
        var params = $.extend({}, { "idlead": idLead }, formData);
        apiRequest("/ajax/leads.aspx", "Update", params, callback);
    };

    api.updateLeadStatus = function (idLead, formData, callback) {
        var params = $.extend({}, { "idlead": idLead }, formData);
        apiRequest("/ajax/leads.aspx", "UpdateLeadStatus", params, callback);
    };
    api.reassignLead = function (idLead, formData, callback) {
        var params = $.extend({}, { "idlead": idLead }, formData);
        apiRequest("/ajax/leads.aspx", "ReassignLead", params, callback);
    };

    api.addLeadActivity = function (idLead, idAgent, formData, callback) {
        if (formData["Comments"]) {
            formData["Comments"] = formData["Comments"].replace(/<\/?[^>]+(>|$)/g, "");
        }

        var params = $.extend({}, { "idlead": idLead, "idagent": idAgent }, formData, { "test": 0 });
        apiRequest("/ajax/leads.aspx", "AddLeadActivity", params, callback);
    };

    api.logCall = function (idLead, idAgent, callback) {

        var comments = "";

        if (api.getUserType() == "Agent") {
            comments = api.getUserName() + " called from mobile";
        } else {
            comments = " called from mobile";
        }

        api.addLeadActivity(idLead, idAgent, { comments: comments, activitytype: ActivityTypeEnum.CALLED }, callback);

    };

    api.xcelerateConnect = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "XcelerateConnect", params, callback);
    };
    api.xcelerateConnectSendLink = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/email.aspx", "XcelerateConnectSendLink", params, callback);
    };
    api.saveCustomerAccountHealthSurvey = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/email.aspx", "SaveCustomerAccountHealthSurvey", params, callback);
    };
    api.lookupLeadService = function (formData, callback, spinnerTarget, spinnerEle) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "LeadLookup", params, callback, false, spinnerTarget, spinnerEle);
    };
    //---------------------------END LEADS---------------------------------------------------
    //---------------------------AE Project Config-------------------------------------------

    api.getAEProjectConfig = function (callback) {
        if (api.getViewCache("aeproject_config")) {
            callback(api.getViewCache("aeproject_config"));
        }
        else {
            apiRequest("/ajax/stats.aspx", "AEConfiguration", {}, function (response) {
                if (response.Status) {
                    var data = response.Data.config;                    
                    api.setViewCache("aeproject_config", data);
                    callback(data);
                }
            });
        }
    };
    api.appendAEProjectLog = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "AppendAEProjectLog", params, callback);
    };
    //---------------------------End AE Project Config---------------------------------------
    //---------------------------CONTACTS----------------------------------------------------
    api.tagContacts = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "TagContacts", params, callback);
    };
    api.removeTag = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "RemoveContactsTag", params, callback);
    }
    api.getTags = function (callback, reload) {

        var reload = (typeof reload === "undefined") ? false : reload;
        if (api.getViewCache("tags") && !reload) {
            callback(api.getViewCache("tags"));
        }
        else {
            apiRequest("/ajax/contacts.aspx", "GetTags", {}, function (response) {
                if (response.Status) {
                    var tags = response.Data.tags;
                    var data = [];
                    for (var i = 0; i < tags.length; i++) {
                        data.push({ Value: tags[i].Value, Key: tags[i].Key.toUpperCase() });
                    }
                    data.sort(function (a, b) { return b.Value - a.Value });
                    api.setViewCache("tags", data);
                    //console.log(tags);
                    callback(data);
                }
            });
        }
    };

    api.getContactGroups = function (formData, callback) {
        var params = $.extend({}, formData);
        var refresh = (typeof params.forcerefresh === "undefined") ? false : params.forcerefresh;

        if (api.getViewCache("contactGroups") && !refresh) {
            callback(api.getViewCache("contactGroups"));
        }
        else {
            apiRequest("/ajax/contacts.aspx", "ViewAllGroups", params, function (response) {
                if (response.Status) {
                    var result = response.Data.groups;
                    api.setViewCache("contactGroups", result);
                    callback(result);
                }
            });
        }
    };

    api.moveContactGroup = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "MoveContactGroup", params, callback);
    };
    api.addContactGroup = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "AddContactGroup", params, callback);
    };
    api.addContact = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "AddContact", params, callback);
    };

    api.getContact = function (formData, callback) {
        var params = $.extend({ showAgentList: false }, formData);

        apiRequest("/ajax/contacts.aspx", "Detail", params, callback);
    };
    api.updateContact = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "UpdateContact", params, callback);
    };
    api.deleteContactGroup = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "DeleteContactGroup", params, callback);
    };
    api.deleteContact = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "DeleteContact", params, callback);
    };
    api.deleteContacts = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "DeleteContacts", params, callback);
    };

    api.convertContactToLead = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "ConvertContactToLead", params, callback);
    };

    api.getContacts = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "ViewAll", params, callback);
    };

    api.getServiceProviderCategories = function (formData, callback) {
        var params = $.extend({}, formData);
        var refresh = (typeof params.forcerefresh === "undefined") ? false : params.forcerefresh;
        if (api.getViewCache("serviceProviderCategories") && !refresh) {
            callback(api.getViewCache("serviceProviderCategories"));
        }
        else {
            apiRequest("/ajax/serviceproviders.aspx", "ViewAllCategories", params, function (response) {
                if (response.Status) {
                    var result = response.Data.serviceProviderCategories;
                    api.setViewCache("serviceProviderCategories", result);
                    callback(result);
                }
            });
        }

    };
    api.deleteServiceProvider = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/serviceproviders.aspx", "DeleteServiceProvider", params, callback);
    };

    api.getServiceProvider = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/serviceproviders.aspx", "Detail", params, callback);
    };
    api.getServiceProviders = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/serviceproviders.aspx", "ViewAll", params, callback);
    };
    api.updateServiceProvider = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/serviceproviders.aspx", "UpdateServiceProvider", params, callback);
    };
    api.addServiceProvider = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/serviceproviders.aspx", "AddServiceProvider", params, callback);
    };
    api.getServiceProviderReviews = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/serviceproviders.aspx", "ViewAllReviews", params, callback);
    };
    api.reviewServiceProvider = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/serviceproviders.aspx", "ReviewServiceProvider", params, callback);
    };

    //--------------------------------END CONTACTS------------------------------------------------

    //--------------------------------DEALS-------------------------------------------------------
    api.addDeal = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/dealmanager.aspx", "AddDeal", params, callback);
    };
    api.updateDeal = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/dealmanager.aspx", "UpdateDeal", params, callback);
    };

    api.getDeals = function (formData, callback) {//TODO: refactor to return ProcessActionResult

        var params = $.extend({}, formData);
        apiRequest("/ajax/dealmanager.aspx", "ViewAll", params, callback);
    };
    api.getDeal = function (formData, callback) { //TODO: refactor to return ProcessActionResult
        var params = $.extend({}, formData);
        var refresh = (typeof params.forcerefresh === "undefined") ? false : params.forcerefresh;
        if (api.getViewCache("dealLookup") && !refresh) {
            callback(api.getViewCache("dealLookup"));
        }
        else {
            apiRequest("/ajax/dealmanager.aspx", "Detail", params, function (result) {
                api.setViewCache("dealLookup", result);
                callback(result);
            });
        }
    };
    api.deleteDeal = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/dealmanager.aspx", "DeleteDeal", params, callback);
    };
    //------------------------------END DEALS----------------------------------------------------

    //------------------------------REPORTS------------------------------------------------------
    api.getReports = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/reports.aspx", "ViewAll", params, callback);
    };
    api.runReport = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/reports.aspx", "RunReport", params, callback);
    };
    api.runReportAction = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/reports.aspx", "RunReportAction", params, callback);
    };
    api.reportToCSV = function (data) {
        var params = $.extend({}, data);
        return host + 'ajax/reports.aspx?action=ToCSV&' + decodeURIComponent($.param(params));
    };

    //-----------------------------END REPORTS---------------------------------------------------

    //------------------------------CUSTOM WIDGETS------------------------------------------------------
    api.getCustomWidgets = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/widget.aspx", "ViewAll", params, callback);
    };
    api.getCustomWidgetConfigurationById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/widget.aspx", "Detail", params, callback);
    };
    api.updateCustomWidgetConfigurationById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/widget.aspx", "UpdateWidget", params, callback);
    };
    //-----------------------------END CUSTOM WIDGETS---------------------------------------------------





    //------------------------------LISTINGS details showings and instructions-------------------
    api.getListingNotes = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetListingNotes", params, callback);
    };
    api.deleteListingNote = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "DeleteListingNote", params, callback);
    }
    api.updateListingNote = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "UpdateListingNote", params, callback);
    };
    api.addListingNote = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "AddListingNote", params, callback);
    };
   
    api.appendRecordLookup = function (formData) {
        var params = $.extend({}, formData);
        var update = params["update"] || false;
        var temp = JSON.stringify(params).toLowerCase();
        var paramsLowercase = JSON.parse(temp);

        //cache is a page level storage. once the listing data is added to record lookup table we don't need to call db over and over again. 
        //the form data is being passed from different places and keys are of a different case. 

        if (cache["appendRecordLookupId"] == paramsLowercase["idlisting"] && !update ) return;
        console.log(params);
        apiRequest("/ajax/listings.aspx", "AppendRecordLookup", params, function (result) {
            if (result.Status) {
                cache["appendRecordLookupId"] = paramsLowercase["idlisting"];
            }
        });
    };
    api.enhanceListing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "EnhanceListing", params, callback);
    };
    api.getRecommendedListings = function (formData, callback, spinnerTarget, spinnerEle) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetRecommendedListings", params, callback, false, spinnerTarget, spinnerEle);
    };
    api.getListingExpense = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetListingExpense", params, callback);
    };
    api.deleteListingExpense = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "DeleteListingExpense", params, callback);
    };
    api.addListingExpense = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "AddListingExpense", params, callback);
    };

    api.getListingCalendarEvents = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetListingCalendarEvents", params, callback);

    };
    api.GetListingWorkflows = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetListingWorkflows", params, callback);

    };
    api.getListingRawDataById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetListingRawDataById", params, callback);

    };
    api.getlistingImpressionsReportData = function (formData, callback, spinnerTarget, spinnerEle) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetlistingImpressionsReportData", params, callback, false, spinnerTarget, spinnerEle);
    };
    api.getInstructions = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetInstructions", params, callback);
    };
    api.updateInstructions = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "UpdateInstructions", params, callback);
    };
    api.getAllShowings = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetAllShowings", params, callback);
    };
    api.getShowings = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetShowings", params, callback);
    };
    api.updateShowing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "UpdateShowing", params, callback);
    };
    api.addShowing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "AddShowing", params, callback);
    };
    api.deleteShowing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "DeleteShowing", params, callback);
    };

    //this is not used currently but if we will use it we need to move the logic to utility? not sure about this one...
    /*api.filteredAgentsToCSV = function (filters) {
    return host + 'ajax/listings.aspx?action=FilteredAgentsToCSV&agentfilter=' + $.param(filters).replace(/&/g, ';');
    };
    api.filteredAgents = function (filters, callback) {
    var params = { "agentfilter": $.param(filters).replace(/&/g, ';') };
    apiRequest("/ajax/listings.aspx", "FilteredAgents", params, callback);
    };*/
    api.submitListingDocumentForReview = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "SubmitListingDocumentForReview", params, callback);
    };
    api.getListings = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.ACTIVE }, formData);
        if (api.getViewCache("getListingsRequest")) {
            api.getViewCache("getListingsRequest").abort();
        }
        api.setViewCache("getListingsRequest", apiRequest("/ajax/listings.aspx", "ViewAll", params,
        function _callback(data) {
            api.setViewCache("getListingsRequest", null);
            callback(data);
        }));
    };
    api.getSoldListings = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.ACTIVE }, formData);
        if (api.getViewCache("getSoldListings")) {
            api.getViewCache("getSoldListings").abort();
        }
        api.setViewCache("getSoldListings", apiRequest("/ajax/listings.aspx", "ViewSoldListings", params,
        function _callback(data) {
            api.setViewCache("getSoldListings", null);
            callback(data);
        }));
    };
    api.getMyListings = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.ACTIVE }, formData);
        if (api.getViewCache("getMyListingsRequest")) {
            api.getViewCache("getMyListingsRequest").abort();
        }
        api.setViewCache("getMyListingsRequest", apiRequest("/ajax/listings.aspx", "ViewMyListings", params,
        function _callback(data) {
            api.setViewCache("getMyListingsRequest", null);
            callback(data);
        }));
    };
    api.getCompanyListings = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.ACTIVE }, formData);
        if (api.getViewCache("getCompanyListingsRequest")) {
            api.getViewCache("getCompanyListingsRequest").abort();
        }
        api.setViewCache("getCompanyListingsRequest", apiRequest("/ajax/listings.aspx", "ViewCompanyListings", params,
        function _callback(data) {
            api.setViewCache("getCompanyListingsRequest", null);
            callback(data);
        }));
    };
    api.getExpiredListings = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.EXPIRED }, formData);
        apiRequest("/ajax/listings.aspx", "ViewAll", params, callback);
    };

    api.getListing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "Detail", params, callback);
    };
    api.getListingByMLSId = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetListingByMLSId", params, callback);
    };
    api.getSearchFilters = function (callback, spinnerTarget, spinnerEle) {
        apiRequest("/ajax/listings.aspx", "GetSearchFilters", {}, callback, false, spinnerTarget, spinnerEle);
    };

    //pocketListings 
    api.getPocketListings = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.POCKET }, formData);
        apiRequest("/ajax/listings.aspx", "ViewAll", params, callback);
    };
    api.deletePocketListing = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.POCKET }, formData);
        apiRequest("/ajax/listings.aspx", "DeletePocketListing", params, callback);
    };
    api.getOfflineListings = function (formData, callback) {
        var params = $.extend({}, { type: ListingTypeEnum.OFFLINE }, formData);
        apiRequest("/ajax/listings.aspx", "ViewAll", params, callback);
    };
    api.getPocketListing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "PocketListingDetail", params, callback);
    };
    api.addPocketListing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "AddPocketListing", params, callback);
    };
    api.updatePocketListing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "UpdatePocketListing", params, callback);
    };
    api.getShowingAgents = function (formData, callback) {
        var params = $.extend({}, formData);
        var refresh = (typeof params.forcerefresh === "undefined") ? false : params.forcerefresh;
        if (api.getViewCache("showingAgents") && !refresh) {
            callback(api.getViewCache("showingAgents"));
        }
        else {
            apiRequest("/ajax/listings.aspx", "GetShowingAgents", params, function (result) {
                api.setViewCache("contacts", result);
                callback(result);
            });
        }
    };
    //end pocketListings

    //PropertyWebsite

    api.getPropertyWebsite = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetPropertyWebsite", params, callback);
    };
    api.updatePropertyWebsiteSettings = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "UpdatePropertyWebsiteSettings", params, callback);
    };
    api.createPropertyWebsite = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "CreatePropertyWebsite", params, callback);
    };

    api.createPropertyDomain = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "CreatePropertyDomain", params, callback);
    };

    api.getCampaingSocialCounts = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "GetCampaingSocialCounts", params, callback);
    };

    //------------------------------end LISTINGS details showings and instructions------------

    //---------------------------------CAMPAIGNS-------------------------------------------
    api.updateDripEmailStatus = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "UpdateDripEmailStatus", params, callback);
    };

    api.addDripMarketingCampaign = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "AddDripMarketingCampaign", params, callback);
    };
    api.addDripRecipients = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "AddDripMarketingCampaignRecipients", params, callback);
    };
    api.updateDripMarketingCampaign = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "UpdateDripMarketingCampaign", params, callback);
    };
    api.getWorkflows = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "GetWorkflows", params, callback);
    };
    api.getWorkflowTasks = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "GetWorkflowTasks", params, callback);
    };
    api.getWorkflowById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "GetWorkflowById", params, callback);
    };
    api.removeWorkflowTask = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "RemoveWorkflowTask", params, callback);
    };
    api.removeWorkflow = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "RemoveWorkflow", params, callback);
    };
    api.createDripMarketingWorkflow = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "CreateDripMarketingWorkflow", params, callback);
    };
    api.updateDripMarketingWorkflow = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "UpdateDripMarketingWorkflow", params, callback);
    };
    //----- send it to EMAIL.aspx as the page has validateRequest turned off for html data in editor...
    api.createDripMarketingWorkflowTask = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/email.aspx", "CreateDripMarketingWorkflowTask", params, callback);
    };
    api.updateDripMarketingWorkflowTask = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/email.aspx", "UpdateDripMarketingWorkflowTask", params, callback);
    };
    //------
    api.getDripMarketingWorkflowTasks = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "GetDripMarketingWorkflowTask", params, callback);
    };
  
    api.addLeadCampaign = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "AddLeadCampaign", params, callback);
    };
    api.getCampaign = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "Detail", params, callback);
    };
    api.getCampaigns = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "ViewAll", params, callback);
    };

    api.updateCampaignFilters = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "UpdateCampaignFilters", params, callback);
    };
    api.updateCampaignStatus = function (formData, callback) {
        apiRequest("/ajax/campaigns.aspx", "UpdateCampaignStatus", formData, callback);
    };
    api.UpdateLeadCampaign = function (formData, callback) {
        apiRequest("/ajax/campaigns.aspx", "UpdateLeadCampaign", formData, callback);
    };
    api.getCampaignEmails = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "GetCampaignEmails", params, callback);
    };
    api.getMassEmailReciepientGroups = function (formData, callback) {
        apiRequest("/ajax/campaigns.aspx", "GetMassEmailReciepientGroups", formData, callback);
    };

    api.getQueueDripEmailPending = function (formData, callback) {
        apiRequest("/ajax/campaigns.aspx", "GetQueueDripEmailPending", formData, callback);
    };
    api.updateQueueDripEmail = function (formData, callback) {
        apiRequest("/ajax/email.aspx", "UpdateQueueDripEmail", formData, callback);
    };
    //---------------------------------------END CAMPAINGS---------------------------------

    //---------------------------------------TEMPLATES-------------------------------------


    api.getEmailTemplateListingSection = function (callback) {
        if (!cache.TemplateListingSections) {
            apiRequest("/ajax/templates.aspx", "GetEmailTemplateListingSection", {}, function (result) {
                if (result && result.length > 0) {
                    cache.TemplateListingSections = result;
                    callback(result);
                }
            });
        } else {
            callback(cache.TemplateListingSections);
        }
    };
    api.getAgentsAllFields = function (callback) {
        
        if (!cache.BrokerAgentsAllFields) {
            apiRequest("/ajax/templates.aspx", "GetAgentsAllFields", {}, function (result) {
                if (result) {
                    result.forEach(function (ele) {
                        ele["AgentName"] = (ele["AgentNameFirst"] + " " + ele["AgentNameLast"]).trim();
                    });
                    cache.BrokerAgentsAllFields = result;
                    callback(result);
                } 
            });
        } else {
            callback(cache.BrokerAgentsAllFields);
        }
    };
    api.getThemes = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "GetThemes", params, callback);
    };

    api.getTemplates = function (formData, callback) {
        var params = $.extend({}, formData);
        console.log(params);
        apiRequest("/ajax/templates.aspx", "ViewAll", params, callback);
    };
    api.getTemplate = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "Detail", params, callback);
    };
    api.addTemplate = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "AddTemplate", params, callback);
    };
    api.updateTemplate = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "UpdateTemplate", params, callback);
    };
    api.deleteTemplate = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "DeleteTemplate", params, callback);
    };
    api.getEventTemplateAssociations = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "GetEventTemplateAssociations", params, callback);
    };
    api.addEventTemplateAssociation = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "AddEventTemplateAssociation", params, callback);
    };

    api.getEmailTemplateGroups = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "GetEmailTemplateGroups", params, callback);
    };
    api.moveEmailTemplateGroup = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/templates.aspx", "MoveEmailTemplateGroup", params, callback);
    };
    //-----------------------------------END TEMPLATES-------------------------------------

    //-----------------------------------CALENDAR------------------------------------------
    api.addCalendarEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "AddEvent", params, callback);
    };

    api.editCalendarEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        console.log(formData);
        apiRequest("/ajax/calendar.aspx", "UpdateEvent", params, callback);
    };
    api.deleteCalendarEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "DeleteEvent", params, callback);
    };
    api.markCalendarEventAsCompleted = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "MarkAsCompleted", params, callback);
    };
    api.getCalendarEvents = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "ViewAll", params, callback);
    };
    api.getCalendarScheduledEvents = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "ViewScheduled", params, callback);
    };
    //-----------------------------------END CALENDAR--------------------------------------

    //-----------------------------------RECURRING EVENT------------------------------------------
    api.addRecurringCalendarEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "AddRecurringEvent", params, callback);
    };
    api.editRecurringCalendarEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "UpdateRecurringEvent", params, callback);
    };
    api.deleteRecurringCalendarEvent = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "DeleteRecurringEvent", params, callback);
    };
    api.getRecurringCalendarEvents = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "ViewAllRecurringEvents", params, callback);
    };
    api.getRecurringCalendarEventById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/calendar.aspx", "GetRecurringEventById", params, callback);
    };
    //-----------------------------------END RECURRING EVENT--------------------------------------



    //-----------------------------------STATISTICS----------------------------------------
    api.getFollowUps = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetFollowUps", params, callback);
    };
    api.getLeadMessage = function (count, callback) {
        var params = $.extend({}, { "count": count });
        apiRequest("/ajax/stats.aspx", "GetLeadMessage", params, callback);
    };
    api.getAllActivityType = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetAllActivityType", params, callback);
    };
    api.getLeadStatusCount = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetLeadStatusCount", params, callback);
    };
    api.getTagCount = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetTagCount", params, callback);
    };
    api.getPredefinedTagValues = function (formData, callback) {
        if (!cache.PredefinedTagValues) {
            apiRequest("/ajax/stats.aspx", "GetPredefinedTagValues", {}, function (response) {
                if (response.Status) {
                    cache.PredefinedTagValues = response.Data.predefinedTags;
                }
            }, true);
        }
        return cache.PredefinedTagValues;
    };


    api.getLeadStatus = function (mode) {
        mode = mode || 1;

        var callback = function (userLeadConfig, mode) {
            if (mode == 1) {
                return userLeadConfig.leadStatus.filter(function (ele) {
                    return ele.Value < 1000;
                });
            } else if (mode == 2) {
                return userLeadConfig.leadStatus.filter(function (ele) {
                    return ele.Value >= 1000;
                });
            }
        };

        if (isMobile) {            
            if (leadConfig) {
                return callback(leadConfig, mode);
            } else {
                var result = apiRequest("/ajax/leads.aspx", "GetLeadStatusTypeAndFlag", {}, function (response) {
                    if (response.Status) {
                        leadConfig = response.leadConfig;
                        return callback(leadConfig, mode);
                    }
                }, true);
                return callback(leadConfig, mode);
            }
        } else {
            return callback(config, mode);  
        }      

    };
    api.getLeadType = function () {
        
        if (isMobile) {
            if (leadConfig) {
                    return leadConfig.leadType;
            } else {           
                var result = apiRequest("/ajax/leads.aspx", "GetLeadStatusTypeAndFlag", {}, function (response) {
                    if (response.Status) {
                        leadConfig = response.leadConfig;
                        return leadConfig.leadType;
                    }
                }, true);
                
                return leadConfig.leadType;
            }
        } else {
            return config.leadType;
        }

    };
    api.getLeadFlag = function () {
        if (isMobile) {
            if (leadConfig) {
                return leadConfig.leadFlag;
            } else {
                var result = apiRequest("/ajax/leads.aspx", "GetLeadStatusTypeAndFlag", {}, function (response) {
                    if (response.Status) {
                        leadConfig = response.leadConfig;
                        return leadConfig.leadFlag;
                    }
                }, true);
                return leadConfig.leadFlag;
            }
        } else {
            return config.leadFlag;
        }
    };


    api.getActivityType = function () {
        if (!cache.ActivityTypeLookup) {
            apiRequest("/ajax/stats.aspx", "GetActivityType", {}, function (response) {
                if (response.Status) {
                    cache.ActivityTypeLookup = response.Data.activityType;
                }
            }, true);
        }
        return cache.ActivityTypeLookup;
    };

    //TODO: customize based on client - for now hardcoded values
    api.getDealStatus = function () {
        if (!cache.DealStatus) {
            apiRequest("/ajax/stats.aspx", "GetDealStatus", {}, function (result) {
                if (result.Status) {
                    cache.DealStatus = result.Data.dealStatus;
                }
                return cache.DealStatus;
            }, true);
        }
        return cache.DealStatus;
        //return [{ Value: 10, Key: "Under Contract" }, { Value: 20, Key: "Closed" }, { Value: 30, Key: "Dead"}];
    };

    api.getLeadCount = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetLeadCount", params, callback);
    };
    //TODO: Brian this is not used anywhere - should we remove it...
    api.getActivityCount = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetActivityCount", params, callback);
    };

    api.getAgentActivitySummary = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetAgentActivitySummary", params, callback);
    };
    //gts users only 
    api.getLaunchAllStatus = function (callback) {

        if (api.getViewCache("launchAllStatus")) {
            callback(api.getViewCache("launchAllStatus"));
        }
        else {
            apiRequest("/ajax/stats.aspx", "GetLaunchAllStatus", {}, function (result) {
                api.setViewCache("launchAllStatus", result);
                callback(result);
            });
        }
    };
    api.getLaunchStatusById = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetLaunchStatusById", params, callback);
    };
    api.updateLaunchStatus = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "UpdateLaunchStatus", params, callback);
    };
    api.getSuggest = function (term, callback) {
        apiRequest("/ajax/stats.aspx", "GetSuggest", { "keyword": term }, callback);
    };

    api.getMassEmailStats = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/stats.aspx", "GetMassEmailStats", params, callback);
    };
    api.getWidgetsConfigurations = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/reports.aspx", "GetWidgetsConfigurations", params, callback);
    };
    api.getWidgetData = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/reports.aspx", "GetWidgetData", params, callback);
    };

    //--------------------------------END STATISTICS----------------------------------------

    //--------------------------------USER-FILES, CONTEXT, USERDATA-------------------------
    api.getStaticPage = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetStaticPage", params, callback);
    };

    api.getAgentBlog = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetAgentBlog", params, callback);
    };

    api.createAgentBlog = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "CreateAgentBlog", params, callback);
    };

    api.getAllMessages = function (showAll) {
        showAll = showAll || false;
        if (userDetail.UserType != "Broker") return;
        apiRequest("/ajax/user.aspx", "ViewAllMessages", { showAll: showAll }, function (result) {
            if (result.Status) {
                cache["refreshMessagesCallback"](result.Data, showAll);
            } else {
                clearInterval(cache["messageRefreshId"]);
            }

        });
    };
    api.pushMessage = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "PushMessage", params, callback);
    };
    api.getTempAuthenticationToken = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetTempAuthenticationToken", params, callback);
    };
    api.updateAppUser = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "UpdateAppUser", params, callback);
    };
    api.getAppUsers = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "ViewAllUsers", params, callback);
    };
    api.getAgentContactInfo = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetAgentContactInfo", params, callback);
    };
    api.deleteProtectedFile = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "DeleteProtectedFile", params, callback);
    };
    api.updateProtectedFile = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "UpdateProtectedFile", params, callback);
    };
    api.getCMSWebsiteRedirect = function (callback, spinnerTarget, spinnerEl) {
        apiRequest("/ajax/user.aspx", "GetCMSWebsiteRedirect", {}, callback,false, spinnerTarget, spinnerEl);
    }
    api.requestLeadUpdate = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/leads.aspx", "RequestLeadUpdate", params, callback);
    };
    api.getCustomerDocumentTypes = function (formData, callback) {

        if (api.getViewCache("customerDocumentTypes")) {
            callback(api.getViewCache("customerDocumentTypes"));
        }
        else {
            apiRequest("/ajax/user.aspx", "GetCustomerDocumentTypes", {}, function (response) {
                console.log(response);
                if (response.Status) {
                    var result = response.Data.customerDocumentTypes;
                    api.setViewCache("customerDocumentTypes", result);
                    callback(result);
                }

            });
        }
    };

    api.sendFeedback = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "SendFeedback", params, callback);
    };

    api.getUserAdminSSOLoginToken = function (formData, callback, spinnerTarget, spinnerEl) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetUserAdminSSOLoginToken", params, callback, false, spinnerTarget, spinnerEl);
    };

    api.getUtilityServiceContext = function (formData, callback) {
        if (!cache.UtilityServiceContext) {
            apiRequest("/ajax/user.aspx", "GetUtilityServiceContext", {}, function (response) {
                if (response.Status) {
                    cache.UtilityServiceContext = response.Data.utilityServiceSettings;
                    callback(response.Data.utilityServiceSettings);
                }

            });
        } else {
            callback(cache.UtilityServiceContext);
        }
    };
    api.getFile = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetFile", params, callback);
    };
    api.createFolder = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "CreateFolder", params, callback);
    };
    api.getProtectedFiles = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetProtectedFiles", params, callback);
    };
    api.deleteFile = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "DeleteFile", params, callback);
    };
    api.updateFile = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "UpdateFile", params, callback);
    };
    api.getPublicFiles = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetFiles", params, callback);
    };
    api.getFileTags = function (formData, callback) {
        //form data must  pass IdFileType parameter to procedure
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "GetFileTag", params, callback);
    };

    api.getUserDetail = function (callback) {
        console.log(userDetail);
        if (isMobile && userDetail)
            callback(userDetail);
        else {
            apiRequest("/ajax/user.aspx", "Detail", {}, function (response) {
                if (response.Status) {
                    userDetail = response.Data.user;
                    callback(response.Data.user);
                }
            });
        }
    };

    api.setUserDetail = function (data) {
        userDetail = data;
    };
    api.updateProfile = function (formData, callback) {
        apiRequest("/ajax/user.aspx", "UpdateProfile", formData, function (response) {
            if (response.Status) {
                //QUESTION
                //api.saveData("authData", formData);
                userDetail = response.Data.user;

            }
            callback(response);
        });
    };
    api.getCachedAgents = function () {
        if (!cache.Agents) {
            apiRequest("/ajax/user.aspx", "ViewAll", {}, function (result) {
                if (result.Status) {
                    cache.Agents = result.Data.agents;
                }
            }, true);
        }
        return cache.Agents;
    };
    api.getAgents = function (callback) {
        if (!cache.Agents) {
            apiRequest("/ajax/user.aspx", "ViewAll", {}, function (result) {
                if (result.Status) {
                    cache.Agents = result.Data.agents;
                    callback(result.Data.agents);
                }
            });
        } else {
            callback(cache.Agents);
        }
    };
    api.getReferralAgents = function (formData, callback) {
        var refresh = (typeof formData.forcerefresh === "underfined") ? false : formData.forcerefresh;
        if (cache.ReferralAgents && !refresh) {
            callback(cache.ReferralAgents);
        } else {
            apiRequest("/ajax/user.aspx", "GetReferralAgents", {}, function (result) {
                if (result.Status) {
                    cache.ReferralAgents = result.Data.referralAgents;
                    callback(result.Data.referralAgents);
                }
            });
        }
    };

    /*api.getAgents = function (callback) {
    var agents = api.loadSessionData(CacheTypeEnum.AGENTS);
    if (agents) {
    callback(agents);
    } else {
    apiRequest("/ajax/user.aspx", "ViewAll", {}, function (result) {
    if (result.Status) {
    api.saveSessionData(CacheTypeEnum.AGENTS, result.Data.agents);
    callback(result.Data.agents);
    }
    });
    }

    };*/
    api.allowSiteSetup = function (idlead, callback) {
        apiRequest("/ajax/user.aspx", "AllowSiteSetup", { idlead: idlead }, callback);
    };
    api.getAgentsByIdTeam = function (params, callback) {
        params = $.extend({}, params);
        apiRequest("/ajax/user.aspx", "GetTeamAgentsByTeamId", params, callback);
    };
    api.deleteTeam = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/user.aspx", "DeleteTeam", params, callback);
    }
    api.getTeams = function (callback) {
        //todo - IMPLEMENT CACHING MAKE SURE THE FORCERELOAD IS SENT FROM TEAMS PAGE...
        apiRequest("/ajax/user.aspx", "GetTeams", {}, callback);
    };

    api.createTeam = function (params, callback) {
        params = $.extend({}, params);
        apiRequest("/ajax/user.aspx", "CreateTeam", params, callback);
    };
    api.updateTeam = function (params, callback) {
        params = $.extend({}, params);
        apiRequest("/ajax/user.aspx", "UpdateTeam", params, callback);
    };

    api.getBrokerAgents = function (callback) {
        var brokerAgents = api.loadSessionData(CacheTypeEnum.BROKERAGENTS);
        if (brokerAgents) {
            callback(brokerAgents);
        } else {
            apiRequest("/ajax/user.aspx", "GetBrokerAgents", {}, function (result) {
                if (result.Status) {
                    api.saveSessionData(CacheTypeEnum.BROKERAGENTS, result.Data.brokerAgents);
                    callback(result.Data.brokerAgents);
                }
            });
        }
    };
    api.getUserToken = function () {
        //TODO:WHY do we have this function?
    };
    api.getUserIdAccountGroup = function () {
        return (userDetail) ? userDetail.IdAccountGroup : null;
    };
    api.getUserIdAccount = function () {
        return (userDetail) ? userDetail.IdAccount : null;
    };
    api.getUserName = function () {
        return (userDetail) ? userDetail.Name : null;
    };
    api.getUserAppName = function () {
        return (userDetail) ? userDetail.AppUserName : null;
    };
    api.getUserEmail = function () {
        return (userDetail) ? userDetail.Email : null;
    };
    api.getIdUser = function () {
        return (userDetail) ? userDetail.IdUser : null;
    };
    api.getIdAppUser = function () {
        return (userDetail) ? userDetail.IdAppUser : null;
    };
    api.getIdWebsite = function () {
        return (userDetail) ? userDetail.IdWebsite : null;
    };
    api.getUserType = function () {
        return (userDetail) ? userDetail.UserType : null;
    };
    api.getAgentId = function () {
        var type = (userDetail) ? userDetail.UserType : null;
        if (type == "Agent") {
            return userDetail.IdUser;
        } else 
            return null;
        
    }
    api.getUserRecordType = function () {
        return (userDetail) ? userDetail.RecordType : null;
    };
    api.getPermissionGroup = function () {
        return (userDetail) ? userDetail.IdPermissionGroup : null;
    };
    api.getPermissionGroupsLookup = function () {
        if (!cache.PermissionGroups) {
            apiRequest("/ajax/user.aspx", "GetPermissionGroupsLookup", {}, function (result) {
                if (result.Status) {
                    cache.PermissionGroups = result.Data.permissionGroupsLookup;
                    return result.Data.permissionGroupsLookup;
                }
            }, true);
        } else {
            return cache.PermissionGroups;
        }
    };
    api.getProfileImageUrl = function () {
        return (userDetail) ? userDetail.ProfileImageUrl : null;
    }
    //--------------------------------END USER---------------------------------------------

    //--------------------------------NOTIFICATION-----------------------------------------
    api.getAllLeadNotificaton = function () {
        //get the param to modify
        apiRequest("/ajax/notifications.aspx", "ViewAllNotifications", {}, function (result) {
            if (result.Status) {
                cache["LeadNotificationCallback"](result.Data.notification);
            } else {
                clearInterval(cache["refreshId"]);
            }

        });
    };
    api.startLeadNotifications = function (callback) {
        if (userDetail) {
            if (userDetail.UserType == "Broker") return;
            cache["LeadNotificationCallback"] = callback;
            api.getAllLeadNotificaton();
            cache["refreshId"] = setInterval(api.getAllLeadNotificaton, 30000);
        }
    };

    api.AcknowledgeLeadRouting = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/notifications.aspx", "AcknowledgeLeadRouting", params, callback);
    };
    api.stopLeadNotifications = function () {
        if (cache["refreshId"]) {
            clearInterval(cache["refreshId"]);
        }
    };


    //--------------------------------END NOTIFICATION-------------------------------------

    //--------------------------------MOBILE-----------------------------------------------

    //end notifications
    api.updatePushNotification = function (platform, id, register) {
        var params = { "platform": platform, "idregistration": id };
        apiRequest("/ajax/mobile.aspx",
            (register) ? "RegisterPushNotification" : "UnRegisterPushNotification",
            params,
            function (result) {

            }
        );
    };
    //--------------------------------END MOBILE-------------------------------------------

    //--------------------------------MISCELLANEOUS----------------------------------------

    api.getAccounts = function (hostname, callback) {
        var params = $.extend({}, { "hostname": hostname });
        apiRequest("/ajax/misc.aspx", "GetAccounts", params, callback);
    };
    //    api.testTableValueParam = function(callback) {
    //        apiRequest("/ajax/misc.aspx", "Test", {}, callback);
    //    };

    //--------------------------------END MISCELLANEOUS------------------------------------


    //--------------------------------AUTHORIZATION----------------------------------------
    api.signUp = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "Signup", formData, function (result) {
            //saving whatever we have on signup form (user name, user last name and email so
            //when redirected back to login page we will fill in the email 
            if (result.success) {
                api.saveData("authData", formData);
            }
            callback(result);
        });
    };
    api.registerUser = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "RegisterUser", formData, function (result) {
            callback(result);
        });
    };
    api.forgotPassword = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "ForgotPassword", formData, callback);
    };

    api.logoutUser = function (callback) {
        accessToken = "";
        userDetail = null;
        apiRequest("/ajax/auth.aspx", "Logout", {}, callback);

        if (isMobile) api.saveData("persistLogin", 0);
        //api.saveData("introJS",  0);
    };

    api.loginUser = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "Login", formData, function (result) {
            if (isMobile) {
                api.saveData("persistLogin", result.success ? 1 : 0);
                accessToken = result.success ? result.token : "";
            }
          
            if((result.success) && (api.loadData("introJS") == null)){
                api.saveData("introJS",  formData.email+"^1");                    
            }else{                
                if((result.success) && !(api.loadData("introJS") === (formData.email+"^2"))) {
                    api.saveData("introJS",  formData.email+"^1");
                }
            }

            if ((result.success) && (formData.saveData || isMobile)) {
                api.saveData("authData", formData);
            }

            callback(result);
        });
    };

    //--------------------------------END AUTHORIZATION------------------------------------

    //--------------------------------SESSION STORAGE--------------------------------------
    api.saveSessionData = function (k, v) {
        try {
            if (window.sessionStorage) {
                v = JSON.stringify(v);
                if (v)
                    window.sessionStorage.setItem(k, v);

                else
                    window.sessionStorage.removeItem(k);
                return true;
            }
        } catch (ex) {
            console.log(ex);
        }

        return false;
    };

    api.loadSessionData = function (k) {
        var data = JSON.parse(window.sessionStorage.getItem(k));
        if (data) {
            try {
                return apiDeserialize(data);
            } catch (ex) {
                console.log(ex);
            }
        }
        return null;
    };
    //    api.getSessionDataSignature = function (k) {
    //        var data = api.loadSessionData(k);
    //        if (data) {

    //            return data["Signature"] || null;
    //        }
    //        return null;

    //    };
    //--------------------------------END SESSION STORAGE----------------------------------

    //--------------------------------LOCAL STORAGE----------------------------------------
    api.saveData = function (k, v) {
        try {
            v = JSON.stringify(v);

            if (v)
                if (localStorage)
                    localStorage.setItem(k, v);
                else
                    $.cookie(k, v);
            else
                if (localStorage)
                    localStorage.removeItem(k);
                else
                    $.removeCookie(k);
        } catch (ex) {
            console.log(ex);
        }
    };

    api.loadData = function (k) {
        return JSON.parse(localStorage.getItem(k)) || JSON.parse($.cookie(k) || 'null');
    };

    api.persistLogin = function () {
        return ((api.loadData("persistLogin") == 1) && (isMobile)) ? api.loadData('authData') : null;
    };

    //--------------------------------END LOCAL STORAGE---------------------------------

    api.getEditableURL = function (page, action) {
        return host + "/ajax/" + page + ".aspx?action=" + action;
    };







    /*api.uploadCSVContact = function (formData, filedata, callback) {
    //for formData - expected parameter is IdContactGroup - must keep the same case as it is not 
    //processed in the standard ajax file!!
    var params = $.extend({ type: "contact" }, formData);
    apiUpload(params, filedata, callback);
    };*/



    //---------------------------EMAIL-----------------------------------------------
    api.emailLeads = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/email.aspx", "Email", params, callback);
    };
    //-----------------------END EMAIL-----------------------------------------------


    //---------------------------WEBSITE SETUP FUNCTIONALITY-----------------------
    //step 1
    api.generateIdWebsite = function (formData, callback, spinnerTarget, spinnerEl) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "GenerateIdWebsite", params, callback, false, spinnerTarget, spinnerEl);
    };
    //step 2
    api.configureAdminSetup = function (formData, callback, spinnerTarget, spinnerEl) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "ConfigureAdminSetup", params, callback, false, spinnerTarget, spinnerEl);
    };
    //step 3
    api.completeBetaSiteSetup = function (formData, callback, spinnerTarget, spinnerEl) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "CompleteBetaSiteSetup", params, callback, false, spinnerTarget, spinnerEl);
    };
    //step 4
    api.completeBetaSiteCMSSetup = function (formData, callback, spinnerTarget, spinnerEl) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "CompleteBetaSiteCMSSetup", params, callback, false, spinnerTarget, spinnerEl);
    };
    //-----------------------END WEBSITE SETUP FUNCTIONALITY-----------------------


    //---------------------------UTILITY-----------------------------------------------
    api.checkDomainNames = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "CheckDomainNames", params, callback, false, spinnerTarget, spinnerEl);
    };
    api.getEmailRecipientsCount = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "GetEmailRecipientsCount", params, callback);
    };
    api.previewTemplate = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "PreviewEmailTemplate", params, callback, false, spinnerTarget, spinnerEl);
    };
    api.sendTestEmail = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "SendTestEmail", params, callback, false, spinnerTarget, spinnerEl);
    };
    api.previewGeneratedTemplate = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "PreviewGeneratedTemplate", params, callback, false, spinnerTarget, spinnerEl);
    };
    api.generateTemplate = function (formData, callback) {
        var params = $.extend({ width: 600 }, formData);
        apiRequest("/ajax/utility.aspx", "GenerateTemplate", params, callback);
    };
    api.convertToImageAndUpload = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "ConvertToImageAndUpload", params, callback, false, spinnerTarget, spinnerEl);
    };

    api.processPdfBrochure = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "ProcessPdfBrochure", params, callback, false, spinnerTarget, spinnerEl);
    };
    api.sharePdfBrochure = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "SharePdfBrochure", params, callback, false, spinnerTarget, spinnerEl);
    };
    api.emailPdfBrochure = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "EmailPdfBrochure", params, callback, false, spinnerTarget, spinnerEl);
    };

    api.getCampaignEmailById = function (formData, callback, spinnerTarget, spinnerEl) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "GetCampaignEmailById", params, callback, false, spinnerTarget, spinnerEl);
    };

    //testing listing alerts

    api.previewListingAlertResults = function (formData, spinnerTarget, spinnerEl, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/utility.aspx", "PreviewListingAlertResults", params, callback, false, spinnerTarget, spinnerEl);
    };

    //-----------------------END UTILITY-----------------------------------------------
    //-----------------------REALPLUS------------------------------------------------

    api.getRealplusCustomerCounts = function (formData, callback) {
        var refresh = (typeof formData.forcerefresh === "underfined") ? false : formData.forcerefresh;
        if (api.getViewCache("realpluscustomercounts") && !refresh) {
            callback(api.getViewCache("realpluscustomercounts"));
        } else {
            $.ajax({
                async: false,
                //url: "http://rpred1.airpear.net/RealPlusPro/listingActivity/customerCounts?agentID=8121",
                //url: "http://rpred1.airpear.net/RealPlusPro/listingActivity/customerCounts?agentID=4271",
                url: host + "includes/data/realplusdata.txt",
                type: "GET",
                //dataType: "jsonp",
                dataType: "json", //! return to JSONP once query rpred1 call
                cache: false
            }).success(function (result) {
                api.setViewCache("realpluscustomercounts", result);
                callback(result);
            }).error(function (err) {
                console.log(err);
            });
        }
    };

    api.getRealplusCustomer = function (formData, callback) {
        var refresh = (typeof formData.forcerefresh === "underfined") ? false : formData.forcerefresh;
        if (api.getViewCache("realpluscustomer" + formData.userID) && !refresh) {
            callback(api.getViewCache("realpluscustomer" + formData.userID));
        } else {
            $.ajax({
                async: false,
                url: "http://rpred1.airpear.net/RealPlusPro/listingActivity?userID=" + formData.userID,
                type: "GET",
                dataType: "jsonp",
                cache: false
            }).success(function (result) {
                api.setViewCache("realpluscustomer" + formData.userID, result);
                callback(result);
            }).error(function (err, ajaxOptions, thrownError) {

            });
        }
    };

    //-----------------------END REALPLUS----------------------------------------------------------


    api.apiUpload = function (params, filedata, callback) {
        $.ajax({
            //url: 'UploadHandler.ashx?' + $.param(params),
            url: 'http://localhost:9411/processZillowTechConnectNotification', //'http://localhost:5050/save'
            type: 'POST',
            data: filedata,
            dataType: 'json',
            success: function (response) {
                callback(response);
            }
        }).error(function (err, ajaxOptions, thrownError) {
            console.log(err);
        });
    };
    api.getRssFeed = function (data, callback) {
        //this will be changed - for now hardcoding service url 
        var url = data.url;
        var icon = data.icon;
        var iconclass = data.iconclass;
        $.ajax({
            type: "GET",
            //"https://fileservice.crm.gabriels.net/rssfeed?url=" + encodeURIComponent(url),
            url: "https://amwtv8f76f.execute-api.us-east-1.amazonaws.com/Production/rssfeed?url=" + encodeURIComponent(url),  
            dataType: 'json',
            error: function (err) {
                console.log('api.getRssFeed: Unable to load feed, Incorrect path or invalid feed');
                console.log(err);
                callback({ Status: false, Data: null });
            },
            success: function (response) {                
                if (response.length>0) {
                    var values = $.map(response, function (item) {
                        var thumbnail = {};
                        if (item["media:content"]) {                            
                            thumbnail["title"] = item["media:content"][0]["media:title"][0];
                            thumbnail["url"] = item["media:thumbnail"][0]["$"]["url"];
                        } else {
                            thumbnail = null;
                        }

                        return {
                            iconclass: iconclass,
                            icon: icon,
                            author: item["dc:creator"],
                            description: item.description,
                            link: item.link,
                            publishedDate: item.pubDate,
                            title: item.title,
                            thumbnail: thumbnail
                        };
                    });
                }
                console.log(values);
                callback({ Status: true, Data: values });
            }
        });

    };

    function apiDeserialize(result) {
        var start = new Date().getTime();
        try {
            if (result["SerializedProperties"]) {
                var properties = result.SerializedProperties;
                var parsedData = $.map(result.Data.serializedObjectArr, function (ele, ind) {
                    var list = new Array();
                    var obj = {};
                    $.each(ele, function (i, value) {
                        obj[properties[i]] = value;
                    });
                    list.push(obj);
                    return list;
                });
                result.Data.deSerializedObjectArr = parsedData;
            }
        } catch (ex) {
            console.log(ex);
        }
        var end = new Date().getTime();
        var time = end - start;
        return result;
    }
    function apiRequest(url, action, params, callback, sync, spinnerTarget, spinnerEl) {
        // Add UI Loading Logic -- e.g. Add Spinning
        if (spinnerTarget && spinnerEl) {
            spinnerTarget.append(spinnerEl);
        }
        return $.ajax({
            async: (sync) ? false : true,
            url: host + url,
            type: "POST",
            dataType: "json",
            data: {
                "token": accessToken,
                "action": action,
                "params": JSON.stringify(params)
            }
        }).success(function (result) {
            callback(result);
        }).error(function (err, ajaxOptions, thrownError) {
            console.log(action);
            console.log(thrownError);
            if (isMobile && err.status == 503) {
                //unauthorized user - the authentication failed
                api.loginUser(api.loadData("authData"), function (result) {
                    if (result.success) {
                        //then try to call one more time the current request
                        apiRequest(url, action, params, callback, sync);
                    }
                });
            }
            else if (err.status == 503) {
                if (action == "ViewAllNotifications") {
                    clearInterval(cache["refreshId"]);
                } else {
                    console.log(window.location.pathname);
                    var redirectUrl = window.location.pathname;
                    window.location.href = "/home" + "?redirectUrl=" + redirectUrl.substr(1);

                }

            }
        }).complete(function () {
            // Add UI Unloading Logic - e.g. Remove Spinning

            if (spinnerTarget && spinnerEl) {
                spinnerTarget.find(spinnerEl).remove();
            }
        });
    }

    
    return api;
});