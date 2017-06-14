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
        buttons: [CKEDITOR.dialog.cancelButton],
        contents: [
		    {
		        id: 'tab-upload',
		        label: 'Upload Files',

		        elements: [
				    {
				        type: 'html',
				        id: 'upload',
				        html: '<div><div class="media-uploadui"></div></div>',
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
				        html: '<div><div class="media-library clearfix"><div class="media-lib"><i class="icon-spinner icon-spin"></i></div><div class="media-detail"><div><h3>Media Details</h3><div class="attachment-info clearfix"></div><form class="attachment-setting clearfix"><label><span>Title</span><input type="text" name="title"></label><label><span>Alt Text</span><input type="text" name="alt"></label><label><span>Width</span><input type="text" name="width"></label><label><span>Height</span><input type="text" name="height"></label><label><input type="hidden" name="idfile"><button class="btn btn-green btn-insert-file">Insert</button></label></form></div></div></div></div></div>',
				        setup: function () {
				            var element = this;
				            var tagvalue = $('#' + element.domId).find(".tags").val() || "all";
				            
				            require(["api"], function (api) {
				                api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: tagvalue }, function (response) {
				                    if (response.Status) {
				                        var result = response.Data.files;
				                        var tags = response.Data.tags;


				                        if ($(".add-media-container").length == 0) {

				                            var mediaTypeDropDowns = "<div class='add-media-container'>";
				                            var mediaTypeTagsDropDown = "";

				                            var buildTagsDropDown = function (alltags, cls, addAllOption) {
				                                var temp = "";
				                                if (alltags.length > 0) {
				                                    temp = "<select class='" + cls + "'>";
				                                    if (addAllOption) temp += "<option value='all'>All</option>";
				                                    temp += "<option value=''>Default</option>";
				                                    for (var i = 0; i < alltags.length; i++) {
				                                        temp += "<option value='" + (alltags[i] == "default" ? "" : alltags[i]) + "'>" + alltags[i].replace("_", " ").toProperCase() + "</option>";
				                                    }
				                                    temp += "</select>";
				                                    if (addAllOption) temp = "<label>Media Type:</label> " + temp;
				                                    return temp;
				                                }
				                            };

				                            mediaTypeTagsDropDown = buildTagsDropDown(tags, "tags", true);
				                            element.getDialog().tagsDropDown = buildTagsDropDown(tags, "addtags", false);

				                            var switchViewButtons = "<button class='btn btn-default view thumb' data-domid='" + element.domId + "'> <i class='icon-th' /></button> <button class='btn btn-default view list' data-domid='" + element.domId + "'> <i class='icon-list' /></button> <input class='search' type='text' data-domid='" + element.domId + "'/>"
				                            mediaTypeDropDowns += switchViewButtons + mediaTypeTagsDropDown + "</div>";
				                            $('#' + element.domId).find(".media-library").before(mediaTypeDropDowns);

				                        }
				                        var imgArr = '<div class="thumbview jsview"><ul class="attachments clearfix">';
				                        var listView = '<div class="listview jsview" ><table><tbody>';


				                        result.forEach(function (ele, ind) {
				                            imgArr += '<li class="attachment"><div class="attachment-preview"><div class="thumbnail"><div class="centered"><img src="' + ele.Url + '" data-tag="' + ele.Tag + '" data-date="' + ele.DateCreated + '" data-name="' + ele.FileName + '" data-id="' + ele.IdFile + '"></div></div><a class="check" title="Deselect"><i class="icon-ok"></i></a></div></li>';
				                            listView += '<tr data-name="' + ele.FileName + '"><td class="attachment"><div class="attachment-preview"><div class="thumbnail"><img src="' + ele.Url + '" data-tag="' + ele.Tag + '" data-date="' + ele.DateCreated + '" data-name="' + ele.FileName + '" data-id="' + ele.IdFile + '"></div></div></td><td>' + ele.FileName + '</td><td>' + ele.DateCreated + '</td></tr>';
				                        });
				                        imgArr += '</ul></div>';
				                        listView += '</tbody></table></div>';

				                        $('#' + element.domId).find(".media-lib").html(imgArr + listView);

				                        if (element.getDialog().view == "listview") {
				                            $('#' + element.domId).find(".listview").show();
				                            $('#' + element.domId).find(".thumbview").hide();
				                            $(element.getElement().$).find(".list").trigger("click");
				                        } else {
				                            $('#' + element.domId).find(".listview").hide();
				                            $('#' + element.domId).find(".thumbview").show();
				                            $(element.getElement().$).find(".thumb").trigger("click");
				                        }

				                        if (element.getDialog().uploaded == true && element.getDialog().idFileLastUploaded > 0) {
				                            console.log("here");
				                            var idFile = element.getDialog().idFileLastUploaded;				                            
				                            var lastuploaded = $(element.getElement().$).find("." + element.getDialog().view + " img[data-id='" + idFile + "']").closest(".attachment");
				                            $(lastuploaded).trigger("click");
				                            element.getDialog().uploaded = false;
				                            element.getDialog().IdFileLastUploaded = 0;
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
            dialog.deleted = false;
            dialog.view = "thumbview";
            dialog.idFileLastUploaded = 0;
            dialog.tagsDropDown = "";
            dialog.setupContent();

            $dom.on("change", ".tags", function (e) {
                var tag = $dom.find(".tags").val();

                require(["api"], function (api) {
                    api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: tag }, function (response) {
                        if (response.Status) {
                            var result = response.Data.files;


                            var imgArr = '<div class="thumbview jsview"><ul class="attachments clearfix">';
                            var listView = '<div class="listview jsview" ><table><tbody>';


                            result.forEach(function (ele, ind) {
                                imgArr += '<li class="attachment"><div class="attachment-preview"><div class="thumbnail"><div class="centered"><img src="' + ele.Url + '" data-tag="' + ele.Tag + '" data-date="' + ele.DateCreated + '" data-name="' + ele.FileName + '" data-id="' + ele.IdFile + '"></div></div><a class="check" title="Deselect"><i class="icon-ok"></i></a></div></li>';
                                listView += '<tr data-name="' + ele.FileName + '"><td class="attachment"><div class="attachment-preview"><div class="thumbnail"><img src="' + ele.Url + '" data-tag="' + ele.Tag + '" data-date="' + ele.DateCreated + '" data-name="' + ele.FileName + '" data-id="' + ele.IdFile + '"></div></div></td><td>' + ele.FileName + '</td><td>' + ele.DateCreated + '</td></tr>';
                            });
                            imgArr += '</ul></div>';
                            listView += '</tbody></table></div>';

                            $dom.find(".media-lib").html(imgArr + listView);

                            if (dialog.view == "listview") {
                                $dom.find(".listview").show();
                                $dom.find(".thumbview").hide();
                                $dom.find(".list").trigger("click");
                            } else {
                                $dom.find(".listview").hide();
                                $dom.find(".thumbview").show();
                                $dom.find(".thumb").trigger("click");
                            }


                        }

                    });
                });
                e.preventDefault();
            });

            $dom.on("change", ".addtags", function (e) {
                var tag = $dom.find(".addtags").val();
                require(["api"], function (api) {
                    var id = $dom.find("input[name=idfile]").val();
                    api.updateFile({ "IdFile": id, "Tag": tag }, function (result) {
                        if (result.Status) {
                            $dom.find("img[data-id=" + id + "]").data("tag", tag);
                            console.log($dom.find("img[data-id=" + id + "]").data("tag"));
                            $dom.find(".jstagupdatestatus").show(1000);
                            window.setTimeout(function () {
                                $dom.find(".jstagupdatestatus").hide();
                            }, 2000);
                        }
                    });
                });
                e.preventDefault();
            });
            $dom.on("keyup", ".search", function (e) {
                var searchfilename = $dom.find(".search").val();
                var domId = $dom.find(".search").data("domid");
                var element = $('#' + domId);
                if (dialog.view == "listview") {
                    var items = element.find(".listview tr");
                } else {
                    var items = element.find(".thumbview .attachment");
                }
                if (searchfilename == "") {
                    items.show();
                    $dom.find(".attachment").removeClass("selected");
                    $dom.find(".media-detail > div").hide();
                    return;
                }
                $.each(items, function (ind, ele) {
                    var filename = $(ele).find("img").data("name");
                    if (filename.toLowerCase().indexOf(searchfilename.toLowerCase()) > -1) {
                        $(ele).show();
                    } else {
                        $(ele).hide();
                    }
                });
                e.preventDefault();
            });

            $dom.on("click", ".view", function (e) {
                var domId = $(this).data("domid");
                var element = $('#' + domId);
                var selected = $dom.find(".attachment.selected");

                element.find(".jsview").hide();
                element.find(".view").removeClass("selected");
                $(this).addClass("selected");

                if ($(this).hasClass("thumb")) {
                    dialog.view = "thumbview";
                    element.find(".thumbview").show();
                }
                else {
                    element.find(".listview").show();
                    dialog.view = "listview";
                }
                $dom.find(".search").trigger("keyup");

                if (selected.length > 0) {
                    var id = selected.find("img").data("id");
                    var lastselected = $dom.find("." + dialog.view + " img[data-id='" + id + "']").closest(".attachment");

                    if (lastselected.length > 0) {
                        lastselected.trigger("click");
                    }
                }

                e.preventDefault();
            });

            $dom.on("click", ".btn-delete-file", function (e) {

                require(["api"], function (api) {
                    var id = $dom.find("input[name=idfile]").val();
                    api.deleteFile({ "IdFile": id }, function (result) {
                        if (result.Status) {
                            dialog.deleted = true;
                            $dom.find(".media-detail > div").hide();
                            dialog.setupContent();

                        }
                    });
                });
                e.preventDefault();
            });
            $dom.on("click", ".btn-insert-file", function (e) {

                var image = editor.document.createElement('img');
                var url = $dom.find(".attachment.selected").find("img").attr("src");
                var form = $dom.find(".attachment-setting").serializeArray();

                form.forEach(function (ele, ind) {
                    if (ele.value !== "") image.setAttribute(ele.name, ele.value);
                });

                image.setAttribute("src", url);
                editor.insertElement(image);
                dialog.hide();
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

            $dom.on("click", ".jsview .attachment", function () {

                $dom.find(".attachment").removeClass("selected");

                $(this).closest(".attachment").addClass("selected");
                $(this).closest(".attachment").clone().find(".check").remove().end().appendTo($dom.find(".selections"));

                //show div.media-detail
                var url = $(this).find("img").attr("src");
                var date = $(this).find("img").data("date");
                var name = $(this).find("img").data("name");
                var idfile = $(this).find("img").data("id");
                var tag = $(this).find("img").data("tag");

                var element = '<div class="thumbnail"><img src="' + url + '"></div><div class="details"><div class="filename">' + name + '</div><div class="uploaded">' + date + '</div><div>' + dialog.tagsDropDown + '<i class="icon-ok jstagupdatestatus"></i></div><button type="button" class="btn btn-red btn-delete-file">Delete</button></div>';

                $dom.find(".attachment-info").html(element);
                //$dom.find('.addtags option[value='+ tag +']').attr('selected', 'selected');
                $dom.find(".addtags").val(tag);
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

                $(this).closest(".attachment").removeClass("selected");
                $(this).find("i").removeClass("icon-minus").addClass("icon-ok");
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
                        $dom.find(".search").val("");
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
                        console.log(message.IdFile);
                        dialog.uploaded = true;
                        dialog.idFileLastUploaded = message.IdFile;
                        dialog.selectPage("tab-lib");
                        $dom.find(".search").val("");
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
            //TODO: THE OK BUTTON IS NOT LOADED - if insert will not work simply remove buttons definition on line 17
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