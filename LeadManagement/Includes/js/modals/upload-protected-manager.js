define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var fileManagerContext = null;
        var fileManagerDefaults = $.extend({}, {
            IdSource: null,
            displayFilesEle: null,
            IdFileType: null,
            IdDocumentType: null,
            colNum: 4,
            //showSize: true,
            documentTypes: null,
            enableDelete: false,
            enableUpdate: false
        }, defaults);
        //console.log(fileManagerDefaults);
        this.showFileUpload = function () {
            //TODO:@BRIAN do we enforce the password?

            var modal;

            var modaldefaults = { isPrivate: "N", password: "", uploadedFile: "", IdDocumentType: "" };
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
                                                { "ServiceUrl": fileManagerContext.ServiceUrl,
                                                    IdFileType: fileManagerDefaults.IdFileType,
                                                    IdSource: fileManagerDefaults.IdSource,
                                                    IdDocumentType: fileManagerDefaults.IdDocumentType,
                                                    showDocumentType: fileManagerDefaults.documentTypes ? true : false,
                                                    documentTypes: fileManagerDefaults.documentTypes
                                                },
                                                $.extend({}, modaldefaults, fileManagerContext),
                                                uploadCallback);

                    modal.off(".protectedUpload");
                    modal.on("change.protectedUpload", "input[type='file']", function (e) {
                        var types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png', 'image/bmp', 'application/pdf', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'];

                        var isMac = (navigator.platform.toLowerCase().indexOf('mac') != -1);

                        $.each(e.target.files, function (key, value) {

                            var isInvalidType = ($.inArray(value.type, types) == -1);
                            //add additional checks for Mac
                            if (isMac && isInvalidType) { //&& value.type == "binary/octet-stream" ?? 
                                var extension = (/[.]/.exec(value.name)) ? /[^.]+$/.exec(value.name) : undefined;
                                if (extension) {
                                    isInvalidType = ($.inArray(extension[0], ['txt', 'jpeg', 'jpg', 'gif', 'png', 'bmp', 'pdf', 'doc', 'docx', 'xlsx', 'xls', 'csv']) == -1);
                                }
                            }

                            if (isInvalidType) {
                                modal.find(".error").html("* Only image/jpeg, image/jpg, image/gif, image/bmp, application/pdf, application/msword files are allowed").show();
                                $("input[type = 'file']").val("");
                                $.uniform.update();
                            } else {
                                modal.find(".error").hide();
                            }
                        });


                    });
                    modal.find(".uniform").uniform();
                    modal.modal("show");

                });
            }


        };

        this.deleteFile = function (id, container) {
            api.deleteProtectedFile({ idfile: id }, function (response) {
                UIManager.promptResult(response, "Delete File");
                if (response.Status) {
                    container.hide();
                }
            });
        };
        this.updateFile = function (idFile, idDocumentType, ele) {
            console.log(idDocumentType);
            var updateCallback = function (formData, modalComplete) {
                api.updateProtectedFile($.extend({}, { idfile: idFile }, formData), function (response) {
                    modalComplete(response);
                    if (response.Status) {
                        var displayType = fileManagerDefaults.documentTypes.filter(function (ele) {
                            return ele.Value == formData["IdDocumentType"];
                        });
                        if (displayType.length == 0) {
                            //the document type was reset
                            displayType = "";
                        } else {
                            displayType = displayType[0]["Key"];
                        }
                        ele.find(".update").data("type", formData["IdDocumentType"]);
                        ele.find(".documenttype").html(displayType);
                    }
                });
            };
            var modal = UIManager.loadModal('modal-update-protected',
                                                { documentTypes: fileManagerDefaults.documentTypes },
                                                { IdDocumentType: idDocumentType },
                                                updateCallback, true);

            modal.find(".uniform").uniform();
            modal.modal("show");


        };

        this.getFile = function (id, isPasswordProtected) {
            var serviceUrl;
            var qs = {};
            qs["idFile"] = id;
            qs["idFileType"] = fileManagerDefaults.IdFileType;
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
                    var datafiles = response.Data.files;
                    //api.setViewCache("totalUploads", data.length);
                    //var totalUploads = data.length;


                    datafiles.forEach(function (ele) {
                        ele = processData(ele);
                    });
                    //console.log(datafiles.length);
                    var dochtml = UIManager.getTemplate({ path: "misc/", template: "docs", data: { "AdditionalDocs": datafiles, "n": fileManagerDefaults.colNum, "enableDelete": fileManagerDefaults.enableDelete, "enableUpdate": fileManagerDefaults.enableUpdate} });
                    fileManagerDefaults.displayFilesEle.html(dochtml);

                    fileManagerDefaults.displayFilesEle.find(".tip").tooltip();



                    if (callback) {
                        callback(data.length);
                    }
                }

            });
        };

        this.getFiles = getFiles;
        var deleteFile = this.deleteFile;

        UIManager.bindMessageEvents(fileManagerDefaults.IdFileType, function (message) {
            if (message.status) {
                Growl.success({ title: message.title, text: message.text });
                if (message.refresh) {
                    $("body").trigger("refresh.protectedUpload");
                }
            } else {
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

            var titleLength = 8;
            if (ele.IdDocumentType > 0)
                titleLength = 13;

            if (name.length > titleLength) ele.FileName = name.slice(0, titleLength - 1) + "..." + type;


            if (size >= 1024 * 1024) ele.FileSize = (size / 1024 / 1024).toFixed(2) + "MB";
            else if (size >= 1024) ele.FileSize = (size / 1024).toFixed(2) + "KB";
            else ele.FileSize = size + "Bytes";


            //ele.Hide = (index > 3) ? "hide" : "";

            //TODO: BRIAN can we aggree that if document type is passed we will show the document type and not the document size

            if (ele.IdDocumentType > 0) {
                var documentType = fileManagerDefaults.documentTypes.filter(function (kv) {
                    return kv.Value == ele.IdDocumentType;
                });

                if (documentType.length) {
                    ele.DocumentType = documentType[0].Key;
                    ele.FileSize = "";
                }
            }

            ele.n = fileManagerDefaults.colNum;
            return ele;
        }
    };
});