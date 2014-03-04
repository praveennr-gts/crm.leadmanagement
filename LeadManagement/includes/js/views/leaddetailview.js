define(["uimanager", "api", "mobile", "backbone"], function (UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.leadContext = null;
            this.idLead = options.idLead;
            this.initLeadAction();

            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "leaddetail", data: options }));
            UIManager.formatView(this);
            this.loadLeadData(options.isMobile);
            return this;
        },

        events: {
            "click #toolBar #btn_edit": "processLead",
            "click #toolBar .activity": "processActivity",
            "click .navLink": "onNavLink",
            "click #btn_addContact": "addToContacts",
            "click #btn_call": "makeCall",
            "click .listing-picker": "showListingPicker"
        },

        showListingPicker: function () {
            var options = {};
            UIManager.loadWizard("wizard-listing-picker", {});

            var wizard = $("#wizard-listing-picker").wizard(options);
            wizard.show();
            var locationCard = wizard.cards["location"];
            locationCard.on("loaded", function () {

            });
            var listingCard = wizard.cards["listings"];
            listingCard.on("loaded", function () {

                var myListings = $("#myListings table").dataTable({
                    "bJQueryUI": false,
                    "bAutoWidth": false,
                    "bLengthChange": false,
                    "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "sEmptyTable": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>"
                    },
                    "sPaginationType": "full_numbers",
                    "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                    "sAjaxSource": "",
                    "fnServerData": function (sSource, aoData, fnCallback) {
                        api.getListings({}, function (result) {
                            fnCallback({ "aaData": result });
                        });
                    },
                    "aoColumns": [
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "Address" }

                ],
                    "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1] },
                    { "bSortable": false, "aTargets": [1] },
                    { "sClass": "center", "aTargets": [1] }
                ],
                    "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                        $('td:eq(0)', nRow).html('<input type="checkbox" class="icheck" id="' + aData.IdListing + '">');
                        $('td:eq(1)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank">' + aData.Address + ", " + aData.AddrZip + '</a>');

                    }
                });

            });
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
                UIManager.loadModal('modal-reassign', { "title": "Reassign Leads", "agents": result });
            });

            UIManager.loadModal('modal-lead', { "title": "Edit Details" });
        },

        loadLeadData: function (isMobile) {
            api.getLeadDetail(this.idLead, $.proxy(function (result) {
                this.leadContext = result;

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
                    result.isMobile = isMobile;
                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "lead", data: result });
                    UIManager.loadModal('modal-add-contact', { "title": "Add To PhoneBook", "name": this.leadContext.Name, "phone": this.leadContext.Phone, "email": this.leadContext.Email });
                    $("#dataLead").html(leadhtml);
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
            var leadStatus = getEnumValue(LeadStatusEnum, this.leadContext.LeadStatus);
            console.log("leadstatus : " + leadStatus);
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