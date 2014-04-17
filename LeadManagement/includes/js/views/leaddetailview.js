define(["uimanager", "api", "mobile", "config", "backbone"], function (UIManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.leadContext = null;
            this.LeadStatusLookup = {};
            this.idLead = options.id;
            this.initLeadAction();
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "leaddetail", data: options }));
            UIManager.formatView(this);
            this.loadLeadData();
            return this;
        },

        events: {
            "click #toolBar #btn_edit": "processLead",
            "click #toolBar .activity": "processActivity",
            "click .navLink": "onNavLink",
            "click #btn_addContact": "addToContacts",
            "click #btn_call": "makeCall",
            "click #btn_delete": "deleteLead",
            "click .listing-picker": "showListingPicker",
            "click #showall": "toggleShowAll",
            "click .btn_detailCampaign": "navigateToCampaignDetail"
        },
        navigateToCampaignDetail: function (e) {
            var idCampaign = $(e.target).data("id");
            UIManager.navigateTo("CampaignDetail", { id: idCampaign });
        },
        toggleShowAll: function (e) {
            var ele = $(e.target);
            if (ele.data("action") == "show") {
                //show all the records
                $("#activityHistory table").find('tr.datarow').show();
                ele.html("Hide <i class='icon-sort-up'></i>");
                ele.data("action", "hide");
            } else {
                $("#activityHistory table").find('tr.datarow:gt(10)').hide();
                ele.html("Show All <i class='icon-sort-down'></i>");
                ele.data("action", "show");
            }
        },
        makeCall: function () {
            var phone = this.leadContext.Phone;
            var idLead = this.idLead;
            var idAgent = this.leadContext.IdAgent;
            var me = this;

            api.logCall(idLead, idAgent, function (result) {
                UIManager.promptResult(result, "Add Acctivity", function (result) { me.loadLeadData(); });
            });

            mobile.makeCall(phone);
        },

        deleteLead: function () {
            modal = UIManager.loadModal('modal-delete-lead', { "title": "Delete Lead", idcontact: this.leadContext.IdContact }, {},
                $.proxy(function (formData, modalComplete) {
                    api.deleteLead($.extend({}, formData, { idlead: this.idLead }), function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            //TODO: is it ok to use setTimeout in the view?
                            setTimeout(function () { UIManager.navigateTo("leadmanager"); }, 500);
                        }
                    });
                }, this)
                );
            modal.modal("show");
        },

        initLeadAction: function () {
            api.getAgents(function (result) {
                UIManager.loadModal('modal-reassign', { "title": "Reassign Leads", "agents": result });
            });

            //save in cache and return - one sync call will be made to get leadstatus
            this.LeadStatusLookup = api.getLeadStatus();

            UIManager.loadModal('modal-lead', { "title": "Edit Details", "leadstatus": this.LeadStatusLookup });

        },

        loadLeadData: function () {
            api.getLeadDetail(this.idLead, $.proxy(function (result) {
                this.leadContext = result;
                if (result.LeadStatus) {
                    result.LeadStatus = getKeyByValue(this.LeadStatusLookup, result.LeadStatus);
                }
                if (result.LeadType) {
                    result.LeadType = getKeyByValue(api.getLeadType(), result.LeadType);
                }
                if (result.Phone) {
                    var regexPhoneUsa = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
                    if (regexPhoneUsa.test(result.Phone)) {
                        result.PhoneDisplay = result.Phone.replace(regexPhoneUsa, "($1) $2-$3");
                    } else
                        result.PhoneDisplay = result.Phone;
                }
                var camp = new Array();
                if (result.Campaigns.length > 0) {
                    $.each(result.Campaigns, function (ind, ele) {
                        ele.Active = (ele.Active) ? 'Active' : 'Inactive';
                        ele.Ratio = ((ele.EmailSentValidated / (ele.EmailSentValidated + ele.EmailSentPending)) * 100).toFixed();
                        ele.EmailsSent = ele.EmailSentValidated + ele.EmailSentPending;
                        ele.Frequency = getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], ele.Frequency);
                        camp.push(ele);
                    });
                }
                result.Campaigns = camp;
                result.LeadCampaignCount = camp.length;
                result.ActivityCount = result.Activities.length;
                result.ContactsCount = result.ChildContacts.length;
                if (result.Valid) {
                    result = $.extend({}, result, config);

                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "lead", data: result });
                    UIManager.loadModal('modal-add-contact', { "title": "Add To PhoneBook", "name": this.leadContext.Name, "phone": this.leadContext.Phone, "email": this.leadContext.Email });
                    $("#dataLead").html(leadhtml);
                    if (result.Activities.length <= 10) {
                        $("#showall").closest("tr").hide();
                    }
                    $("#activityHistory table").find('tr.datarow:gt(10)').hide();
                    $("#leadCampaigns table").find(".tip").tooltip("destroy").tooltip();
                }
                else {
                    $("#dataLead").html("Invalid Lead");
                }

            }, this));
        },

        processLead: function (e) {
            var name = this.leadContext.Name;
            var email = this.leadContext.Email;
            var phone = this.leadContext.Phone;
            var lastActive = this.leadContext.LastActive;
            var leadStatus = getValueByKey(this.LeadStatusLookup, this.leadContext.LeadStatus);
            //console.log("leadstatus : " + leadStatus);
            var me = this;
            var modal = UIManager.getModal(
                    'modal-lead',
                    { "Name": name, "Email": email, "Phone": phone, "Comments": "", "LastActive": lastActive, "LeadStatus": leadStatus },
                    function (formData, modalComplete) {
                        api.updateLead(me.idLead, formData, function (result) {
                            modalComplete(result);
                            me.loadLeadData();
                        });
                    }
            );
            modal.modal("show");
        },

        addToContacts: function () {
            var params = { "name": this.leadContext.Name, "phone": this.leadContext.Phone, "email": this.leadContext.Email };
            modal = UIManager.getModal("modal-add-contact");
            modal.modal("show");
            modal.on("click.modalManager", ".btn-submit", function () {
                modal.modal('hide');
                mobile.addToContact(params);
            });
        },

        processActivity: function (e) {
            var context = {};
            var modal = null;
            var activitytype = $(e.target).closest(".activity").data("type");
            var idLead = this.idLead;
            var idAgent = this.leadContext.IdAgent;
            var me = this;

            switch (activitytype) {
                case ActivityTypeEnum.REASSIGNLEAD:
                    modal = UIManager.getModal(
                        "modal-reassign",
                        { "idagent": idAgent },
                        function (formData, modalComplete) {
                            api.reassignLead(idLead, formData, function (result) {
                                modalComplete(result);
                                me.loadLeadData();
                            });
                        });
                    break;
                case ActivityTypeEnum.ADDNOTE:
                    context = { title: 'Add Notes', commentsLabel: "Notes", showActivityTypeDropdown: false };
                    break;
                default:
                    context = { title: 'Add Activity', commentsLabel: "Comments", showActivityTypeDropdown: true };
                    break;
            }

            modal = modal || UIManager.loadModal(
                    'modal-activity',
                    context,
                    { "activitytype": activitytype },
                    function (formData, modalComplete) {
                        api.addLeadActivity(idLead, idAgent, formData, function (result) {
                            modalComplete(result);
                            me.loadLeadData();
                        });
                    });

            modal.modal("show");

        },

        onNavLink: function (e) {
            var view = $(e.target).data("ref");
            UIManager.navigateTo(view);
        }
    });
});