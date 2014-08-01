define(["uimanager", "api"], function (UIManager, api) {
    return function (defaults) {
        var mediaManagerContext = null;
        //TODO: BRIAN - not sure if we need instances of this module if not - better maybe a static class
        //maybe they want later videos as well so, then type can be used ... 
        var mediaManagerDefaults = $.extend({}, {
        }, defaults);

        this.showMediaUpload = function () {
            //TODO: show Media upload modal to test the code ... 
            var modal;
            var modaldefaults = { uploadedFile: "" };
            var uploadCallback = function (formData, modalComplete) {
                modal.find("form")[0].submit();
                modalComplete({ Status: true }, false);
            };

            if (mediaManagerContext && modal) {
                modal = UIManager.getModal('modal-upload-media',
                                                $.extend({}, modaldefaults, mediaManagerContext),
                                                uploadCallback);
                modal.modal("show");
            } else {
                api.getFileManagerContext({}, function (result) {
                    mediaManagerContext = $.extend({}, mediaManagerDefaults, result);

                    modal = UIManager.loadModal('modal-upload-media',
                                                { "ServiceUrl": mediaManagerContext.ServiceUrl },
                                                $.extend({}, modaldefaults, mediaManagerContext),
                                                uploadCallback);

                    modal.off(".mediaUpload");
                    modal.on("change.mediaUpload", "input[type='file']", function (e) {
                        var types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png'];
                        //TODO: more types? 
                        $.each(e.target.files, function (key, value) {
                            if ($.inArray(value.type, types) == -1) {
                                modal.find(".error").html("* Only image/jpeg, image/jpg, image/gif, image/png").show();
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

        var getMedia = function (callback) {
            api.getMedia({}, function (data) {
                console.log(data);

                //UI ... 
            });
        };

        this.getMedia = getMedia;
        //TODO: BRIAN - this is something we need to discuss as we have it two files - i think we need to move it to uimanager 
        //or even global and pass callback to that function....
        window.addEventListener("message", function (event) {
            console.log("in window event listener");

            var message = event.data;
            var type = message.type;
            if (type != "media") return;

            if (message.status) {
                Growl.success({ title: message.title, text: message.text });
                if (message.refresh)
                    getMedia();
            }
            else {
                console.log(message.error);
                Growl.error({ title: message.title, text: message.text });
            }

        });


    };
});