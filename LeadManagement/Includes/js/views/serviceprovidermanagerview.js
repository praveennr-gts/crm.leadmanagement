define(["mustache", "uimanager", "api", "mobile", "config", "modals/serviceprovider-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, serviceProviderManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.renderBrowser(options);

            return this;
        },

        events: {
            "click #toolBar #btnAdd": "addServiceProvider",
            "click .btn-contact-detail, .btn-lead-detail": "navigateToDetail",
            "click .edit": 'editServiceProvider'
        },

        renderBrowser: function (options) {
            var data = $.extend({}, options);
            this.$el.html(UIManager.getTemplate({ template: "serviceprovidermanager", data: data }));
            UIManager.formatView(this);

            var loadRowData = $.proxy(this.loadRowData, this);
            
            this.initGroups();

            var contactProperties = [];
            var oTable = this.$("#myContacts table").DataTable({
                "autoWidth": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\"l>t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getServiceProviders({}, function (result) {
                        if (result.Status) {
                            var tags = $.grep(result.Data.tags, function (s) { return $.trim(s).length != 0; });
                            tags.unshift(""); //one empty tag to make sure we have initial value
                            api.setViewCache("tags", tags);
                            callback({ "data": result.Data.contacts });
                        }
                    });
                },
                "columns": [
                    { "data": "Name", "width": "160px" },
// TODO                    
//                    { "data": "IdServiceProviderCategory", "width": "130px" },
                    { "data": "IdContactGroup", "width": "130px" },
                    { "data": "Email" },
                    { "data": "Phone" },
                    { "data": "IdAgent" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [0, 3, 4] },
                    { "className": "center", "targets": [4] }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $(".dataTables_length select").uniform();

            $("#myContacts .dataTables_length").before('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myContacts .dataTables_length").before('<div id="contactGroups" class="clearfix"><label>Category:</label></div>');
            $("#myContacts .dataTables_length").before('<div id="Reset"><button class="btn btn-sm btn-blue">Reset</button></div>');            

            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.search(this.value).draw();
            });

            $("#myContacts .table-header").addClass("clearfix");

            var onServiceCategoryChange = function(id, name)
            {
                var serviceCategory = $("#contactGroups");
                var title = $.trim(serviceCategory.find(".title").text());

                if (name !== title) {
                    serviceCategory.find(".title").text(name).show();
                    serviceCategory.find(".icon-group").hide();
                    serviceCategory.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                    $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                    if (id == "") {
                        serviceCategory.find(".icon-group").show();
                        serviceCategory.find(".title").hide();
                    }
                    oTable.column(1).search(id).draw();
                }
            }

            $("#Reset").on('click', function () {
                if ($("#tableFilter").find("input").val() !== "") $("#tableFilter").find("input").val("");
                
                onServiceCategoryChange("" ,"");

                oTable.columns().search("").draw();
            });

            $("#contactGroups").on('click.filterGroup', 'li', function () {
                var id = $(this).find("a").data("status");
                var name = $(this).find("a").data("statusdisplay");
                onServiceCategoryChange(id, name);                
            });
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("ServiceProviderDetail", { id: id }, e.ctrlKey);
        },

        loadRowData: function (nRow, aData) {
// TODO            
            aData.IdServiceProvider = aData.IdContact;
            aData.ServiceCategoryName = aData.ContactGroupName;

            $('td:eq(0)', nRow).html('<a href="javascript:void(0);" data-id="' + aData.IdServiceProvider + '" class="btn-contact-detail">' + (aData.Name ? aData.Name : "[no name]") + '</a>');
            $('td:eq(1)', nRow).html(aData.ServiceCategoryName);
            $('td:eq(3)', nRow).html(displayPhoneFormatter(aData.Phone));
            actionhtml = "<button class='tip btn btn-blue edit' title='Edit' data-id='" + aData.IdServiceProvider + "'><i class='icon-edit'></i></button>";
            $('td:eq(4)', nRow).html(actionhtml);
            $(nRow).find(".tip").tooltip("destroy").tooltip();
        },

        addServiceProvider: function () {
            var callback = function () {
                $("#myContacts table").DataTable().ajax.reload();
            };
            serviceProviderManager.showAddServiceProviderEditor({ }, callback);
        },

        editServiceProvider: function (e) {
            var callback = function (formData, response) {
                var aData = response.Data.contact;                
                var nRow = $(e.currentTarget).closest("tr")[0];
                $("#myContacts table").DataTable().row(nRow).data(aData).draw();
            };

            serviceProviderManager.showEditServiceProviderEditor($(e.currentTarget).data("id"), callback);
        },

        initGroups: function (forcerefresh) {
            forcerefresh = (typeof forcerefresh === "undefined") ? false : forcerefresh;

            api.getServiceCategories({ forcerefresh: forcerefresh }, function (data) {
                $("#contactGroups").find(".btn-group").empty();

                var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-group"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    r += '<li><a data-statusdisplay= "' + ele.Value + '" data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Value + '</a></li>';
                });
                r += '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';

                $("#contactGroups").append(r).find(".title").hide(); //group dropdown
            });
        }
    });
});



