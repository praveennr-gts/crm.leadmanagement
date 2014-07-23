define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var fileManagerContext = null;

        var fileManagerDefaults = $.extend({}, {
            type: "listing", //default listing could be lead, etc, needs the support for other in c# getfilemanagercontext
            id: "",
            displayFilesEle: null
        }, defaults);
        //var TotalUploads = 0;

        this.showFileUpload = function () {
            //TODO:@BRIAN do we enforce the password?

            var modal;
            var modaldefaults = { IdListing: fileManagerDefaults.id, password: "", uploadedFile: "" };
            var uploadCallback = function (formData, modalComplete) {
                modal.find("form")[0].submit();
                modalComplete({ Status: true }, false);
                //Still a problem ... cannot call getFiles - 
                //                setTimeout(function () {
                //                    getFiles(function (uploadedFileCount) {

                //                        if (uploadedFileCount > totalUploads) {
                //                            status = true;
                //                        } else {
                //                            status = false;
                //                        }
                //                        modalComplete({ Status: status });
                //                    });
                //                }, 10000);
            };

            if (fileManagerContext) {
                modal = UIManager.getModal('modal-upload-file',
                                                $.extend({}, modaldefaults, fileManagerContext),
                                                uploadCallback);
                modal.modal("show");
            } else {
                api.getFileManagerContext({ type: fileManagerDefaults.type }, function (result) {
                    fileManagerContext = $.extend({}, fileManagerDefaults, result);

                    modal = UIManager.loadModal('modal-upload-file',
                                                { "ServiceUrl": fileManagerContext.ServiceUrl },
                                                $.extend({}, modaldefaults, fileManagerContext),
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


        };
        this.getFile = function (idlistingfile) {
            var modal = UIManager.loadModal('modal-verify-password');
            var serviceUrl;

            var downloadCallback = function (formData, modalComplete) {

                api.getFile($.extend(formData, { IdListingFile: idlistingfile }), function (data) {
                    if (data.Status) {

                        //window.open(serviceUrl + data.Data.StorageAccessKey + "&originalname=" + data.Data.FileName, "_blank");
                        //TODO: @Brian - how many will we open?
                        $("<iframe/>").attr({
                            src: serviceUrl + data.Data.StorageAccessKey + "&originalname=" + data.Data.FileName,
                            style: "visibility:hidden;display:none"
                        }).appendTo('body');
                    }
                    modalComplete(data);

                });
            };
            if (fileManagerContext) {
                serviceUrl = fileManagerContext.ServiceUrl + "/file?name=";
                modal = UIManager.getModal('modal-verify-password',
                                            { password: "" },
                                            downloadCallback);
                modal.modal("show");
            } else {
                api.getFileManagerContext({ type: fileManagerDefaults.type }, function (result) {
                    fileManagerContext = $.extend({}, fileManagerDefaults, result);

                    serviceUrl = fileManagerContext.ServiceUrl + "/file?name=";
                    //
                    modal = UIManager.getModal('modal-verify-password',
                                            { password: "" },
                                            downloadCallback);
                    modal.modal("show");

                });
            }
        };

        var getFiles = function (callback) {

            api.getUploadedFiles({ idlisting: fileManagerDefaults.id, type: fileManagerDefaults.type }, function (data) {
                //api.setViewCache("totalUploads", data.length);
                console.log("in get files");
                //TotalUploads = data.length;
                data.forEach(function (ele) {
                    ele = processData(ele);
                });
                var dochtml = UIManager.getTemplate({ path: "misc/", template: "docs", data: { "AdditionalDocs": data} });
                fileManagerDefaults.displayFilesEle.html(dochtml);
                if (callback) {
                    callback(data.length);
                }


            });
        };

        this.getFiles = getFiles;

        window.addEventListener("message", function (event) {
            console.log(event.data);
            var message = event.data;

            if (message.status) {
                Growl.success({ title: message.title, text: message.text });                
                getFiles();
            }
            else {
                console.log(message.error);
                Growl.error({ title: message.title, text: message.text });
            }
        });


        function processData(ele) {
            var index = api.getViewCache("sumDoc");
            var types = [{ type: "doc", icon: "file" }, { type: "pdf", icon: "columns" }, { type: "img", icon: "picture"}];

            api.setViewCache("sumDoc", ++index);
            var name = ele.FileName.split(".")[0];
            var type = ele.FileName.split(".")[1];
            var size = ele.FileSize;

            for (var i = 0; i < types.length; i++) {
                if (type == types[i].type) ele.Type = types[i].icon;
            }

            if (name.length > 8) ele.FileName = name.slice(0, 7) + "..." + type;
            if (size >= 1024 * 1024) ele.FileSize = (size / 1024 / 1024).toFixed(2) + "MB";
            else if (size >= 1024) ele.FileSize = (size / 1024).toFixed(2) + "KB";
            else ele.FileSize = size + "Bytes";

            //ele.Hide = (index > 3) ? "hide" : "";

            return ele;
        }
    };
});