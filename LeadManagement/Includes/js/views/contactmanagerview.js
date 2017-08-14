define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/contact-manager", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config, contactManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("enableAgentContactGroup", (api.getUserType() == "Broker" || config.enableAgentContactGroup) );
                api.setViewCache("selectedContacts", []);
                me.render(options);
            });

        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click #toolBar #btnAdd": "addContact",
            "click  #btnToCSV": "contactsToCSV",
            "click #toolBar #btnConvertFromCSV": "convertContacts",
            "click #toolBar #groupAdd": "processContactGroup",
            "click #toolBar #removeTag": "removeTags",
            "change .icheck": "toggleCheck",
            "change #btn_checkAll": "toggleCheckAll",
            "click .btn-contact-detail, .btn-lead-detail": "navigateToDetail",
            "click .btn-bhhs-contact-detail": "navigateToBHHSContactDetail",
            "click .edit": 'editContact',
            "click .btn-call-mobile": "makeCall"
        },

        renderBrowser: function (options) {
            var isMasterLogin = (api.getUserType() == "Broker" && api.getPermissionGroup() == 1000);
            var data = $.extend({}, options, {
                showEditGroupButton: isMasterLogin,
                showEditTagButton:(api.getUserType()=="Agent" && !config.enableAgentContactGroup),//THE BUTTON IS HIDDEN ON CONTACTS TEMPLATE 
                showDownload: api.getViewCache("addon").showDownloadButton()                
            });
            this.$el.html(UIManager.getTemplate({ template: "contactmanager", data: data }));
            UIManager.formatView(this);
            
            var loadRowData = $.proxy(this.loadRowData, this);
            var clearContact = $.proxy(this.clearContact, this);
            var moveGroup = $.proxy(this.moveGroup, this);
            var deleteContact = $.proxy(this.deleteContact, this);
            var tagContacts = $.proxy(this.tagContacts, this);
            var populateTags = $.proxy(this.populateTags, this);

            //UIManager.loadModal('modal-contactgroup', { "title": "Edit Groups" });
            this.initGroups();

            var contactProperties = [];
            var onTagChange = $.proxy(this.onTagChange, this);
           
            var fullyLoaded = false;
            var typingFlag = false;
            var oTable = this.$("#myContacts table").DataTable({
                "autoWidth": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "initComplete": function (settings) {
                    fullyLoaded = true;
                    var tag = window.location.hash.substr(1);
                    if (tag) onTagChange(tag);
                },
                "preDrawCallback": function (settings) {
                    if (typingFlag) return false;
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\"l>t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getContacts({}, function (result) {
                        if (result.Status) {
                            api.getTags(function (tags) {
                                var tags = $.grep(tags, function (s) { return $.trim(s.Key).length != 0 && s.Key.indexOf("STATE:") == -1; });
                                tags.unshift({ Key: "", Value: result.Data.contacts.length });
                                api.setViewCache("tags", tags);
                                populateTags();
                            }, true);                            
                            var contacts = $.each(result.Data.contacts, function (ind, ele) {
                                ele.IdContactGroup = paddingWithZeros(ele.IdContactGroup);
                                ele.EmailVerified = ele.ContactFlag && ele.ContactFlag.indexOf("EmailVerified") > -1;
                                ele.PhoneVerified = ele.ContactFlag && ele.ContactFlag.indexOf("PhoneVerified") > -1;
                            });
                            callback({ "data": contacts });
                        }
                    });
                },
                "columns": [
                    { "data": null, "width": "40px" },
                    { "data": "Name", "width": "160px" },
                    { "data": "ParentContactName", "width": "160px" },
                    { "data": "IdContactGroup", "width": "130px" },
                    { "data": "Email" },
                    { "data": "ContactType", "width": "170px" },
                    { "data": "DateCreated", "width": "120px" },
                    { "data": "Tag", "width": "120px" },
                    { "data": "IdLead", "width": "120px" },
                    { "data": "Phone" },
                    { "data": "IdAgent", "width": "110px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [0, 5, 7] },
                    { "className": "center", "targets": [7] }
                   
                ],
                "rowCallback": function (nRow, aData) {

                    loadRowData(nRow, aData);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });
            //oTable.column(7).visible(false);
            if(!api.getViewCache("enableAgentContactGroup"))
                oTable.column(3).visible(false);

            oTable.column(8).visible(false);
            oTable.column(9).visible(false);
            oTable.column(10).visible(false);
           
            $(".dataTables_length select").uniform();

            $("#myContacts .dataTables_length").before('<div id="tableFilter" class="clearfix"><input type="text" placeholder="Search" /></div>');
            $("#myContacts .dataTables_length").before('<div id="contactGroups" class="clearfix"><label>Group:</label></div>' +
                '<div id="moveGroup" class="clearfix"><label class="disabled">Move to:</label></div>' +
                '<div id="deleteContact" class="clearfix"><button title="Delete Contacts" class="tip btn btn-red disabled" style="margin-top: 2px;padding-bottom: 5px;"><i class="icon-trash"></i></button></div>'+
                '<div id="tagContacts" class="clearfix"><button title="Tag Contacts" class="tip btn btn-green disabled" style="margin-top: 2px;padding-bottom: 5px;"><i class="icon-tag"></i></button></div>');
            $("#myContacts .dataTables_length").before('<div id="tableTagFilter" class="clearfix"><input type="hidden" style="width:200px;" /></div>');


            $("#moveGroup").hide();
            $("#deleteContact").hide();
            $("#tagContacts").hide();

            if (!api.getViewCache("enableAgentContactGroup")) {
                $("#moveGroup").remove();
                $("#contactGroups").remove();
            }

            if (options.UserDetail.UserType !== "Agent" || config.allowAgentAccessBrokerContacts == true) {
                $("#myContacts .dataTables_length").before('<div id="agents" class="clearfix"><input type="hidden"/></div>');
                this.loadAgentSelect(options.UserDetail.UserType);
            }
            //$("#myContacts .dataTables_length").before('<div id="tableLeadFilter" class="clearfix"><input type="checkbox"  /> <label> Lead</label></div>');

            $(".tip").tooltip("destroy").tooltip();
            if (config.allowChildContactsPerAccount) {
                //var advancedConrols = '<div id="advancedSearch" class="clearfix"></div>';
                $("#myContacts .dataTables_length").before('<div id="contactType" class="clearfix"></div>');
            }
            $("#myContacts .dataTables_length").before('<div id="Reset"><button class="btn btn-sm btn-blue">Reset</button></div>');

            var doneTypingInterval = 200;
            var timer = setTimeout(function () { return true; }, 1);

            api.setViewCache("timer", timer);
            $("#tableFilter").on('keyup', 'input', function () {
                typingFlag = false;
                if (api.getViewCache("timer")) clearTimeout(api.getViewCache("timer"));
                var value = this.value;
                timer = setTimeout(function () {

                    oTable.search(value).draw();
                }, doneTypingInterval);
                api.setViewCache("timer", timer);

            });
            $("#tableFilter").on('keydown', 'input', function () {
                typingFlag = true;
                if (api.getViewCache("timer")) clearTimeout(api.getViewCache("timer"));
            });

            $("#tableTagFilter").on('change', 'input', function (e) {
                var tagVal = $(this).select2("data").text;
                onTagChange(tagVal);
            });

            $("#tableLeadFilter").on('click', 'input', function (e) {

                if (this.checked) {
                    oTable.column(8).search("[^-1]", true).draw();
                } else {
                    oTable.column(8).search("").draw();
                }

            });
            if (config.allowChildContactsPerAccount) {
                //contact type is showing whether contact is having a parent account 
                //enabled only for configurations that allow child accounts
                //$("#advancedSearch").append('<div id="contactType" class="clearfix"><label>Type:</label></div>');
                this.initType();

                $("#contactType").on('click.filterType', 'li', function () {

                    var contactType = $("#contactType");
                    var title = $.trim(contactType.find(".title").text());
                    var type = $.trim($(this).find("a").text());
                    if (type !== title) {
                        contactType.find(".title").text(type).show();
                        contactType.find(".icon-sitemap").hide();
                        contactType.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                        if (type == "All") {
                            type = "";
                            contactType.find(".icon-sitemap").show();
                            contactType.find(".title").hide();
                        }

                        oTable.column(5).search(type).draw();
                    }
                });

            } else {
                oTable.column(2).visible(false);
            }

            $("#myContacts .table-header").addClass("clearfix");

            var showAdvanced = false;
            $("#Advanced").on("click", function () {
                if (!showAdvanced) {
                    $("#advancedSearch").show();
                    $(this).children(".btn").text("Hide");
                    showAdvanced = true;
                } else {
                    $("#advancedSearch").hide();
                    $(this).children(".btn").text("Advanced");
                    showAdvanced = false;
                }
            });

            $("#Reset").on('click', function () {


                if ($("#tableFilter").find("input").val() !== "") $("#tableFilter").find("input").val("");
                if ($("#contactGroups").find(".title").text() !== "") {
                    $("#contactGroups").find(".title").text("").hide();
                    $("#contactGroups").find(".icon-group").show();
                    $("#contactGroups").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $("#contactGroups").find("li").each(function (ind, ele) {
                        if ($(this).text() == "All") $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    });
                }
                if ($("#tableTagFilter").find("input").select2("val") !== []) {
                    $("#tableTagFilter").find("input").select2("val", "");
                    window.location.hash = "";
                }
                if ($("#agents").find("input").select2("val") !== []) $("#agents").find("input").select2("val", []);
                if ($("#contactType").find(".title").text() !== "") {
                    $("#contactType").find(".title").text("").hide();
                    $("#contactType").find(".icon-sitemap").show();
                    $("#contactType").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $("#contactType").find("li").each(function (ind, ele) {
                        if ($(this).text() == "All") $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    });
                }
                oTable.columns().search("").draw();
                oTable.search("").draw();
            });

            $("#agents").on('change', 'input[type="hidden"]', function () {

                var agent = $("#agents").find("input").select2("data").id;
                oTable.column(10).search(agent).draw();
            });

            /* Filter & Move Groups */
            $("#contactGroups").on('click.filterGroup', 'li', function () {
                var contactGroups = $("#contactGroups");
                var title = $.trim(contactGroups.find(".title").text());
                var status = $(this).find("a").data("status");
                var statusDisplay = $(this).find("a").data("statusdisplay");

                if (statusDisplay !== title) {
                    contactGroups.find(".title").text(statusDisplay).show();
                    contactGroups.find(".icon-group").hide();
                    contactGroups.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status === "") {
                        contactGroups.find(".icon-group").show();
                        contactGroups.find(".title").hide();
                    }

                    if (statusDisplay == "All") {
                        oTable.column(3).search("").draw();
                    } else {
                        oTable.column(3).search(paddingWithZeros(status)).draw();
                    }

                }
            });

            $("#moveGroup").on("click.moveGroup", 'li', function () {
                var IdContactGroup = $.trim($(this).find("a").data("status"));
                moveGroup(IdContactGroup);
            });

            $("#deleteContact").on("click.deleteContact", function () {
                deleteContact();
            });
            $("#tagContacts").on("click.tagContacts", function () {
                tagContacts();
            });

            $("#myContacts").on("page", "table", function (eve, obj) {
                clearContact(eve, obj);
            });




        },

        renderMobile: function (options) {
            var data = $.extend({}, options, { showEditGroupButton: false });
            this.$el.html(UIManager.getTemplate({ template: "contactmanager", data: data }));
            this.initGroups();
            UIManager.formatView(this);

            var oTable = this.$("#myContacts table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getContacts({}, function (result) {
                        if (result.Status) {
                            var contacts = $.each(result.Data.contacts, function (ind, ele) {
                                ele.IdContactGroup = paddingWithZeros(ele.IdContactGroup);
                            });
                            callback({ "data": contacts });
                        }
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "IdContactGroup", "width": "164px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1] },
                    { "className": "center", "targets": [1] }
                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(0)', nRow).html('<a href="javascript:void(0);" data-id="' + aData.IdContact + '" class="btn-contact-detail">' + aData.Name + '</a>');
                    var phone = aData.Phone.replace(/[^\d]/gi, '');
                    var mobileActionContext = { row: [{ idlead: aData.IdContact, idagent: null, phone: phone, isMobile: true}] };
                    var mobileactionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: mobileActionContext });
                    $('td:eq(1)', nRow).html(mobileactionhtml);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myContacts .table-header").addClass("clearfix");
            $("#myContacts .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myContacts .table-header").append('<div id="contactGroups" class="clearfix"><label>Group:</label></div>');

            $("#tableFilter").on('keyup', 'input', function () {

                oTable.column(0).search(this.value).draw();
            });

            /* Filter Groups */

            $("#contactGroups").on('click.filterGroup', 'li', function () {

                var contactGroups = $("#contactGroups");
                var title = $.trim(contactGroups.find(".title").text());
                var status = $(this).find("a").data("status");
                var statusDisplay = $(this).find("a").data("statusdisplay");
                if (statusDisplay !== title) {
                    contactGroups.find(".title").text(statusDisplay).show();
                    contactGroups.find(".icon-group").hide();
                    contactGroups.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status === "") {
                        contactGroups.find(".icon-group").show();
                        contactGroups.find(".title").hide();
                    }

                    oTable.column(1).search(paddingWithZeros(status)).draw();
                }
            });

        },
        onTagChange : function (tag) {
            var oTable = this.$("#myContacts table").DataTable();
            window.location.hash = tag;
            $("#tableTagFilter").find("input").select2("data", { id: tag, text: tag });

            if (tag === "") {
                history.pushState('', document.title, window.location.pathname);
                $("#tableTagFilter").find("input").select2("val", []);
            }
               
            if (tag) {
                    
                oTable.column(7).search("," + tag + ",").draw();
            }
            else {
                oTable.column(7).search("").draw();
            }
        },
        removeTags: function () {
            var onTagChange = $.proxy(this.onTagChange, this);
            var deleted = false;
            var oTable = this.$("#myContacts table").DataTable();
            var reloadTable = function () {
                if (deleted) {
                    oTable.ajax.reload();
                    deleted = false;
                }
            };
            var populateTags = $.proxy(this.populateTags, this);
            var modal = UIManager.loadModal('modal-remove-tag', { "title": "Remove Tags" }, { "Name": "" });
            this.populateTags(); //should we refresh the tag list entirely? Agents only contacts... 
            modal.modal("show");
            $("body").on("click.removeTag", "#removeTags .icon-trash", function () {
                var tag = $(this).closest("tr").data("tag");
                console.log(tag);
                var formData = {tag:tag};
                api.removeTag(formData, function (response) {
                    UIManager.promptResult(response, "Remove Tag");
                    if (response.Status) {
                        deleted = true;
                        modal.find(".dataTable tbody > tr[data-tag='" + tag + "']").remove();

                    }
                });
            });

            $("body").off("click.refreshTable").on("click.refreshTable", "#closeRemoveGroup", function () {
                reloadTable();
                onTagChange('');
            });

            $("body").off("hide.bs.modal").on("hide.bs.modal", ".modal[data-title='Remove Tags']", function () {
                reloadTable();
                onTagChange('');
            });
        },
        contactsToCSV: function () {
            var modal = UIManager.loadModal('modal-csv-format',
                    { "title": "Download Format",
                        "includesStandard": "Contact's Name, Email, Phone, Agent Name, Contact Group Name and Tags",
                        "includesMailing": "Contact's Name, Email, Phone, Agent Name, Contact Group Name, Tags and Address",
                        "includesExtraInfoRaw": "Lead's Name, Email, Phone, Lead Status, Lead Type, Date Last Active, Agent Name, Tags and all raw data from ExtraInfo",
                        "includesBatchUpdate": "Contact's Id, Name, Email, Phone and Tags. Use this format to update existing contacts."
                    },
                    { "IdFormat": 1 },
                    function (formData, modalComplete) {
                        var format = formData["IdFormat"];
                        api.getUtilityServiceContext({}, function (data) {
                            var path = '/toCSV?format=' + format + '&type=contact&token=' + data.Token;

                            var agentid = $("#agents").find("input").select2("data").id;
                            var tagVal = $("#tableTagFilter").find("input").select2("data").text;

                            if (agentid) {
                                path += "&idagent=" + agentid;
                            }
                            if (tagVal) {
                                path += "&tag=" + tagVal;
                            }


                            $("<iframe/>").attr({
                                src: data.ServiceUrl + path,
                                style: "visibility:hidden;display:none"
                            }).appendTo('body');
                            modal.modal("hide");
                        });
                    }, true);

            if (!modal.loaded) {

                modal.on("change", ".uniform", function () {
                    if ($(this).val() == 10) {//mailing
                        modal.find(".standard").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".raw").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".update").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".mailing").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
                    } else if ($(this).val() == 1) {
                        modal.find(".mailing").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".raw").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".update").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".standard").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
                    } else if ($(this).val() == 20) {
                        modal.find(".raw").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
                        modal.find(".mailing").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".update").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".standard").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                    } else { //30 update
                        modal.find(".update").find(".label").removeClass('label-default').addClass('label-green').find("i").removeClass("icon-check-empty").addClass("icon-check");
                        modal.find(".mailing").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".standard").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");
                        modal.find(".raw").find(".label").removeClass('label-green').addClass('label-default').find("i").removeClass("icon-check").addClass("icon-check-empty");

                    }

                });
                modal.on("click", ".format-option", function (e) {
                    if (this.className.indexOf("mailing") > -1) {
                        modal.find(".uniform").val("10").change();
                    } else if (this.className.indexOf("standard") > -1) {
                        modal.find(".uniform").val("1").change();
                    } else if (this.className.indexOf("raw") > -1) {
                        modal.find(".uniform").val("20").change();
                    } else {
                        modal.find(".uniform").val("30").change();
                    }
                    $.uniform.update();
                });
            }
            modal.modal("show");

        },
        populateTags: function (title) {

            var tags = api.getViewCache("tags");
                tags.sort(function (a, b) { return b.Value - a.Value });

                if ($("#removeTags")) $("#removeTags").find(".tags").empty();
                var t = '';
                $.each(tags, function (ind, ele) {
                    if (ele.Key == "") return;
                    var removeicon = "<i class='icon-trash'></i>";
                    t += '<tr data-tag="' + ele.Key + '">' +
                        '<td>' + ele.Key + '</td>' +
                        '<td>' + ele.Value + '</td>' +
                        '<td><span class="btn label label-red btn-delete">' + removeicon + '</span></td>' +
                    '</tr>';
                });
                if ($("#removeTags")) $("#removeTags").find(".tags").append(t); //modal

                var data = [];
                for (var i = 0; i < tags.length; i++) {
                    data.push({ id: tags[i].Key, text: tags[i].Key });
                }

                $("#tableTagFilter > input").select2("destroy").select2({
                    //multiple: true,
                    data: data,
                    placeholder: "Select Tag"
                });          
            

        },
        loadAgentSelect: function (usertype) {
            var callback = function (result) {
                var agents = $.extend(true, [], result);
                agents.unshift({ "Key": "unassigned", "Value": "[unassigned]" });
                agents.unshift({ "Key": "", "Value": "[all]" });

                var data = [];

                for (var i = 0; i < agents.length; i++) {
                    data.push({ id: agents[i].Key, text: agents[i].Value });
                }
                $("#agents > input").select2({ data: data, placeholder: "Select Agent" });

            };
            if (usertype == "Agent" && config.allowAgentAccessBrokerContacts) {
                api.getBrokerAgents(callback);
            } else {
                api.getAgents(callback);
            }

        },
        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            if (e.ctrlKey && !config.isMobile) return false;
            UIManager.navigateTo("ContactDetail", { id: id }, e.ctrlKey);
        },
        navigateToBHHSContactDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            if (e.ctrlKey && !config.isMobile) return false;
            UIManager.navigateTo("BHHSContactDetail", { id: id }, e.ctrlKey);
        },
        clearContact: function (eve, obj) {
            api.setViewCache("selectedContacts", []);
            $("th:eq(0)", obj.nthead).find("input").prop("checked", false);
            $("#moveGroup").children("label").addClass("disabled");
            $("#moveGroup").find(".dropdown-toggle").addClass("disabled");
            $("#deleteContact").find(".btn-red").addClass("disabled");


            $("#moveGroup").hide();
            $("#deleteContact").hide();
        },
        deleteContact: function () {
            var myTable = $("#myContacts table").DataTable();
            console.log(api.getViewCache("selectedContacts"));
            var ids = api.getViewCache("selectedContacts").map(function (item) { return item["id"]; });
            //var names = api.getViewCache("selectedContacts").map(function (item) { return item["name"]; });
            var params = $.extend({}, { "IdContacts": ids.join(",") });

            var callback = $.proxy(function () {
                api.setViewCache("selectedContacts", []);
                this.updateCount();
            }, this);

            var modal = UIManager.loadModal('modal-delete', { "title": "Delete Contacts", prompt: "Delete " + ids.length + " user contacts?" }, {},
                function (formData, modalComplete) {
                    api.deleteContacts(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            myTable.rows('.selected').remove().draw();
                            $("#btn_checkAll").prop("checked", false).trigger("change");
                            callback();

                        }
                    });
                }
            );
            modal.modal("show");

        },
        tagContacts: function () {
            var populateTags = $.proxy(this.populateTags, this);
            var toggleCheckAll = $.proxy(this.toggleCheckAll, this);
            var myTable = $("#myContacts table").DataTable();
            var ids = api.getViewCache("selectedContacts").map(function (item) { return item["id"]; });

            var arrtags = api.getViewCache("tags").map(function (ele) { return ele.Key }).filter(function (ele) { return ele.indexOf("STATE:") == -1 && ele!==""});
            var tagselected;
            var callback = $.proxy(function (tag) {
                api.setViewCache("selectedContacts", []);
                $("#btn_checkAll").prop("checked", false).trigger("change");
                myTable.ajax.reload();
                //important - call ajax reload first!
                populateTags();
            }, this);

            var modal = UIManager.loadModal('modal-tag-contacts', { "title": "Tag Contacts" }, null,
                function (formData, modalComplete) {
                    var params = $.extend({}, formData, { "IdContacts": ids.join(",") });
                    console.log(params);
                    api.tagContacts(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            callback(result.Data.Tag); 
                        }
                    });
                }, true
            );
            var ajaxTagsSource = function (request, response) {

                api.getTags(function (returndata) {
                    console.log(returndata);
                    if (returndata.length > 0) {                       

                        var temp = returndata.filter(function (ele) {
                            console.log(ele);
                            return ele.Key.toUpperCase().indexOf("STATE:") < 0 &&
                                   ele.Key.toUpperCase() != "" &&
                                   ele.Key.toUpperCase().indexOf(request.term.toUpperCase()) > -1;
                        });                      
                        
                        response($.map(temp, function (item) {
                            return {
                                label: item.Key,
                                value: item.Key,
                                id: item.Key
                            };
                        }));
                    }

                }, modal.find("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
            };
            modal.find("input").on("keyup", function (e) {              
                if ($(e.currentTarget).hasClass("autocomplete-tags")) {
                    
                    if($(this).val()!="")
                        modal.find(".btn-submit").removeClass("disabled");
                    else
                        modal.find(".btn-submit").addClass("disabled");
                }
                   
            });
            modal.find(".autocomplete-tags").one("keydown", function (e) {
                if ($(this).val() == "")
                    modal.find(".btn-submit").addClass("disabled");
                else
                    modal.find(".btn-submit").removeClass("disabled");
                    modal.find(".autocomplete-tags").autocomplete({
                    source: ajaxTagsSource,
                    select: function (e, ui) {
                        $(this).val(ui.item.value);
                    },
                    appendTo: "#tagContactsSuggest"
                });
                modal.find(".autocomplete-tags").one("autocompletesearch", function () {
                    modal.find(".autocomplete-tags").autocomplete("option", "source", ajaxTagsSource);
                });

            });

            modal.modal("show");
            modal.find(".tagsinput input").attr("disabled", true);
        },
        moveGroup: function (IdContactGroup) {
            var myTable = $("#myContacts table").DataTable();

            var groupsToMoveContact = api.getViewCache("moveGroups");
            var selectedGroup = groupsToMoveContact.filter(function (group) {
                return group.Key == IdContactGroup;
            });
            var groupName = (selectedGroup.length == 0) ? "" : selectedGroup[0];


            var ids = api.getViewCache("selectedContacts").map(function (item) { return item["id"]; });
            var rowInds = api.getViewCache("selectedContacts").map(function (item) { return item["ind"]; });

            var params = $.extend({ "IdContacts": ids.join(",") }, { "IdContactGroup": IdContactGroup });
            var callback = $.proxy(function () {
                api.setViewCache("selectedContacts", []);
                this.updateCount();
            }, this);

            api.moveContactGroup(params, function (result) {

                $.each(rowInds, function (ele, ind) {
                    var row = myTable.row(ind);
                    var rowData = $.extend({}, row.data(), { "IdContactGroup": paddingWithZeros(IdContactGroup), "ContactGroupName": groupName.Value });
                    row.data(rowData).draw();
                });

                $(".icheck").prop("checked", false).trigger("change");
                $("#btn_checkAll").prop("checked", false).trigger("change");
                callback();
            });
        },
        loadRowData: function (nRow, aData) {

            var checked = "";
            var match = $.grep(api.getViewCache("selectedContacts"), function (e) { return e == aData.IdContact; });

            if (match.length > 0) {
                checked = " checked";
            }

            var displayPredefinedTags = [];
            var tag = "";
            if (aData.Tag) {
                var tags = aData.Tag.split(",").filter(function (t) {
                    return t != "" && api.getPredefinedTagValues().indexOf(t) > -1;
                });
                $.each(tags, function (ind, t) {
                    var m = t.match(/\b(\w)/g);
                    var tagacronym = m.length > 1 ? m.join('') : t.toUpperCase();
                    displayPredefinedTags.push({ Value: t, ShortValue: tagacronym.toUpperCase() });
                });
                $.each(displayPredefinedTags, function (i, pt) {
                    tag += " <label class='tip label label-default' title='" + pt.Value + "'>" + pt.ShortValue + "</label> ";
                });
            }

            $('td:eq(0)', nRow).html('<input type="checkbox"' + checked + ' class="icheck" id="' + aData.IdContact + '"/>');

            if (api.getViewCache("addon").BHHSContact()) {
                $('td:eq(1)', nRow).html('<a href="/BHHSContactDetail/' + aData.IdLead + '" data-id="' + aData.IdLead + '" class="btn-bhhs-contact-detail">' + (aData.Name ? aData.Name : "[no name]") + '</a>' + tag);
            } else {
                $('td:eq(1)', nRow).html('<a href="/ContactDetail/' + aData.IdContact + '" data-id="' + aData.IdContact + '" class="btn-contact-detail">' + (aData.Name ? aData.Name : "[no name]") + '</a>' + tag);
            }


            if (aData.ContactGroupName == "Agent Private Group") {
                aData.ContactGroupName = (api.getUserType() == "Broker") ? aData.ContactGroupName : aData.ContactGroupName.replace("Agent", api.getUserName() + "'s");
            }
            
            var phoneverified = aData.PhoneVerified && aData.Phone ? " <span class='tip contactflag' title='Phone Verified'><i class='icon-ok green'></i></span>" : "";
            var emailverified = aData.EmailVerified && aData.Email ? " <span  class='tip contactflag' title='Email Verified'><i class='icon-ok green'></i></span>" : "";


            var actionhtml = "";
            if (config.allowChildContactsPerAccount) {
                $('td:eq(2)', nRow).html((aData.IdParentContact > 0) ? '<a href="javascript:void(0);" data-id="' + aData.IdParentContact + '" class="btn-contact-detail">' + aData.ParentContactName + '</a>' : "--");
                actionhtml = "<button class='tip btn btn-blue edit' title='Edit' data-id='" + aData.IdContact + "'><i class='icon-edit'></i></button>";
                
                if (api.getViewCache("enableAgentContactGroup")) {
                    $('td:eq(3)', nRow).html(aData.ContactGroupName);
                    $('td:eq(4)', nRow).html(aData.Email + emailverified);
                    $('td:eq(5)', nRow).html(displayPhoneFormatter(aData.Phone) + phoneverified);
                    $('td:eq(7)', nRow).html(actionhtml);
                } else {
                    $('td:eq(3)', nRow).html(aData.Email + emailverified);
                    $('td:eq(4)', nRow).html(displayPhoneFormatter(aData.Phone) + phoneverified);
                    $('td:eq(6)', nRow).html(actionhtml);
                }
                

            } else {
                actionhtml = "<button class='tip btn btn-green edit' title='Edit' data-id='" + aData.IdContact + "'><i class='icon-edit'></i></button>" +
                            "<button class='tip btn btn-blue btn-contact-detail' title='Details' data-id='" + aData.IdContact + "'><i class='icon-book'></i></button>";
                if (api.getViewCache("addon").BHHSContact()) {
                    actionhtml = "<button class='tip btn btn-green edit' title='Edit' data-id='" + aData.IdContact + "'><i class='icon-edit'></i></button>" +
                            "<button class='tip btn btn-blue btn-bhhs-contact-detail' title='Details' data-id='" + aData.IdLead + "'><i class='icon-book'></i></button>";
                }
                if (api.getViewCache("enableAgentContactGroup")) {
                    $('td:eq(2)', nRow).html(aData.ContactGroupName);
                    $('td:eq(3)', nRow).html(aData.Email + emailverified);
                    $('td:eq(4)', nRow).html(displayPhoneFormatter(aData.Phone) + phoneverified);
                    $('td:eq(6)', nRow).html(actionhtml);
                } else {
                    $('td:eq(2)', nRow).html(aData.Email + emailverified);
                    $('td:eq(3)', nRow).html(displayPhoneFormatter(aData.Phone) + phoneverified);
                    $('td:eq(5)', nRow).html(actionhtml);
                }                
               
            }
            $(nRow).find(".tip").tooltip("destroy").tooltip();
        },
        convertContacts: function () {
            var myTable = $("#myContacts table").DataTable();

            api.getContactGroups({}, function (data) {
                               
                api.getUtilityServiceContext({}, function (response) {
                    api.getAgents(function (result) {
                        
                        var agents = $.extend(true, [], result);
                        agents.unshift({ "Key": "", "Value": "[unassigned]" });
                        var modal = UIManager.loadModal('modal-upload-contacts',
                        { "title": "Upload Contacts",
                        "contactgroup": data ,
                        ServiceUrl: response.ServiceUrl,
                        "enableAgentContactGroup": api.getViewCache("enableAgentContactGroup"),
                            //agents: agents,
                        showConvertToLead: true,
                        showAllowOverwrite: false //api.getViewCache("addon").allowUploadContactOverwrite                            
                        },
                        {
                            IdContactGroup: api.getViewCache("enableAgentContactGroup") ? 0 : 5,
                            filename: "", IdFileType: FileTypeEnum.CSV,
                            Token: response.Token
                        },
                        function (formData, modalComplete) {
                            modal.find("form")[0].submit();
                            modal.find(".js-spinner").show();
                        }, true);

                        if(api.getUserType()=="Agent") modal.find(".savelead").iCheck("check");

                        if (!modal.loaded) {
                            if (api.getUserType() == "Agent") {
                                modal.find("[name='idagent']").closest("div[class='col-sm-6']").hide();
                            };

                            var notificationHandler = function (visible, type, text){
                                var notification = modal.find(".js-notifications");
                                visible ? notification.show() : notification.hide();
                                if (type != undefined) notification.attr('type', type);
                                if (text != undefined) modal.find(".js-message").text(text);
                            };

                            modal.on("change.contactUpload", "input[type='file']", function (e) {
                                var types = ['application/vnd.ms-excel', 'text/csv'];
                                $.each(e.target.files, function (key, value) {
                                    if ($.inArray(value.type, types) == -1) {
                                        notificationHandler(true, 'error', 'Only text/csv files are allowed');
                                        $("input[type = 'file']").val("");
                                        $.uniform.update();
                                    } else {
                                        notificationHandler(false);
                                        modal.find(".js-btn-submit").removeAttr("disabled");
                                    }
                                });
                            });

                            UIManager.bindMessageEvents(FileTypeEnum.CSV, function (message) {
                                if (message.status) {
                                    notificationHandler(false);
                                    var notificationMessage = (message.process == "Add") ? message.count + ' new contact(s) has been created' : message.count + ' contact(s) has been updated';
                                    notificationHandler(true, 'success', notificationMessage);
                                    if (message.invalid.length) {
                                        notificationHandler(true, 'error', message.invalid.length + ' errors occured.');
                                        $.each(message.invalid, function (ind, err) {
                                            notificationHandler(true, 'error', err);
                                        });
                                    };
                                    myTable.ajax.reload();
                                } else {
                                    var errorMessage = message.errormessage || "Uploading contact failed. Please retry.";
                                    notificationHandler(true, 'error', errorMessage);
                                }
                                modal.find(".icon-spinner").remove();
                            });
                        };

                        notificationHandler(false);
                        modal.modal("show");
                    });

                });
            });

        },
        addContact: function () {
            var callback = function () {
                $("#myContacts table").DataTable().ajax.reload();
            };            
            contactManager.showAddContactEditor({ idParentContact: 0, enableGTS: config.enableGTS }, callback);

        },
        editContact: function (e) {
            if (contactManager.getState() != null) return;
            contactManager.open($(e.currentTarget), true);            
            var populateTags = $.proxy(this.populateTags, this);

            var callback = function (formData, response) {
                var aData = response.Data.contact;
                aData.EmailVerified = aData.ContactFlag && aData.ContactFlag.indexOf("EmailVerified") > -1;
                aData.PhoneVerified = aData.ContactFlag && aData.ContactFlag.indexOf("PhoneVerified") > -1;
                //i need to find the row by id cause that is what im passing
                var nRow = $(e.currentTarget).closest("tr")[0];
               
                var newTagList = formData.Tag.split(",");
                $.each(newTagList, function (i, e) {
                    var allTags = api.getViewCache("tags").map(function (ele) { return ele.Key.toLowerCase() });                    
                    e = e.toLowerCase();                    
                    if ($.inArray(e, allTags) == -1) {                        
                        //add element with count = 1
                        api.getViewCache("tags").push({ Key: e.toUpperCase(), Value: 1 });
                    } else {
                        $.each(api.getViewCache("tags"), function (ind, ele) {
                            if (ele.Key.toLowerCase() == e) {
                                ele.Value += 1;
                            }
                        });
                        //exists - add count;
                    }                        
                });                
                populateTags();
                aData.IdContactGroup = paddingWithZeros(aData.IdContactGroup);

                $("#myContacts table").DataTable().row(nRow).data(aData).draw(false);
            };
            contactManager.showEditContactEditor({ enableGTS: config.enableGTS, idContact: $(e.currentTarget).data("id") }, callback);

        },
        initType: function () {
            var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown">' +
            '<span class="title">All</span><i class="icon-sitemap"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
            r += '<li><a><i class="icon-check-empty"></i>Company</a></li>';
            r += '<li><a><i class="icon-check-empty"></i>Contact</a></li>';
            r += '<li class="divider"></li><li><a><i class="icon-check"></i>All</a></li></ul></div>';
            $("#contactType").append(r).find(".title").hide();
        },
        initGroups: function (forcerefresh) {

            if (!api.getViewCache("enableAgentContactGroup")) return;

            forcerefresh = (typeof forcerefresh === "undefined") ? false : forcerefresh;

            api.getContactGroups({ forcerefresh: forcerefresh }, function (data) {
                if ($("#contactGroups")) $("#contactGroups").find(".btn-group").empty();
                if ($("#moveGroup")) $("#moveGroup").find(".btn-group").empty();
                if ($("#editGroups")) $("#editGroups").find(".groups").empty();

                var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-group"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    //change the value for private group for all the drop down...
                    if (ele.Name == "Agent Private Group") {
                        ele.Name = (api.getUserType() == "Broker") ? ele.Name : ele.Name.replace("Agent", api.getUserName() + "'s");
                    }
                    r += '<li><a data-statusdisplay= "' + ele.Name + '" data-status="' + ele.IdContactGroup + '"><i class="icon-check-empty"></i>' + ele.Name + '</a></li>';
                });
                r += '<li class="divider"></li><li><a data-status="" data-statusdisplay="All"><i class="icon-check"></i>All</a></li></ul></div>';

                var s = '<div class="btn-group"><button class="btn btn-default dropdown-toggle disabled" data-toggle="dropdown"><i class="icon-folder-open"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    api.setViewCache("moveGroups", data);
                    if (ele.Name != "Agent Private Group") {
                        //this condition will exclude Agent Private Group from dropdown to move contact to the group - 
                        //only for broker login
                        s += '<li><a data-status="' + ele.IdContactGroup + '">' + ele.Name + '</a></li>';
                    }
                });

                var t = '';
                $.each(data, function (ind, ele) {

                    var removeicon = (ele.IdContactGroup < 10) ? "" : "<i class='icon-trash'></i>";

                    t += '<tr data-id="' + ele.IdContactGroup + '">' +
                        '<td>' + ele.Name + '</td>' +
                        '<td>' + ele.Description + '</td>' +
                    //(ele.IsShared ? '<td style="text-align:center;"><label><span class="label label-blue "><i class="icon-check"></i></span></label></td>' : '<td></td>') +
                            (ele.IsShared ? '<td style="text-align:center;"><i class="icon-ok" style="color:#3e89b9"></i></td>' : '<td></td>') +
                        '<td><span class="btn label label-red btn-delete">' + removeicon + '</span></td>' +
                    '</tr>';

                });
                //no removable same as default?

                if ($("#contactGroups")) $("#contactGroups").append(r).find(".title").hide(); //group dropdown
                if ($("#moveGroup")) $("#moveGroup").append(s); //move group drop down
                if ($("#editGroups")) $("#editGroups").find(".groups").append(t); //modal
            });
        },

        processContactGroup: function () {
            var deleted = false;
            var oTable = this.$("#myContacts table").DataTable();

            var reloadTable = function () {
                if (deleted) {
                    oTable.ajax.reload();
                    deleted = false;
                }
            };
            var initGroups = $.proxy(this.initGroups, this);

            var modal = UIManager.loadModal('modal-contactgroup', { "title": "Edit Groups" }, { "Name": "" });
            this.initGroups(false);
            $(".jsShared").iCheck("uncheck");

            if (!modal.loaded) {

                modal.on("click", ".btn-add", function () {
                    var group = $("input[name='Name']");
                    if (group.val() !== '') {
                        var formData = $("#editGroups").serializeObject();
                        console.log(formData);
                        //return;
                        api.addContactGroup(formData, function (response) {

                            UIManager.promptResult(response, "Add Contact Group");

                            if (response.Status) {
                                initGroups(true);
                                var newIdContactGroup = response.Data.IdContactGroup;

                                var removeicon = "<i class='icon-trash'></i>";

                                var newRowContent = '<tr data-id="' + newIdContactGroup + '">' +
                                    '<td>' + formData.Name + '</td>' +
                                    '<td>' + formData.Description + '</td>' +
                                ///(formData.IsShared == 'Y' ? '<td style="text-align:center;"><label><span class="label label-blue "><i class="icon-check"></i></span></label></td>' : '<td></td>') +
                                        (formData.IsShared == 'Y' ? '<td style="text-align:center;"><i class="icon-ok" style="color:#3e89b9"></i></td>' : '<td></td>') +
                                    '<td><span class="btn label label-red btn-delete">' + removeicon + '</span></td>' +
                                '</tr>';


                                table.append($(newRowContent));
                                $(".jsShared").iCheck("uncheck");
                                modal.find("input[name=Name]").val("");
                                modal.find("input[name=Description]").val("");
                            }

                        });
                    }
                });
                $("body").on("click.removeGroup", "#editGroups .icon-trash", function () {
                    var id = $(this).closest("tr").data("id");
                    console.log(id);
                    var formData = { "IdContactGroup": id };
                    api.deleteContactGroup(formData, function (response) {
                        UIManager.promptResult(response, "Delete Contact Group");
                        if (response.Status) {
                            initGroups(true);
                            deleted = true;
                            modal.find(".dataTable tbody > tr[data-id=" + id + "]").remove();
                        }

                    });
                });

                $("body").off("click.refreshTable").on("click.refreshTable", "#closeGroup", function () {
                    reloadTable();
                });

                $("body").off("hide.bs.modal").on("hide.bs.modal", ".modal[data-title='Edit Groups']", function () {
                    reloadTable();
                });
            }
            modal.modal("show");
            var table = modal.find(".dataTable tbody");
        },

        toggleCheck: function (e) {
            var oTable = this.$("#myContacts table").DataTable();
            var eleCheck = e.currentTarget;
            var tr = $(eleCheck).closest("tr");

            var rowIndex = oTable.row(tr).index();
            var id = eleCheck.id;

            if (eleCheck.checked) {
                api.getViewCache("selectedContacts").push({ ind: rowIndex, id: id });
                tr.addClass("selected");
            }
            else {
                api.setViewCache("selectedContacts", $.grep(api.getViewCache("selectedContacts"), function (value) {
                    return value.id != id;
                }));
                tr.removeClass("selected");
            }
            this.updateCount();
        },

        toggleCheckAll: function (e) {
            var eleCheck = e.currentTarget;
            api.setViewCache("selectedContacts", []);
            $(".icheck").prop("checked", eleCheck.checked).trigger("change");
            this.updateCount();
        },

        updateCount: function () {

            if (api.getViewCache("selectedContacts").length > 0) {
                $("#moveGroup").find(".disabled").removeClass("disabled");
                $("#deleteContact").find(".disabled").removeClass("disabled");
                $("#tagContacts").find(".disabled").removeClass("disabled");
                $("#moveGroup").show();
                $("#deleteContact").show();
                $("#tagContacts").show();
            } else {
                $("#moveGroup").children("label").addClass("disabled");
                $("#moveGroup").find(".dropdown-toggle").addClass("disabled");
                $("#deleteContact").find(".btn-red").addClass("disabled");
                $("#tagContacts").find(".btn-green").addClass("disabled");
                $("#moveGroup").hide();
                $("#deleteContact").hide();
                $("#tagContacts").hide();

            }
        },

        makeCall: function (e) {
            var phone = $(e.currentTarget).data("phone");
            mobile.makeCall(phone);
        }


    });
});



