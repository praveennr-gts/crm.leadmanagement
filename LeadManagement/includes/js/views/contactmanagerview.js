define(["mustache", "uimanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("selectedContacts", []);
            this.render(options);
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
            "click #toolBar #btnAdd": "processContact",
            "click #toolBar #btnConvertFromCSV": "convertContacts",
            "click #toolBar #groupAdd": "processContactGroup",
            "change .icheck": "toggleCheck",
            "change #btn_checkAll": "toggleCheckAll",
            "click .btn-contact-detail, .btn-lead-detail": "navigateToDetail",
            "click .edit": 'editContact',
            "click .btn-call-mobile": "makeCall"
        },

        renderBrowser: function (options) {

            var data = $.extend({}, options, { showEditGroupButton: api.getUserType() == "Agent" ? false : true });
            this.$el.html(UIManager.getTemplate({ template: "contactmanager", data: data }));
            UIManager.formatView(this);

            var loadRowData = $.proxy(this.loadRowData, this);
            var clearContact = $.proxy(this.clearContact, this);
            var moveGroup = $.proxy(this.moveGroup, this);
            var initGroups = $.proxy(this.initGroups, this);
            var populateTags = $.proxy(this.populateTags, this);

            UIManager.loadModal('modal-contactgroup', { "title": "Edit Groups" });
            initGroups();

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
                            var tags = $.grep(result.Data.tags, function (s) { return $.trim(s).length != 0; });
                            api.setViewCache("tags", tags);
                            populateTags();
                            callback({ "data": result.Data.contacts });
                        }

                    });
                },
                "columns": [
                    { "data": null, "width": "40px" },
                    { "data": "Name", "width": "160px" },
                    { "data": "ParentContactName", "width": "160px" },
                    { "data": "ContactGroupName", "width": "130px" },
                    { "data": "Email" },
                    { "data": "ContactType", "width": "170px" },
                    { "data": "DateCreated", "width": "120px" },
                    { "data": "Tag", "width": "120px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [0, 5, 6] },
                    { "className": "center", "targets": [6] }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });
            oTable.column(7).visible(false);

            $("#myContacts .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myContacts .table-header").append('<div id="contactGroups" class="clearfix"><label>Group:</label></div>' +
               '<div id="moveGroup" class="clearfix"><label class="disabled">Move to:</label></div>');
            $("#myContacts .table-header").append('<div id="Advanced"><button class="btn btn-xs btn-blue">Advanced</button></div><div id="Reset"><button class="btn btn-xs btn-blue">Reset</button></div>');
            $("#myContacts .table-header").append('<div id="advancedSearch" class="clearfix"><div id="tableTagFilter" class="clearfix"><label>Tag:</label><input type="hidden" style="width:200px;" /></div></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(1).search(this.value).draw();
            });

            $("#tableTagFilter").on('change', 'input', function (e) {
                var vals = e.val;
                //console.log(vals);
                var tags = api.getViewCache("tags");

                if (vals.length > 0) {
                    var selected = [];
                    for (var i = 0; i < vals.length; i++) {
                        selected.push(tags[vals[i]]);
                    }
                    selected = selected.join(" ");
                    //console.log(selected);
                    oTable.column(7).search(selected).draw();
                } else {
                    oTable.column(7).search("").draw();
                }
            });

            if (config.allowChildContactsPerAccount) {
                //contact type is showing whether contact is having a parent account 
                //enabled only for configurations that allow child accounts
                $("#advancedSearch").append('<div id="contactType" class="clearfix"><label>Type:</label></div>');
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
                if ($("#tableTagFilter").find("input").select2("val") !== []) $("#tableTagFilter").find("input").select2("val", []);
                if ($("#contactType").find(".title").text() !== "") {
                    $("#contactType").find(".title").text("").hide();
                    $("#contactType").find(".icon-sitemap").show();
                    $("#contactType").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $("#contactType").find("li").each(function (ind, ele) {
                        if ($(this).text() == "All") $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    });
                }
                oTable.columns().search("").draw();
            });

            /* Filter & Move Groups */
            $("#contactGroups").on('click.filterGroup', 'li', function () {
                var contactGroups = $("#contactGroups");
                var title = $.trim(contactGroups.find(".title").text());
                var status = $(this).find("a").data("status");

                if (status !== title) {
                    contactGroups.find(".title").text(status).show();
                    contactGroups.find(".icon-group").hide();
                    contactGroups.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status === "") {
                        contactGroups.find(".icon-group").show();
                        contactGroups.find(".title").hide();
                    }
                    oTable.column(3).search(status).draw();
                }
            });

            $("#moveGroup").on("click.moveGroup", 'li', function () {
                var IdContactGroup = $.trim($(this).find("a").data("status"));
                moveGroup(IdContactGroup);
            });

            $("#myContacts").on("page", "table", function (eve, obj) {
                clearContact(eve, obj);
            });
            /* End of Filter & Move Groups */

            /* Add & Delete Contact Fields */
            $("body").on("click.addMode", ".btn-add", function () {
                var form = $(this).closest(".form-group");
                var template = "#tpl_" + $(this).data("field");
                form.append(Mustache.render($(template).html(), {})).find(".uniform").uniform();
                if (form.find(".extra").length > 0) form.find(".btn-delete").show();
                if (form.hasClass("deleting")) {
                    form.find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                }
            });

            $("body").on("click.deleteMode", ".btn-delete", function () {
                var form = $(this).closest(".form-group");
                if (!form.hasClass("deleting")) {
                    $(this).removeClass("btn-red").addClass("btn-green").find("i").removeClass("icon-pencil").addClass("icon-ok");
                    form.addClass("deleting").find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                } else {
                    $(this).removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
                    form.removeClass("deleting").find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
                }
            });

            $("body").on("click.deleteCell", ".icon-remove-sign", function () {
                var form = $(this).closest(".form-group");
                if (form.find(".extra").length == 1)
                    form.removeClass("deleting").find(".btn-delete").hide().removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");

                $(this).closest(".extra").remove();
            });
            /* End of Add & Delete Contact Fields */

            /* Add & Delete Group */
            $("body").on("click.addGroup", "#addNewGroup", function () {
                var group = $("#userDetails .name");
                if (group.val() !== '') {
                    var formData = $("#userDetails").serializeObject();
                    api.addContactGroup(formData, function () {
                        initGroups();
                        group.val('');
                    });
                }
            });

            var deleted = false;
            var reloadTable = function () {
                if (deleted) {
                    oTable.ajax.reload();
                    deleted = false;
                }
            };

            $("body").on("click.removeGroup", "#userDetails .icon-remove-sign", function () {
                var id = $(this).closest(".btn").data("id");
                var formData = { "IdContactGroup": id };
                api.deleteContactGroup(formData, function () {
                    initGroups();
                    deleted = true;
                });
            });

            $("body").on("click.refreshTable", "#closeGroup", function () {
                reloadTable();
            });

            $("body").on("hide.bs.modal", ".modal[data-title='Edit Groups']", function () {
                reloadTable();
            });
            /* End of Add & Delete Group */
        },

        renderMobile: function (options) {

            var data = $.extend({}, options, { showEditGroupButton: api.getUserType() == "Agent" ? false : true });
            this.$el.html(UIManager.getTemplate({ template: "contactmanager", data: data }));
            UIManager.formatView(this);

            var initGroups = $.proxy(this.initGroups, this);

            var oTable = this.$("#myContacts table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "ajax": function (data, callback) {
                    api.getContacts({}, function (result) {
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "ContactGroupName" },
                    { "data": "ContactType", "width": "172px" },
                    { "data": "Tag" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [1, 2] }
                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(0)', nRow).html('<a href="javascript:void(0);" data-id="' + aData.IdContact + '" class="btn-contact-detail">' + aData.Name + '</a>');
                    var mobileActionContext = { row: [{ idlead: aData.IdContact, idagent: null, phone: aData.Phone, isMobile: true}] };
                    var mobileactionhtml = UIManager.getTemplate({ path: "misc/", template: "action", data: mobileActionContext });
                    $('td:eq(2)', nRow).html(mobileactionhtml);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            //            $("#myContacts .table-header").append('<div id="tableTagFilter" class="clearfix"><label>Tag:</label><input type="text" /></div>');
            //            $("#myContacts .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myContacts .table-header").append('<div id="contactGroups" class="clearfix"><label>Group:</label></div>');

            oTable.column(4).visible(false);
            //            $("#tableTagFilter").on('keyup change', 'input', function () {
            //                oTable.column(4).search(this.value).draw();
            //            });

            if (config.allowChildContactsPerAccount) {
                $("#myContacts .table-header").append('<div id="contactType" class="clearfix"><label>Type:</label></div>');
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
                        oTable.column(2).search(type).draw();
                    }
                });
            }

            $("#myContacts .table-header").addClass("clearfix");

            UIManager.loadModal('modal-contactgroup', { "title": "Edit Groups" });
            initGroups();


            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(0).search(this.value).draw();
            });

            /* Filter Groups */

            $("#contactGroups").on('click.filterGroup', 'li', function () {
                var contactGroups = $("#contactGroups");
                var title = $.trim(contactGroups.find(".title").text());
                var status = $(this).find("a").data("status");

                if (status !== title) {
                    contactGroups.find(".title").text(status).show();
                    contactGroups.find(".icon-group").hide();
                    contactGroups.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (status === "") {
                        contactGroups.find(".icon-group").show();
                        contactGroups.find(".title").hide();
                    }
                    oTable.column(1).search(status).draw();
                }
            });

            /* End of Filter Groups */

            /* Add & Delete Contact Fields */
            $("body").on("click.addMode", ".btn-add", function () {
                var form = $(this).closest(".form-group");
                var template = "#tpl_" + $(this).data("field");
                form.append(Mustache.render($(template).html(), {})).find(".uniform").uniform();
                if (form.find(".extra").length > 0) form.find(".btn-delete").show();
                if (form.hasClass("deleting")) {
                    form.find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                }
                return false;
            });

            $("body").on("click.deleteMode", ".btn-delete", function () {
                var form = $(this).closest(".form-group");
                if (!form.hasClass("deleting")) {
                    $(this).removeClass("btn-red").addClass("btn-green").find("i").removeClass("icon-pencil").addClass("icon-ok");
                    form.addClass("deleting").find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                } else {
                    $(this).removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
                    form.removeClass("deleting").find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
                }
                return false;
            });

            $("body").on("click.deleteCell", ".icon-remove-sign", function () {
                var form = $(this).closest(".form-group");
                if (form.find(".extra").length == 1)
                    form.removeClass("deleting").find(".btn-delete").hide().removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");

                $(this).closest(".extra").remove();
                return false;
            });
            /* End of Add & Delete Contact Fields */

            /* Add & Delete Group */
            $("body").on("click.addGroup", "#addNewGroup", function () {
                var group = $("#userDetails .name");
                if (group.val() !== '') {
                    var formData = $("#userDetails").serializeObject();
                    api.addContactGroup(formData, function (result) {
                        initGroups();
                        group.val('');
                    });
                }
            });

            var deleted = false;
            var reloadTable = function () {
                if (deleted) {
                    oTable.ajax.reload();
                    deleted = false;
                }
            };

            $("body").on("click.removeGroup", "#userDetails .icon-remove-sign", function () {
                var id = $(this).closest(".btn").data("id");
                var formData = { "IdContactGroup": id };
                api.deleteContactGroup(formData, function () {
                    initGroups();
                    deleted = true;
                });
                return false;
            });

            $("body").on("click.refreshTable", "#closeGroup", function () {
                reloadTable();
            });

            $("body").on("hide.bs.modal", ".modal[data-title='Edit Groups']", function () {
                reloadTable();
            });
            /* End of Add & Delete Group */
        },

        populateTags: function () {
            var tags = api.getViewCache("tags");
            var data = [];

            for (var i = 0; i < tags.length; i++) {
                data.push({ id: i, text: tags[i] });
            }
            $("#tableTagFilter > input").select2({
                multiple: true,
                data: data
            });
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");

            UIManager.navigateTo("ContactDetail", { id: id });
        },

        clearContact: function (eve, obj) {
            api.setViewCache("selectedContacts", []);
            $("th:eq(0)", obj.nthead).find("input").prop("checked", false);
            $("#moveGroup").children("label").addClass("disabled");
            $("#moveGroup").find(".dropdown-toggle").addClass("disabled");
        },

        moveGroup: function (IdContactGroup) {
            var myTable = $("#myContacts table").DataTable();
            var params = $.extend({ "IdContacts": api.getViewCache("selectedContacts").join(",") }, { "IdContactGroup": IdContactGroup });

            var callback = $.proxy(function () {
                api.setViewCache("selectedContacts", []);
                this.updateCount();
            }, this);

            api.moveContactGroup(params, function (result) {
                myTable.ajax.reload();
                $(".icheck").prop("checked", false).trigger("change");
                $("#btn_checkAll").prop("checked", false).trigger("change");
                callback();
            });
        },

        loadRowData: function (nRow, aData) {
            //console.log("row data: " + aData.Tag);
            var checked = "";
            var match = $.grep(api.getViewCache("selectedContacts"), function (e) { return e == aData.IdContact; });

            if (match.length > 0) {
                checked = " checked";
            }

            $('td:eq(0)', nRow).html('<input type="checkbox"' + checked + ' class="icheck" id="' + aData.IdContact + '"/>');
            $('td:eq(1)', nRow).html('<a href="javascript:void(0);" data-id="' + aData.IdContact + '" class="btn-contact-detail">' + aData.Name + '</a>');
            var actionhtml = "";
            if (config.allowChildContactsPerAccount) {
                $('td:eq(2)', nRow).html((aData.IdParentContact > 0) ? '<a href="javascript:void(0);" data-id="' + aData.IdParentContact + '" class="btn-contact-detail">' + aData.ParentContactName + '</a>' : "--");
                $('td:eq(5)', nRow).html(displayPhoneFormatter(aData.Phone));

                actionhtml = "<button class='tip btn btn-blue edit' title='Edit' data-id='" + aData.IdContact + "'><i class='icon-edit'></i></button>";
                $('td:eq(6)', nRow).html(actionhtml);

            } else {
                $('td:eq(4)', nRow).html(displayPhoneFormatter(aData.Phone));
                actionhtml = "<button class='tip btn btn-blue edit' title='Edit' data-id='" + aData.IdContact + "'><i class='icon-edit'></i></button>";
                $('td:eq(5)', nRow).html(actionhtml);
            }
            $(nRow).find(".tip").tooltip("destroy").tooltip();
        },
        convertContacts: function () {
            var myTable = $("#myContacts table").DataTable();
            var modal = UIManager.getModal(
                'modal-upload-contacts',
                { IdContactGroup: 0, uploadedFile: "" },
                function (formData, modalComplete) {
                    var filedata = new FormData();

                    var files = $('input[type=file]')[0].files;
                    $.each(files, function (key, value) {
                        filedata.append(key, value);
                    });
                    api.uploadCSVContact(formData, filedata, function (data) {
                        if (!data.Status) {
                            if (data.Message == "ValidationError") {
                                var errorlog = "* There were problems converting following lines";
                                modal.find(".status").html(errorlog).css("color","red").show();
                                $.each(data.Data, function (ind, kvp) {
                                    $("<div/>").html("Line:[" + kvp.Key + "] Data:" + kvp.Value).appendTo(modal.find(".status"));
                                });
                            } else {
                                modalComplete(data);
                            }
                        } else {
                            //modalComplete(data);
                            console.log(data);
                            $("<div/>").html(data.Data.count + " new contac(s) has been created").appendTo(modal.find(".status"));
                            $("<div/>").html(data.Data.duplicates + " duplicates found.").appendTo(modal.find(".status"));
                            modal.find(".status").css("color","green").show();
                            myTable.ajax.reload();
                        }

                    });
                });
            modal.find(".error").hide();
            modal.modal("show");

            modal.off(".contactUpload");

            modal.on("change.contactUpload", "input[type='file']", function (e) {

                var types = ['application/vnd.ms-excel', 'text/csv'];
                $.each(e.target.files, function (key, value) {
                    console.log(value.type);
                    if ($.inArray(value.type, types) == -1) {
                        modal.find(".error").html("* Only text/csv files are allowed").show();
                        $("input[type = 'file']").val("");
                        $.uniform.update();
                    } else {
                        modal.find(".error").hide();
                    }
                });
            });

        },
        processContact: function () {
            var myTable = $("#myContacts table").DataTable();
            var getContactInfo = $.proxy(this.getContactInfo, this);
            var populateTags = $.proxy(this.populateTags, this);
            var modal = UIManager.getModal(
                'modal-contact',
                { "Name": "", "Email": "", "Phone": "", "IdContactGroup": 0, "title": "Add Contact", Tag: "" },
                function (formData, modalComplete) {
                    var newContact = $("#contactDetails");
                    var info = getContactInfo(newContact);
                    var newTagList = formData.Tag.split(",");
                    $.each(newTagList, function (i, e) {
                        if ($.inArray(e, api.getViewCache("tags")) == -1)
                            api.getViewCache("tags").push(e);
                    });
                    populateTags();
                    formData = $.extend(formData, { "extraInfo": JSON.stringify(info) });
                    api.addContact(formData, function (result) {
                        modalComplete(result);
                        myTable.ajax.reload();
                    });

                });
            this.configContactModal(modal, []);
            modal.modal("show");
        },

        editContact: function (e) {
            var id = $(e.currentTarget).data("id");
            var nRow = $(e.currentTarget).closest("tr")[0];
            var myTable = $("#myContacts table").DataTable();
            var configContactModal = $.proxy(this.configContactModal, this);
            var getContactInfo = $.proxy(this.getContactInfo, this);
            var populateTags = $.proxy(this.populateTags, this);

            api.getContact({ idcontact: id }, function (result) {
                var extraInfo = [];
                if (result.ExtraInfo)
                    extraInfo = JSON.parse(result.ExtraInfo);

                var modal = UIManager.getModal(
                'modal-contact',
                { "Name": result.Name, "Email": result.Email, "Tag": result.Tag, "Phone": result.Phone, "IdContactGroup": result.IdContactGroup, title: "Edit Contact" },
                function (formData, modalComplete) {
                    var contact = $("#contactDetails");
                    var info = getContactInfo(contact);
                    formData = $.extend(formData, { "idcontact": id, "extraInfo": JSON.stringify(info) });
                    api.updateContact(formData, function (response) {
                        if (response.Status) {
                            //TODO: Data must include Contact object in Data on C#
                            var aData = response.Data;
                            var newTagList = formData.Tag.split(",");
                            $.each(newTagList, function (i, e) {
                                if ($.inArray(e, api.getViewCache("tags")) == -1)
                                    api.getViewCache("tags").push(e);
                            });
                            populateTags();
                            myTable.row(nRow).data(aData).draw();
                        }
                        modalComplete(response);
                    });

                });
                configContactModal(modal, extraInfo);
                modal.modal("show");
            });
        },

        getContactInfo: function (newContact) {
            var info = [];
            newContact.find(".phone").each(function () {
                var control = $.extend($(this).serializeObjectById(), { "control": "phone" });
                if (control.phonenumber)
                    info.push(control);
            });
            newContact.find(".email").each(function () {
                var control = $.extend($.extend($(this).serializeObjectById(), { "control": "email" }));
                if (control.email)
                    info.push(control);
            });

            newContact.find(".address").each(function () {
                var address = $.extend($(this).serializeObjectById(), { "control": "address" });
                //Save address only if there is at least one address field set
                if (address.address1 || address.address2 || address.city || address.state || address.zip) {
                    info.push(address);
                }
            });

            newContact.find(".other").each(function () {
                var other = $.extend($(this).serializeObjectById(), { "control": "other" });
                //do not save any of the empty controls
                if (other.othervalue !== '') {
                    other.othername = other.othername || "Other";
                    info.push(other);
                }
            });

            return info;
        },

        configContactModal: function (modal, extraInfo) {
            // Reset Logic
            modal.find(".btn-green").removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
            modal.find(".deleting").removeClass("deleting").end().find(".btn-delete").hide();
            modal.find(".extra").remove();

            // Apply Values
            $.each(extraInfo, function (ind, ele) {
                ele.ptSelected = function () {
                    return function (val, render) {
                        return (ele.phonetype == val) ? "selected" : "";
                    };
                };
                var template = $("#tpl_" + ele.control).text();
                var html = Mustache.render(template, ele);

                modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").append(html).find(".uniform").uniform().end().find(".btn-delete").show();

            });

            // PlaceHolder Logic
            if (modal.find(".address").length === 0) {
                modal.find(".btn-add[data-field='address']").trigger("click");
                modal.find(".btn-add[data-field='address']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
            }

            if (modal.find(".other").length === 0) {
                modal.find(".btn-add[data-field='other']").trigger("click");
                modal.find(".btn-add[data-field='other']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
            }
        },

        initType: function () {
            var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown">' +
            '<span class="title">All</span><i class="icon-sitemap"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
            r += '<li><a><i class="icon-check-empty"></i>Company</a></li>';
            r += '<li><a><i class="icon-check-empty"></i>Contact</a></li>';
            r += '<li class="divider"></li><li><a><i class="icon-check"></i>All</a></li></ul></div>';
            $("#contactType").append(r).find(".title").hide();
        },

        initGroups: function () {
            api.getContactGroups({}, function (data) {
                $(".modal[data-type='contact']").remove();
                console.log(data);
                UIManager.loadModal('modal-contact', { "title": "Add Contact", "contactgroup": data });
                UIManager.loadModal('modal-upload-contacts', { "contactgroup": data });
                $("#contactGroups").find(".btn-group").empty();
                $("#moveGroup").find(".btn-group").empty();
                $("#userDetails").find(".groups").empty();

                var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-group"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    r += '<li><a data-status="' + ele.Value + '"><i class="icon-check-empty"></i>' + ele.Value + '</a></li>';
                });
                r += '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';

                var s = '<div class="btn-group"><button class="btn btn-default dropdown-toggle disabled" data-toggle="dropdown"><i class="icon-folder-open"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    s += '<li><a data-status="' + ele.Key + '">' + ele.Value + '</a></li>';
                });

                var t = '';
                $.each(data, function (ind, ele) {
                    var removeicon = (ele.Value == "Default") ? "" : "<i class='icon-remove-sign'></i>";
                    t += '<div class="btn btn-default" data-id="' + ele.Key + '">' + ele.Value + removeicon + '</div>';
                });

                $("#contactGroups").append(r).find(".title").hide();
                $("#moveGroup").append(s);
                $("#userDetails").find(".groups").append(t);
            });
        },

        processContactGroup: function () {
            var modal = UIManager.getModal('modal-contactgroup', { "Name": "" });
            modal.modal("show");
        },

        toggleCheck: function (e) {
            var eleCheck = e.currentTarget;
            var id = eleCheck.id;

            if (eleCheck.checked) {
                api.getViewCache("selectedContacts").push(id);
            }
            else {
                api.setViewCache("selectedContacts", $.grep(api.getViewCache("selectedContacts"), function (value) {
                    return value != id;
                }));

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
            } else {
                $("#moveGroup").children("label").addClass("disabled");
                $("#moveGroup").find(".dropdown-toggle").addClass("disabled");
            }
        },

        makeCall: function (e) {
            var phone = $(e.currentTarget).data("phone");
            mobile.makeCall(phone);
        }
    });
});



