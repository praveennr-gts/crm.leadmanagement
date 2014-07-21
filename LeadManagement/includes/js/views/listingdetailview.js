define(["mustache", "uimanager", "api", "mobile", "config", "modals/showing-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, showingManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);
            api.setViewCache("sumDoc", 0);
            this.render(options);

        },

        render: function (options) {
            var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];
            var loadRowData = $.proxy(this.loadRowData, this);
            var getUploadedFiles = $.proxy(this.getUploadedFiles, this);

            this.$el.html(UIManager.getTemplate({ template: "listingdetail", data: options }));
            UIManager.formatView(this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: listingResult });
                $("#dataListing").html(listinghtml);
                getUploadedFiles();
                showingManager.render($("#dataListing"), api.getViewCache("idListing"));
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
                var modal = UIManager.loadModal('modal-verify-password');
                var serviceUrl;

                var downloadCallback = function (formData, modalComplete) {

                    api.getFile($.extend(formData, { IdListingFile: idlistingfile }), function (data) {
                        if (data.Status) {
                            window.open(serviceUrl + data.Data.StorageAccessKey + "&originalname=" + data.Data.FileName, "_blank");
                        }
                        modalComplete(data);

                    });
                };
                if (api.getViewCache("fileservice")) {
                    serviceUrl = api.getViewCache("fileservice").ServiceUrl + "/file?name=";
                    modal = UIManager.getModal('modal-verify-password',
                                            { password: "" },
                                            downloadCallback);
                    modal.modal("show");
                } else {
                    api.getFileServiceSettings(function (result) {
                        api.setViewCache("fileservice", result);
                        serviceUrl = api.getViewCache("fileservice").ServiceUrl + "/file?name=";
                        //
                        modal = UIManager.getModal('modal-verify-password',
                                            { password: "" },
                                            downloadCallback);
                        modal.modal("show");

                    });
                }
            });

            $("body").on("click", ".btn-addDoc", function () {
                //TODO:@BRIAN do we enforce the password?

                var modal;
                var defaults = { title: "Upload", IdListing: api.getViewCache("idListing"), password: "", file: "" };
                var status = false;
                var totalUploads = api.getViewCache("totalUploads");

                var uploadCallback = function (formData, modalComplete) {
                    modal.find("form")[0].submit();
                    setTimeout(function () {
                        getUploadedFiles(function (uploadedFileCount) {
                           
                            if (uploadedFileCount > totalUploads) {
                                status = true;
                            } else {
                                status = false;
                            }
                            modalComplete({ Status: status });
                        });
                    }, 10000);
                };

                if (api.getViewCache("fileservicesettings")) {
                    modal = UIManager.getModal('modal-upload-file',
                                            $.extend(defaults, api.getViewCache("fileservice")),
                                            uploadCallback
                                            );
                    modal.show();

                } else {
                    api.getFileServiceSettings(function (result) {
                        api.setViewCache("fileservice", result);
                        //
                        modal = UIManager.loadModal('modal-upload-file',
                                            { "ServiceUrl": result.ServiceUrl },
                                            $.extend(defaults, result),
                                            uploadCallback);                        

                        modal.off(".fileUpload");
                        modal.on("change.fileUpload", "input[type='file']", function (e) {

                            var types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png', 'image/bmp', 'application/pdf', 'application/msword'];
                            $.each(e.target.files, function (key, value) {
                                if ($.inArray(value.type, types) == -1) {
                                    modal.find(".error").html("* Only image/jpeg, image/jpg, image/gif, image/bmp, application/pdf, application/msword files are allowed").show();
                                    $("input[type = 'file']").val("");
                                    $.uniform.update();
                                } else {
                                    modal.find(".error").hide();
                                }
                            });
                        });

                        modal.modal("show");

                    });
                }


            });

            return this;
        },

        events: {
            "click #btn_addShowing": "processShowing",
            "click .btn-editShowing": "editShowing",
            "click #btn_editInstruct": "editInstruct"
        },
        getUploadedFiles: function (callback) {
            //dummy data from api.getAdditionalDocs()
            var processFileData = $.proxy(this.processData, this);
            api.getUploadedFiles({ idlisting: api.getViewCache("idListing") }, function (data) {
                api.setViewCache("totalUploads", data.length);
                data.forEach(function (ele) {
                    ele = processFileData(ele);
                });
                var dochtml = UIManager.getTemplate({ path: "misc/", template: "docs", data: { "AdditionalDocs": data} });
                $("#dataListing").find("#Docs").html(dochtml);
                if (callback) {
                    callback(data.length);
                }
            });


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

        processData: function (ele) {
            var index = api.getViewCache("sumDoc");
            var types = [{ type: "doc", icon: "file" }, { type: "pdf", icon: "columns" }, { type: "img", icon: "picture"}];

            api.setViewCache("sumDoc", ++index);
            var name = ele.FileName.split(".")[0];
            var type = ele.FileName.split(".")[1];
            var size = ele.FileSize;

            for (i = 0; i < types.length; i++) {
                if (type == types[i].type) ele.Type = types[i].icon;
            }

            if (name.length > 8) ele.FileName = name.slice(0, 7) + "..." + type;
            if (size >= 1024 * 1024) ele.FileSize = (size / 1024 / 1024).toFixed(2) + "MB";
            else if (size >= 1024) ele.FileSize = (size / 1024).toFixed(2) + "KB";
            else ele.FileSize = size + "Bytes";

            //ele.Hide = (index > 3) ? "hide" : "";

            return ele;
        }

    });
});