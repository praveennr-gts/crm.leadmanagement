define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var fileManagerContext = null;
        //TODO: BRIAN - not sure if we need instances of this module if not - better maybe a static class
        //maybe they want later videos as well so, then type can be used ... 
        var fileManagerDefaults = $.extend({}, {
            IdFileType: null,
            fileTypes:null,
        }, defaults);

        this.showFileUpload = function () {
            //TODO: show Media upload modal to test the code ... 
            var modal;
            var title = (fileManagerDefaults.IdFileType == FileTypeEnum.DOCUMENT) ? "Upload Document" : "Upload Media";
            var modaldefaults = { uploadedFile: "", IdFileType: fileManagerDefaults.IdFileType, title: title };

            var uploadCallback = function (formData, modalComplete) {
                modal.find("form")[0].submit();
                modalComplete({ Status: true }, false);
            };

            if (fileManagerContext && modal) {
                modal = UIManager.getModal('modal-upload',
                                                $.extend({}, modaldefaults, fileManagerContext),
                                                uploadCallback);
                modal.modal("show");
                
            } else {
                api.getUtilityServiceContext({}, function (result) {
                    fileManagerContext = $.extend({}, fileManagerDefaults, result);

                    modal = UIManager.loadModal('modal-upload',
                                                { title: title, "ServiceUrl": fileManagerContext.ServiceUrl },
                                                $.extend({}, modaldefaults, fileManagerContext),
                                                uploadCallback);

                    modal.off(".publicUpload");
                    modal.on("change.publicUpload", "input[type='file']", function (e) {
                        var types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png'];
                        var typesPrompt = "* Only image/jpeg, image/jpg, image/gif, image/png";

                        if (fileManagerDefaults.IdFileType == FileTypeEnum.DOCUMENT) {
                            types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png', 'image/bmp', 'application/pdf', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document', 'application/msword', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 'application/vnd.ms-excel', 'application/postscript', 'application/octet-stream', 'application/xml', 'text/xml', 'application/vnd.ms-outlook', 'application/vnd.openxmlformats-officedocument.presentationml.presentation', 'application/vnd.ms-powerpoint'];
                            typesPrompt = "* Only image/jpeg, image/jpg, image/gif, image/bmp, application/pdf, application/msword, application/excel,'application/postscript', 'application/octet-stream', 'application/xml', 'text/xml', 'application/vnd.ms-outlook', 'application/mspowerpoint' and  'application/vnd.openxmlformats-officedocument.presentationml.presentation' files are allowed";

                        }
                        var isMac = (navigator.platform.toLowerCase().indexOf('mac') != -1);
                        //TODO: more types? 
                        $.each(e.target.files, function (key, value) {
                            var isInvalidType = ($.inArray(value.type, types) == -1);
                            //add additional checks for Mac
                            if (isMac && !isInvalidType) { //&& value.type == "binary/octet-stream" ?? 
                                var extension = (/[.]/.exec(value.name)) ? /[^.]+$/.exec(value.name) : undefined;
                                if (extension) {
                                    isInvalidType = ($.inArray(extension[0], ['txt', 'jpeg', 'jpg', 'gif', 'png', 'bmp', 'pdf', 'doc', 'docx', 'xlsx', 'xls', 'csv', 'eps','psd','xml', 'msg','pptx', 'ppt']) == -1);
                                }
                            }

                            if (isInvalidType) {
                                modal.find(".error").html(typesPrompt).show();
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

        var getFiles = function (callback) {
            api.getPublicFiles({ IdFileType: fileManagerDefaults.IdFileType }, function (data) {

                if (callback)
                    callback(data);
            });
        };

        this.getFiles = getFiles;

        //TODO: BRIAN - this is something we need to discuss as we have it two files - i think we need to move it to uimanager 
        //TODO: or even global and pass callback to that function....

        UIManager.bindMessageEvents(fileManagerDefaults.IdFileType, function (message) {
            if (message.status) {
                Growl.success({ title: message.title, text: message.text });
                if (message.refresh) {
                    $("body").trigger("refresh.publicUpload");
                }
            } else {
                Growl.error({ title: message.title, text: message.text });
            }
        });




    };
});