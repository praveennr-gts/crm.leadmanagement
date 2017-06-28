define(["mustache", "uimanager","addonmanager", "api", "mobile", "config", "modals/serviceprovider-manager", "backbone"],
    function (Mustache, UIManager,AddonManager, api, mobile, config, serviceProviderManager) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                var me = this;

                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("geotag", options["id"]);
                    console.log(api.getViewCache("geotag"));
                    me.render(options);
                });

            },

            render: function (options) {
                this.renderBrowser(options);

                return this;
            },

            events: {
                "click #toolBar #btnAdd": "addServiceProvider",
                "click .btn-contact-detail": "navigateToDetail",
                "click .edit": 'editServiceProvider',
                "click .add-review": 'addReview'
            },

            renderBrowser: function (options) {
                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "serviceprovidermanager", data: data }));
                UIManager.formatView(this);

                var loadRowData = $.proxy(this.loadRowData, this);

                this.initGroups();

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
                                if (api.getViewCache("geotag")) {
                                    result.Data.serviceProviders = result.Data.serviceProviders.filter(function (ele) {
                                        return ele.Tag.toLowerCase().indexOf(api.getViewCache("geotag")) > -1;
                                    })
                                }
                                callback({ "data": result.Data.serviceProviders });
                            }
                        });
                    },
                    "columns": [
                    { "data": "Company", "width": "160px" },
                    { "data": "Name", "width": "160px" },
                    { "data": "Category", "width": "130px" },
                    { "data": "Email" },
                    { "data": "Phone" },
                    { "data": "AverageRating", "width": "135px" },
                    { "data": null, "width": "160px"}
                ],
                    "columnDefs": [
                    { "orderable": false, "targets": [1, 4, 6] },
                    { "className": "center", "targets": [6] }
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
                $("#myContacts .dataTables_length").before('<div id="serviceCategory" class="clearfix"><label>Category:</label><div><input class="select2"/></div></div>');
                $("#myContacts .dataTables_length").before('<div id="Reset"><button class="btn btn-sm btn-blue">Reset</button></div>');

                $("#tableFilter").on('keyup', 'input', function () {
                    oTable.search(this.value).draw();
                });

                $("#myContacts .table-header").addClass("clearfix");

                $("#Reset").on('click', function () {
                    if ($("#tableFilter").find("input").val() !== "") $("#tableFilter").find("input").val("");
                    $("#serviceCategory").find(".select2").val("").trigger("change");
                    oTable.columns().search("").draw();
                });

                $("#serviceCategory").on('change', '.select2', function (e) {
                    oTable.column(2).search(this.value).draw();
                });
            },

            navigateToDetail: function (e) {
                var id = $(e.currentTarget).data("id");
                UIManager.navigateTo("ServiceProviderDetail", { id: id }, e.ctrlKey);
            },

            loadRowData: function (nRow, aData) {
                $('td:eq(1)', nRow).html('<a href="javascript:void(0);" data-id="' + aData.IdServiceProvider + '" class="btn-contact-detail">' + (aData.Name ? aData.Name : "[no name]") + '</a>');
                //$('td:eq(1)', nRow).html(aData.Category);
                $('td:eq(0)', nRow).html(aData.Company);
                $('td:eq(4)', nRow).html(displayPhoneFormatter(aData.Phone));
                var actionhtml = "<button class='tip btn btn-green edit' title='Edit' data-id='" + aData.IdServiceProvider + "'><i class='icon-edit'></i></button>" +
                                 "<button class='tip btn btn-red add-review' title='Add Review' data-id='" + aData.IdServiceProvider + "'><i class='icon-star'></i></button>" + 
                                 "<button class='tip btn btn-blue btn-contact-detail' title='Details' data-id='" + aData.IdServiceProvider + "'><i class='icon-book'></i></button>";
                $('td:eq(5)', nRow).html(this.generateStarRating(aData));
                $('td:eq(6)', nRow).html(actionhtml);
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            },

            generateStarRating: function (aData){
                var stars = '<div class="star-rating rating-xss rating-active average-rating" style="display:inline-block">' +
                                '<div class="rating-container rating-gly-star" data-content="">' +
                                    '<div class="rating-stars gold rating-star__custom" data-content="" value="'+ aData.AverageRating +'"></div>'  +
                                '</div>' +
                            '</div>' +
                            ' ('+ aData.TotalRating +')';

                return stars;
            },

            addServiceProvider: function () {
                var callback = function () {
                    $("#myContacts table").DataTable().ajax.reload();
                };
               
                serviceProviderManager.showAddServiceProviderEditor({}, callback);
            },

            editServiceProvider: function (e) {
                var callback = function (formData, response) {                    
                    if (api.getViewCache("geotag")) {
                        $("#myContacts table").DataTable().ajax.reload();
                    } else {
                        var aData = response.Data.serviceProvider;
                        var nRow = $(e.currentTarget).closest("tr")[0];
                        $("#myContacts table").DataTable().row(nRow).data(aData).draw();
                    }
                    
                };
                serviceProviderManager.showEditServiceProviderEditor($(e.currentTarget).data("id"), callback);
            },

            addReview: function (e) {
                var callback = function (formData, response) {
                    var nRow = $(e.currentTarget).closest("tr")[0];
                    var aData = $("#myContacts table").DataTable().row(nRow).data();

                    aData.AverageRating = Math.round(((aData.TotalRating * aData.AverageRating) + Number(formData.rating))/(aData.TotalRating + 1));
                    aData.TotalRating += 1;
                    $("#myContacts table").DataTable().row(nRow).data(aData).draw();
                };
                serviceProviderManager.addReview($(e.currentTarget).data("id"), callback);
            },

            initGroups: function () {
                api.getServiceProviderCategories({ forcerefresh: true }, function (data) {
                    var formattedData = [];
                    $.each(data, function (ind, ele) {
                        formattedData.push({ id: ele.Value, text: ele.Value });
                    });
                    $("#serviceCategory input.select2").select2({ data: formattedData });
                });
            }
        });
    });



