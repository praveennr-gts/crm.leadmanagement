define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var fileManagerContext = null;

        var fileManagerDefaults = $.extend({}, {
            IdListing: null,
            IdLead: null,
            displayFilesEle: null,
            type: null
        }, defaults);

        this.showFileUpload = function () {
            //TODO:@BRIAN do we enforce the password?

            var modal;
            var modaldefaults = { password: "", uploadedFile: "", IdListing: fileManagerDefaults.IdListing, IdLead: fileManagerDefaults.IdLead };
            var uploadCallback = function (formData, modalComplete) {
                modal.find("form")[0].submit();
                modalComplete({ Status: true }, false);
            };

            if (fileManagerContext && modal) {
                modal = UIManager.getModal('modal-upload-file',
                                                $.extend({}, modaldefaults, fileManagerContext),
                                                uploadCallback);
                modal.modal("show");
            } else {
                api.getFileManagerContext({ type: fileManagerDefaults.type }, function (result) {
                    fileManagerContext = $.extend({}, fileManagerDefaults, result);

                    modal = UIManager.loadModal('modal-upload-file',
                                                { "ServiceUrl": fileManagerContext.ServiceUrl, IdListing: fileManagerDefaults.IdListing, IdLead: fileManagerDefaults.IdLead },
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

        this.getFile = function (id, isPasswordProtected) {
            var serviceUrl;
            var qs = {};
            qs["id" + fileManagerDefaults.type + "File"] = id;
            var downloadcallback = function (formData, modalComplete) {
                qs["password"] = formData.password;
                if ($("#download").length) {
                    $("#download").attr("src", serviceUrl + "?" + decodeURIComponent($.param(qs)));
                } else {
                    $("<iframe/>").attr({
                        src: serviceUrl + "?" + decodeURIComponent($.param(qs)),
                        style: "visibility:hidden;display:none",
                        id: "download"
                    }).appendTo('body');
                }

                if (isPasswordProtected)
                    modalComplete({ Status: true }, false);

            };

            var modal = isPasswordProtected ? UIManager.loadModal('modal-verify-password') : {};

            if (fileManagerContext) {
                serviceUrl = fileManagerContext.ServiceUrl + "/file";
                qs["token"] = fileManagerContext.Token;
                if (isPasswordProtected) {
                    modal = UIManager.getModal('modal-verify-password',
                                            { password: "" },
                                            downloadcallback);
                    modal.modal("show");
                } else {
                    downloadcallback({ password: "" });
                }

            } else {
                api.getFileManagerContext({ type: fileManagerDefaults.type }, function (result) {
                    fileManagerContext = $.extend({}, fileManagerDefaults, result);
                    serviceUrl = fileManagerContext.ServiceUrl + "/file";
                    qs["token"] = fileManagerContext.Token;
                    if (isPasswordProtected) {
                        modal = UIManager.getModal('modal-verify-password',
                            { password: "" },
                            downloadcallback
                        );
                        modal.modal("show");
                    } else {
                        downloadcallback({ password: "" });
                    }

                });
            }
        };

        var getFiles = function (callback) {
            var params = fileManagerDefaults.type == "Listing" ? { idlisting: fileManagerDefaults.IdListing} : { idlead: fileManagerDefaults.IdLead };

            api.getUploadedFiles(params, function (data) {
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
            console.log("in window event listener");

            var message = event.data;
            var type = message.type;
            if (type != "file") return;
            if (message.status) {
                Growl.success({ title: message.title, text: message.text });
                if (message.refresh)
                    getFiles();
            }
            else {
                console.log(message.error);
                Growl.error({ title: message.title, text: message.text });
            }

        });


        function processData(ele) {
            //var index = api.getViewCache("sumDoc");
            var types = [{ type: "doc", icon: "file" }, { type: "pdf", icon: "columns" }, { type: "jpg", icon: "picture"}];

            //api.setViewCache("sumDoc", ++index);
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