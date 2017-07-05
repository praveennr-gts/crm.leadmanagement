define(["uimanager", "api", "config", "addonmanager","intro", "backbone" ], function (UIManager, api, config, AddonManager, introJs) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            //console.log(config);
            api.getLeadStatus();
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                me.render(options);
                api.setViewCache("selectedActivities", [ActivityTypeEnum.CALLED, ActivityTypeEnum.EMAILSENT]);
            });
        },

        render: function (options) {

            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
               // console.log("leadtype");
               // console.log(api.getLeadType());
                this.renderBrowser(options);
                
            }

            return this;
        },

        renderBrowser: function (options) {
            var view = this;
            var adminMode = (api.getUserType() == "Broker");
            var getUpcomingEvents = $.proxy(this.getUpcomingEvents, this);
            var getCountChart = $.proxy(this.getCountChart, this);
            var getActivityChart = $.proxy(this.getActivityChart, this);
            var getLeadMessage = $.proxy(this.getLeadMessage, this);
            var loadTab = $.proxy(this.loadTab, this);
            var getNewListings = $.proxy(this.getNewListings, this);
            var getRsvpEvents = $.proxy(this.getRsvpEvents, this);
            var getRssFeed = $.proxy(this.getRssFeed, this);
            var getYapmoFeed = $.proxy(this.getYapmoFeed, this);
            var showListingAlertWidget = $.proxy(this.showListingAlertWidget, this);
            var $el = this.$el;
                       
                       
            require(["goog!visualization,1,packages:[corechart]"], function () {
                options = $.extend({}, config, options, { AdminMode: adminMode });
                //
                //options["test"] = true;
               // console.log(options);
                $el.html(UIManager.getTemplate({ template: "dashboard", data: options }));
                showListingAlertWidget();                
                getYapmoFeed();
                getUpcomingEvents();
                getLeadMessage();               
                api.getViewCache("addon").getFollowUps(); //gts users
                
                api.getViewCache("addon").init(loadTab);
                getNewListings();
                getRsvpEvents();
                getRssFeed();
                UIManager.formatView(view);               

                $el.find(".title").first().append('<span style="font-size: 16px;vertical-align: middle;margin-top: 12px; cursor: pointer;"  class="introTrigger-btn icon icon-info-sign"></span>');
               
                /*if(api.loadData("introJS") !=null){
                    if(parseInt(api.loadData("introJS").split("^")[1]) == 1) {
                        introJs().start(); 
                        //console.log("Check value: "+ api.loadData("introJS").split("^")[0] + "^2");
                        api.saveData("introJS" , api.loadData("introJS").split("^")[0] + "^2");
                    }
                }*/
                $("body").on('click', '[data-toggle=crm-buttons]', function (e) {
                    var $btn = $(e.target);
                    var $btngroup = $(e.currentTarget);
                    
                    var name;

                    if (!$btn.hasClass('btn')) $btn = $btn.closest('.btn');
                    name = $btn.find("input[type=radio]").attr("name");
                   
                    if ($btn.hasClass("active")) return false;
                    else {
                        $btngroup.find("input[type=radio]").prop("checked", false);
                        $btn.find("input[type=radio]").prop("checked", true);
                        $btngroup.find(".active").removeClass("active");
                        $btn.addClass("active");
                        $btngroup.data("action")();
                        e.preventDefault();
                    }
                });
            });
           
            $("body").on('click', "#dashboardTabs li > a", loadTab);

            var loadEvents = $.proxy(this.loadEvents, this);

            $("body").on('click', ".btn-rsvp", function (e) {
                var btn = $(e.currentTarget);
                var id = btn.data("id");
                api.acknowledgeRsvpEvent({ IdRsvpEvent: id }, function (response) {
                    if (response.Status) {
                        var nRow = btn.closest("tr")[0];
                        var myTable = $("#rsvpEvents table").DataTable();
                        var aData = api.getViewCache("rsvpEvents").filter(function (data) {
                            return data.IdRSVPEvent == id;
                        });
                        var data = aData[0];
                        data["IsConfirmed"] = 'Y';
                        data["ConfirmedParticipantCount"] += 1;
                        myTable.row(nRow).data(aData[0]).draw();
                        loadEvents();
                        Growl.success({
                            title: "Confirming RSVP Event",
                            text: "Confirming RSVP Success."
                        });
                    } else {
                        Growl.error({
                            title: "Confirming RSVP Event Error",
                            text: "Confirming RSVP Event failed. Please retry."
                        });
                    }
                });
            });
        },

        renderMobile: function (options) {
            var adminMode = (api.getUserType() == "Broker");

            options = $.extend({}, config, options, { AdminMode: adminMode });
            this.$el.html(UIManager.getTemplate({ template: "dashboard", data: options }));

            this.getUpcomingEvents();
            api.getViewCache("addon").init(loadTab);
            this.getLeadMessage();


            UIManager.formatView(this);

            //custom button-group click event for accelerating mobile devices
            $("body").on('click', '[data-toggle=crm-buttons]', function (e) {
                var $btn = $(e.target);
                var $btngroup = $(e.currentTarget);

                if (!$btn.hasClass('btn')) $btn = $btn.closest('.btn');
                $btngroup.find("input[type=radio]").prop("checked", false);
                $btn.find("input[type=radio]").prop("checked", true);
                $btngroup.find(".active").removeClass("active");
                $btn.addClass("active");
                getCountChart();
                e.preventDefault();
            });
            $("body").on('click', "#dashboardTabs li > a", loadTab);
        },

        events: {
            "click .btn-lead-detail": "navigateToDetail",
            "click .btn-contact-detail": "navigateToDetail",
            "click .btn-listing-detail": "navigateToDetail",
            "click .listing-title": "openListingUrl",
            "click .leadstatus": "navigateToLead",
            "click #btnMore": "getLeadMessage",
            "click #btnViewCalendar": "navigateToCalendar",
            //"click #dashboardTabs li > a": "loadTab",
            "click .events": "loadEvents",
            "click #btnCompleted": "completeEvent",
            "click .btn-rsvp": "acknowledgeRsvpEvent",
            "click .hotspot-btn": "introHotspot",
            "click .introTrigger-btn": "introTrigger",            
            "click #btn_test": "testZillowConnect", //"testCustomSqlType"
            "click .btn-campaign-detail": "navigateToDetail"
        },

        showListingAlertWidget: function () {
            var tableDefaults = {
                "autoWidth": false,
                "lengthChange": false,
                "iDisplayLength": 5,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"p>"
            };

            var listTableConfig = $.extend(tableDefaults, {
                "ajax": function (data, callback) {
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.LISTINGSEARCH }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaigns;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "DateCreated", "width": "145px" },
                    { "data": null, "width": "105px" },
                    { "data": null, "width": "65px" }

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2,3] }

                ],
                "rowCallback": function (nRow, aData) {
                    //TODO: Refactor Into NavigateManager
                  
                    $('td:eq(0)', nRow).html('<a class="btn-campaign-detail" data-id="'+aData.Id+'">' + aData.Name + '</a><br/><a class="btn-lead-detail" data-id='+aData.IdLead+'><i class="icon-user icon-xsmall" style="color:#6db9f0"></i> ' + aData.LeadName + "</a>");


                    var openedratio = ((aData.EmailOpened / aData.EmailSent) * 100).toFixed();
                    var clickedratio = ((aData.EmailClicked / aData.EmailSent) * 100).toFixed();
                    $('td:eq(2)', nRow).html('<div class="progress tip" title="' + aData.EmailOpened + ' Opened, ' + aData.EmailClicked + ' Clicked"><div class="progress-bar progress-blue" data-percent="' + openedratio + '" style="width: ' + openedratio + '%"></div><div class="progress-bar progress-orange" data-percent="' + clickedratio + '" style="width: ' + clickedratio + '%"></div></div><div class="stats-label">' + aData.EmailSent + ' Sent</div>');
                                       
                    $('td:eq(3)', nRow).html("<button class='tip btn-campaign-detail btn btn-blue' title='Details' data-id='"+aData.Id+"'><i class='icon-book'></i></button>");
                   
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },

                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count_alert").html(aiDisplay.length);
                }
            });

            var listingTable = $("#myListingSearch table").DataTable(listTableConfig);           
            UIManager.formatView(this);            

        },
        introHotspot: function () {

                introJs().addHints();introJs().pulseCheck();

        },introTrigger: function () {
                introJs().start();
        },
        getYapmoFeed: function () {
            var feedData = [];
            var feedsourcedata = api.getViewCache("addon").getYapmoFeedData();
            var feedCount = feedsourcedata.length;
            console.log(feedCount);
            if (feedCount > 0) {
                $.each(feedsourcedata, function (i, sourcedata) {

                    // console.log(feedCount);
                    api.getRssFeed(sourcedata, function (result) {

                        if (result.Status) {
                            $.each(result.Data, function (ind, feed) {
                                feedData.push(feed);
                            });
                            feedCount = feedCount - 1;
                            if (feedCount == 0) {

                                feedData.sort(function (a, b) {
                                    var x = new Date(a.publishedDate);
                                    var y = new Date(b.publishedDate);
                                    return (x <= y) ? 1 : -1;
                                });

                                var rssData = UIManager.getTemplate({
                                    path: "misc/", template: "yapmofeed", data: {
                                        yapmofeed: feedData,
                                        wrapped: function () {
                                            return function (text, render) {
                                                var date = new Date(render(text));
                                                var day = date.getDate();
                                                var mo = date.getMonth();
                                                var month = ["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                                                var day = (day < 10) ? "0" + day : day;
                                                month = month[mo];
                                                return "<span>" + day + "</span>" + month;

                                            };
                                        }
                                    }
                                });
                                $("#yapmoFeed").html(rssData)
                                $("#yapmoCount").html(feedData.length);

                            }
                        }
                    });

                });



            }
        },
        getRssFeed: function () {
            var feedData = [];
            var feedsourcedata = api.getViewCache("addon").getRssFeedData();            
            
            var feedCount = feedsourcedata.length;
            
           // console.log(feedCount);
            if (feedCount > 0) {
                $.each(feedsourcedata, function (i, sourcedata) {
                    
                   // console.log(feedCount);
                    api.getRssFeed(sourcedata, function (result) {
                        
                        if (result.Status) {
                            
                            $.each(result.Data, function (ind,feed) {
                                feedData.push(feed);
                            });
                            feedCount = feedCount - 1;
                            if (feedCount == 0) {

                                feedData.sort(function (a, b) {
                                    var x = new Date(a.publishedDate);
                                    var y = new Date(b.publishedDate);
                                    return (x <= y) ? 1 : -1;
                                });

                                var rssData = UIManager.getTemplate({
                                    path: "misc/", template: "rss", data: {
                                        feed: feedData,
                                        wrapped: function () {
                                            return function (text, render) {
                                                var date = new Date(render(text));
                                                var day = date.getDate();
                                                var mo = date.getMonth();
                                                var month = ["jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                                                var day = (day < 10) ? "0" + day : day;
                                                month = month[mo];
                                                return "<span>" + day + "</span>" + month;

                                            };
                                        }
                                    }
                                });
                                $("#rssFeed").html(rssData)
                                $("#rssCount").html(feedData.length);

                            }
                        }
                    });
                    
                });
                
                
                
            }
        },
        testZillowConnect: function () {

            
            api.getUtilityServiceContext({}, function (result) {
                $.ajax({
                    url: result.ServiceUrl + '/animate',
                    type: 'POST',
                    data: {
                        uploadMessage: {
                            width: 660,                            height: 426,                            images: [                            'http%3A%2F%2Fm.sothebysrealty.com%2F1103i215%2Fdjz3yff10tq249tdxbc509ery4i215',                            'http%3A%2F%2Fm.sothebysrealty.com%2F1103i215%2Fb7zqc547khx3mv2hbarsqwkqs7i215',                            'http%3A%2F%2Fm.sothebysrealty.com%2F1103i215%2F9wyjcyqjeek3m5ys0jhp7gkva1i215'
                            ],
                            title: "use_id_listing_or_any_text",
                            interval: 3000
                        }
                    },
                    dataType: 'json',
                    success: function (response) {
                        console.log(response);
                        if (response.status) {
                            console.log(response.url); //url will return aws url of the uploaded animated gif
                        } else {
                            console.log(response.error);
                        }
                    }
                }).error(function (err, ajaxOptions, thrownError) {
                    console.log(err);
                });
            });

         
            var contact = { "Message":
                { "Source": "zillow",
                    "ContactMessage":
                        { "ContactInfo": { "PartnerAgentIdentifier": "adrian.schmidt@sothebysrealty.com",
                                        "ZillowAgentID": "X1-ZUz1ci9bfrn5zd_at3ii",
                                        "ZillowAgentProfileURL": "",
                                        "ClientGUID": "0",
                                        "ContactName": "irina test",
                                        "ContactPhone": "(451) 456-7799",
                                        "ContactEmail": "irina.testonemore@yahoo.com",
                                        "ContactMessage": "My housing needs have recently changed and I am actively looking for a new place to live.",
                                        "ContactDateTime": "2016-08-22T09:32:00.642-07:00",
                                        "Brokerage": "",
                                        "CommunicationGUID": "0",
                                        "Update": false
                                    },
                            
                        "SearchCriteria": { "City": "Atlanta",
                                            "State": "GA",
                                            "ZIP": "30305",
                                            "MinBeds": "0",
                                            "MinBaths": "0",
                                            "MinPrice": "0",
                                            "MaxPrice": "0",
                                            "MinSqFt": "0",
                                            "MaxSqFt": "0",
                                            "MinLotSize": "0",
                                            "MaxLotSize": "0",
                                            "MinYearBuilt": "0",
                                            "MaxYearBuilt": "0",
                                            "PropertyTypes": "CondoApartment, Manufactured, MultiFamily, SingleFamily"
                                        },
                            
                        "PropertyInfo": { "ZillowPropertyURL": "http://www.zillow.com/homedetails/2097775316_zpid",
                            "MLSNumber": "5723402",
                            "StreetAddress": "3060N Pharr Ct NW Apt 119, Atlanta, GA 30305-2022",
                            "City": "Atlanta", 
                            "State": "GA",
                            "Zip": "30305",
                            "Beds": "1",
                            "Baths": "1.0",
                            "ListingPrice": "1300",
                            "ListingStatus": "For Rent",
                            "PhotoURL": "http://photos3.zillowstatic.com/p_a/ISu00t4pl6pec30000000000.jpg"
                        }
                    }
                } 
            };

            var message = JSON.parse("{\"Source\":\"realestate.com\",\"ContactMessage\":{\"ContactInfo\":{\"PartnerAgentIdentifier\":\"\\t jon.ufland@unlimitedsir.com\",\"ZillowAgentID\":\"X1-ZUz2fdkz1zfpc9_4ixyh\",\"ClientGUID\":\"2ppo592qi7br96993\",\"ContactName\":\"Miss Carol Smith\",\"ContactPhone\":\"(812) 620-2619\",\"ContactEmail\":\"cs182229@gmail.com\",\"ContactMessage\":\"Im interested in these property, Please me know when its available for showing.\",\"ContactDateTime\":\"2017-05-17T06:20:49-0700\",\"ZillowAgentProfileURL\":\"http://www.zillow.com/profile/Jon-Ufland/\",\"ZillowAgentWebsiteURL\":\"http://www.unlimitedsir.com\",\"Brokerage\":\"\",\"CommunicationGUID\":\"2u54c62qi777d1138\",\"Update\":false},\"SearchCriteria\":{\"City\":\"Boston\",\"State\":\"MA\",\"ZIP\":null,\"MinBeds\":\"0\",\"MinBaths\":\"0\",\"MinPrice\":\"0\",\"MaxPrice\":\"0\",\"MinSqFt\":\"0\",\"MaxSqFt\":\"0\",\"MinLotSize\":\"0\",\"MaxLotSize\":\"0\",\"MinYearBuilt\":\"0\",\"MaxYearBuilt\":\"0\",\"PropertyTypes\":\"\"},\"PropertyInfo\":{\"MLSNumber\":null,\"StreetAddress\":\"200 South St\",\"City\":\"Boston\",\"State\":\"MA\",\"Zip\":null,\"Beds\":\"2\",\"Baths\":\"2\",\"ListingPrice\":525000,\"ListingStatus\":\"None\",\"PhotoURL\":\"https://photos.zillowstatic.com/s_a/ISegho3reol3l51000000000.jpg\",\"ZillowPropertyURL\":\"http://www.zillow.com/https://www.realestate.com/200-south-st-unit-3-boston-ma-02130--2138646769\"}}}");
            
            var contact = { "Message": message };
            
            api.apiUpload({}, contact, function (data) {
                console.log(data);
            });
        },
        //        testCustomSqlType: function () {
        //            api.testTableValueParam(function(response) {
        //                console.log(response);
        //            });
        //        },
        loadTab: function (e) {
            //TODO: change the logic the click happens before the class is changed...
            var tab = (e) ? $(e.currentTarget).attr("href") : $("#dashboardTabs li.active > a").attr("href");
            api.getViewCache("addon").loadTab(tab);           
            if (tab == "#leadsummary") {
                $("#leadsummary [data-toggle=crm-buttons]").data("action", this.getCountChart);
                this.getLeadStatusCount();
                this.getCountChart();
            }
        },

        loadEvents: function (e) {
            var tab = "upcomingEvents";
            if (e) tab = $(e.currentTarget).attr("href") || "upcomingEvents";
            if (tab.indexOf("upcomingEvents") > -1) {
                this.getUpcomingEvents();
            } else if (tab.indexOf("upcomingShowings") > -1) {
                this.getUpcomingShowings();
            } else {
                this.getPastDueEvents();
            }
        },

        completeEvent: function (e) {
            var $this = $(e.currentTarget);
            //only class markascomplete will containt the data-id
            var idevent = $this.closest(".news.with-icons").data("id");
            if (idevent) {
                api.markCalendarEventAsCompleted({ "idevent": idevent }, function (result) {
                   // console.log(result);
                    if (result.Status) {
                        $this.removeClass("red").addClass("gray");

                        setTimeout(function () {
                            $this.find(".tip").tooltip("destroy");
                            $this.closest(".news.with-icons").fadeOut(500);
                        }, 200);
                    }
                });
            }

        },

        getLeadStatusCount: function () {

            var data = {};
            api.getLeadStatusCount(data, function (response) {
                if (response.Status) {
                    var result = response.Data.leadStatusCount;
                    var context = { records: result };
                    $("#leadStatusCount").html(UIManager.getTemplate({ path: "misc/", template: "leadstatuscount", data: context }));
                }
            });
        },

        getCountChart: function () {
            var mode = parseInt($("[name='mode']:checked").val() || 0);
            var data = { "mode": mode };
            api.getLeadCount(data, function (response) {
                if (response.Status) {
                    var result = response.Data.leadCount;
                    var oData = [];
                    $.each(result, function (ind, ele) {
                        var o = { "x": ele.Key, "y": ele.Value };
                        oData.push(o);
                    });

                    var tt = document.createElement('div'),
                leftOffset = -($('html').css('padding-left').replace('px', '') + $('body').css('margin-left').replace('px', '')),
                topOffset = -32;
                    tt.className = 'ex-tooltip';
                    document.body.appendChild(tt);

                    var data = {
                        "xScale": "time",
                        "yScale": "linear",
                        "main": [
                        {
                            "className": ".pizza",
                            "data": oData
                        }
                    ],
                        "yMin": 0
                    };
                    var opts = {
                        paddingLeft: 35,
                        paddingRight: 0,
                        axisPaddingTop: 5,
                        axisPaddingLeft: 5,
                        dataFormatX: function (x) {
                            return d3.time.format('%Y-%m-%d').parse(x);
                        },
                        //tickFormatX: function (x) { return d3.time.format('%m/%d')(x) + ", " + d3.time.format('%a')(x); },
                        tickFormatX: function (x) {
                            //we might want to format 
                            switch (mode) {
                                case 0: //day
                                case 1: //week
                                    return d3.time.format('%m/%d')(x);
                                case 2:
                                    return d3.time.format('%b %y')(x);
                            }
                        },
                        tickFormatY: function (y) {
                            if (y == parseInt(y)) { return y; }
                            return "";
                        },
                        mouseover: function (d) {
                            var tt_text = (mode != 2) ? d3.time.format('%m/%d')(d.x) + ' : ' + d.y : d3.time.format('%b %y')(d.x) + ' : ' + d.y;
                            var pos = $(this).offset();
                            $(tt).text(tt_text)
                        .css({ top: topOffset + pos.top, left: pos.left + leftOffset })
                        .show();
                        },
                        "mouseout": function (x) { $(tt).hide(); }
                    };

                    if ($("#xchart-sine").length > 0) {
                        new xChart('line-dotted', data, '#xchart-sine', opts);
                    }
                }

            });

        },

        navigateToCalendar: function () {
            UIManager.navigateTo("CalendarManager");
        },
        getPastDueEvents: function () {
            this.getEvents(0); //for past due
        },
        getUpcomingEvents: function () {
            this.getEvents(1); //for upcoming events
        },
        getUpcomingShowings: function () {

            api.getAllShowings({}, function (response) {
                if (response.Status) {
                    var result = response.Data.showings;
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);

                    //wrapper
                    result = result.map(function (showing) {
                        var showingdate = new Date(showing.StartDate);
                        if (showingdate.getTime() < today.getTime()) {
                            showing.Status = "showing_past";
                        } else {
                            if (showingdate.getFullYear() == today.getFullYear() && showingdate.getMonth() == today.getMonth() && showingdate.getDate() == today.getDate()) {
                                showing.Status = "showing_current";
                            } else {
                                showing.Status = "showing_future";
                            }
                        }
                        showing.AllowMarkAsComplete = false;
                        showing.Title = "<a class='btn-listing-detail' data-id='" + showing.IdListing + "'>" + showing.ListingTitle + "</a>";

                        return showing;
                    });

                    result.sort(function (a, b) {
                        var x = new Date(a.StartDate);
                        var y = new Date(b.StartDate);
                        return (x <= y) ? 1 : -1;

                    });

                    var showingsData = "";
                    if (result.length > 0) {

                        var context = {
                            event: result.length > 50 ? result.slice(0, 50) : result,
                            wrappedDate: function () {
                                return function (text, render) {
                                    var timeArr = render(text).split(" ")[0].split("/");

                                    var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                                    var day = (timeArr[1].length == 1) ? "0" + timeArr[1] : timeArr[1];
                                    month = month[timeArr[0]];

                                    return "<span>" + day + "</span>" + month;
                                };
                            },
                            wrappedFromTo: function () {
                                return function (text, render) {
                                    var isAllDay = render(text).split(",")[0];
                                    var startDate = render(text).split(",")[1];
                                    var endDated = render(text).split(",")[2];
                                    if (isAllDay == "Y") return "All Day";

                                    var fromTime = startDate.split(" ")[1];
                                    fromTime = fromTime.split(":")[0] + ":" + fromTime.split(":")[1] + " " + startDate.split(" ")[2];

                                    var toTime = endDated.split(" ")[1];
                                    toTime = toTime.split(":")[0] + ":" + toTime.split(":")[1] + " " + endDated.split(" ")[2];
                                    return fromTime + " - " + toTime;
                                };
                            },
                            wrappedStatus: function () {
                                return function (text, render) {
                                    var status = render(text);
                                    var cls = "";
                                    switch (status) {
                                        case "showing_past":
                                            {
                                                cls = 'avatar gray tip';
                                                break;
                                            }
                                        case "showing_current":
                                            {
                                                cls = 'avatar green tip';
                                                break;
                                            }
                                        case "showing_future":
                                            {
                                                cls = 'avatar green tip';
                                                break;
                                            }
                                    }
                                    return '<div class="' + cls + '"><i class="icon-home"></i></div>';
                                };
                            },
                            wrappedPhone: function () {
                                return function (text, render) {
                                    var formattedPhone = displayPhoneFormatter(render(text));
                                    return (formattedPhone != "") ? formattedPhone : render(text);
                                };
                            }
                        };
                        showingsData = UIManager.getTemplate({ path: "misc/", template: "event", data: context });
                        $("#upcomingShowings").html(showingsData);
                    } else {
                        $("#upcomingShowings").html('<div class="box-section news with-icons">No upcoming showings.</div> ');
                    }

                }
            });

        },

        getEvents: function (status) {
            var processEventsAndShowings = $.proxy(this.processEventsAndShowings, this);
            api.getCalendarEvents({}, function (response) {
                if (response.Status) {
                    var result = response.Data.calendarEvents;
                    var today = new Date();
                    today.setHours(0, 0, 0, 0);

                    // Display only Scheduled Event;
                    result = result.filter(function (evt) {
                        return (evt.IdEventStatus == 10);
                    });

                    result = result.map(function (evt) {
                        var eventdate = new Date(evt.StartDate);
                        var allowUpdate = (evt.AllowUpdate == "Y");
                        if (allowUpdate) {
                            if (eventdate.getTime() < today.getTime()) {
                                evt.Status = "past";
                            } else {
                                if (eventdate.getFullYear() == today.getFullYear() && eventdate.getMonth() == today.getMonth() && eventdate.getDate() == today.getDate()) {
                                    evt.Status = "current";
                                } else {
                                    evt.Status = "future";
                                }
                            }
                        } else {
                            evt.Status = "disabled";
                        }
                        evt.UpcomingEventType = "calendar";
                        evt.AllowMarkAsComplete = (evt.AllowUpdate == "Y") && !config.isMobile;
                        return evt;
                    });


                    if (api.getViewCache("addon").enableShowings() && status == 1) {
                        api.getAllShowings({}, function (data) {
                            if (data.Status) {
                                var showingsResult = data.Data.showings;
                                showingsResult = api.getViewCache("addon").filterShowings(showingsResult);
                                //wrapper
                                showingsResult = showingsResult.map(function (showing) {
                                    var showingdate = new Date(showing.StartDate);
                                    if (showingdate.getTime() < today.getTime()) {
                                        showing.Status = "showing_past";
                                    } else {
                                        if (showingdate.getFullYear() == today.getFullYear() && showingdate.getMonth() == today.getMonth() && showingdate.getDate() == today.getDate()) {
                                            showing.Status = "showing_current";
                                        } else {
                                            showing.Status = "showing_future";
                                        }
                                    }
                                    showing.AllowMarkAsComplete = false;
                                    showing.UpcomingEventType = "showing";
                                    showing.Title = "<a class='btn-listing-detail' data-id='" + showing.IdListing + "'>" + showing.ListingTitle + "</a>";

                                    return showing;
                                });

                                result = result.concat(showingsResult);
                                processEventsAndShowings(status, result);
                            }
                        });
                    } else {
                        processEventsAndShowings(status, result);
                    }
                }

            });
        },
        processEventsAndShowings: function (status, result) {
            var today = new Date();
            today.setHours(0, 0, 0, 0);
            if (status == 0) {
                result = result.filter(function (evt) {
                    return (new Date(evt.StartDate)).getTime() < today.getTime();
                });
            } else {
                result = result.filter(function (evt) {
                    return (new Date(evt.StartDate)).getTime() >= today.getTime();
                });
            }

            result.sort(function (a, b) {
                var x = new Date(a.StartDate);
                var y = new Date(b.StartDate);
                if (status == 0) {
                    return (x <= y) ? 1 : -1;
                } else {
                    return (x >= y) ? 1 : -1;
                }
            });

            var eventsData = "";
            if (result.length > 0) {
                var context = {
                    event: result.length > 50 ? result.slice(0, 50) : result,
                    wrappedDate: function () {
                        return function (text, render) {
                            var timeArr = render(text).split(" ")[0].split("/");

                            var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                            var day = (timeArr[1].length == 1) ? "0" + timeArr[1] : timeArr[1];
                            month = month[timeArr[0]];

                            return "<span>" + day + "</span>" + month;
                        };
                    },
                    wrappedFromTo: function () {
                        return function (text, render) {
                            var isAllDay = render(text).split(",")[0];
                            var startDate = render(text).split(",")[1];
                            var endDated = render(text).split(",")[2];
                            if (isAllDay == "Y") return "All Day";

                            var fromTime = startDate.split(" ")[1];
                            fromTime = fromTime.split(":")[0] + ":" + fromTime.split(":")[1] + " " + startDate.split(" ")[2];

                            var toTime = endDated.split(" ")[1];
                            toTime = toTime.split(":")[0] + ":" + toTime.split(":")[1] + " " + endDated.split(" ")[2];
                            return fromTime + " - " + toTime;
                        };
                    },
                    wrappedStatus: function () {
                        return function (text, render) {
                            var _status = render(text);
                            var cls = "";
                            var style = "cursor:pointer";
                            var title = "Mark as Completed";
                            var icon = "icon-volume-up";
                            switch (_status) {
                                case "showing_past":
                                    {
                                        cls = 'avatar gray tip';
                                        style = title = "";
                                        icon = "icon-home";
                                        break;
                                    }
                                case "showing_current":
                                    {
                                        cls = 'avatar green tip';
                                        style = title = "";
                                        icon = "icon-home";
                                        break;
                                    }
                                case "showing_future":
                                    {
                                        cls = 'avatar green tip';
                                        style = title = "";
                                        icon = "icon-home";
                                        break;
                                    }
                                case "past":
                                    {
                                        cls = 'avatar red tip';
                                        break;
                                    }
                                case "current":
                                    {
                                        cls = 'avatar yellow tip';
                                        break;
                                    }
                                case "future":
                                    {
                                        cls = 'avatar blue tip';
                                        break;
                                    }
                                case "disabled":
                                    {
                                        cls = "avatar gray";
                                        style = title = "";
                                        break;
                                    }
                            }
                            return '<div class="' + cls + '" id="btnCompleted" style="' + style + '" title="' + title + '" ><i class="' + icon + '"></i></div>';

                        };
                    },
                    wrappedPhone: function () {
                        return function (text, render) {
                            var formattedPhone = displayPhoneFormatter(render(text));
                            return (formattedPhone != "") ? formattedPhone : render(text);
                        };
                    }
                };

                eventsData = UIManager.getTemplate({ path: "misc/", template: "event", data: context });
                if (status == 0) {
                    $("#pastdueEvents").html(eventsData).find(".tip").tooltip();
                } else {
                    $("#upcomingEvents").html(eventsData).find(".tip").tooltip();
                }

            }
        },

        getRsvpEvents: function () {
            var oTable = this.$("#rsvpEvents table").DataTable({
                "autoWidth": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"p>",
                "ajax": function (data, callback) {
                    api.getRSVPEvents({}, function (result) {
                        if (result.Status) {
                            var today = new Date();
                            today.setHours(0, 0, 0, 0);                             
                            var result = result.Data.rsvpEvents.filter(function (evt) {
                                return (new Date(evt.StartDate)).getTime() >= today.getTime();
                            });
                            api.setViewCache("rsvpEvents", result);
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "Name", "width": "420px" },                    
                    { "data": "StartDate", "width": "140px" },
                    { "data": "EndDate", "width": "140px" },
                    { "data": "ParticipantLimit", "width": "130px" },
                    { "data": null, "width": "70px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2, 3, ] },
                    { "className": "center", "targets": [3,4] }
                ],
                "rowCallback": function (nRow, aData) {
                    
                    var temp = aData.Description.replace(/\s/g, '');
                    $('td:eq(0)', nRow).html((temp != "" ? ("<span class='tip' title='" + aData.Description + "'>" + aData.Name + "</span>") : aData.Name));
                    $('td:eq(2)', nRow).html((aData.IsAllDay == "Y") ? "All Day" : aData.EndDate);

                    var confirmed = aData.ConfirmedParticipantCount;
                    if (aData.ParticipantLimit > 0) {
                        confirmed += " out of " + aData.ParticipantLimit;
                    }
                    $('td:eq(3)', nRow).html(confirmed);

                    var actionHtml = "<button class='tip btn btn-blue btn-rsvp' style= 'width:80px;' title='RSVP' data-id='" + aData.IdRSVPEvent + "'>Confirm</button>";
                    if (aData.IsConfirmed == 'Y') {
                        actionHtml = "<button class='tip btn btn-default' title='RSVP' disabled>Confirmed</button>";
                    }
                    $('td:eq(4)', nRow).html(actionHtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });
            
            oTable.column(4).visible((api.getUserType() == "Agent"));

        },
        getNewListings: function () {
            var enableReplaceExclusiveWithAgentListings = api.getViewCache("addon").enableReplaceExclusiveWithAgentListings();
            
           // console.log(enableReplaceExclusiveWithAgentListings);
            var listingsCallback = function (response, columns, columnDefs, addActionButton) {
                if (response.Status) {
                    var result = response.Data.listings;
                    api.setViewCache("totalListingCount", response.Data.totalListingCount);
                   // console.log("total count" + api.getViewCache("totalListingCount"));
                    result.sort(function (a, b) {
                        var x = a.DaysOnMarket;
                        var y = b.DaysOnMarket;
                        return (x <= y) ? -1 : 1;
                    });
                    initTable(result, columns, columnDefs, addActionButton);
                };
                if (api.getViewCache("addon").sameHeightExclusiveAnnouncementAndRecentInquiries!=null){
                    api.getViewCache("addon").sameHeightExclusiveAnnouncementAndRecentInquiries();
                    $(window).resize(function(){
                        api.getViewCache("addon").sameHeightExclusiveAnnouncementAndRecentInquiries();
                    });
                }
            };           
            var initTable = function(result, column, columnDefs, addActionButton){
                $("#newListings table").DataTable({
                    "autoWidth": false,
                    "lengthChange": false,
                    "pageLength": 5,
                    "orderable": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "t<\"table-footer\"p>",
                    data: result,                    
                    "columns": columns,
                    "columnDefs": columnDefs,
                    "rowCallback": function (nRow, aData) {
                        //var detailUrl = "/ListingDetail/" + aData.IdListing + "?referer=dashboard";

                        if (aData.PropertyThumbnail === "") {
                            $('td:eq(0)', nRow).html('<div class="no-image"><i class="icon-picture icon-2x"></i></div>');
                        } else {
                            $('td:eq(0)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank" ><img src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=160&H=120&Option=P&ImageUrl=' + encodeURIComponent(aData.PropertyThumbnail) + '" class="thumb"></a>');
                        }

                        var listingDetail = [];
                        var cityzipstate = [];
                        cityzipstate.push(aData.AddrCity);
                        cityzipstate.push(aData.AddrStateAbbr);
                        cityzipstate.push(aData.AddrZip);
                        cityzipstate = cityzipstate.filter(function (p) {
                            return p !== null && p !== "" && typeof (p) !== "undefined";
                        });
                        listingDetail.push("<strong><a target='_blank' href='/ListingDetail/" + aData.IdListing + "'>" + aData.AddressFormatted + ", " + cityzipstate.join(", ") + "</a></strong>");
                        listingDetail.push("<p style='margin-top:10px;'><label class='label label-blue'>" + aData.DecodePropertyType + "</label> <strong>" + aData.Price + "</strong>" + (aData.Bedroom ? " / " + aData.Bedroom + " bd" : "") + (aData.BathsFull ? " / " + aData.BathsFull + " ba" : "") + "</p>");

                        if (aData.OpenHouse.length > 0) {
                            listingDetail.push("<i class='icon-home icon-xsmall' style='color:#6eb056'></i> " + aData.OpenHouse.join("<br/>"));
                        }
                        listingDetail = listingDetail.filter(function (d) {
                            return d !== null && d !== "" && typeof (d) !== "undefined";
                        });

                        var listingAgent = [];

                        if (aData.AgentDirectoryEmails) {
                            for (var j = 0; j < aData.AgentDirectoryEmails.length; j++) {
                                listingAgent.push("<a href='mailto:" + aData.AgentDirectoryEmails[j] + "' target='_blank' ><i class='icon-envelope'/> " + aData.AgentDirectoryNames[j] + "</a>");
                            }
                        }
                        $('td:eq(1)', nRow).html(listingDetail.join(" "));
                        $('td:eq(2)', nRow).html(listingAgent.join("<br/>"));
                        if (addActionButton) {                            
                            $('td:eq(3)', nRow).html('<a style="padding:4px 7px" href="/ListingDetail/' + aData.IdListing + '?action=propertymarketing&referer=dashboard" class="tip btn btn-default btn-listing-detail"  data-id="' + aData.IdListing + '" title="Property Marketing"><i class="icon-bullhorn"></i></a></td>');
                        }

                        $(nRow).find(".tip").tooltip("destroy").tooltip();
                    },
                });
                $("#newListings table").on('page.dt', function () {
                    setTimeout(function(){
                        if (api.getViewCache("addon").sameHeightExclusiveAnnouncementAndRecentInquiries!=null){
                            api.getViewCache("addon").sameHeightExclusiveAnnouncementAndRecentInquiries()
                        }
                    }, 100);
                })
            }
           
            var columns = [
                  { "data": null },
                  { title: "Thumbnail", "data": null, "width": "80px" },
                  { title: "Listing Detail", "data": null, "width": "254px" },
                  { title: "Listing Agent", "data": null, "width": "150px" }
            ];
            var columnDefs = [
                                { "orderable": false, "targets": [1, 2, 3] },
                                { "visible": false, "targets": [0] }
            ];
            
            var showExclusiveListingWidget = function () {
                $("#jsExclusiveListings").html("New Exclusive Listings Announcement");
                var filters = { customfilters: 2 };
                api.getCompanyListings(filters, function (response) {
                    listingsCallback(response, columns, columnDefs, false);
                });
            };

            if (api.getUserType() == "Agent" && enableReplaceExclusiveWithAgentListings) {
                api.getMyListings({}, function (response) {
                    console.log(response.Data.totalListingCount);
                    if (response.Data.totalListingCount == 0) {
                        showExclusiveListingWidget();
                    } else {
                        $("#jsExclusiveListings").html("My Listings");                        
                        columns = [
                              { "data": null },
                              { title: "Thumbnail", "data": null, "width": "80px" },
                              { title: "Listing Detail", "data": null },
                              { title: "Listing Agent", "width": "150px", "data": null }, //ask Brian with this column the table looks better
                              { title: "Action", "className": "center", "data": null, "width": "70px" }
                        ];
                        columnDefs = [
                                 { "visible": false, "targets": [0] },
                                { "orderable": false, "targets": [1, 2, 3] },                                
                                { "className": "center", "targets": [4] }
                        ];

                        listingsCallback(response, columns, columnDefs,  true);
                    }
                });
            } else {
                showExclusiveListingWidget();
            }
            
        },
        getLeadMessage: function () {
            //this function is called on click of btnMore as well as first time from the render
            if ($("#latestMessages").length > 0) {
                var count = $("#latestMessages > div").length + 9;


                api.getLeadMessage(count, function (response) {
                    if (response.Status) {
                        var result = response.Data.leadMessage;
                        var eof = response.Data.eof;
                        var context = {
                            message: result,
                            wrapped: function () {
                                return function (text, render) {
                                    var date = render(text).split(" ")[0].split("/");
                                    var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                                    var day = (date[1].length == 1) ? "0" + date[1] : date[1];
                                    month = month[date[0]];

                                    return "<span>" + day + "</span>" + month;
                                };
                            },
                            isMobile: config.isMobile
                        };

                        var btn_more = $("#latestMessages > div:last");
                        btn_more.before(UIManager.getTemplate({ path: "misc/", template: "message", data: context }));

                        if (eof) btn_more.hide();
                        $("#mesNum").html($("#latestMessages > div").length - 1);
                    }

                });
            }
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            var type = $(e.currentTarget).attr('class');
           // console.log(type);
            if (type) {
                if (type.indexOf("-lead-") > 0) {
                    UIManager.navigateTo("leaddetail", { id: id });
                } else if (type.indexOf("-listing-") > 0) {
                    UIManager.navigateTo("listingdetail", { id: id });
                } else if (type.indexOf("-contact-") > 0) {
                    UIManager.navigateTo("contactdetail", { id: id });
                }
                else if (type.indexOf("-campaign-") > 0) {
                    UIManager.navigateTo("campaigndetail", { id: id });
                } else {
                    UIManager.navigateTo("leaddetail", { id: id });
                }

            } else {
                UIManager.navigateTo("leaddetail", { id: id });
            }

        },

        navigateToLead: function (e) {
            var status = $(e.currentTarget).closest("li").data("status");
            UIManager.navigateTo("leadmanager", { status: status });
        },

        openListingUrl: function (e) {
            UIManager.openExternalUrl($(e.currentTarget).data("url"));
        }
    });
});