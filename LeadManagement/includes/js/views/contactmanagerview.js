define(["mustache", "uimanager", "api", "backbone"], function (Mustache, UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",
        initialize: function (options) {
            this.selectedContacts = [];
            this.contactsLookup = [];

            this.render(options);
        },

        events: {
            "click #toolBar #btnAdd": "processContact",
            "click #toolBar #groupAdd": "processContactGroup",
            "click .icheck": "toggleCheck",
            "click #btn_checkAll": "toggleCheckAll"
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "contactmanager", data: options }));
            UIManager.formatView(this);

            var loadRowData = $.proxy(this.loadRowData, this);
            var callback = $.proxy(function (result, fnCallback) {
                this.contactsLookup = result;
                fnCallback({ "aaData": result });
            }, this);

            var oTable = this.$("#myContacts table").dataTable({
                "bJQueryUI": false,
                "bAutoWidth": false,
                "bLengthChange": false,
                "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "sEmptyTable": "<span> No records found ...</span>"
                },
                "sPaginationType": "full_numbers",
                "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "fnServerData": function (sSource, aoData, fnCallback) {
                    api.getContacts({}, function (result) {
                        callback(result, fnCallback);
                    });
                },
                "aoColumns": [
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "Name" },
                    { "mData": "ContactGroupName" },
                    { "mData": "Email" },
                    { "mData": null },
                    { "mData": "DateCreated", "sWidth": "120px" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [0, 2, 3, 4, 5] },
                    { "bSortable": false, "aTargets": [4] },
                    { "sClass": "center", "aTargets": [] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    loadRowData(nRow, aData);
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            $("#myContacts .table-header").append('<div id="contactGroups" class="clearfix"><label>Group:</label></div><div id="moveGroup" class="clearfix"><label class="disabled">Move to:</label></div>').addClass("clearfix");

            this.initGroups();
            UIManager.loadModal('modal-contactgroup', { "title": "Add Contact Group" });

            $("#contactGroups").on('click.toggleGroup', 'li', function (e) {
                var title = $.trim($("#contactGroups").find(".title").text());
                var group = $.trim($(this).find("a").text());

                if (group !== title) {
                    window.location.hash = group;
                    $("#contactGroups").find(".title").text(group).show();
                    $("#contactGroups").find(".icon-group").hide();
                    $("#contactGroups").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (group == "All") {
                        history.pushState('', document.title, window.location.pathname);
                        group = "";
                        $("#contactGroups").find(".icon-group").show();
                        $("#contactGroups").find(".title").hide();
                    }
                    oTable.fnFilter(group, 2);
                }
            });

            $("body").on("click", ".btn-add-phone", function () {
                $(this).closest(".form-group").append(Mustache.render($("#tpl_phone").html(), {}));
                $(this).closest(".form-group").find(".uniform").uniform();
            });

            $("body").on("click", ".btn-add-email", function () {
                $(this).closest(".form-group").append(Mustache.render($("#tpl_email").html(), {}));
            });

            $("body").on("click", ".btn-add-address", function () {
                $(this).closest(".form-group").append(Mustache.render($("#tpl_address").html(), {}));
                $(this).closest(".form-group").find(".uniform").uniform();
            });

        },

        loadRowData: function (nRow, aData) {
            var checked = "";
            var match = $.grep(this.selectedContacts, function (e) { return e == aData.IdContact; });

            if (match.length > 0) {
                checked = " checked";
            }

            $('td:eq(0)', nRow).html('<input type="checkbox"' + checked + ' class="icheck" id="' + aData.IdContact + '"/>');
            $('td:eq(4)', nRow).html(displayPhoneFormatter(aData.Phone));
        },

        processContact: function () {
            var myTable = $("#myContacts table").dataTable();
            var modal = UIManager.getModal(
                'modal-contact',
                { "Name": "", "Email": "", "Phone": "", "PhoneWork": "", "IdContactGroup": 0 },
                function (formData, modalComplete) {
                    var extraInfo = [];
                    var newContact = $("#contactDetails");

                    newContact.find(".phone").each(function () {
                        extraInfo.push($.extend($(this).serializeObjectById(), { "control": "phone" }));
                    });

                    newContact.find(".email").each(function () {
                        extraInfo.push($.extend($(this).serializeObjectById(), { "control": "email" }));
                    });

                    newContact.find(".address").each(function () {
                        extraInfo.push($.extend($(this).serializeObjectById(), { "control": "address" }));
                    });

                    formData = $.extend(formData, { "extraInfo": extraInfo });

                    api.addContact(formData, function (result) {
                        modalComplete(result);
                        myTable.fnReloadAjax();
                        newContact.find(".extra").remove();
                    });

                });

            modal.modal("show");
        },

        initGroups: function () {
            api.getContactGroups({}, function (data) {
                UIManager.loadModal('modal-contact', { "title": "Add Contact", "contactgroup": data });

                $("#contactGroups").find(".btn-group").empty();
                $("#moveGroup").find(".btn-group").empty();

                var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-group"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Value + '</a></li>';
                });
                r += '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';

                var s = '<div class="btn-group"><button class="btn btn-default dropdown-toggle disabled" data-toggle="dropdown"><i class="icon-folder-open"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    s += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Value + '</a></li>';
                });

                $("#contactGroups").append(r);
                $("#contactGroups").find(".title").hide();
                $("#moveGroup").append(s);

            });
        },

        initGroupsMenu: function (data) {
            var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span>  <span class="caret"></span></button><ul class="dropdown-menu">';
            $.each(data, function (ind, ele) {
                r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Value + '</a></li>';
            });

            return r + '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';
        },

        processContactGroup: function () {
            var myTable = $("#myContacts table").dataTable();
            var initGroups = this.initGroups;
            var modal = UIManager.getModal(
                'modal-contactgroup',
                { "Name": "", "Description": "" },
                function (formData, modalComplete) {
                    api.addContactGroup(formData, function (result) {
                        modalComplete(result);
                        initGroups();
                    });

                });
            modal.modal("show");
        },

        toggleCheck: function (e) {
            var eleCheck = e.target;
            var id = eleCheck.id;

            (eleCheck.checked) ? this.selectedContacts.push(id) :
                this.selectedContacts = $.grep(this.selectedContacts, function (value) {
                    return value != id;
                });
        },

        toggleCheckAll: function (e) {
            var eleCheck = e.target;
            this.selectedContacts = [];
            var that = this;

            if (eleCheck.checked) {
                $.each(this.contactsLookup, function (ind, ele) {
                    that.selectedContacts.push(ele.IdContact);
                });
                $(".icheck").prop("checked", true);
            } else
                $(".icheck").prop('checked', false);
        }
    });
});