define(["mustache", "uimanager", "api", "mobile", "config", "modals/showing-manager", "modals/generate-brochure", "modals/upload-protected-manager", "modals/deal-manager", "backbone"],
 function (Mustache, UIManager, api, mobile, config, showingManager, generateBrochure, protectedUpload, dealManager) {
     return Backbone.View.extend({
         el: "#mainContentView",

         initialize: function (options) {
             api.setViewCache("idListing", options["id"]);

             api.setViewCache("view", options["view"]);
             api.setViewCache("addressDisplay", null);
             api.setViewCache("channel", null);
             api.setViewCache("sumDoc", 0);
             api.setViewCache("agentContactInfo", null);
             api.setViewCache("agentContactInfoCustom", null);
             this.render(options);
         },

         render: function (options) {
             api.getAgentContactInfo({}, function (response) {
                 if (response.Status) {
                     api.setViewCache("agentContactInfo", response.Data.agentContactInfo);
                 }
             });
             var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];

             var listingType = ListingTypeEnum.ACTIVE;
             if (options["id"].indexOf("expired") > -1) {
                 listingType = ListingTypeEnum.EXPIRED;
             } else if (options["id"].indexOf("pocket") > -1) {
                 listingType = ListingTypeEnum.POCKET;
                 api.setViewCache("idListing", options["id"].split("-pocket")[0]);
             }
             else if (options["id"].indexOf("offline") > -1) {
                 listingType = ListingTypeEnum.OFFLINE;
                 api.setViewCache("idListing", options["id"].split("-offline")[0]);
             } else {
                 listingType = ListingTypeEnum.ACTIVE;
             }

             api.setViewCache("listingType", listingType);
             this.$el.html(UIManager.getTemplate({ template: "listingdetail",
                 data: $.extend({}, { listingType: listingType, wrappedTypeDisplay: function () {
                     return function (text, render) {
                         var type = render(text);
                         if (type == 1) {
                             return "Listings";
                         } else if (type == 2) {
                             return "Expired Listings";
                         } else if (type == 3 || type == 4) {
                             return "Pocket Listings";
                         }
                     };
                 },
                     wrappedDataRef: function () {
                         return function (text, render) {
                             var type = render(text);
                             if (type == 1) {
                                 return "listingmanager";
                             } else if (type == 2) {
                                 return "expiredlistingmanager";
                             } else if (type == 3) {
                                 return "pocketlistingmanager";
                             } else if (type == 4) {
                                 return "offlinelistingmanager";
                             }
                         };
                     }

                 },
                options)
             }));

             UIManager.formatView(this);
             api.getListing({ "idlisting": api.getViewCache("idListing"), type: api.getViewCache("listingType") }, function (response) {
                 if (response.Status) {
                     var listingResult = response.Data.listing;
                     var showingPermissions;

                     if (api.getUserType() == "Broker" ||
                        (listingResult.IdAgents != "" && listingResult.IdAgents.indexOf(api.getIdUser()) > -1)) {
                         showingPermissions = PermissionsEnum.FULL;
                     } else {
                         showingPermissions = PermissionsEnum.READONLY;
                     }

                     if (api.getViewCache("listingType") == ListingTypeEnum.POCKET ||
                         api.getViewCache("listingType") == ListingTypeEnum.OFFLINE) {
                         showingPermissions = PermissionsEnum.NONE;
                     }
                     if (listingResult.AgentDirectoryNames) {
                         listingResult.AgentDirectoryNames = listingResult.AgentDirectoryNames.join(", ");
                     }
                     var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: $.extend({}, { enablePropertyWebsite: config.enablePropertyWebsite }, listingResult) });

                     $("#dataListing").html(listinghtml);
                     var file = new protectedUpload({ IdSource: api.getViewCache("idListing"),
                         IdFileType: FileTypeEnum.LISTING,
                         "displayFilesEle": $("#dataListing").find("#Docs")
                     });
                     api.setViewCache("file", file);
                     api.getViewCache("file").getFiles();
                     var listingData = { Channel: listingResult.Channel,
                         IdListing: api.getViewCache("idListing"),
                         Thumbnail: listingResult.PropertyThumbnail,
                         Title: listingResult.AddressDisplay,
                         IdAgents: listingResult.IdAgents,
                         ListingAgentEmail: listingResult.AgentDirectoryEmails
                     };

                     console.log(listingData);
                     if (showingPermissions != PermissionsEnum.FULL) {
                         $("#btn_addShowing").parent().hide();
                     }
                     if (showingPermissions == PermissionsEnum.NONE) {
                         $("#btn_printShowing").parent().hide();
                     }

                     showingManager.render($("#dataListing"), $.extend({}, { Permissions: showingPermissions }, listingData));
                     api.setViewCache("channel", listingResult.Channel);
                     api.setViewCache("addressDisplay", listingResult.AddressDisplay);
                     api.setViewCache("propertyThumbnail", listingResult.PropertyThumbnail);
                     api.setViewCache("listingPrice", listingResult.PriceUnformatted);
                     api.setViewCache("listingData", listingResult);
                     api.setViewCache("agentContactInfoCustom", listingResult.ContactListingAgentInfo);
                     //preload images for "generate brochure"
                     for (i = 0; i < listingResult.Photos.length; i++) {
                         $('<img src="' + 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&Option=O&ImageUrl=' + listingResult.Photos[i].Value + '"/>');
                     };
                 }
             });
             $("body").on("change", "#Start", function () {
                 var value = $(this).val();
                 var index = timeArr.indexOf(value);

                 $("#End option").removeAttr("disabled").removeAttr("selected");
                 for (var i = 0; i < index + 1; i++) {
                     $("#End option").eq(i).attr("disabled", "disabled");
                 }
                 if (index == ($("#End option").length - 1)) $("#End option").eq(0).removeAttr('disabled').attr('selected', 'selected');
                 else $("#End option").eq(index + 1).attr('selected', 'selected');

                 $.uniform.update(".uniform");
             });


             $("body").on("mouseover", ".doc", function () {
                 $(this).find(".download").show();
             }).on("mouseout", ".doc", function () {
                 $(this).find(".download").hide();
             }).on("click", ".doc", function () {
                 var idlistingfile = $(this).data("id");
                 var isPasswordProtected = $(this).data("protected");
                 api.getViewCache("file").getFile(idlistingfile, isPasswordProtected);
             });

             $("body").on("click", ".btn-addDoc", function () {
                 api.getViewCache("file").showFileUpload();
             });

             $("body").on("refresh.protectedUpload", function () {
                 api.getViewCache("file").getFiles();
             });

             return this;
         },

         events: {
             "click #btn_addShowing": "processShowing",
             "click .btn-editShowing": "editShowing",
             "click #btn_editInstruct": "editInstruct",
             "click #btn_addDeal": "addDeal",
             "click #btn_printShowing": "printShowings",
             "click #btn_generateBrochure": "generateBrochure",
             "click #btn_propertyWebsite": "getPropertyWebsite"
         },
         getPropertyWebsite: function () {
             var modal = {};
             var idListing = api.getViewCache("idListing");
             var dispAddress = api.getViewCache("addressDisplay");

             var showSiteStatusSection = function (siteData) {
                 modal.find(".website-status").each(function () {
                     $(this).hide();
                 });
                 var processStatus = siteData.ProcessStatus;
                 modal.find(".btn-create").html("Create");
                 modal.find(".btn-create").hide();
                 switch (processStatus) {
                     case -10:
                         {
                             modal.find("div[data-status='NO_SITE']").show();
                             modal.find(".btn-create").show();
                             break;
                         }
                     case -1:
                         {
                             modal.find("div[data-status='ERROR']").show();
                             break;
                         }
                     case 0:
                     case 2:
                         {
                             modal.find("div[data-status='IN_PROGRESS']").show();
                             break;
                         }
                     case 1:
                         {
                             var websiteUrl = modal.find("a[name='WebsiteUrl']").first();
                             websiteUrl.attr("href", "http://" + siteData.WebsiteUrl);
                             websiteUrl.text(siteData.WebsiteUrl);
                             modal.find("[name='Username']").text(siteData.Username);
                             modal.find("[name='Password']").text(siteData.Password);
                             modal.find("div[data-status='SITE']").show();

                             modal.find(".btn-create").show();
                             modal.find(".btn-create").html("Recreate");

                             break;
                         }
                 }
             };

             api.getPropertyWebsite({ idlisting: idListing }, function (response) {
                 if (response.Status) {
                     var siteData = response.Data.propertyWebsite;

                     modal = UIManager.loadModal(
                         "modal-property-website",
                         $.extend({}, { title: "Property Website", IdListing: idListing, DisplayAddress: dispAddress }, siteData),
                         {},
                         function (formData, modalComplete) {
                             showSiteStatusSection({ ProcessStatus: 0 });
                             api.createPropertyWebsite($.extend({}, { idlisting: idListing, createDedicatedDomain: modal.find(".icheck").prop('checked'), domainName: modal.find("#domainname").val() }, siteData), function (data) {
                                 if (data.Status) {
                                     showSiteStatusSection(data.Data.propertyWebsite);
                                 }
                             });
                         });
                     showSiteStatusSection(siteData);

                     modal.find(".icheck").prop('checked', false);
                     modal.find(".icheck").iCheck('update');
                     modal.find("#checkDomainAvailability").hide();
                     modal.find("#availabilityStatus").hide();
                     if (!modal.loaded) {
                         var buttonDisplayed = false;
                         modal.on("click", ".btn-check-availability", function () {
                             var domainName = modal.find("#domainname").val();
                             modal.find("#availabilityStatus").show();
                             api.checkDomainNames({ "domainname": domainName },
                                 $("#availabilityStatus"),
                                 $("<i class='icon-spinner icon-spin'></i>"),
                                 function (data) {
                                     if (data.Status) {
                                         var domainList = data.Data.domainAvailabilityStatus;
                                         if (domainList[domainName]) {
                                             modal.find(".btn-create").removeClass("disabled");
                                             modal.find(".btn-check-availability").hide();
                                             buttonDisplayed = false;
                                             modal.find("#availabilityStatus").append("<i class='icon-ok'></i>");
                                         } else {
                                             modal.find(".btn-check-availability").hide();
                                             modal.find(".btn-create").addClass("disabled");
                                             buttonDisplayed = false;
                                             modal.find("#availabilityStatus").append("<i class='icon-remove'></i>");
                                         }
                                     }
                                 });
                         });
                         modal.on("keyup", "#domainname", function (e) {
                             if (buttonDisplayed) {
                                 if (this.value.length == 0) {
                                     modal.find(".btn-check-availability").hide();
                                     modal.find("#availabilityStatus").html("");
                                     buttonDisplayed = false;
                                 }
                             } else {
                                 if (this.value.length > 0) {
                                     modal.find(".btn-check-availability").show();
                                     buttonDisplayed = true;
                                 }
                             }

                         });
                         modal.on("click", "#domainname", function (e) {
                             this.value = "";
                             modal.find("#availabilityStatus").html("");
                             modal.find(".btn-check-availability").hide();
                             modal.find(".btn-create").addClass("disabled");
                             buttonDisplayed = false;
                         });

                         modal.on('ifChecked', '.icheck', function (e) {
                             modal.find(".btn-create").addClass("disabled");
                             modal.find("#checkDomainAvailability").show();
                             modal.find(".btn-check-availability").hide();
                         });
                         modal.on('ifUnchecked', '.icheck', function (e) {
                             modal.find(".btn-create").removeClass("disabled");
                             modal.find("#checkDomainAvailability").hide();
                         });

                     }
                     modal.modal("show");
                 }
             });
         },

         processShowing: function () {
             showingManager.showAddShowing();
         },

         editShowing: function (e) {
             var id = $(e.currentTarget).data("id");
             showingManager.editShowing(id);
         },

         editInstruct: function () {
             showingManager.editInstruct();
         },

         addDeal: function () {
             dealManager.addDeal({ Channel: api.getViewCache("channel"), DisplayAddress: api.getViewCache("addressDisplay"),
                 IdListing: api.getViewCache("idListing"),
                 PropertyThumbnail: api.getViewCache("propertyThumbnail"),
                 ListingPrice: api.getViewCache("listingPrice"),
                 source: "listingdetailview"
             });
         },

         printShowings: function () {
             var content = showingManager.printShowings(api.getViewCache("addressDisplay"), window.document.domain);
             var printShowingWindow = window.open("", 'printShowing', "width=750, height=750, scrollbars=yes");
             printShowingWindow.document.write(content);
         },

         generateBrochure: function () {
             generateBrochure.render(api.getViewCache("listingData"), api.getViewCache("agentContactInfo"), api.getViewCache("agentContactInfoCustom"));
         }
     });
 });