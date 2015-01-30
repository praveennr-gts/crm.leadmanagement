define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var fileManagerContext = null;
        var fileManagerDefaults = $.extend({}, {
            IdSource: null,
            displayFilesEle: null,
            IdFileType: null,
            colNum: 4
        }, defaults);

        this.showFileUpload = function () {
            //TODO:@BRIAN do we enforce the password?

            var modal;

            var modaldefaults = { isPrivate: "N", password: "", uploadedFile: "" };
            var uploadCallback = function (formData, modalComplete) {
                modal.find("form")[0].submit();
                modalComplete({ Status: true }, false);
            };

            if (fileManagerContext && modal) {
                modal = UIManager.getModal('modal-upload-protected',
                                                $.extend({}, modaldefaults, fileManagerContext),
                                                uploadCallback);
                modal.modal("show");
            } else {
                api.getUtilityServiceContext({ IdFileType: fileManagerDefaults.IdFileType }, function (result) {
                    fileManagerContext = $.extend({}, fileManagerDefaults, result);

                    modal = UIManager.loadModal('modal-upload-protected',
                                                { "ServiceUrl": fileManagerContext.ServiceUrl, IdFileType: fileManagerDefaults.IdFileType, IdSource: fileManagerDefaults.IdSource },
                                                $.extend({}, modaldefaults, fileManagerContext),
                                                uploadCallback);

                    modal.off(".protectedUpload");
                    modal.on("change.protectedUpload", "input[type='file']", function (e) {
                        var types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png', 'image/bmp', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'];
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
            qs["idFile"] = id;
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
                api.getUtilityServiceContext({ type: fileManagerDefaults.type }, function (result) {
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

            var params = { IdSource: fileManagerDefaults.IdSource, IdFileType: fileManagerDefaults.IdFileType };

            api.getProtectedFiles(params, function (response) {
                if (response.Status) {
                    var data = response.Data.files;
                    //api.setViewCache("totalUploads", data.length);
                    console.log("in get files");
                    //TotalUploads = data.length;
                    data.forEach(function (ele) {
                        ele = processData(ele);
                    });

                    var dochtml = UIManager.getTemplate({ path: "misc/", template: "docs", data: { "AdditionalDocs": data, "n": fileManagerDefaults.colNum} });
                    fileManagerDefaults.displayFilesEle.html(dochtml);
                    if (callback) {
                        callback(data.length);
                    }
                }

            });
        };

        this.getFiles = getFiles;

        window.addEventListener("message", function (event) {
            console.log("in window event listener");
            var message = event.data;
            var type = message.type;
            if (type >= 10) return;
            if (message.status) {
                Growl.success({ title: message.title, text: message.text });
                if (message.refresh) {
                    $("body").trigger("refresh.protectedUpload");
                }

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
            ele.FileFullName = ele.FileName;
            for (var i = 0; i < types.length; i++) {
                if (type == types[i].type) ele.Type = types[i].icon;
            }

            if (name.length > 8) ele.FileName = name.slice(0, 7) + "..." + type;
            if (size >= 1024 * 1024) ele.FileSize = (size / 1024 / 1024).toFixed(2) + "MB";
            else if (size >= 1024) ele.FileSize = (size / 1024).toFixed(2) + "KB";
            else ele.FileSize = size + "Bytes";

            //ele.Hide = (index > 3) ? "hide" : "";
            ele.n = fileManagerDefaults.colNum;
            return ele;
        }
    };
});