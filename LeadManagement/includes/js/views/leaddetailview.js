define(["uimanager", "api", "mobile", "backbone"], function (UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        leadContext: null,

        initialize: function (options) {
            this.idLead = options.idLead;
            this.initLeadAction();
            this.render(options);
        },

        render: function (options) {
            console.log(options);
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
            "click #btn_call": "makeCall"
        },

        addToContacts: function () {
            var params = { "name": this.leadContext.Name, "phone": this.leadContext.Phone, "email": this.leadContext.Email };
            mobile.addToContact(params);
        },

        makeCall: function () {
            var phone = this.leadContext.Phone;
            var idLead = this.idLead;
            var idAgent = this.leadContext.ContactIdAgent;
            var me = this;

            api.logCall(idLead, idAgent, function (result) {
                UIManager.promptResult(result, "Add Acctivity", function (result) { me.loadLeadData(); });
            });

            mobile.makeCall(phone);
        },

        initLeadAction: function () {
            api.getAgents(function (result) {
                var context = { "title": "Reassing Leads", "agents": result };
                UIManager.loadModal('modal-reassign', context);
            });
            UIManager.loadModal('modal-lead', { "title": "Edit Details" });
        },

        loadLeadData: function () {
            var me = this;
            api.getLeadDetail(this.idLead, function (result) {
                me.leadContext = result;
                if (result.LeadStatus) {
                    result.LeadStatus = getEnumName(LeadStatusEnum, result.LeadStatus);
                }
                if (result.LeadType) {
                    result.LeadType = getEnumName(LeadTypeEnum, result.LeadType);
                }
                if (result.Phone) {
                    var regexPhoneUsa = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
                    if (regexPhoneUsa.test(result.Phone)) {
                        result.PhoneDisplay = result.Phone.replace(regexPhoneUsa, "($1) $2-$3");
                    } else
                        result.PhoneDisplay = result.Phone;
                }
                if (result.Valid) {
                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "lead", data: result });
                    $("#dataLead").html(leadhtml);
                }
                else {
                    $("#dataLead").html("Invalid Lead");
                }

            });
        },

        processLead: function (e) {
            var name = this.leadContext.Name;
            var email = this.leadContext.Email;
            var phone = this.leadContext.Phone;
            var lastActive = this.leadContext.LastActive;
            var me = this;
            var modal = UIManager.getModal(
                    'modal-lead',
                    { "Name": name, "Email": email, "Phone": phone, "Comments": "", "LastActive": lastActive },
                    function (formData, modalComplete) {
                        api.updateLead(me.idLead, formData, function (result) {
                            modalComplete(result);
                            me.loadLeadData();
                        });
                    }
            );
            modal.modal("show");
        },

        processActivity: function (e) {
            var context = {};
            var modal = null;
            var activitytype = $(e.target).closest(".activity").data("type");
            var idLead = this.idLead;
            var idAgent = this.leadContext.ContactIdAgent;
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