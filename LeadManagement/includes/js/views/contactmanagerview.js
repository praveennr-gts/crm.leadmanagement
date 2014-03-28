define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",
        initialize: function (options) {
            this.render(options);
        },
        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "contactmanager", data: options }));
            UIManager.formatView(this);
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
                        fnCallback({ "aaData": result });
                    });
                },
                "aoColumns": [
                    { "mData": "Name" },
                    { "mData": "ContactGroupName" },
                    { "mData": "Email" },
                    { "mData": null },
                    { "mData": "DateCreated" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1, 2, 3, 4] },
                    { "bSortable": false, "aTargets": [3] },
                    { "sClass": "center", "aTargets": [] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    var phones = new Array();
                    phones.push(aData.Phone);
                    phones.push(aData.PhoneWork);
                    var html = "";
                    $.each(phones, function (index, ele) {
                        html += (ele=="") ? "" : ("<span class='phones'>" + ele + "</span>");
                    });

                    $('td:eq(3)', nRow).html(html);
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });
            $("#myContacts .table-header").addClass("clearfix");
        }

    });
});