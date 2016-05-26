/**
 * The media dialog definition by Yan Zhang.
 *
 * Created out of the CKEditor Plugin SDK:
 * http://docs.ckeditor.com/#!/guide/plugin_sdk_sample_1
 */

// The dialog definition.
CKEDITOR.dialog.add('mediaDialog', function (editor) {
    return {
        title: 'Add Media',
        minWidth: 1000,
        minHeight: 750,

        contents: [
		    {
		        id: 'tab-upload',
		        label: 'Upload Files',

		        elements: [
				    {
				        type: 'html',
				        id: 'upload',
				        html: '<div><div class="media-uploadui"></div><div class="media-selection empty"><div class="selection-info"><span class="count">0 selected</span><a class="clear-selection">Clear</a></div><div class="selection-view"><ul class="selections clearfix"></ul></div></div></div>',
				        setup: function () {
				            var element = this;

				            require(["api"], function (api) {
				                api.getUtilityServiceContext({}, function (result) {

				                    var uploadHtml = '<div class="media-upload"><div class="upload-ui"><h3>Drop files anywhere to upload</h3><div><iframe name="upload_target" src="about:blank" style="display:none; height:0px; width:0px; "></iframe><form class="upload-form" method="post" action="' + result.ServiceUrl + '/uploadpublic" target="upload_target" enctype="multipart/form-data" ><div class="upload-bar"><input type="file" name="uploadedFile" accept="image/jpeg, image/jpg, image/gif, image/png"/><a class="btn btn-default btn-upload" href="#">Select Files</a></div><input type="hidden" name="IdFileType" value="' + FileTypeEnum.MEDIA + '"/><input type="hidden" name="Token" value="' + result.Token + '" /><span class="error"></span></form></div><p>Maximum upload file size: 5MB.</p></div></div>';
				                    $('#' + element.domId).find(".media-uploadui").html(uploadHtml);

				                });
				            });
				        }
				    }
			    ]
		    },

			{
			    id: 'tab-lib',
			    label: 'Media Library',
			    elements: [
				    {
				        type: 'html',
				        id: 'library',
				        html: '<div><div class="media-library clearfix"><div class="media-lib"><i class="icon-spinner icon-spin"></i></div><div class="media-detail"><div><h3>Media Details</h3><div class="attachment-info clearfix"></div><form class="attachment-setting clearfix"><label><span>Title</span><input type="text" name="title"></label><label><span>Alt Text</span><input type="text" name="alt"></label><label><span>Width</span><input type="text" name="width"></label><label><span>Height</span><input type="text" name="height"></label><label><input type="hidden" name="idfile"><button type="button" class="btn btn-red btn-delete-file">Delete</button></label></form></div></div></div><div class="media-selection empty clearfix"><div class="selection-info"><span class="count">0 selected</span><a class="clear-selection">Clear</a></div><div class="selection-view"><ul class="selections clearfix"></ul></div></div></div>',
				        setup: function () {
				            var element = this;

				            require(["api"], function (api) {
				                api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: "" }, function (response) {
				                    if (response.Status) {
				                        var result = response.Data.files;
				                        console.log(result);
				                        var tags = response.Data.tags;
				                        if ($(".add-media-container").length == 0) {

				                            var mediaTypeDropDowns = "<div class='add-media-container'>";
				                            var mediaTypeTagsDropDown = "";

				                            if (tags.length) {
				                                mediaTypeTagsDropDown = "Media Type: <select class='tags' data-domid='" + element.domId + "'>";
				                                mediaTypeTagsDropDown += "<option value=''>Default</option>";
				                                for (var i = 0; i < tags.length; i++) {
				                                    mediaTypeTagsDropDown += "<option value='" + tags[i] + "'>" + tags[i].replace("_", " ").toProperCase() + "</option>";
				                                }
				                                mediaTypeTagsDropDown += "</select>";
				                            }

				                            var switchViewDropDown = "View: <select class='view' data-domid='" + element.domId + "'><option value='thumbview'>Thumbnails</option><option value='listview'>File List</option></select> <input class='search' type='text' data-domid='" + element.domId + "'/></div>";
				                            mediaTypeDropDowns += switchViewDropDown + mediaTypeTagsDropDown + "</div>";
				                            $('#' + element.domId).find(".media-library").before(mediaTypeDropDowns);

				                        }
				                        var imgArr = '<div class="thumbview jsview"><ul class="attachments clearfix">';
				                        var listView = '<div class="listview jsview" ><table cellpadding="0" cellspacing="0" border="0" style="margin:15px;width:100%"><tbody>';


				                        result.forEach(function (ele, ind) {
				                            imgArr += '<li class="attachment"><div class="attachment-preview"><div class="thumbnail"><div class="centered"><img src="' + ele.Url + '" data-date="' + ele.DateCreated + '" data-name="' + ele.FileName + '" data-id="' + ele.IdFile + '"></div></div><a class="check" title="Deselect"><i class="icon-ok"></i></a></div></li>';
				                            listView += '<tr data-name="' + ele.FileName + '"><td><div><img style="height:40px; width: 40px" src="' + ele.Url + '" data-date="' + ele.DateCreated + '" data-name="' + ele.FileName + '" data-id="' + ele.IdFile + '"></div></td><td>' + ele.FileName + '</td><td>' + ele.DateCreated + '</td></tr>';
				                        });
				                        imgArr += '</ul></div>';
				                        listView += '</tbody></table></div>';

				                        $('#' + element.domId).find(".media-lib").html(imgArr + listView);

				                        $('#' + element.domId).find(".listview").hide();


				                        if (element.getDialog().uploaded == true) {
				                            $(element.getElement().$).find(".attachments .attachment:last").trigger("click");
				                            element.getDialog().uploaded = false;
				                        }
				                    }

				                });
				            });
				        }
				    }
			    ]
			}
		],

        onLoad: function () {

            var dialog = this;
            var dom = dialog.getElement().$;
            var $dom = $(dom);

            dialog.uploaded = false;
            dialog.setupContent();
            $dom.on("change", ".tags", function (e) {
                var tag = $dom.find(".tags").val();
                var domId = $dom.find(".tags").data("domid");
                var element = $('#' + domId);
                console.log(tag);
                require(["api"], function (api) {
                    api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: tag }, function (response) {
                        if (response.Status) {
                            var result = response.Data.files;
                            var imgArr = '<div><ul class="attachments clearfix">';

                            result.forEach(function (ele, ind) {
                                console.log(ele);
                                imgArr += '<li class="attachment"><div class="attachment-preview"><div class="thumbnail"><div class="centered"><img src="' + ele.Url + '" data-date="' + ele.DateCreated + '" data-name="' + ele.FileName + '" data-id="' + ele.IdFile + '"></div></div><a class="check" title="Deselect"><i class="icon-ok"></i></a></div></li>';
                            });
                            imgArr += '</ul></div>';

                            element.find(".media-lib").html(imgArr);

                        }

                    });
                });
                e.preventDefault();
            });
            $dom.on("keyup", ".search", function (e) {
                var searchfilename = $dom.find(".search").val();
                var domId = $dom.find(".search").data("domid");
                var element = $('#' + domId);
                if (element.find(".jsview:visible").hasClass("listview")) {

                    var rows = element.find(".listview tr");
                    console.log($(rows[0]).data("name"));
                    if (searchfilename == "") { rows.show(); return; }
                    $.each(rows, function (ind,ele) {
                        if ($(ele).data("name").indexOf(searchfilename) > -1) {
                            $(ele).show();
                        } else {
                            $(ele).hide();
                        }

                    })

                }
                e.preventDefault();
            });
            $dom.on("change", ".view", function (e) {
                var view = $dom.find(".view").val();
                var domId = $dom.find(".view").data("domid");
                var element = $('#' + domId);
                element.find(".jsview").hide()
                element.find("." + view).show();
                e.preventDefault();
            });
            $dom.on("click", ".btn-delete-file", function (e) {
                console.log($dom.find("input[name=idfile]").val());
                require(["api"], function (api) {
                    var id = $dom.find("input[name=idfile]").val();
                    api.deleteFile({ "IdFile": id }, function (result) {
                        if (result.Status) {
                            dialog.setupContent();
                            $dom.find(".selection-info").find(".count").html("0 selected");
                            $dom.find(".selections").empty();
                            $dom.find(".media-selection").addClass("empty");
                            $dom.find(".attachment-info").empty();
                            $dom.find(".media-detail > div").hide();
                            //$(dom).find(".attachments .attachment:last").trigger("click");
                        }
                    });
                });
                e.preventDefault();
            });
            $dom.on("click", ".btn-upload", function (e) {
                $dom.find("input[type=file]").trigger("click");
                e.preventDefault(); // prevent navigation to "#"
            });

            $dom.on("change.mediaUpload", "input[type='file']", function (e) {

                var types = ['image/jpeg', 'image/jpg', 'image/gif', 'image/png'];
                //TODO: more types? 
                $.each(e.target.files, function (key, value) {
                    if ($.inArray(value.type, types) == -1) {
                        $dom.find(".error").html("* Only image/jpeg, image/jpg, image/gif, image/png").show();
                        this.val("");
                    } else {
                        $dom.find(".error").hide();
                        $dom.find(".upload-form").submit();
                    }
                });
            });

            $dom.on("click", ".attachment_", function () {
                $dom.find(".attachment").removeClass("selected");
                $(this).addClass("selected");

                //show div.media-selection
                var count = $dom.find(".selected").length;
                $dom.find(".selection-info").find(".count").html(count + " selected");
                $dom.find(".selections").empty();
                $dom.find(".media-selection").removeClass("empty");
                $(this).clone().find(".check").remove().end().appendTo($dom.find(".selections"));

                //show div.media-detail
                var url = $(this).find("img").attr("src");
                var date = $(this).find("img").data("date");
                var name = $(this).find("img").data("name");
                var idfile = $(this).find("img").data("id");
                var element = '<div class="thumbnail"><img src="' + url + '"></div><div class="details"><div class="filename">' + name + '</div><div class="uploaded">' + date + '</div></div>';
                $dom.find(".attachment-info").html(element);
                $dom.find(".media-detail").find("form").find("input").val("");
                $dom.find(".media-detail").find("form").find("input[name=title]").val(name);
                $dom.find(".media-detail").find("form").find("input[name=idfile]").val(idfile);
                $dom.find(".media-detail > div").show();
            });

            $dom.on("click", ".jsview img", function () {
                $dom.find(".attachment").removeClass("selected");
                $(this).closest(".attachment").addClass("selected");

                //show div.media-selection
                var count = $dom.find(".selected").length;
                $dom.find(".selection-info").find(".count").html(count + " selected");
                $dom.find(".selections").empty();
                $dom.find(".media-selection").removeClass("empty");
                $(this).closest(".attachment").clone().find(".check").remove().end().appendTo($dom.find(".selections"));

                //show div.media-detail
                var url = $(this).attr("src");
                var date = $(this).data("date");
                var name = $(this).data("name");
                var idfile = $(this).data("id");


                var element = '<div class="thumbnail"><img src="' + url + '"></div><div class="details"><div class="filename">' + name + '</div><div class="uploaded">' + date + '</div></div>';
                
                $dom.find(".attachment-info").html(element);
                $dom.find(".media-detail").find("form").find("input").val("");
                $dom.find(".media-detail").find("form").find("input[name=title]").val(name);
                $dom.find(".media-detail").find("form").find("input[name=idfile]").val(idfile);
                $dom.find(".media-detail > div").show();
            });
            $dom.on("click", ".file_", function () {
                $dom.find(".file").removeClass("selected");
                $(this).addClass("selected");

                //show div.media-selection
                var count = $dom.find(".selected").length;
                $dom.find(".selection-info").find(".count").html(count + " selected");
                $dom.find(".selections").empty();
                $dom.find(".media-selection").removeClass("empty");
                $(this).clone().find(".check").remove().end().appendTo($dom.find(".selections"));

                //show div.media-detail
                var url = $(this).data("url");
                var date = $(this).data("date");
                var name = $(this).data("name");
                var idfile = $(this).data("id");

                var element = '<div class="thumbnail"><img src="' + url + '"></div><div class="details"><div class="filename">' + name + '</div><div class="uploaded">' + date + '</div></div>';
                $dom.find(".attachment-info").html(element);
                $dom.find(".media-detail").find("form").find("input").val("");
                $dom.find(".media-detail").find("form").find("input[name=title]").val(name);
                $dom.find(".media-detail").find("form").find("input[name=idfile]").val(idfile);
                $dom.find(".media-detail > div").show();
            });

            $dom.on("mouseover", ".check", function () {
                if ($(this).find("i").hasClass("icon-ok")) $(this).find("i").removeClass("icon-ok").addClass("icon-minus");
            }).on("mouseout", ".check", function () {
                if ($(this).find("i").hasClass("icon-minus")) $(this).find("i").removeClass("icon-minus").addClass("icon-ok");
            }).on("click", ".check", function (e) {
                e.stopPropagation();

                $(this).closest("li").removeClass("selected");
                $(this).find("i").removeClass("icon-minus").addClass("icon-ok");

                $dom.find(".selection-info").find(".count").html("0 selected");
                $dom.find(".selections").empty();
                $dom.find(".media-selection").addClass("empty");

                $dom.find(".attachment-info").empty();
                $dom.find(".media-detail > div").hide();
            });

            $dom.on("click", ".clear-selection", function () {
                $dom.find(".attachments").find(".selected").find(".check").trigger("click");
            });

            /* file drag & drop */
            dom.addEventListener("dragenter", function (e) {
                e.stopPropagation();
                e.preventDefault();
                if ($dom.find(".dropover").length == 0) $dom.find("table.cke_dialog").append('<div class="dropover"><p>Drop files to upload</p></div>');
            }, false);

            dom.addEventListener("dragover", function (e) {
                e.stopPropagation();
                e.preventDefault();
                if ($dom.find(".dropover").length == 0) $dom.find("table.cke_dialog").append('<div class="dropover"><p>Drop files to upload</p></div>');
            }, false);

            document.addEventListener("dragleave", function (e) {
                if (e.target.className == "dropover") {
                    e.stopPropagation();
                    e.preventDefault();
                    $dom.find(".dropover").remove();
                }
            }, false);

            dom.addEventListener("drop", function (e) {
                e.stopPropagation();
                e.preventDefault();
                $dom.find(".dropover").remove();
                $dom.find(".error").hide();

                // Menaully submit the form with file object attached
                var files = e.dataTransfer.files;
                var uri = $dom.find(".upload-form").attr("action");
                var token = $dom.find("input[name=Token]").val();
                var type = $dom.find("input[name=IdFileType]").val();
                var xhr = new XMLHttpRequest();
                var fd = new FormData();

                xhr.open("POST", uri, true);
                xhr.onreadystatechange = function () {
                    if (xhr.readyState == 4 && xhr.status == 200) {
                        $dom.find(".error").html(xhr.responseText);
                    } else {
                        dialog.uploaded = true;
                        dialog.selectPage("tab-lib");
                        dialog.setupContent();
                    }
                };

                fd.append("Token", token);
                fd.append("IdFileType", type);
                fd.append('uploadedFile', files[0]);
                xhr.send(fd);

            }, false);

            require(["uimanager"], function (UIManager) {
                UIManager.bindMessageEvents(FileTypeEnum.MEDIA, function (message) {
                    if (message.status) {
                        dialog.uploaded = true;
                        dialog.selectPage("tab-lib");
                        dialog.setupContent();
                    }
                    else {
                        $dom.find(".upload-bar").append("<span class='error'>" + message.error + "</span>");
                    }
                });
            });

            /*
            window.addEventListener("message", function (event) {
            var message = event.data;
            var type = message.type;
            if (type < 10) return;

            if (message.status) {
            dialog.uploaded = true;
            dialog.selectPage("tab-lib");
            dialog.setupContent();
            }
            else {
            $dom.find(".upload-bar").append("<span class='error'>" + message.error + "</span>");
            }

            });*/

        },

        onShow: function () {
            this.selectPage("tab-lib");
        },

        onOk: function () {
            var dom = this.getElement().$;
            var $dom = $(dom);
            var image = editor.document.createElement('img');
            var url = $dom.find(".attachment.selected").find("img").attr("src");
            var form = $dom.find(".attachment-setting").serializeArray();

            form.forEach(function (ele, ind) {
                if (ele.value !== "") image.setAttribute(ele.name, ele.value);
            });

            image.setAttribute("src", url);

            editor.insertElement(image);
        }
    };
});