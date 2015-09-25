define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/showing-manager", "modals/generate-brochure", "modals/upload-protected-manager", "modals/deal-manager", "backbone", "sampling"],
 function (Mustache, UIManager, AddonManager, api, mobile, config, showingManager, generateBrochure, protectedUpload, dealManager) {
     return Backbone.View.extend({
         el: "#mainContentView",

         initialize: function (options) {
             var me = this;
             AddonManager.getAddon(options.view, options, function (addon) {
                 api.setViewCache("addon", addon);
                 api.setViewCache("idListing", options["id"]);
                 api.setViewCache("view", options["view"]);
                 api.setViewCache("addressDisplay", null);
                 api.setViewCache("channel", null);
                 api.setViewCache("sumDoc", 0);
                 api.setViewCache("agentContactInfo", null);
                 api.setViewCache("agentContactInfoCustom", null);
                 me.render(options);
             });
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
             $("#btn_propertyWebsite").parent().hide();
             var getListingImpressions = $.proxy(this.getListingImpressions, this);
             var buildRawXmlList = $.proxy(this.buildRawXmlList, this);
             UIManager.formatView(this);
             api.getListing({ "idlisting": api.getViewCache("idListing"), type: api.getViewCache("listingType") }, function (response) {
                 if (response.Status) {
                     var listingResult = response.Data.listing;

                     api.getListingRawDataById({ "idlisting": api.getViewCache("idListing") }, function (rawDataResponse) {

                         api.setViewCache("rawData", rawDataResponse);
                         console.log(rawDataResponse);


                         var showingPermissions;
                         var adminOrListingAgent = false;
                         
                         if (listingResult.IdAgents && listingResult.IdAgents != '') {
                             adminOrListingAgent = (api.getUserType() == "Broker" || listingResult.IdAgents.indexOf(api.getIdUser()) > -1);
                         }
                         if (adminOrListingAgent) $("#btn_propertyWebsite").parent().show();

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
                         var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: $.extend({}, { enablePropertyWebsite: adminOrListingAgent && config.enablePropertyWebsite }, listingResult) });



                         $("#dataListing").html(listinghtml);
                         if (rawDataResponse["Status"] != false) {
                             $("#listingDetailsCrest").show();
                             buildRawXmlList(rawDataResponse, $("#listingDetailsCrest").find(".box-content"), true);
                         }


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

                         listingResult = $.extend({}, api.getViewCache("addon").parseRawData(), listingResult);
                         console.log(listingResult);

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



                         if (listingResult.IsBrokerListing && config.enableListingImpression && showingPermissions == PermissionsEnum.FULL) {
                             getListingImpressions();
                         }


                         //preload images for "generate brochure"
                         for (i = 0; i < listingResult.Photos.length; i++) {
                             $('<img src="' + 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&Option=O&ImageUrl=' + listingResult.Photos[i].Value + '"/>');
                         };


                     });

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
             "click #btn_propertyWebsite": "getPropertyWebsite",
             "click #btn_printSellerReport": "printSellerReport"
         },

         buildRawXmlList: function (jsonObj, container, isRootNode) {
             var buildRawXmlList = $.proxy(this.buildRawXmlList, this);

             var cont = $('<ul/>');
             if (isRootNode) {
                 cont.attr("id", "list");
             }
             $.each(jsonObj, function (key, value) {
                 var el = $('<li/>');

                 if (jsonObj[key] !== null && typeof (jsonObj[key]) == "object") {
                     el.html(key);
                     el.append(buildRawXmlList(value, el, false));
                 } else {
                     el.html(key + " = " + value);
                 }
                 cont.append(el);
             });
             container.append(cont);
             $('#list').sapling();
             //or
             //$('#list').sapling({ animation: true });

         },
         getListingImpressionsPieChartData: function () {
             api.getlistingImpressionsReportData({ IdListing: api.getViewCache("idListing"), Mode: 1 }, function (response) {
                 if (response.Status) {
                     var listingImpressionsData = response.Data.listingImpressionsReportData.Impressions;

                     var chartData = listingImpressionsData.filter(function (ele) {
                         return (new Date(ele.Date)).getFullYear() == (new Date()).getFullYear(); //this year data?
                     });
                     console.log(chartData);
                     if (chartData.length) {
                         var arrayResultsData = [["Website", 'Results Page Impressions']];
                         $.each(chartData[0].SitesResultPageImpressions, function (ind, ele) {
                             var temp = [];
                             temp.push(ele.Key.WebsiteName);
                             temp.push(ele.Value);
                             arrayResultsData.push(temp);
                         });

                         var arrayDetailsData = [["Website", 'Detail Page Impressions']];
                         $.each(chartData[0].SitesDetailPageImpressions, function (ind, ele) {
                             var temp = [];
                             temp.push(ele.Key.WebsiteName);
                             temp.push(ele.Value);
                             arrayDetailsData.push(temp);
                         });

                         require(["goog!visualization,1,packages:[corechart]"], function () {

                             var dataResults = google.visualization.arrayToDataTable(arrayResultsData);
                             var chartResults = new google.visualization.PieChart(document.getElementById('ResultImpressionsChart'));
                             chartResults.draw(dataResults, { title: 'Result Page Impressions' });


                             var dataDetails = google.visualization.arrayToDataTable(arrayDetailsData);
                             var chartDetails = new google.visualization.PieChart(document.getElementById('DetailImpressionsChart'));
                             chartDetails.draw(dataDetails, { title: 'Details Page Impressions' });

                         });
                     }

                 }
             }, $("#Charts"), $("<i class='icon-spinner icon-spin'></i>Loading Charts..."));
         },
         getListingImpressionsChart: function () {
             var type = $("#chartType").val();
             var chartData = api.getViewCache(type);
             require(["goog!visualization,1.1,packages:[bar]"], function () {
                 var chartDataFormatted = google.visualization.arrayToDataTable(chartData.data);
                 var chart = new google.charts.Bar(document.getElementById('ImpressionsChart'));
                 chart.draw(chartDataFormatted, google.charts.Bar.convertOptions(chartData.options));
             });
         },
         getListingImpressions: function () {
             //var getListingImpressionsPieChartData = $.proxy(this.getListingImpressionsPieChartData, this);
             var getListingImpressionsChart = $.proxy(this.getListingImpressionsChart, this);
             api.getlistingImpressionsReportData({ IdListing: api.getViewCache("idListing"), Mode: 2 }, function (response) {
                 if (response.Status) {
                     var listingImpressionsData = response.Data.listingImpressionsReportData.Impressions;

                     var listingLeadData = response.Data.listingImpressionsReportData.LeadData;
                     var leadCount = listingLeadData.length;
                     $.each(listingLeadData, function (ind, ele) {
                         ele["LeadStatusName"] = getKeyByValue(api.getLeadStatus(), ele["LeadStatus"]);
                     });

                     var sites = response.Data.listingImpressionsReportData.Sites;
                     var dates = response.Data.listingImpressionsReportData.reportDates;

                     var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
                     var subtitleDateRange = "";

                     if (dates.length > 0) {
                         var reportFirstDate = new Date(dates[0]);
                         var reportLastDate = new Date(dates[dates.length - 1]);
                         if (dates.length == 1) {
                             subtitleDateRange = monthNames[reportFirstDate.getMonth()] + ", " + reportFirstDate.getFullYear();
                         } else {
                             subtitleDateRange = monthNames[reportFirstDate.getMonth()] + ", " + reportFirstDate.getFullYear() + " - " + monthNames[reportLastDate.getMonth()] + ", " + reportLastDate.getFullYear();
                         }
                     }

                     var resultChartData = [];
                     var detailChartData = [];
                     sites.unshift('Report Date');

                     var columnNumber = sites.length;

                     resultChartData.push(sites);
                     detailChartData.push(sites);
                     /*if (listingImpressionsData.length > 1) {
                     listingImpressionsData.pop();
                     }*/
                     $.each(listingImpressionsData, function (ind, ele) {
                         var d = new Date(ele["Date"]);
                         ele["DisplayDate"] = monthNames[d.getMonth()] + ", " + d.getFullYear();

                         ele["ResultPageRateIncreased"] = (ele["ResultPageImpTotalRate"] > 0);
                         ele["DetailPageRateIncreased"] = (ele["DetailPageImpTotalRate"] > 0);
                         ele["ClickThroughsRateIncreased"] = (ele["ClickThroughsTotalRate"] > 0);

                         var tempDetail = new Array(columnNumber);
                         var tempResult = new Array(columnNumber);

                         tempResult[0] = ele["DisplayDate"];

                         $.each(ele["SitesResultPageImpressions"], function (ind, ele) {
                             tempResult[ind + 1] = ele.Value;
                         });
                         resultChartData.push(tempResult);


                         tempDetail[0] = ele["DisplayDate"];
                         $.each(ele["SitesDetailPageImpressions"], function (ind, ele) {
                             tempDetail[ind + 1] = ele.Value;
                         });
                         detailChartData.push(tempDetail);

                     });

                     api.setViewCache("resultChart", { data: resultChartData, options: { chart: { title: 'Total Views - Search Result',
                         subtitle: subtitleDateRange
                     },
                         legend: { position: 'none'} //top and bottom are not supported 
                     }
                     });

                     api.setViewCache("detailChart", { data: detailChartData, options: { chart: { title: 'Total Views - Details Page',
                         subtitle: subtitleDateRange
                     },
                         legend: { position: 'none'} //top and bottom are not supported 
                     }
                     });

                     var impressions = listingImpressionsData.filter(function (ele) {
                         if (dates.length > 1) {
                             return (new Date(ele.Date)).getMonth() == (new Date()).getMonth() - 1;
                         } else {
                             return (new Date(ele.Date)).getMonth() == (new Date()).getMonth();
                         }
                     });

                     var html = UIManager.getTemplate({ path: "misc/", template: "impressions", data: { Leads: listingLeadData, Impressions: impressions} });

                     $("#Impressions").html(html);
                     $("#Impressions").find("#lbl_count").html(leadCount);
                     $(".uniform").uniform();

                     $("body").on("change", "#chartType", function () {
                         getListingImpressionsChart();
                     });
                     getListingImpressionsChart();

                 }


             }, $("#Impressions"), $("<i class='icon-spinner icon-spin'></i>Loading Listing Impressions..."));
         },
         printSellerReport: function () {
             var modal = UIManager.loadModal("modal-seller-report", {}, {});
             modal.modal("show");
         },
         getPropertyWebsite: function () {
             var modal = {};
             var idListing = api.getViewCache("idListing");
             var dispAddress = api.getViewCache("addressDisplay");
             var tempParts = dispAddress.split(",");
             var domainSuggested = "";
             if (tempParts.length > 0) {
                 domainSuggested = tempParts[0].replace(/\s+/g, "-").toLowerCase() + ".com";
             }
             //TODO: should we first validate the domain name?
             var showSiteStatusSection = function (siteData, message) {
                 console.log(siteData);
                 console.log(message);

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

                             if (siteData.DedicatedDomain) {
                                 websiteUrl.attr("href", "http://" + siteData.DedicatedDomain);
                                 websiteUrl.text(siteData.DedicatedDomain);
                                 modal.find("#customDomain").show();

                                 var internalUrl = modal.find("a[name='InternalUrl']").first();
                                 internalUrl.attr("href", "http://" + siteData.WebsiteUrl);
                                 internalUrl.text(siteData.WebsiteUrl);
                             } else {
                                 //                                 if (message.indexOf("CreateDedicatedDomainError") > -1) {
                                 //                                     //the dedicated domain can be empty cause it was an error in utility (should we display an error...)
                                 //                                     console.log(message);
                                 //                                 }
                                 modal.find("#customDomain").hide();

                                 websiteUrl.attr("href", "http://" + siteData.WebsiteUrl);
                                 websiteUrl.text(siteData.WebsiteUrl);
                             }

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
                 //if (response.Status) {
                 var siteData = response.Data.propertyWebsite;

                 modal = UIManager.loadModal(
                         "modal-property-website",
                         $.extend({}, { title: "Property Website", IdListing: idListing, DisplayAddress: dispAddress, DomainName: domainSuggested }, siteData),
                         {},
                         function (formData, modalComplete) {
                             showSiteStatusSection({ ProcessStatus: 0 });

                             api.createPropertyWebsite($.extend({}, { listingtype: api.getViewCache("listingType"), idlisting: idListing, createDedicatedDomain: modal.find(".icheck").prop('checked'), domainName: modal.find("#domainname").val() }, siteData), function (data) {
                                 showSiteStatusSection(data.Data.propertyWebsite, data.Data.Message);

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
                                             modal.find("#availabilityStatus").append("<i class='icon-ok green'></i>");
                                         } else {
                                             modal.find(".btn-check-availability").hide();
                                             modal.find(".btn-create").addClass("disabled");
                                             modal.find("#availabilityStatus").append("<i class='icon-remove red'></i>");
                                         }
                                     } else {
                                         modal.find(".btn-check-availability").hide();
                                         modal.find(".btn-create").addClass("disabled");

                                         if (data.Message == "TLDError") {
                                             modal.find("#availabilityStatus").append("<i class='icon-remove red'></i> <span style='font-size:0.8em'> *Limit top level domain to .com, .us or .info!</span>");
                                         } else {
                                             modal.find("#availabilityStatus").append("<i class='icon-remove red'></i>");
                                         }
                                     }
                                 });
                     });

                     modal.on("click", "#domainname", function (e) {
                         //this.value = "";
                         modal.find("#availabilityStatus").html("");
                         modal.find(".btn-check-availability").hide();
                         modal.find(".btn-create").addClass("disabled");
                         modal.find(".btn-check-availability").show();
                         buttonDisplayed = false;
                     });

                     modal.on('ifChecked', '.icheck', function (e) {
                         modal.find(".btn-create").addClass("disabled");
                         modal.find("#checkDomainAvailability").show();
                         modal.find(".btn-check-availability").show();
                     });
                     modal.on('ifUnchecked', '.icheck', function (e) {
                         modal.find(".btn-create").removeClass("disabled");
                         modal.find("#checkDomainAvailability").hide();
                     });

                 }
                 modal.modal("show");
                 //}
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