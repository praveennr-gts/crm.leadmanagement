define(["mustache", "api", "config", "star-rating"], function (Mustache, api, config) {
    var tplBaseUrl = config.tplBaseUrl;
    var isMobile = config.isMobile;
    var UIManager = {};
    var navHistory = [];
    var notificationData = {};
    var messageData = {};
    var restrictedViews = null;

    UIManager.bindMessageEvents = function (eventType, callback) {
        window.addEventListener("message", function (event) {
            console.log(event);
            var message = event.data;
            if (message.type == eventType) {
                callback(message);
            }
        });
    };
    UIManager.getReferer = function () {
        var referer = "";
        var regex = new RegExp("[\\?&]referer=([^&#]*)");
        var results = regex.exec(location.search);
        if (results !== null) {
            referer = decodeURIComponent(results[1].replace(/\+/g, " "));
            return referer;
        }
        else {
            return null;
        }
    };
    UIManager.getAction = function (action) {
        var act = "";
        var regex = new RegExp("[\\?&]action=([^&#]*)");
        var results = regex.exec(location.search);
        if (results !== null) {
            act = decodeURIComponent(results[1].replace(/\+/g, " "));
            return act == action;
        }
        else {
            return false;
        }
    };
   
    UIManager.formatNavbar = function () {
        var navbaractivelink = $(".primary-sidebar li.active").last();
        console.log("in formatNavbar");
        console.log(navbaractivelink);
        if (navbaractivelink.length > 0) {
            $(".datacontent.title").text(navbaractivelink.text());
            $("#mainContentView .header h3.title").text(navbaractivelink.text());
            $("#breadcrumbs .breadcrumb-button").last().find(".breadcrumb-label").text(navbaractivelink.text());
        }
        var referer = UIManager.getReferer();       
        if (referer !== null) {
            $("#breadcrumbs .breadcrumb-button a").last().data("ref", referer);
            var label = $(".primary-sidebar a[data-ref='" + referer + "']").text();
            $("#breadcrumbs .breadcrumb-button a").last().find(".breadcrumb-label").text(label);
        }
    };

    UIManager.formatView = function (view) {
        view.$(".uniform").uniform();
        view.$(".chzn-select").select2();
        view.$('.icheck').iCheck({
            checkboxClass: 'icheckbox_flat-aero',
            radioClass: 'iradio_flat-aero'
        });
        view.$("img.lazy").lazyload();
        view.$(".editable").editable();
        view.trigger("onSubviewRenderCompleted");
        
    };

    UIManager.setNotification = function (notification) {
        notificationData = notification;
        $(".leads").find(".badge").text(notificationData.Count);
        if (+($(".leads").find(".badge").text()) > 0) {
            $("#Leads").addClass("new-alert");
        } else { $("#Leads").removeClass("new-alert"); }
    };

    UIManager.setPageTitle = function (title, viewname, id) {
        console.log(viewname);
        var displayViewName = title;
        var titleLookup = {
            "projectmanagerview": "Project Manager",
            "projectdetailview": "Project Detail",
            "calendarmanagerview": "Calendar Manager",
            "campaigndetailview": "Listing Alert",
            "campaignmanagerview": "Listing Alert Manager",
            "contactdetailview": "Contact",
            "bhhscontactdetailview":"BHHS Contact Detail",
            "contactmanagerview": "Contact Manager",
            "customerdetailview": "Customer Detail",
            "customermanagerview": "Customer Manager",
            "dashboardview": "Dashboard",
            "dealdetailview": "Deal Detail",
            "dealmanagerview": "Deal Manager",
            "documentmanagerview": "Document Manager",
            "expiredlistingmanagerview": "Expired Listing Manager",
            "homeview": "Home",
            "customformmanagerview": "Custom Forms",
            "leaddetailview": "Lead Detail",
            "leadmanagerview": "Lead Manager",
            "listingdetailview": "Listing Detail",
            "listingmanagerview": "Listing Manager",
            "massemaildetailview": "Mass Email Detail",
            "massemailmanagerview": "Mass Email Manager",
            "mediaview": "Media Manager",
            "mediamanagerview": "Media Manager",
            "agentbrandingview": "Agent Branding",
            "offlinelistingmanagerview": "Listing Manager",
            "pocketlistingdetailview": "Listing Detail",
            "pocketlistingmanagerview": "Listing Manager",
            "reportmanagerview": "Report Manager",
            "chartmanagerview": "Chart Manager",
            "serviceproviderdetailview": "Service Provider Detail",
            "serviceprovidermanagerview": "Service Provider Manager",
            "signupview": "Sign Up",
            "teammanagerview": "Team Manager",
            "templatedetailview": "Template Detail",
            "templatemanagerview": "Template Manager",
            "thememanagerview": "Template Manager",
            "widgetmanagerview": "Widget Manager",
            "usermanagerview": "User Manager",
            "printmanagerview": "Print Manager",
            "workflowmanagerview": "Workflow Manager",
            "workflowdetailview": "Workflow Detail",
            "rsvpmanagerview": "RSVP Manager",
            "rsvpdetailview": "RSVP Event Detail",
            "aodtaskmanagerview": "Assistance On Demand Task Manager",
            "aodtaskdetailview": "Assistance On Demand Task Detail"
        };

        if (viewname.toLowerCase().indexOf("customer") > -1 && id && id.toLowerCase().indexOf("vendor") > -1) {
            displayViewName = titleLookup[viewname.toLowerCase()].replace("Customer", "Vendor") + " - " + title;
        } else if (viewname.toLowerCase().indexOf("lead") > -1 && id && id.toLowerCase().indexOf("transaction") > -1) {
            displayViewName = titleLookup[viewname.toLowerCase()].replace("Lead", "Transaction") + " - " + title;
        }
        else {
            displayViewName = titleLookup[viewname.toLowerCase()] + " - " + title;
        }

        return displayViewName;

    };

    UIManager.refreshMessages = function (data, showAll) {
        messageData = data;
        var agents = api.getViewCache("BrokerAgentsAllFields");
        $.each(messageData.messages, function (ind, item) {
            try {
                if (item.FromIdAgent != "") {
                    var fromAgent = agents.filter(function (a) {
                        return a.IdAgent == item.FromIdAgent;
                    })[0];
                    if (fromAgent) {
                        item["AgentNameFrom"] = fromAgent.AgentNameFirst + " " + fromAgent.AgentNameLast;
                        item["AgentPhoto"] = fromAgent.AgentPhoto; //if no photo - what do we use
                        item["from_or_to"] = "right";
                    }
                } else {
                    item["from_or_to"] = "left";
                    item["AgentNameFrom"] = "[Admin]";
                }
                if (item.ToIdAgent == "ALL") {
                    item["AgentNameTo"] = "ALL";
                    item["AgentPhoto"] = "../Includes/Images/default-placeholder.png"; //icon for a group
                } else if (item.ToIdAgent == "") {
                    item["AgentNameTo"] = "[Admin]";
                } else {
                    var agentsTo = item.ToIdAgent.split(",");
                    var temp = [];
                    $.each(agentsTo, function (i, agent) {
                        var agentTo = agents.filter(function (a) {
                            return a.IdAgent == agent;
                        })[0];
                        temp.push(agentTo.AgentNameFirst + " " + agentTo.AgentNameLast);
                    });

                    item["AgentNameTo"] = temp.join(", ");
                }
            }
            catch (exception) {
                console.log(exception);
            }


        });
        if (messageData) {
            var messages = $.extend({}, messageData, {
                wrapperVia: function () {
                    return function (text, render) {
                        if (render(text) == "10") {
                            return "Email";
                        } else {
                            return "SMS";
                        }
                    };
                }
            });
            var container = $("#messageCenter .chat-box.timeline");
            var html = UIManager.getTemplate({ path: "misc/", template: "messagequeueitem", data: messages });
            container.html(html);
            if (!showAll) {
                $('#messageCenter').stop().animate({
                    scrollTop: 1000000
                }, 1000);
                $("#btnLoadAll").parent().show();
            } else {
                $("#btnLoadAll").parent().hide();
            }

        }
    };

    UIManager.setupNavbar = function (view, name, id) {
       
        if (restrictedViews && restrictedViews.length > 0) {
            $.each(restrictedViews, function (ind, ele) {
                $(".primary-sidebar  a[data-ref^='" + ele + "']").parent().remove();                
            });
            
            $.each($(".primary-sidebar li.dark-nav"), function (i, eleLI) {               
                var navlinks = $(eleLI).find("a").not(".accordion-toggle");                
                if (navlinks.length == 0) {
                    eleLI.remove();
                }
            });
        }


        $("#Logout").on("click", function () {
            api.logoutUser(function (result) {
                if (result.success) {
                    if (window.sessionStorage)
                        window.sessionStorage.clear();
                    UIManager.navigateTo("Home");
                    navHistory = [];
                } else {
                    Growl.error({
                        title: "Logout Error",
                        text: "User Logout failed. Please retry."
                    });
                }
            });
        });

        $("#Support").on("click", function () {
            var modal = UIManager.loadModal(
                'modal-support',
                {},
                { comments: "", name: api.getUserType() == "Agent" ? api.getUserName() : "", email: api.getUserType() == "Agent" ? api.getUserEmail() : "" },
                function (formData, modalComplete) {                    
                    api.sendFeedback(formData, function (data) {
                        modalComplete(data);
                    });
                });
            modal.modal("show");
        });

        function admin4SsoHandler (e) {
            e.stopPropagation();
            $(".admin4sso").off("click");
            var me = $(this);
            var ele = $(e.currentTarget);
            var section = $(e.currentTarget).parent().data("section");
            
            api.getUserAdminSSOLoginToken({ "section": section }, function (result) {
                if (result.Status) {
                    window.open(result.Data.ssoredirecturl);

                } else {
                    Growl.error({
                        title: "Admin Login Error",
                        text: "User Login failed. Please retry."
                    });
                }
                $(".admin4sso").on("click",admin4SsoHandler);
                me.closest(".dropdown").toggleClass('open');

            }, ele, $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        }
        $(".admin4sso").on("click", admin4SsoHandler);
        

        $("#Profile").on("click", function () {
            
            api.getUserDetail(function (result) {
                var modal = UIManager.loadModal(
                    'modal-profile',
                    $.extend(result, { isAdmin: result.UserType == "Broker" }, config, { allowGoogleSync: (config.allowGoogleSync && result.UserType != "Broker") }),
                    { password: "", LeadRoutingEnabled: result.LeadRoutingEnabled, IdNotificationPreference: result.IdNotificationPreference },
                    function (formData, modalComplete) {
                        if ($("#txtPassword").val().length > 0 && $("#txtPassword").val().length < 4) {
                            $("#txtPassword").validationEngine('showPrompt', '* Min 4 characters', 'load');
                            return;
                        }
                        if (!formData["ProfileImageUrl"]) {
                            {
                                if (result.PhotoUrl == '')
                                    url = "/Includes/Images/default-placeholder.png";
                                else
                                    url = result.PhotoUrl;
                            }
                            $.each($(".js-topNavPhotoUrl"), function (ind, ele) { ele.src = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&H=140&BestFit=true&ImageURL=" + url; });

                        }
                        api.updateProfile(formData, function (data) {
                            modalComplete(data);
                        });
                    }, true);
                var fileContainer = modal.find(".js-file-container");
                
                var loadhandle;
                var completeLoad = function (e) {                   
                    clearInterval(loadhandle);
                    fileContainer.find("li").last().after('<li class="js-profile-file">' + '<div class="profile-file dotted" style="position:relative;"><a class="remove js-remove-file"></a><img src="' + e.path[0].src + '" class="thumbnail"/></div></li>');
                    fileContainer.find(".loader").hide();
                    fileContainer.find(".plus").show();
                    fileContainer.find("li").first().hide();
                    $.each($(".js-topNavPhotoUrl"), function (ind, ele) { ele.src = e.path[0].src; });

                };                
                var tryToLoad = function (url, timeout) {
                    loadhandle = setInterval(function () {
                        console.log(url);
                        var tempimg = new Image();
                        tempimg.src = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&H=140&BestFit=true&ImageURL=" + url;
                        tempimg.onload = completeLoad;
                    }, timeout);
                 };
                var generateFileCallback = function (filename, url, filetype, timeout) {                    
                    if (!url) return;
                    var i = 0;
                    timeout = timeout || 6000;
                    //trying to load the image first time...
                    var tempimg = new Image();
                    tempimg.src = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&H=140&BestFit=true&ImageURL=" + url;

                    tryToLoad(url, timeout);
                   
                    /*fileContainer.find("li").last().after('<li class="js-profile-file">' + '<div class="profile-file dotted" style="position:relative;"><a class="remove js-remove-file"></a><img src="' + tempimg.src + '" class="thumbnail"/></div></li>');*/
                    modal.find("[name='ProfileImageUrl']").val(url);                    
                    fileContainer.find(".loader").show();
                    fileContainer.find(".plus").hide();
                };
               
                generateFileCallback("", result.ProfileImageUrl, 0, 500);
                //question - should we store proxy url or aws url as user profile upload?

                
                modal.find("#email").iCheck("uncheck");
                modal.find("#sms").iCheck("uncheck");

                //1 - email
                //2 - sms
                //3 - both
                if ((parseInt(result.IdNotificationPreference) & 1) == 1) {
                    modal.find("#email").iCheck("check");
                }
                if ((parseInt(result.IdNotificationPreference) & 2) == 2) {
                    modal.find("#sms").iCheck("check");
                }
               

                if (!modal.loaded) {

                    var fileDropZone = modal.find(".js-dotted"),
                        selectFile = modal.find(".js-select-file");
                    
                    fileDropZone.on('drop dragdrop', function () {
                        fileDropZone.removeClass("is-hovered");
                        event.preventDefault();
                        var file = event.dataTransfer.files[0];
                        generateFile(event, file, generateFileCallback);
                    });

                    fileDropZone.on('dragleave', function () {
                        fileDropZone.removeClass("is-hovered");
                    });

                    fileDropZone.on('dragover', function (event) {
                        fileDropZone.addClass("is-hovered");
                        event.preventDefault();
                    });

                    fileDropZone.on('ondragend', function (event) {
                        event.preventDefault();
                    });

                    fileDropZone.on('click', function (event) {
                        event.preventDefault();
                        selectFile.trigger('click');
                    });

                    selectFile.on('click', function () {
                        $(this).val("");
                    });

                    selectFile.on('change', function () {
                        var file = this.files[0];
                        generateFile(this, file, generateFileCallback);
                    });

                    modal.find(".drag-drop").on("click", ".js-remove-file", function (e) {
                        modal.find("li.js-profile-file").remove();
                        var fileContainer = modal.find(".js-file-container");
                        fileContainer.find("li").first().show();
                        modal.find("[name='ProfileImageUrl']").val("");
                    });


                    modal.on("ifChanged", "#email", function () {
                        if ($(this).prop("checked")) {
                            $("#IdNotificationPreference").val(parseInt($("#IdNotificationPreference").val()) + 1);

                        } else {
                            $("#IdNotificationPreference").val(parseInt($("#IdNotificationPreference").val()) - 1);
                        }

                    });
                    modal.on("ifChanged", "#sms", function () {
                        if ($(this).prop("checked")) {
                            $("#IdNotificationPreference").val(parseInt($("#IdNotificationPreference").val()) + 2);
                        } else {
                            $("#IdNotificationPreference").val(parseInt($("#IdNotificationPreference").val()) - 2);
                        }
                    });

                    modal.on("click", "#googleSync", function () {
                        var consentWindow = window.open('/auth', 'AuthenticateGoogleSync', "width=600, height=600, scrollbars=no");
                        modal.modal('hide');
                    });

                    modal.find(".uniform").uniform();
                }

                $.uniform.update();
                modal.modal("show");
            });
        });

        //if (!isMobile) api.startLeadNotifications(UIManager.setNotification);

        $("#Leads").on('click', function () {
            if (+($(".leads").find(".badge").text()) > 0) {

                if (notificationData.EventName == "LeadRoutingNotification") {
                    var idlead = notificationData.EventData[notificationData.EventData.length - 1].IdLead;
                    var verificationCode = notificationData.EventData[notificationData.EventData.length - 1].VerificationCode;
                    var modal = UIManager.loadModal('modal-lead-alert', {}, {}, function (formData, modalComplete) {
                        api.AcknowledgeLeadRouting({ IdLead: idlead, VerificationCode: verificationCode },
                        function (result) {
                            modalComplete(result);
                            if (result.Status) {
                                setTimeout(function () {
                                    UIManager.navigateTo("LeadDetail", { id: idlead });
                                }, 500);

                            }
                        });
                    });
                    modal.modal("show");
                }
            }
        });

        if (+($(".leads").find(".badge").text()) > 0) {
            $("#Leads").addClass("new-alert");
        } else { $("#Leads").removeClass("new-alert"); }

        $("#Help").on('click', function () {
            api.getUserDetail(function (user) {
                var items = [{ name: "Login & Registration", link: "http://screencast.com/t/PTnsoB7i" },
                             { name: "Dashboard", link: "http://screencast.com/t/hJ1iNJVyAn" },
                             { name: "Lead Manager", link: "http://screencast.com/t/RogpTYWB" },
                             { name: "Lead Detail (part 1)", link: "http://screencast.com/t/mKIG0zDOA" },
                             { name: "Lead Detail (part 2)", link: "http://screencast.com/t/HIoBcStw" },
                             { name: "Send Listing To Lead", link: "http://screencast.com/t/SuiA1wP3eDC" },
                             { name: "CRM Tutorial - Mass Email (Newsletter / Holiday Greetings)", link: "http://screencast.com/t/Qv3EfJU2JD1f" },
                             { name: "CRM Tutorial - Upload Contacts", link: "http://screencast.com/t/ypGXrr822qpV" },
                             { name: "Feature Spotlight - Campaign Social Share", link: "http://screencast.com/t/ddExT4Sva" },
                             { name: "Xcelerate CRM Webinar - Introduction to Xcelerate CRM", link: "https://www.youtube.com/watch?v=XzEI_Lq02RA"},
                             { name: "Send Email to Leads - Quick Message (Beta Release)", link: "https://youtu.be/3lXvyUb8394"}];

                if (user.IdWebsite == 452) // Kuper SIR
                    items.push({ naem: "Xcelerate Staff Training - Listing Marketing (Kuper SIR)", link: "https://youtu.be/gbSvwtMZbvg"});

                var modal = UIManager.loadModal('modal-help', { items: items }, {}, function (formData, modalComplete) {
                    //do we need to do something here....
                });
                if (!modal.loaded) {
                    //we may add the modal.modal("hide") when links are clicked? 
                }
                modal.modal("show");
            });
        });

        $("#ProjectTask").on('click', function () {
            /*
            api.getProjectUsers(function (data) {
                var createdBy = api.getUserType() == "Agent" ? data.filter(function (user) { return user.IdAppUser == api.getIdAppUser() }) : data;
                var modal = UIManager.loadModal('modal-project', { title: "Add Project", assignee: data, createdBy : createdBy }, {}, function (formData, modalComplete) {
                    api.addProjectTask($.extend({}, formData), function (data) {
                        modalComplete(data);
                        if (callback) callback(data);
                    });

                }, true);
                modal.find("#CreatedBy").val(api.getIdAppUser());
                modal.find(".uniform").uniform();
                if (!modal.loaded) {
                    $('.form_datetime').datetimepicker('setStartDate', new Date());
                }
                var ajaxListingsSource = function (request, response) {
                    api.getCompanyListings({ keyword: request.term, maxRecords: 10 }, function (returndata) {
                        if (returndata.Status) {
                            response($.map(returndata.Data.listings, function (item) {
                                return {
                                    label: item.AddressDisplay,
                                    value: item.AddressDisplay,
                                    id: item.IdListing
                                };
                            }));
                        }

                    }, modal.find("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
                };


                modal.find(".autocomplete-listing").one("keydown", function () {

                    modal.find(".autocomplete-listing").autocomplete({
                        source: ajaxListingsSource,
                        minLength: 3,
                        select: function (e, ui) {
                            $(this).val(ui.item.value);
                            modal.find("input[name=IdListing]").val("");
                            modal.find("input[name=IdListing]").val(ui.item.id);
                        },
                        appendTo: "#suggestBox",
                        response: function (event, ui) {
                            // ui.content is the array that's about to be sent to the response callback.
                            if (ui.content.length === 0) {
                                modal.find("#empty-message").text("No listings found");
                            } else {
                                modal.find("#empty-message").empty();
                            }
                        }
                    });

                    modal.find(".autocomplete-listing").one("autocompletesearch", function () {
                        modal.find(".autocomplete-listing").autocomplete("option", "source", ajaxListingsSource);
                    });

                });

                modal.modal("show");
            });
            */
            UIManager.navigateTo("ProjectManager", {action:"AddProjectTask"});
        });
        $("#Accountability").on('click', function () {
            var  getReviewInfo = function getReviewInfo(project) {
                var review = project.serializeObjectById();
                review.rating = review.rating || "0";
                review.comments = review.comments || "N/A";
                return review;
            };
            var settings = {};
            var modalDefaults = { leadmode: 1 };
            //TODO: - [check name and id] on the listing detail page  - prefill the listing details...
                       
            var category = [{ Key: "PR", Value: "PR" }, { Key: "Listing eBlast", Value: "Listing eBlast" }, { Key: "Listing Brochure", Value: "Listing Brochure" }, {Key:"Facebook", Value:"Facebook"}];//api.getAEProjectType();
            //we should pass what here?
            api.getAEProjectConfig(function (config) {
                //console.log(config);
                api.getAgents(function (agents) {
                    var modal = UIManager.loadModal('modal-ae-project', { agents: agents, config: config, category: category }, modalDefaults,
                        function (formData, modalComplete) {
                            var projectFiles = [];
                            $.each(modal.find(".js-ae-file"), function (ind, ele) {
                                projectFiles.push($(ele).data('url'));
                            });

                            var projectUrls = [];
                            $.each(modal.find(".js-project-url"), function (ind, ele) {
                                if ($(ele).val()) {
                                    projectUrls.push($(ele).val());
                                }
                            });               
                            
                            var info = getReviewInfo(modal.find("#projectDetails"));
                          
                            
                        formData = $.extend(formData, info, { projectFiles: projectFiles.join(","), projectUrls: projectUrls.join(",") });

                        var isValid = true;
                        if (!formData["IdAEProject"] && formData["IdAEProject"] == "") {
                            modal.find("#js-project-id-label").validationEngine('showPrompt', 'Please select the AE Project.', 'load');
                            isValid = false;
                        }
                        if (!formData["Description"] && formData["Description"] == "") {
                            modal.find("#js-project-description-label").validationEngine('showPrompt', 'Please add description to selected project.', 'load');
                            isValid = false;
                        }
                        if (!formData["TimeSpent"] && formData["TimeSpent"] == "") {
                            modal.find("#js-project-timespent-label").validationEngine('showPrompt', 'Please provide time spent on the project', 'load');
                            isValid = false;
                        }
                        if (formData["rating"] == "0") {
                            modal.find("#rating-label").validationEngine('showPrompt', 'Not Rated - Please select at least one star.', 'load');
                            isValid = false;
                        }
                        
                        if (modal.find("#IdAgent").val()  == "") {
                            modal.find("#agent").validationEngine('showPrompt', 'Please select agent', 'load');
                            isValid = false;
                        }
                        if (formData["IdAgents"] && typeof (formData["IdAgents"])!="string") {
                            formData["IdAgents"] = $.grep(formData["IdAgents"], Boolean).join(",");
                        }
                        if (!isValid) return;
                        console.log(formData);
                        api.getUserDetail(function (user) {
                            if ((!formData["IdListing"] || formData["IdListing"] == "")&&(formData["DisplayAddress"]!="" )) {
                                var parts = [];
                                parts.push(user.IdWebsite);
                                parts.push("l");
                                parts.push("manual");
                                if (formData["MLSId"] && formData["MLSId"] != "")
                                    parts.push(formData["MLSId"]);
                                parts.push((new Date()).valueOf());
                                formData["IdListing"] = parts.join("-");  
                            }
                            api.appendAEProjectLog(formData, function (result) {
                                modalComplete(result);
                                api.appendRecordLookup($.extend({}, formData, { "thumbnail": formData.PropertyThumbnail, "title": formData.DisplayAddress }));
                            });
                         });
                        
                        }, true);
                    modal.find("[name='ShowOnListingReport']").iCheck('check');
                    //modal.find(".uniform").uniform();
                    //if (!modal.loaded) {
                    $("#IdAgent").select2("val", "");
                    
                        var el = modal.find('#rating-input');
                        el.rating({
                            min: 0,
                            max: 5,
                            step: 1,
                            size: 'xs',
                            showClear: true,
                            starCaptions: {                            
                                    1: 'Awful!',                            
                                    2: 'Not Good',                            
                                    3: 'It\'s Ok',                            
                                    4: 'Pretty Good',                            
                                    5: 'Perfect!'
                                }
                        });
                        el.on('rating.change', function () {
                            modal.find("#rating-label").validationEngine('hide');
                        });
                        modal.on("click", "[name=TimeSpent]", function (e) {
                            modal.find("#js-project-timespent-label").validationEngine("hide");
                        });
                        modal.on("click", "[name=Description]", function (e) {
                            modal.find("#js-project-description-label").validationEngine("hide");
                        });
                        modal.on("change", ".js-project-id", function (e) {
                            modal.find("#js-project-id-label").validationEngine('hide');
                            var showCategories = ($(this).find(":selected").text().trim() == "Advertising");

                            
                            if (showCategories) {
                                modal.find(".js-ad-category").show();
                            }
                            else {
                                modal.find(".js-ad-category").hide();
                            }
                            var selectedGroup = $(this).find(":selected").parent().attr("label");

                            if (selectedGroup == "Marketing") {
                                modal.find(".js-project-files-urls").show();
                            } else {
                                modal.find(".js-project-files-urls").hide();
                            }

                        });
                        
                       
                        modal.on("click", ".btn-new", function (e) {
                            if ($(this).find("i").hasClass("icon-plus")) {
                                modal.find(".address").val("");

                                modal.find("select[name=Channel]").removeAttr('disabled');
                                modal.find("input[name=IdListing]").removeAttr('disabled');
                                modal.find("input[name=DisplayAddress]").removeAttr('disabled');
                                modal.find("input[name=ListingPrice]").removeAttr('disabled');
                                modal.find("input[name=MLSId]").removeAttr('disabled');

                                modal.find("select[name=Channel]").val("Sales");
                                $.uniform.update();
                                modal.find("input[name=IdListing]").val("");
                                modal.find("input[name=DisplayAddress]").val("");
                                modal.find("input[name=ListingPrice]").val("");
                                modal.find("input[name=MLSId]").val("");
                                modal.find("input[name=PropertyThumbnail]").val("");
                                modal.find(".search-listing").find(".form-group").empty().end().hide();
                                modal.find(".add-listing").show();
                                $(this).find("i").removeClass("icon-plus").addClass("icon-minus");
                            } else {
                                modal.find(".add-listing").find("input").val("").end().hide();
                                modal.find(".add-listing").find("select[name=Channel]").attr('disabled', 'disabled');
                                modal.find("input[name=IdListing]").attr('disabled', 'disabled');
                                modal.find("input[name=DisplayAddress]").attr('disabled', 'disabled');
                                modal.find("input[name=ListingPrice]").attr('disabled', 'disabled');
                                modal.find("input[name=MLSId]").attr('disabled', 'disabled');
                                $(this).find("i").removeClass("icon-minus").addClass("icon-plus");
                            }
                            
                        });

                       

                        var ajaxListingsSource = function (request, response) {

                            api.getCompanyListings({ keyword: request.term, maxRecords: 10 }, function (returndata) {
                                if (returndata.Status) {
                                    api.setViewCache("listingLookup", $.map(returndata.Data.listings, function (item) {
                                        return {
                                            Channel: item.Channel,
                                            ListingPrice: item.PriceUnformatted,
                                            IdMLS: item.IdMLS,
                                            PropertyThumbnail:item.PropertyThumbnail,
                                            IdListing: item.IdListing
                                        };
                                    }));
                                    response($.map(returndata.Data.listings, function (item) {
                                        return {
                                            label: item.AddressDisplay,
                                            value: item.AddressDisplay,
                                            id: item.IdListing
                                        };
                                    }));
                                }

                            }, modal.find("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));                           
                        };



                        modal.find(".autocomplete-listing").one("keydown", function () {

                            modal.find(".autocomplete-listing").autocomplete({
                                source: ajaxListingsSource,
                                minLength: 3,
                                select: function (e, ui) {
                                    $(this).val(ui.item.value);
                                    var listing = api.getViewCache("listingLookup").filter(function (l) {
                                        return l.IdListing == ui.item.id;
                                    })[0];
                                    //console.log(listing);                                    
                                    modal.find("select[name=Channel]").removeAttr('disabled');
                                    modal.find("input[name=IdListing]").removeAttr('disabled');
                                    modal.find("input[name=DisplayAddress]").removeAttr('disabled');
                                    modal.find("input[name=ListingPrice]").removeAttr('disabled');
                                    modal.find("input[name=MLSId]").removeAttr('disabled');

                                    modal.find("select[name=Channel]").val(listing.Channel);
                                    $.uniform.update();
                                    modal.find("input[name=DisplayAddress]").val(ui.item.value);
                                    modal.find("input[name=ListingPrice]").val(listing.ListingPrice);
                                    modal.find("input[name=MLSId]").val(listing.IdMLS);
                                    modal.find("input[name=PropertyThumbnail]").val(listing.PropertyThumbnail);
                                    modal.find("input[name=IdListing]").val(ui.item.id);
                                   
                                },
                                appendTo: "#suggestBox",
                                response: function (event, ui) {
                                    // ui.content is the array that's about to be sent to the response callback.
                                    if (ui.content.length === 0) {
                                        modal.find("#empty-message").text("No listings found");
                                    } else {
                                        modal.find("#empty-message").empty();
                                    }
                                }
                            });

                            modal.find(".autocomplete-listing").one("autocompletesearch", function () {
                                modal.find(".autocomplete-listing").autocomplete("option", "source", ajaxListingsSource);
                            });


                        });
                    
                        var fileDropZone = modal.find(".js-dotted"),
                        selectFile = modal.find(".js-select-file");
                        var generateFileCallback = function (filename, url, type) {
                            var fileContainer = modal.find(".js-file-container");
                          
                            if (type && type.indexOf("image/") > -1) {
                                fileContainer.find("li").last().after('<li class="js-ae-file image dotted" data-url="' + url + '"><a class="remove js-remove-file"></a><img src="' + url + '"/></li>');
                            } else {
                                fileContainer.find("li").last().after('<li class="js-ae-file" data-url="' + url + '">' + '<div class="ae-file dotted" style="position:relative;">' + filename + '<a class="remove js-remove-file"></a></div></li>');
                            }
                        };
                        fileDropZone.on('drop dragdrop', function () {
                            fileDropZone.removeClass("is-hovered");
                            event.preventDefault();
                            for (var i = 0; i < event.dataTransfer.files.length; i++) {
                                var file = event.dataTransfer.files[i];
                                generateFile(event, file, generateFileCallback);
                            }
                        });

                        fileDropZone.on('dragleave', function () {
                            fileDropZone.removeClass("is-hovered");
                        });

                        fileDropZone.on('dragover', function (event) {
                            fileDropZone.addClass("is-hovered");
                            event.preventDefault();
                        });

                        fileDropZone.on('ondragend', function (event) {
                            event.preventDefault();
                        });

                        fileDropZone.on('click', function (event) {
                            event.preventDefault();
                            selectFile.trigger('click');
                        });

                        selectFile.on('click', function () {
                            $(this).val("");
                        });

                        selectFile.on('change', function () {
                            for (var i = 0; i < this.files.length; i++) {
                                var file = this.files[i];
                                
                                //if type is image lets pass parameter to generatefilecallback to include the image...
                                generateFile(this, file, generateFileCallback);
                            }
                        });

                        modal.find(".drag-drop").on("click",  ".js-remove-file", function (e) {
                            console.log(e);
                            $(e.currentTarget).closest("li.js-ae-file").remove();
                        });

                        /* Add & Delete Contact Fields */
                        modal.on("click.addMode", ".js-add-url", function (e) {
                           
                            var form = $(this).closest(".form-group");
                           
                            form.append( '<div class="extra clearfix">'  +
                                '<i class="icon-remove-sign"></i>'  +
                                '<div class="edit">'  +
                                    '<input type="text" class="js-project-url" placeholder="Project URL"  />' +
                                '</div>' + 
                                '</div>');
                            if (form.find(".extra").length > 0) form.find(".js-delete-url").show();
                            if (form.hasClass("deleting")) {
                                form.find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                            }
                        });

                        modal.on("click.deleteMode", ".js-delete-url", function () {
                            var form = $(this).closest(".form-group");
                            if (!form.hasClass("deleting")) {
                                $(this).removeClass("btn-red").addClass("btn-green").find("i").removeClass("icon-pencil").addClass("icon-ok");
                                form.addClass("deleting").find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                            } else {
                                $(this).removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
                                form.removeClass("deleting").find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
                            }
                        });

                        modal.on("click.deleteCell", ".icon-remove-sign", function () {
                            var form = $(this).closest(".form-group");
                            if (form.find(".extra").length == 1)
                                form.removeClass("deleting").find(".js-delete-url").hide().removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");

                            $(this).closest(".extra").remove();
                        });
                        /* End of Add & Delete Contact Fields */

                    //}
                    modal.find("#empty-message").empty();
                    modal.find(".js-ad-category").hide();


                    if (name == "listingdetailview") {
                        modal.find(".address").val(api.getViewCache("addressDisplay") || "");
                        modal.find(".search-listing").find(".form-group").empty().end().hide();

                        modal.find("select[name=Channel]").removeAttr('disabled');
                        modal.find("input[name=IdListing]").removeAttr('disabled');
                        modal.find("input[name=DisplayAddress]").removeAttr('disabled');
                        modal.find("input[name=ListingPrice]").removeAttr('disabled');
                        modal.find("input[name=MLSId]").removeAttr('disabled');

                        modal.find("select[name=Channel]").val(api.getViewCache("channel")||"");
                        $.uniform.update();
                        modal.find("input[name=IdListing]").val(api.getViewCache("idListing")||"");
                        modal.find("input[name=DisplayAddress]").val(api.getViewCache("addressDisplay") || "");
                        modal.find("input[name=ListingPrice]").val(api.getViewCache("listingPrice")||"");
                        modal.find("input[name=MLSId]").val(api.getViewCache("IdMLS") || "");
                        modal.find("input[name=PropertyThumbnail]").val(api.getViewCache("propertyThumbnail") || "");                   
                    }

                    

                    modal.modal("show");
                });
            });
            

        });
        $("#cmsWebsiteLogin").on('click', function (e) {
            var ele = $(e.currentTarget);
            api.getCMSWebsiteRedirect(function (response) {
                if (response.Status) {
                    //open new window
                    window.open(response.Data.websiteURL, '_blank');
                }
            }, ele, $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
       });

        $("#Messages").on('click', function () {

            api.getUtilityServiceContext({}, function (result) {               

                api.getAgentsAllFields(function (agents) {
                    api.setViewCache("BrokerAgentsAllFields", agents);
                    api.getOffices(function (offices) {
                        var context = $.extend({}, result, { title: "Message Center", offices:offices });
                        console.log(context);
                        var modal = UIManager.loadModal('modal-message-center', context, {}, function (formData, modalComplete) {
                            //do we need to do something here....
                        }, true);

                        //attachment functionality
                        var attachMessageCallback = function (message) {
                            if (message.status) {
                                Growl.success({ title: message.title, text: message.text });
                                $("#MessageBody").val($("#MessageBody").val() + message.shorturl);
                                modal.find(".btn.btn-blue.btn-xl.sms").removeClass("disabled");
                                modal.find(".btn.btn-blue.btn-xl.email").removeClass("disabled");
                                modal.find(".btn.btn-blue.btn-xl.both").removeClass("disabled");
                                modal.find("input[type = 'file']").val("");
                                var row = $('<tr></tr>');
                                var th = $("<th/>").text(message.filename);
                                row.append(th);
                                th = $("<th/>").text(message.shorturl);
                                row.append(th);
                                modal.find(".attached").append(row);
                                $.uniform.update();
                                $("#MessageBody").focus();
                            } else {
                                Growl.error({ title: message.title, text: message.text });
                            }
                        };
                        modal.off(".attach");
                        modal.on("change.attach", "input[type='file']", function (e) {
                            var types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png', 'image/bmp', 'application/pdf', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/msword', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 'application/vnd.ms-excel'];
                            var typesPrompt = "* Only image/jpeg, image/jpg, image/gif, image/bmp, application/pdf, application/msword and application/excel files are allowed";
                            $.each(e.target.files, function (key, value) {
                                if ($.inArray(value.type, types) == -1) {
                                    modal.find(".error").html(typesPrompt).show();
                                    modal.find("input[type = 'file']").val("");
                                    $.uniform.update();
                                } else {
                                    modal.find(".error").hide();
                                    modal.find("form")[0].submit();
                                }
                            });
                        });
                        UIManager.bindMessageEvents(FileTypeEnum.ATTACHMENT, attachMessageCallback);
                        //end attachment 

                        modal.find(".closable-chat-box").addClass("open");
                        /*
                        api.setViewCache("IdAgents", null); 
                        $('.autocomplete-agent').val(null);

                        var source = agents.map(function (a) {
                            return { label: a.AgentNameFirst + " " + a.AgentNameLast, value: a.AgentPhoto, id: a.IdAgent, lastname: a.AgentNameLast };
                        });

                        source.unshift({ label: "ALL STAFF", value: "../Includes/Images/default-placeholder.png", id: "STAFF", lastname: "Staff" });
                        source.unshift({ label: "ALL AGENTS", value: "../Includes/Images/default-placeholder.png", id: "ALL", lastname: "Agents" });
                        $(".autocomplete-agent").val("ALL AGENTS");
                        api.setViewCache("IdAgents", "ALL");
                       
                        $(".autocomplete-agent").one("keydown", function () {
                            $(".autocomplete-agent").autocomplete({
                                source: function (request, response) {
                                    var data = source.filter(function (ele) {

                                        if (ele.label.toLowerCase().startsWith(request.term.toLowerCase()) || ele.lastname.toLowerCase().startsWith(request.term.toLowerCase())) {
                                            return ele;
                                        } else {
                                            return null;
                                        }
                                    });
                                            response(data);
                                },
                                minLength: 1,
                                select: function (e, ui) {
                                    $(this).val(ui.item.label);
                                    api.setViewCache("IdAgents", ui.item.id);
                                    modal.find("#selected_agent").html(ui.item.label);
                                    modal.find(".note-to").html("Sending a message to ");
                                    modal.find(".avatar-small.agent").attr("src", ui.item.value);
                                    if (modal.find("#MessageBody").val().trim().length > 0) {
                                        modal.find(".btn.btn-blue.btn-xl.sms").removeClass("disabled");
                                        modal.find(".btn.btn-blue.btn-xl.email").removeClass("disabled");
                                        modal.find(".btn.btn-blue.btn-xl.both").removeClass("disabled");
                                    }
                                    return false;
                                },
                                appendTo: "#agentSuggest",
                                response: function (event, ui) {
                                    // ui.content is the array that's about to be sent to the response callback.
                                    if (ui.content.length === 0) {
                                        $("#empty-message").text("No agent found");
                                        api.setViewCache("IdAgents", null);
                                    } else {
                                        $("#empty-message").empty();
                                    }
                                }
                            });
                        });
                        $(".autocomplete-agent").trigger("click");
                        */
                        modal.find("#MessageBody").on("keyup", function (e) {
                            var message = $('#MessageBody').val();
                            //if (message.trim() != "" && api.getViewCache("IdAgents") != null) {
                            if (message.trim() != "") {
                                modal.find(".btn.btn-blue.btn-xl.sms").removeClass("disabled");
                                modal.find(".btn.btn-blue.btn-xl.email").removeClass("disabled");
                                modal.find(".btn.btn-blue.btn-xl.both").removeClass("disabled");
                            } else {
                                modal.find(".btn.btn-blue.btn-xl.sms").addClass("disabled");
                                modal.find(".btn.btn-blue.btn-xl.email").addClass("disabled");
                                modal.find(".btn.btn-blue.btn-xl.both").addClass("disabled");
                            }
                        });

                        modal.find(".btn.btn-blue.btn-xl.action").on("click", function (e) {
                            var messageVia = $(e.currentTarget).hasClass("sms") ? 20 :
                                ($(e.currentTarget).hasClass("email") ? 10 : 30);
                            var params = { "IdAgents": modal.find("[name='IdAgents']").val(), "Body": modal.find("textarea").val(), "MessageVia": messageVia };
                            //console.log(params);
                            //return;
                            api.pushMessage(params, function (response) {
                                if (response.Status) {
                                    modal.find("textarea").val("");
                                    modal.find(".attached").html("");
                                    modal.find(".btn.btn-blue.btn-xl.sms").addClass("disabled");
                                    modal.find(".btn.btn-blue.btn-xl.email").addClass("disabled");
                                    modal.find(".btn.btn-blue.btn-xl.both").addClass("disabled");
                                    Growl.success({ title: "Success", text: "Message Sent!" });
                                } else {
                                    Growl.error({ title: "Error", text: "Error Sending Message!" });
                                }
                            });
                        });

                        //Disable auto - refresh; add a button to call refresh on demand...
                        //modal.on('hidden.bs.modal', function () {
                        //clearInterval(api.getViewCache("messageRefreshId"));
                        //});

                        modal.modal("show");

                        $('#messageCenter').stop().animate({
                            scrollTop: 1000000
                        }, 1000);

                        api.setViewCache("refreshMessagesCallback", UIManager.refreshMessages);
                        api.getAllMessages();

                        modal.find(".btn.btn-blue.btn-xl.refresh").on("click", function (e) {
                            api.getAllMessages();
                        });
                        modal.find("#btnLoadAll").on("click", function (e) {
                            api.getAllMessages(true);
                        });

                    ////Disable auto - refresh; add a button to call refresh on demand...
                    //api.setViewCache("messageRefreshId", setInterval(api.getAllMessages, 5000));
                    });
                });
            }); //end api.getAgentsAllFields

        });

        $(".primary-sidebar li a:not(.accordion-toggle), #ios-footer .btn-group a.link, #Calendars").click(function () {
            var view = $(this).data("ref");
            if (view) UIManager.navigateTo(view);
        });

        if (!isMobile) {
            $("body").on("click", "#breadcrumbs .breadcrumb-button a.nav-link", function () {
                var view = $(this).data("ref");
                if (view) UIManager.navigateTo(view);
            });
        }

        if (isMobile)
            view.$(".show-browser").remove();
        else
            view.$(".show-mobile").remove();

        $(".primary-sidebar ul li a").each(function () {
            var sublist = null;
            if (id) {
                if (id == $(this).data("id")) {
                    $("[data-id='" + id + "']").parents("li").addClass("active");
                    sublist = $("[data-id='" + id + "']").closest("ul");
                }
            }
            else {
                if (name == ($(this).data("ref") + "view")) {
                    $(this).parents("li").addClass("active");
                    sublist = $(this).closest("ul");
                }
            }
            if (sublist && sublist.hasClass("collapse"))
                sublist.removeClass("collapse").addClass("in");

        });


        $("#ios-footer .btn-group a.link").each(function () {
            if (name == ($(this).data("ref") + "view")) $(this).addClass("active");
        });

        setupQuickSearch();
        UIManager.subview = view;
    };

    UIManager.masterView = null;
    UIManager.subview = null;

    UIManager.restrictedViews = null;

    UIManager.setRestrictedViews = function(views)
    {
        restrictedViews = views;
        console.log(views);
    }

    UIManager.navigateTo = function (view, params, newWindow) {

        params = params || {};
        //first make sure to remove all temp values cached for view
        if (!newWindow) api.resetViewCache();
        if (isMobile) {
            view = view + "view";
            // required for mobile, as it is case sensitive.
            view = view.toLowerCase();
            var options;

            var platform = (device.platform || "android").toLowerCase();

            if (UIManager.masterView) {
                UIManager.subview.remove();
                options = $.extend({ view: view, curUser: api.getAppUserName(),  isMobile: true, platform: platform }, params);
                UIManager.masterView.render(options);
                navHistory.push(options);
            }
            else {
                require(["./views/masterview"], function (View) {
                    options = { view: view, isMobile: true, platform: platform };
                    UIManager.masterView = new View(options);
                });
            }
        } else {
            var url = "/" + view;

            if ("id" in params)
                url = "/" + view + "/" + params.id;
            else if ("status" in params)
                url = "/" + view + "#" + params.status;
            else if ("tag" in params)
                url = "/" + view + "#" + params.tag;

            var qs = [];
            if ("referer" in params) {
                qs.push("referer=" + params.referer);
               
            }
            if ("action" in params) {
                qs.push("action=" + params.action);
            }
           
            url += qs.join("&").length>0? "?" + qs.join("&") : "";
            window.open(url, (newWindow) ? "_blank" : "_self");
        }
    };

    UIManager.navigateBack = function () {
        if (navHistory.length > 1) {
            var options = navHistory[navHistory.length - 2];

            if (options.view != "home") {
                navHistory.pop();
                UIManager.subview.remove();
                UIManager.masterView.render(options);
            }
        }
    };

    UIManager.openExternalUrl = function (url) {
        if (!isMobile) window.open(url, '_blank');
    };

    UIManager.resizeTables = function (target, arr) {

        for (var i = 0; i < arr.length; i++) {
            //target.fnSetColumnVis(arr[i], ($(window).width() > 767));
            target.column(arr[i]).visible($(window).width() > 767).draw();
        }

    };

    UIManager.getTemplate = function (params) {
        return getTemplateAjax(params);
        //the navbarlink is only opened when you are on manager page

    };

    var modals = {};

    // Load existing modals
    UIManager.getModal = function (name, defaults, callback) {
        //remove all event listener on .btn-once -- for reusable modal only.
        //TODO: should we remove validation once we reopen ?
        var modal = modals[name];
        if (modal) {
            modal.find(".btn-once").off();
            setupModal(modal, defaults, callback);
        }
        return modal;
    };

    // Load modal from template
    var counter = 1;
    UIManager.loadModal = function (name, context, defaults, callback, reload) {

        reload = (typeof reload === "undefined") ? false : reload;        
        if (name in modals) {           
            if (reload){
                modals[name].modal("hide");
                modals[name].remove();
            }
            else {
                var tmp = UIManager.getModal(name, defaults, callback);
                tmp.loaded = true;
                return tmp;
            }
        }
            

        var modalHtml = getTemplateAjax({ template: name, data: context, path: "modals/" });
        var modal = $(modalHtml);

        modals[name] = modal;
        $("body").append(modal);

        modal.find(".chzn-select").select2();
        modal.find(".uniform").uniform();
        modal.find('.icheck').iCheck({
            checkboxClass: 'icheckbox_flat-aero',
            radioClass: 'iradio_flat-aero'
        });

        
        modal.find(".tagsInput").tagsInput({ defaultText: '', interactive: true });

        modal.find(".form_datetime").datetimepicker({
            format: "m/d/yyyy",
            autoclose: true,
            startView: "month",
            minView: "month",
            maxView: "month",
            todayBtn: true,
            minuteStep: 15,
            startDate: getTodayDate("yyyy-mm-dd"),
            pickerPosition: "bottom-right"
        });



        modal.find("form").on("submit", function () {
            return false;
        });

        setupModal(modal, defaults, callback);

        return modal;
    };

    UIManager.promptResult = function (result, title, callback) {
        if (result.Status) {
            Growl.success({ title: "Success", text: title + " succeeded" });
            if (callback) callback(result);
        } else
            Growl.error({ title: "Error", text: (result.Message != "" && result.Message != "ErrorProcessingAction") ? result.Message : title + " failed. Please retry." });
    };

    
    function setupModal(modal, defaults, callback) {
        if (modal.find("form:first")) modal.find("form").validationEngine("hide");
        modal.find(".btn-group .btn input[type='radio']").prop("checked", false);
        modal.find(".icheck").iCheck('uncheck');
        modal.find(".btn-group .btn.active").removeClass("active");

        //custom button-group click event for accelerating mobile devices
        modal.on('click', '[data-toggle=crm-buttons]', function (e) {

            var $btn = $(e.target);
            var $btngroup = $(e.currentTarget);

            if (!$btn.hasClass('btn')) $btn = $btn.closest('.btn');
            if ($btn.hasClass("active")) return false;
            else {
                $btngroup.find("input[type=radio]").prop("checked", false);
                $btn.find("input[type=radio]").prop("checked", true);
                $btngroup.find(".active").removeClass("active");
                $btn.addClass("active");
                e.preventDefault();
            }
        });


        if (defaults) {
            modal.deserializeJSON(defaults);
            //hide validation on the form
            modal.find(".chzn-select").trigger("change");
            modal.find(".icheck").iCheck('update');
            modal.find(".btn-group .btn input[type='radio']:checked").closest('.btn').addClass("active");

            modal.find(".tagsInput").each(function (index, value) {
                $(this).importTags(defaults[value.name]);
            });

            $.uniform.update();

            if ("title" in defaults) {
                modal.find(".modal-header h6").text(defaults.title);
                modal.data("title", defaults.title);
            };

            //create predefined tags
            if (typeof defaults.PredefinedTagValues != 'undefined' && $(".js-predefined-tags").length == 0) {
                if (defaults.PredefinedTagValues.length > 0) {
                    var element = '';
                    for (i = 0; i < defaults.PredefinedTagValues.length; i++) {
                        element += '<input type="button" class="tag js-add-tag" value="' + defaults.PredefinedTagValues[i] + '"/>';
                    };
                    var predefinedTagsHtml = '<div class="predefined-tags js-predefined-tags group">' +
                    '<a class="arrow"></a>' + element + '</div>';
                    $(predefinedTagsHtml).insertAfter(".tagsinput");
                    //$(predefinedTagsHtml).insertAfter("#tags");
                };
            };
        }
       
        if (callback) {
            
            var form = modal.find("form:first");
            modal.off(".modalManager");
            modal.on("click.modalManager", "input,textarea", function () {
                $(this).validationEngine('hide');
            });

            modal.on("click.modalManager", ".btn-submit", function () {
                
                if (form.validationEngine("validate")) {
                    var radios = modal.find(".radio-required");
                    
                    if (radios.length > 0) {
                        var radioValidated = false;
                        radios.each(function (i, e) {
                            if ($(e).prop("checked")) {
                                radioValidated = true;
                                return false;
                            }
                        });

                        if (!radioValidated) {
                            $("#requiredStatus").validationEngine('showPrompt', 'Lead Status is required!', 'load');
                            return false;
                        }
                    }

                    var submittype = $(this).data("submittype");
                   
                    var data = $.extend({}, { submittype: submittype }, form.serializeObject());

                    callback(data, function (result, showPrompt) {
                        showPrompt = showPrompt !== false;
                        if (showPrompt)
                            UIManager.promptResult(result, modal.data("title"));

                        modal.modal('hide');
                    });
                }
            });
        }
    }

    // TBD: 1/31/2015, Commented by Yan. Deprecated.
    // Load existing wizards
    //    UIManager.getWizard = function (name, defaults) {
    //        var wizardModal = modals[name];

    //        if (defaults) {
    //            wizardModal.el.deserializeJSON(defaults);
    //            wizardModal.el.find(".chzn-select").trigger("change");
    //            $.uniform.update();
    //            wizardModal.el.find(".icheck").iCheck("update");
    //        }

    //        return wizardModal;
    //    };

    // Load wizard from template and set it up
    UIManager.loadWizard = function (name, context, options) {
        var wizardModalHtml = getTemplateAjax({ template: name, data: context, path: "modals/" });
        var wizardModal = $(wizardModalHtml);
        $("body").append(wizardModal);

        wizardModal.find(".chzn-select").select2();
        wizardModal.find(".uniform").uniform();
        wizardModal.find('.icheck').iCheck({
            checkboxClass: 'icheckbox_flat-aero',
            radioClass: 'iradio_flat-aero'
        });
        wizardModal.find(".form_datetime").datetimepicker({
            format: "m/d/yyyy",
            autoclose: true,
            startView: "month",
            minView: "month",
            maxView: "month",
            todayBtn: true,
            minuteStep: 15,
            startDate: getTodayDate("yyyy-mm-dd"),
            pickerPosition: "bottom-left"
        });

        wizardModal = wizardModal.wizard(options);
        wizardModal.el.find("form").addClass("fill-up " + name);
        modals[name] = wizardModal;

        return wizardModal;
    };

    var mustache_templates = {};

    var defaults = {
        path: "",
        extension: ".txt",
        callback: $.noop
    };

    function getTemplateAjax(params) {
        
        var options = $.extend({}, defaults, params);
       
        var customTKey = options.path == "" ? options.template : "/" + options.path + options.template;
        var t = config.templates[customTKey]  || (options.path + options.template);
        var template = mustache_templates[t];
        
        if (!template) {
            $.ajax({
                url: tplBaseUrl + t + options.extension + "?v=" + APP_VERSION,
                dataType: "text",
                async: false,
                success: function (data) {                     
                    mustache_templates[t] = template = data;
                }
            });
        }
        //Brian - the new logic to remove elements by IdPermissionGroup 
        //the elements that should be restricted to level say 900 and above should have 
        //data-permission defined to data-permission = 900;
        //we will parse the returned html and remove all elements with higher permission level set  that the user's ..
        var container = $("<div />");
        container.html(Mustache.render(template, options.data));
        //lets remove elements 
        var idPermissionGroup = api.getPermissionGroup();
        if (idPermissionGroup) {
            var elementsToRemove = container.find("*").filter(function (i, el) {
                return $(this).data("permission") !== undefined
                    && $(this).data("permission") > idPermissionGroup;
            });
            $.each(elementsToRemove, function (ind, ele) {
                $(ele).remove();
            });
        }
        
        if (restrictedViews && restrictedViews.length > 0) {
            $.each(restrictedViews, function (ind, restrictedView) {
                var elementsToRemove = container.find("[data-source='" + restrictedView + "']");
                $.each(elementsToRemove, function (ind, ele) {
                    $(ele).remove();
                });
            });
        }
        return container.html();
    }
    UIManager.generateFile = generateFile;

    function generateFile(e, file, callback) {

        api.getUtilityServiceContext({}, function (result) {
            var uri = result.ServiceUrl + '/uploadpublic',
            token = result.Token,
            type = FileTypeEnum.UPLOADONLY;
            //fileContainer = modal.find(".js-file-container");

            var xmlHttpRequest = new XMLHttpRequest();
            xmlHttpRequest.onreadystatechange = function (e) {
                //we cant access status or most of the xmlHttpRequest data...

                if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                    try {
                        var message = JSON.parse(xmlHttpRequest.responseText);
                        var url = message.Url;
                        var filename = message.FileName;
                        if (message.status) {
                            if (callback) {                                
                                callback(filename, url, file.type);
                            }
                            Growl.success({ title: message.title, text: message.text });
                        }
                        else {
                            Growl.error({ title: message.title, text: message.text });
                        }
                    } catch (ex) {
                        console.log(ex);
                    }
                }
            };
            xmlHttpRequest.open("POST", uri, true);
            var formData = new FormData();

            formData.append("uploadedFile", file);
            formData.append("Token", token);
            formData.append("IdFileType", type);
            formData.append("postMessageToParent", false);
            formData.append("doSave", false);
            xmlHttpRequest.send(formData);
        });
    };

    function setupQuickSearch() {
        var autocompletefield = $(".search-query");
        
        var ajaxQuickSearchSource = function (request, response) {

            api.getQuickSearchResults({ keyword: request.term, maxRecords: 10 }, function (returndata) {
                if (returndata.Status) {
                    api.setViewCache("quickSearchLookup", returndata.Data.quicksearch);
                    response($.map(returndata.Data.quicksearch, function (item) {
                        var temp = [];
                        var re = new RegExp(request.term, 'gi');
                        temp.push(item.DisplayHTML.toUpperCase().replace(re, "<b>" + request.term.toUpperCase() + "</b>"));                        
                        return {
                            label: temp.join("<br/>"),
                            value: item.DisplayName,
                            id: item.ResultId
                        };
                    }));
                }

            }, $("#quicksearchLoader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        };

        autocompletefield.on("click", function (e) {
            $(e.currentTarget).attr("placeholder", "Type min 3 char to search");
            console.log(e.keyCode);
           
        });
        autocompletefield.on("focusout", function (e) {
            $(e.currentTarget).attr("placeholder", "Search");
        });
        autocompletefield.on("keydown", function (e) {
            if (e.keyCode == 13) {
                //this.cancelSearch(e);
                $(e.currentTarget).trigger("focusout");
                e.preventDefault();
                //we can call cancerSearch(e)?
            }
        });

        autocompletefield.one("keyup", function (e) {
            
            autocompletefield.autocomplete({
                source: ajaxQuickSearchSource,
                minLength: 3,
                select: function (e, ui) {
                    $(this).val(ui.item.value);
                    var item = api.getViewCache("quickSearchLookup").filter(function (ele) {
                        return ele.ResultId == ui.item.id;
                    })[0];
                    //create a link and simulate the click event 
                    var qsnavigatelink = $(".quicksearchnavigate");

                    qsnavigatelink.attr("href", item.Link);
                    qsnavigatelink.attr("target", item.LinkTarget);
                    qsnavigatelink[0].click();

                    //UIManager.navigateTo("ContactDetail", { id: item.Id });
                },
                appendTo: "#quickSearchSuggest",
                response: function (event, ui) {
                    // ui.content is the array that's about to be sent to the response callback.
                    if (ui.content.length === 0) {

                        $("#quicksearch-empty-message").text("No results found");
                    } else {

                        $("#quicksearch-empty-message").empty();
                    }
                }
            }).data("ui-autocomplete")._renderItem = function (ul, item) {
                return $("<li></li>")
                   .data("item.autocomplete", item)
                   .append("<a>" + item.label + "</a>")
                   .appendTo(ul);
            };

            autocompletefield.one("autocompletesearch", function () {
                autocompletefield.autocomplete("option", "source", ajaxQuickSearchSource);
            });


        });
    }
    return UIManager;
});