define(["mustache", "uimanager", "api", "mobile", "config", "modals/showing-manager", "modals/upload-protected-manager", "modals/deal-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, showingManager, protectedUpload, dealManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);

            api.setViewCache("view", options["view"]);
            api.setViewCache("addressDisplay", null);
            api.setViewCache("sumDoc", 0);
            this.render(options);
        },

        render: function (options) {
            var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];

            this.$el.html(UIManager.getTemplate({ template: "listingdetail", data: $.extend({}, { Active: (options["id"].indexOf("offline") == -1) }, options) }));
            UIManager.formatView(this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {


                //                var renderShowingData = api.getUserType() == "Broker" ||
                //                                            listingResult.IdAgents == "" ||
                //                                            listingResult.IdAgents.indexOf(api.getIdUser()) > -1;

                var showingPermissions;

                if (api.getUserType() == "Broker" ||
                    (listingResult.IdAgents != "" && listingResult.IdAgents.indexOf(api.getIdUser()) > -1)) {
                    showingPermissions = PermissionsEnum.FULL;
                } else {
                    showingPermissions = PermissionsEnum.READONLY;
                }

                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: listingResult });

                $("#dataListing").html(listinghtml);
                var file = new protectedUpload({ IdSource: api.getViewCache("idListing"), IdFileType: FileTypeEnum.LISTING, "displayFilesEle": $("#dataListing").find("#Docs") });
                api.setViewCache("file", file);
                api.getViewCache("file").getFiles();
                var listingData = { IdListing: api.getViewCache("idListing"), Thumbnail: listingResult.PropertyThumbnail, Title: listingResult.AddressDisplay, IdAgents: listingResult.IdAgents, ListingAgentEmail: listingResult.AgentDirectoryEmails };

                //                if (renderShowingData) {
                //                    showingManager.render($("#dataListing"), listingData);
                //                } else {
                //                    //hide the button for adding showing... - 
                //                    $("#btn_addShowing").parent().hide();
                //                }

                if (showingPermissions == PermissionsEnum.READONLY) {
                    $("#btn_addShowing").parent().hide();
                }

                showingManager.render($("#dataListing"), $.extend({}, { Permissions: showingPermissions }, listingData));

                api.setViewCache("addressDisplay", listingResult.AddressDisplay);
                api.setViewCache("propertyThumbnail", listingResult.PropertyThumbnail);
                api.setViewCache("listingPrice", listingResult.PriceUnformatted);
            });



            $("body").on("change", "#Start", function () {
                var value = $(this).val();
                var index = timeArr.indexOf(value);

                $("#End option").removeAttr("disabled").removeAttr("selected");
                for (var i = 0; i < index + 1; i++) {
                    $("#End option").eq(i).attr("disabled", "disabled");
                }
                if (index == ($("#End option").length - 1)) $("#End option").eq(0).removeAttr('disabled').attr('selected', 'selected');
                else $("#End option").eq(index + 1).attr('selected', 'selected');

                $.uniform.update(".uniform");
            });


            $("body").on("mouseover", ".doc", function () {
                $(this).find(".download").show();
            }).on("mouseout", ".doc", function () {
                $(this).find(".download").hide();
            }).on("click", ".doc", function () {
                var idlistingfile = $(this).data("id");
                var isPasswordProtected = $(this).data("protected");
                api.getViewCache("file").getFile(idlistingfile, isPasswordProtected);
            });

            $("body").on("click", ".btn-addDoc", function () {
                api.getViewCache("file").showFileUpload();
            });

            $("body").on("refresh.protectedUpload", function () {
                api.getViewCache("file").getFiles();
            });

            return this;
        },

        events: {
            "click #btn_addShowing": "processShowing",
            "click .btn-editShowing": "editShowing",
            "click #btn_editInstruct": "editInstruct",
            "click #btn_addDeal": "addDeal",
            "click #btn_printShowing": "printShowings"
        },

        processShowing: function () {
            showingManager.showAddShowing();
        },

        editShowing: function (e) {
            var id = $(e.currentTarget).data("id");
            showingManager.editShowing(id);
        },

        editInstruct: function () {
            showingManager.editInstruct();
        },

        addDeal: function () {
            dealManager.addDeal({ DisplayAddress: api.getViewCache("addressDisplay"),
                IdListing: api.getViewCache("idListing"),
                PropertyThumbnail: api.getViewCache("propertyThumbnail"),
                ListingPrice: api.getViewCache("listingPrice"),
                source: "listingdetailview"
            });
        },

        printShowings: function () {
            var content = showingManager.printShowings(api.getViewCache("addressDisplay"));
            var printShowing = window.open("", 'printShowing', "width=750, height=750, scrollbars=yes");

            printShowing.document.write("");
            printShowing.document.write(content);
        }

    });
});