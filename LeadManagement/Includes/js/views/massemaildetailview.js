define(["uimanager", "addonmanager", "api", "backbone", "ckeditor-jquery"], function (UIManager, AddonManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",
        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("activeEmail", null);
                api.setViewCache("totalEmail", null);
                api.setViewCache("id", options.id);
                me.render(options);
                UIManager.formatView(me);
            });
        },

        render: function (options) {
            var me = this;

            api.getContactGroups({}, function (contactGroups) {
                api.getMassEmailStats({ IdCampaign: api.getViewCache("id") }, function (response) {
                    //TODO: Question to Brian how do I map them and what is subscribed? i changed to unsubscribed ... 
                    if (response.Status) {
                        api.getMassEmailReciepientGroups({ idcampaign: api.getViewCache("id") }, function (responseData) {
                            var result = response.Data.massEmailStats;
                            var impressions = response.Data.impressions;
                            var impressionlinks = response.Data.impressionlinks;
                            var impressioncontacts = response.Data.impressioncontacts;
                            var openedContacts = response.Data.opened;

                            var statsdata = {};

                            statsdata["Impressions"] = [];
                            var impressionStatsAll = { name: "All", contactsAndClicks: impressioncontacts.length + " contacts / " + impressions.length + " clicks", checked: "checked" };
                            statsdata["Impressions"].push(impressionStatsAll);


                            $.each(impressionlinks, function (ind, link) {
                                console.log(link);
                                var records = impressions.filter(function (ele) {
                                    return ele.Link == link;
                                });
                                console.log(records);
                                //getting distinct contacts per links
                                var contacts = [];
                                $.each(records, function (i, record) {

                                    if ($.inArray(record["IdContact"], contacts) < 0) {
                                        contacts.push(record["IdContact"]);
                                    }
                                });

                                var impressionStats = { name: link, contactsAndClicks: contacts.length + " contacts / " + records.length + " clicks" };
                                statsdata["Impressions"].push(impressionStats);

                            });


                            $.each(result, function (ind, ele) {
                                ele["Detail"] = (ele.IdLead != 0) ? "LeadDetail" : "ContactDetail";
                                ele["IdLeadOrContact"] = (ele.IdLead != 0) ? ele.IdLead : ele.IdContact;
                            });

                            statsdata["EmailSent"] = result; //all users
                            statsdata["EmailOpened"] = result.filter(function (item) {
                                return (item.ValidationStatus == 1 || item.ValidationStatus == 10);
                            });


                            $.each(statsdata["EmailOpened"], function (ind, ele) {
                                var opencount = openedContacts.filter(function (contact) {
                                    return contact.IdContact == ele.IdContact;
                                });
                                ele.openCount = opencount.length;
                            });

                            statsdata["EmailClicked"] = result.filter(function (item) {
                                return item.ValidationStatus == 10;
                            });

                            $.each(statsdata["EmailClicked"], function (ind, ele) {
                                var totalClicks = impressions.filter(function (contact) {
                                    return contact.IdContact == ele.IdContact;
                                });
                                ele.linkClicks = [];
                                ele.linkClicks.push({ link: "All", clicks: totalClicks.length });
                                $.each(impressionlinks, function (ind, url) {
                                    var clicks = impressions.filter(function (item) {
                                        return item.IdContact == ele.IdContact &&
                                            item.Link == url;
                                    });
                                    ele.linkClicks.push({ link: url, clicks: clicks.length });
                                });
                            });
                            statsdata["EmailUnsubscribed"] = result.filter(function (item) {
                                return item.ValidationStatus == -1;
                            });
                            statsdata["EmailBounced"] = [];
                            statsdata["EmailBounced"] = result.filter(function (item) {
                                return item.ValidationStatus == -100;
                            });

                            var total = statsdata.EmailSent.length;
                            var opened = statsdata.EmailOpened.length;
                            var clicked = statsdata.EmailClicked.length;
                            var bounced = statsdata.EmailBounced.length;
                            var unsubscribed = statsdata.EmailUnsubscribed.length;

                            // getting reciepient groups
                            if (responseData.Status) {
                                var groups = responseData.Data.groups;
                                var temp;
                                var displayGroups = [];
                                var idstatusgroups = groups["IdStatusGroups"];
                                var statusgroups = [];
                                if (idstatusgroups) {
                                    temp = idstatusgroups.split(",");
                                    var statusGroups = api.getLeadStatus();
                                    $.each(temp, function (ind, ele) {
                                        var lg = statusGroups.filter(function (g) {
                                            return g.Value == ele;
                                        });
                                        if (lg.length > 0) {
                                            statusgroups.push(lg[0].Key);
                                        }
                                    });

                                    displayGroups.push({ "name": "Lead Status Group", "value": statusgroups.join(",") });
                                }

                                var idleadtypegroups = groups["IdLeadTypeGroups"];
                                var leadtypegroups = [];
                                if (idleadtypegroups) {
                                    temp = idleadtypegroups.split(",");
                                    var leadTypeGroups = api.getLeadType();
                                    $.each(temp, function (ind, ele) {
                                        var lg = leadTypeGroups.filter(function (g) {
                                            return g.Value == ele;
                                        });
                                        if (lg.length > 0) {
                                            leadtypegroups.push(lg[0].Key);
                                        }
                                    });
                                    displayGroups.push({ "name": "Lead Type Group", "value": leadtypegroups.join(",") });

                                }

                                var taggroups = groups["IdTagGroups"];
                                if (taggroups) {
                                    displayGroups.push({ "name": "Tag Group", "value": taggroups });
                                }

                                var idcontactgroups = groups["IdContactGroups"];
                                var contactgroups = [];
                                if (idcontactgroups) {
                                    temp = idcontactgroups.split(",");

                                    $.each(temp, function (ind, ele) {
                                        var cg = contactGroups.filter(function (g) {
                                            return g.IdContactGroup == ele;
                                        });
                                        if (cg.length > 0) {
                                            contactgroups.push(cg[0].Name);
                                        }
                                    });
                                    displayGroups.push({ "name": "Contact Group", "value": contactgroups.join(",") });
                                }
                                //api.setViewCache("groups", displayGroups);


                                // end getting reciepient groups
                                
                                $.each(groups.ContactsInfo, function (ind, ele) {
                                    if (ind == groups.ContactsInfo.length - 1) {
                                        ele = $.extend(ele, { coma: false });
                                    }else {
                                        ele = $.extend(ele, { coma: true });
                                    }
                                    
                                })
                                api.setViewCache("idDripEmail", groups.IdDripEmail);
                                var data = $.extend({}, options, statsdata,
                                    {
                                        total: total,
                                        CampaignName: groups.CampaignName,
                                        Contacts: groups.ContactsInfo,
                                        IdContacts: groups.IdContacts,
                                        CampaignStatus: (groups.ProcessStatus == 100 && groups.ScheduledDateTime != '') ? 110 : groups.ProcessStatus,
                                        ScheduledDateTime:groups.ScheduledDateTime,
                                        showApproveRejectButtons: (groups.ProcessStatus == 100 && api.getUserType()=="Broker" ? true : false),
                                        CampaignEmailSubject: groups.CampaignEmailSubject,
                                        token: groups.CampaignPublicAccessToken,
                                        opened: opened,
                                        clicked: clicked,
                                        bounced: bounced,
                                        unsubscribed: unsubscribed,
                                        groups: displayGroups,
                                        wrapped: function () {
                                            return function (text, render) {
                                                var text = render(text);
                                                text = Math.round(text / total * 100) + "%";
                                                return text;
                                            };
                                        },
                                        wrappedStatus: function () {
                                            return function (text, render) {
                                                var status = parseInt(render(text));
                                                var displayStatus = [];
                                                var csscls = [];

                                                switch (status) {
                                                    case -1:
                                                        displayStatus.push("Rejected");
                                                        csscls.push("red");
                                                        break;
                                                    case 0:
                                                        displayStatus.push("Queued");
                                                        csscls.push("default");
                                                        break;
                                                    case 1:
                                                        displayStatus.push("Completed");
                                                        csscls.push("default");
                                                        break;
                                                    case 2:
                                                        displayStatus.push("Processing");
                                                        csscls.push("default");
                                                        break;
                                                    case 10:
                                                        displayStatus.push("Scheduled");
                                                        csscls.push("blue");
                                                        break;
                                                    case 100:
                                                        displayStatus.push("Pending Review");
                                                        csscls.push("warning");
                                                        break;
                                                    case 110:
                                                        displayStatus.push("Scheduled");
                                                        csscls.push("blue");
                                                        displayStatus.push("Pending Review");
                                                        csscls.push("warning");
                                                        break;
                                                }

                                                var statusDisplay = "";
                                                for (var i = 0; i < displayStatus.length; i++) {
                                                    statusDisplay += " <span id='status' class='label label-" + csscls[i] + "' >" + displayStatus[i] + "</span>";
                                                }

                                                return statusDisplay;
                                            };
                                        },
                                        editPendingCampaign: (groups.ProcessStatus == 100 && api.getUserType() == "Broker")?true:false
                                        //
                                    });

                                api.setViewCache("totalEmail", total);

                                me.$el.html(UIManager.getTemplate({ template: "massemaildetail", data: data }));
                                UIManager.formatView(me);
                                //hide the impression section - enabled only when email-clicked button is clicked
                                $("#impressions").hide();
                                $(".contactimpressions").hide();

                                /*api.getCampaingSocialCounts({ campaignPublicAccessToken: groups.CampaignPublicAccessToken }, function (respData) {
                                var socialShareCounts = respData.Data;
                                console.log(socialShareCounts);
                                $("#facebook").html((socialShareCounts["facebook"] || 0) + " total likes");
                                $("#twitter").html((socialShareCounts["twitter"] || 0) + " total tweets");
                                $("#linkedin").html((socialShareCounts["linkedin"] || 0) + " total shares");
                                $("#pinterest").html((socialShareCounts["pinterest"] || 0) + " total pins");
                                $("#googleplus").html((socialShareCounts["googleplus"] || 0) + " total  +1's");
                                });*/


                                $(".easy-pie-chart").easyPieChart({
                                    lineWidth: 8,
                                    size: 90,
                                    lineCap: "square",
                                    barColor: "#6e97aa",
                                    scaleColor: "#6B787F",
                                    animate: 600
                                });


                            }


                        });
                    }

                });
            });
            return this;
        },

        events: {
            "click .action-nav-button": "emailDetail",
            "click #btnToCSV": "downloadCSV",
            "click #btnViewCampaign": "viewCampaign",
            "click #btnEditPendingCampaign": "editPendingMassEmailCampaign",
            "click .rd-impressions": "showContactImpressions",
            "click #btnConfirmApproveReject": "showApproveRejectDialog"           
        },
        editPendingMassEmailCampaign: function (e) {
            var id = api.getViewCache("id");

            var callback = function (formData, modalComplete) {
                console.log(formData);
                var body = CKEDITOR.instances["textarea-edit"].getData();
                var subject = formData["Subject"];
                var iddripemail = formData["IdDripEmail"];
                var params = $.extend({}, { body: body, IdDripEmail: iddripemail, subject: subject });
                api.updateQueueDripEmail(params, function (result) {
                    modalComplete(result);                    
                });
            };
            var modal = UIManager.loadModal('modal-edit-drip', {}, {}, callback, true);

            api.getQueueDripEmailPending({ "idcampaign": id }, function (response) {
                if (response.Status) {
                    modal.find("[name='Subject']").val(response.Data.queueDripEmail.Subject);
                    modal.find("[name='IdDripEmail']").val(response.Data.queueDripEmail.IdDripEmail);
                    var myEditor = CKEDITOR.replace("textarea-edit", {
                        customConfig: '../ckeditor/config_full.js'
                    });
                    myEditor.setData(response.Data.queueDripEmail.Body);
                    myEditor.updateElement();
                    modal.modal("show");
                }
            });

        },
        showApproveRejectDialog: function () {
            var processStatus = 0;
            var me = this;
            var modal = UIManager.loadModal(
                'modal-approve-reject',
                { title: "Pending Review", prompt: "This campaign email is currently pending review. Please review and click 'Approve' or 'Reject' to proceed." },
                {},
                function (formData, modalComplete) {
                    if (formData.submittype == "approve") {
                        processStatus = 0;
                        me.render();
                        UIManager.formatView(me);
                    }
                    else {
                        processStatus = -1;
                    }
                    console.log({ IdDripEmail: api.getViewCache("idDripEmail"), "ProcessStatus": processStatus });
                    var params = { IdDripEmail: api.getViewCache("idDripEmail"), "ProcessStatus": processStatus };

                    api.updateDripEmailStatus(params, function (response) {
                        if (response.Status) {
                            console.log(processStatus);
                            if (processStatus == 0) {
                                window.setTimeout(function () {
                                    UIManager.navigateTo("MassEmailDetail", { id: api.getViewCache("id") });
                                }, 100);

                            } else {
                                //TODO:Ask Brian
                                window.setTimeout(function () {
                                    UIManager.navigateTo("MassEmailManager");
                                }, 500);
                            }
                        }
                        modalComplete(response);
                    });
                });
            modal.modal("show");
        },
        showContactImpressions: function (e) {

            var link;
            if (e) {
                link = $(e.currentTarget).val();
            } else {
                link = $('.rd-impressions:checked').val();
            }
            console.log(link);
            $(".contactimpressions").hide();
            if (link != "All") {
                $(".btn-lead-detail").parent().hide();
                $(".contactimpressions[data-ref='" + link + "']").each(function () {
                    $(this).parent().show();
                });
            } else {
                $(".email-clicked .col-sm-3").show();
                $(".btn-lead-detail").show();
            }
            $(".contactimpressions[data-ref='" + link + "']").show();
        },
        viewCampaign: function (e) {
            var $target = $(e.currentTarget);
            var token = $target.data("token");
            api.getUtilityServiceContext({}, function (data) {
                window.open(data.EmailServiceUrl + '/viewInBrowser?accesstoken=' + token, '_blank');
            });
        },
        downloadCSV: function (e) {
            var $target = $(e.currentTarget);
            var verifiedStatus = $target.data("verifiedstatus");
            verifiedStatus = verifiedStatus.split("-")[1];
            console.log(verifiedStatus);
            var impressionUrl = "";
            if (verifiedStatus == "clicked") {
                impressionUrl = encodeURIComponent($('.rd-impressions:checked').val());
            }
            api.getUtilityServiceContext({}, function (data) {
                var path = '/campaignStatsToCSV?impressionUrl=' + impressionUrl + '&verifiedstatus=' + verifiedStatus + '&idcampaign=' + api.getViewCache("id") + '&token=' + data.Token;


                $("<iframe/>").attr({
                    src: data.ServiceUrl + path,
                    style: "visibility:hidden;display:none"
                }).appendTo('body');

                /*$("<iframe/>").attr({
                src: "http://localhost:9411" + path,
                style: "visibility:hidden;display:none"
                }).appendTo('body');*/

            });
        },
        emailDetail: function (e) {

            var $target = $(e.currentTarget);
            var name = $target.find("a").attr("class");



            $("#emailDetail").find("#btnToCSV").data("verifiedstatus", name);

            if (name == "email-clicked") {

                $("#impressions").show();
                this.showContactImpressions();

            } else {

                $("#impressions").hide();
                $(".contactimpressions").hide();
                $(".email-clicked .col-sm-3").show();
                $(".btn-lead-detail").parent().show();

                if (name == "email-opened") {
                    $(".contactopen").show();
                } else {
                    $(".contactopen").show();
                }

            }

            var html = $target.find("a").data("email");
            var value = parseFloat($target.find("a").data("value"));

            if (api.getViewCache("activeEmail") == name) return false;

            else {

                $(".easy-pie-chart").data('easyPieChart').update(Math.round(value / api.getViewCache("totalEmail") * 100));
                $(".easy-pie-chart").find("span").html(html);

                $("#emailDetail .chat-box").show();
                $("#emailDetail .content").find(".row").hide().end().find("." + name).show();
                $("#massEmailInfo .action-nav-button").children(".label-green").hide();
                $target.closest(".action-nav-button").children(".label-green").show();

                api.setViewCache("activeEmail", name);
            }
        }

        /*
         if (status >= 100 && api.getUserType()=="Broker") {
                        
                        actionhtml += " <button class='tip btn btn-massemail-edit btn-warning' title='Edit' data-id='" + aData.Id + "'><i class='icon-pencil'></i></button>";
                    }
        */

    });
});