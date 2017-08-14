define(["uimanager", "api", "config", "mustache", "ckeditor-jquery", "minicolors", "templateStudio", "split"], function (UIManager, api, config, Mustache) {

    var generateTemplate = {
        'action': undefined,
        'access': config.enableTemplateStudio,
        'button': {
            'default': { 
                'type': 'web',
                'align': "center",
                'backgroundColor': "#002C61",
                'color': "#FFFFFF",
                'font': '',
                'href': "javascript:void(0)",
                'padding': "10",
                'target': "_blank",
                'text': "Button",
                'display': "inline-block"
            },
            'initial': ''
        },
        'themes': '',
        'themeType': '',
        'agentSection': {
            'currentSelection': '',
            'withTokens': '',
            'withoutTokens': ''
        },
        //charts should be moved inside template-studio.js and be used for leads details page as well
        'charts' : [{ id: 1, imgsource: "../Includes/images/charts/c1.png", title: "Market Snapshot" },
                    { id: 2, imgsource: "../Includes/images/charts/c2.png", title: "Sale Price – Single Bar" },
                    //{ id: 3, imgsource: "../Includes/images/charts/c3.png", title: "List Price vs. Sale Price" },
                    { id: 4, imgsource: "../Includes/images/charts/c4.png", title: "Number of Homes Sold" },
                    //{ id: 5, imgsource: "../Includes/images/charts/c5.png", title: "Number Listed Vs. Sold"},
                    { id: 6, imgsource: "../Includes/images/charts/c6.png", title: "Percent in Contract" },
                    { id: 7, imgsource: "../Includes/images/charts/c7.png", title: "Homes Sold by Area" },
                    { id: 8, imgsource: "../Includes/images/charts/c8.png", title: "Homes Sold by Price"}],

    };
    $.extend(generateTemplate, templateStudio.config);

    generateTemplate.render = function (IdWebsite, action, params, html) {
        var me = this, modal,

        setVariables = function () {
            api.setViewCache("generateTemplate", modal);
            api.setViewCache("tag", "template_studio");
            api.setViewCache("tagSlide", "template_studio_slide");
            api.setViewCache("edit", (action == "edit"));
        };

        api.setViewCache("imgfile","");

        me.IdWebsite = IdWebsite;
        me.action = action;

        //load agents data
        var callback = function (result) {
            var agents = $.extend(true, [], result);
            var data = [];

            for (var i = 0; i < agents.length; i++) {
                data.push({ id: agents[i].IdAgent, text: agents[i].AgentNameFirst + ' ' + agents[i].AgentNameLast });
            };
            api.setViewCache("agents", agents);
            me.agentData = api.getViewCache("agents")[0];
            me.placeholderText = api.getViewCache("agents")[0].AgentNameFirst + ' ' + api.getViewCache("agents")[0].AgentNameLast;
            api.setViewCache("agents-data", data);
            //remove any remaining sections from other templates
            $(".js-template-section").remove();

            switch (action){
                case "edit":
                    me.settings.name = params.Name;
                    modal = UIManager.loadModal('modal-template', params);
                    if (!modal.loaded) {
                        var setIframeContent = function(){
                            var iframe = modal.find('.js-edit-zone').contents();
                            iframe.find('.js-no-content').remove();
                            api.setViewCache("iframe", iframe.find('.js-main').html());
                        };
                        modal.on('shown.bs.modal', function () {
                            templateStudio.initializeDraggableSplit(2);
                        });
                        modal.on("hidden.bs.modal", function () {
                            setIframeContent();
                            templateStudio.destroyDraggableSplit(1);
                            templateStudio.destroyDraggableSplit(2);
                        });
                        modal.find('.js-update-template').bind('click', function () {
                            setIframeContent();
                            //replace previous html
                            $('.js-iframe').contents().find('html').html(api.getViewCache("iframe"));
                            //update template
                            $(".btn-update").trigger('click');
                        })
                    };
                    setVariables();
                    me.customizeTemplate(true, html);
                    me.bindSectionEvents();
                break;
                case "create":
                    modal = UIManager.getModal('modal-template', {
                        "title": "Add Template",
                        "Name": "",
                        "IdEmailTemplateGroup": 0,
                        "DefaultCC": "",
                        "DefaultBCC": "",
                        "Subject": "",
                        "IsShared": api.getUserType() == "Broker" ? "Y" : "N"
                    },function (formData, modalComplete) {
                        var params = $.extend({ "Body": "", IsShared: $('.isShared').prop('checked') ? "Y" : "N", "IdEmailTemplateType": 20, 'useTemplateStudio': 'N' }, formData);
                        params.Subject = nameInput.val();
                        if (modal.find('.js-write').prop('checked')) {
                            api.addTemplate(params, function (result) {
                                modalComplete(result);
                                if (result.Status) {
                                    setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate, referer: "templatemanager/general" }); }, 500);
                                }
                            });
                        } else {
                            var iframe = modal.find(".js-edit-zone").contents();
                            iframe.find('.js-no-content').remove();
                            $.extend(params, { 
                                "Body": iframe.find('.js-main').html(), 
                                'useTemplateStudio': 'Y' 
                            }); //this is for template studio templates
                            api.addTemplate(params, function (result) {
                                modalComplete(result);
                                if (result.Status) {
                                    setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate, referer: "templatemanager/general" }); }, 500);
                                }
                            });
                        }
                    });

                    setVariables();
                    if (!modal.loaded) {
                        modal.find('.icheck').prop('checked', (api.getUserType() == "Broker"));
                        if (me.access)
                            modal.find(".js-generate").prop('checked', true);
                        else {
                            modal.find(".js-write").prop('checked', true);
                        }
                        modal.find('.icheck').iCheck('update');

                        var write = modal.find(".js-write"),    //selects write your own template
                            generate = modal.find(".js-generate"), //selects generate template with Template Studio
                            create = modal.find(".js-create"),   //based on the selected action from above takes you to details page(w) or to Template Studio(g)
                            nameInput = modal.find('input[name="Name"]');

                        write.on('ifChecked', function () {
                            create.addClass("btn-submit");
                        });
                        generate.on('ifChecked', function () {
                            create.removeClass("btn-submit");
                        });
                        create.on('click', function () {
                            if (nameInput.val() == '') {
                                nameInput.validationEngine("showPrompt", "Name is required!", "load")
                            } else if (generate.prop("checked")) {
                                api.getThemes({ Section: "general" }, function (response) {
                                    //console.log(response.Data.themes);
                                    me.themes = response.Data.themes;
                                    $(".js-themes-placeholder").replaceWith(Mustache.render($('.js-theme-thumbnail').html(), { "themes": me.themes }));
                                    me.settings.name = nameInput.val();
                                    me.chooseTheme();
                                });
                            }
                        });
                        //Irina - simply checking the button will not trigger ifChecked.
                        if (me.access) {
                            modal.find(".js-generate").trigger("ifChecked");
                        }
                    }
                break;
                case "company": //created from template manager page "Company" subsection
                    me.settings.name = params.name;
                    me.themeId = params.id;
                    //we have two fonts: one from theme and one from the client - the one from the client has the priority
                    me.font = (me.themeId == "000") ?
                        templateStudio.getThemeFont([getObjectById(me.clientsFont, api.getViewCache("IdWebsite")).font], me.font) : 
                        templateStudio.getThemeFont([getObjectById(api.getViewCache('themes'), me.themeId).font, getObjectById(me.clientsFont, api.getViewCache("IdWebsite")).font], me.font);

                    me.button.default.font = me.font;

                    modal = UIManager.loadModal('modal-template', params, {},
                        function (formData, modalComplete) {
                            var iframe = modal.find(".js-edit-zone").contents();
                            iframe.find('.js-no-content').remove();
                            var params = {
                                "Body": iframe.find('.js-main').html(),
                                "useTemplateStudio": 'Y',
                                "IsShared": "N",
                                "IdEmailTemplateGroup": "0",
                                "IdEmailTemplateType": 20,
                                "Subject": me.settings.name,
                                "Name": me.settings.name
                            };
                            api.addTemplate(params, function (result) {
                                modalComplete(result);
                                if (result.Status) {
                                    setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate, referer: "templatemanager/general" }); }, 500);
                                }
                            });
                        }
                    );
                    modal.find(".js-back").hide();
                    setVariables();
                    //jump to step 3
                    me.customizeTemplate(false);
                    me.bindSectionEvents();
                    modal.one('shown.bs.modal', function () {
                        templateStudio.initializeDraggableSplit(2);
                    });
                    modal.one('hide.bs.modal', function () {
                        templateStudio.destroyDraggableSplit(1);
                        templateStudio.destroyDraggableSplit(2);
                    });
                break;
            };

            //limit access to template studio
            if (me.access) modal.find(".js-not-show").removeClass("hide");
            
            modal.modal("show");

            //lets hide the sections from Content right panel that are custom to the different website
            me.privateContentSections();
        };
        api.getAgentContactInfo({}, function (response) {
            if (response.Status) {
                api.setViewCache('agentData', response.Data.agentContactInfo);
            }
        });
        api.getAgentsAllFields(callback);
    };
    generateTemplate.privateContentSections = function () {
        var me = this,
        modal = api.getViewCache("generateTemplate");
        el = modal.find(".js-content-widget > li");

        $.each(el, function (ind, o) {
            var privateId = $(this).attr("private"),
                privateIdsArray = [];

            (privateId != undefined && privateId.indexOf(",") > -1) ? privateIdsArray = privateId.split(",") : privateIdsArray.push(privateId);
            
            for (var i = 0; i < privateIdsArray.length; i++) {
                if (privateIdsArray[i] != undefined && !(privateIdsArray.indexOf(me.IdWebsite.toString())>-1)) 
                {
                   $(o).hide();
                }
            }
        });
    };

    // 2nd Step
    generateTemplate.chooseTheme = function () {
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = modal.find(".js-edit-zone").contents();

        //we add/change the main attribute 'step' - multiple css hide/show actions are connected to this selector
        modal.find(".js-modal-content").attr("step", 2);

        //show content of the second step - animation
        modal.find(".js-modal-title").text("Select theme");
        setTimeout(function () {
            modal.find(".js-step-one").hide();
            modal.find(".js-step-two").addClass("visible");
        }, 500);

        templateStudio.initializeDraggableSplit(1);

        //select theme
        modal.find(".js-select-theme").off('click').on('click', function () {
            //TODO:rdumitrescu refactor?
            var mainParent = $(this).closest(".js-theme");

            modal.find(".js-select-theme[disabled]").removeAttr('disabled').text("Select");
            $(this).prop('disabled', true).text("Selected");
            modal.find(".js-theme").removeAttr("active");

            mainParent.attr("active", true);
            //store theme id for future use in customizeTemplate
            me.themeId = mainParent.data("id");
            me.themeType = $(this).attr("template-type");

            //we have two fonts: one from theme and one from the client - the one from the client has the priority
            me.font = (me.themeId == "000") ?
                templateStudio.getThemeFont([getObjectById(me.clientsFont, api.getViewCache("IdWebsite")).font], me.font) :
                templateStudio.getThemeFont([getObjectById(me.themes, me.themeId).font, getObjectById(me.clientsFont, api.getViewCache("IdWebsite")).font], me.font);

            me.button.default.font = me.font;

            //set preview image
            var image = $(this).parent().parent().find(".js-theme-image").css("background-image");
            var themePreview = modal.find(".js-theme-preview");
            if (image == "none") {
                themePreview.empty().css("background-image", "none").html('<span>No preview available</span>');
            } else {
                themePreview.empty().css("background-image", image);
            };

            modal.find(".js-toolbar").attr('visible', true);
            modal.find(".preview-overflow").addClass("smaller");
        });

        //search themes
        modal.find(".js-search-themes").off('keyup').on('keyup', function () {
            var name = modal.find(".js-search-themes").val().toLowerCase();
            modal.find(".js-theme h5").each(function () {
                var id = $(this).data("id");
                ($(this).text().toLowerCase().indexOf(name) !== -1) ? modal.find(".js-theme[data-id=" + id + "]").show() : modal.find(".js-theme[data-id=" + id + "]").hide();
            });
        });

        //collapse panel when we don't have enough space to display the information
        modal.find(".js-collapse").off('click').on('click', function () {
            ($(this).parent().hasClass("open")) ? $(this).parent().removeClass("open") : $(this).parent().addClass("open");
        });

        //go to 3rd step
        modal.find(".js-next").off('click').on('click', function () {
            me.customizeTemplate(false);
            me.bindSectionEvents();
        });
    };

    generateTemplate.bindSectionEvents = function (dropzone) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            el = modal.find(".js-drag-add"),                  //this element will be dragged from outside the template and dropped inside - new content
            iframe = modal.find(".js-edit-zone").contents(),
            dropZone = (dropzone === undefined) ? iframe.find(".js-drop-item") : iframe.find(dropzone), // this is used as a target/reference for the newly created content
            movedEl;

        //the drag events from jquery UI didn't have the proper behavior so we need to use native drag and drop events
        el.on('dragstart', function (event) {
            me.dragType = $(event.currentTarget).attr("type"); //type is used for the drop event where we need to know what type of content to add
            event.originalEvent.dataTransfer.setData('application/node type', this); //Firefox requires that dataTransfer is set before the drag event is fired
        });

        dropZone.on('dragenter', function (event) {
            event.preventDefault();
        });

        dropZone.on('dragover', function (event) {
            event.preventDefault();
            me.dragEvent(event); 
        });

        dropZone.on('dragleave', function (event) {
            event.preventDefault();
        });

        dropZone.on('drop', function (event) {
            me.dropEvent(event, me.dragType, me.dragEl);
            event.preventDefault();
        });

        el.on('dragend', function (event) {
            api.getViewCache("iframe").find(".js-placeholder").remove();
            event.preventDefault();
            me.sectionPosition == '';
        })

        //iframe section move events
        dropZone.on('dragstart', function (event) {
            if (me.preview === false) {
                me.dragEl = $(event.currentTarget).addClass('js-new-dropped');
                me.dragType = 'reposition';
            }
        });

        dropZone.on('dragend', function (event) {
            if (me.preview === false) {
                api.getViewCache("iframe").find(".js-placeholder").remove();
                event.preventDefault();
            }
        });
    };

    generateTemplate.dragEvent = function (ev) {
        var me = this,
            p = api.getViewCache("iframe").find(".js-placeholder"),
            c = api.getViewCache("iframe").find('.js-drop-zone'), //the drop container is vertical aligned in the middle; we need to take this in consideration 
            e = $(ev.currentTarget).find(".js-editable-section");

        //place the placeholder before as a default
        if (p.length == 0) e.before('<div class="js-placeholder placeholder">Drop content here</div>');

        if (ev.originalEvent.pageY < (ev.currentTarget.clientHeight / 2 + ev.currentTarget.offsetTop + c.offset().top)) {
            e.before(p); //position = true (above)
            me.sectionPosition = false;
        } else {
            e.after(p); //position = false (under)
            me.sectionPosition = true;
        }
    };

    generateTemplate.dropEvent = function (ev, type, movedEl, empty) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            placeholder = (empty) ? api.getViewCache("iframe").find(".js-no-content") : api.getViewCache("iframe").find(".js-placeholder"),
            targetPlace = (empty) ? placeholder : placeholder.closest(".js-drop-item"),
            html = '', d,
            w = me.listingSettings[0].width,
            h = me.listingSettings[0].height,
            c = me.listingSettings[0].width + 10;

        var template = "#" + type;
        switch (type) {
            case "multiple-listings-new":
                html = Mustache.render($(template).html(), {
                    // we add three images as default
                    'images': [{ container: c, width: w, height: h, number: 1 },
                               { container: c, width: w, height: h, number: 2 },
                               { container: c, width: w, height: h, number: 3 }],
                    'font': me.font
                });
                break; 
            case "multiple-images-new":
                html = Mustache.render($(template).html(), {
                    // we add three images as default
                    'images': [{'src': me.generateImageURL("https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg", 260, 152), 'number': 1},
                               {'src': me.generateImageURL("https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg", 260, 152), 'number': 2}]
                });
                break;
            case "multiple-imagetext-new":
                html = Mustache.render($(template).html(), {
                    // we add three images as default
                    'imagetext': [{imageURL:me.generateImageURL("https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg", w, h), container: c, width: w, height: h, number: 1 },
                               {imageURL:me.generateImageURL("https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg", w, h), container: c, width: w, height: h, number: 2 },
                               {imageURL:me.generateImageURL("https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg", w, h), container: c, width: w, height: h, number: 3 }],
                    'font': me.font
                });
                break;  
            case "reposition":
                html = (movedEl !== undefined) ? movedEl : html;
                break;
            case "image-text-new":
                html = Mustache.render($(template).html(), {
                    'font': me.font,
                    'src': 'https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg'
                }); 
                break;
            case "agent-new":
                var agent = api.getViewCache("agents")[0];
                $.extend(agent, { 
                    'showOfficeInformation': me.showOfficeInformation                           
                });
                me.agentSection.currentSelection = jQuery.extend({}, agent);
                me.agentSection.withTokens = jQuery.extend({}, agent);
                var agentDefaultSection = Mustache.render($("#agent-default-section").html(), agent);
                    $.extend(agent, {'agentDefaultSection': agentDefaultSection});
                html = me.agentDataGeneration(agent, '#agent-new');
                break;
            case "media-new":
                var mediaDefaultSection = Mustache.render($("#media-default-section").html(), {
                    'rss':       {link: ''},
                    'facebook':  {link: ''},
                    'twitter':   {link: ''},
                    'linkedin':  {link: ''},
                    'instagram': {link: ''},
                    'pinterest': {link: ''},
                    'youtube':   {link: ''},
                    'blog':      {link: ''},
                    'googleplus':  {link: ''},
                    'vimeo':  {link: ''}
                });
                html = Mustache.render($(template).html(), {'mediaDefaultSection': mediaDefaultSection});
                break;
            case "video-new":
                html = Mustache.render($(template).html(), { 
                    'link': '', 
                    'font': me.font 
                });
                break;
            case "button-new":
                html = Mustache.render($(template).html(), me.button.default);                
                break;
            case "slide-new":
                html = Mustache.render($(template).html(), { width: 600 });                
                break;
            default:
                html = Mustache.render($(template).html(), {
                    'font': me.font
                });                
        }

        //add new section and hide placeholder
        (me.sectionPosition) ? targetPlace.after(html) : targetPlace.before(html);
        placeholder.remove();

        //each new dropped element should have js-new-dropped class and this class should be removed after each edit process
        //we have two cases: new drop and move 
        d = api.getViewCache("iframe").find(".js-new-dropped");
        //add events for the newly dropped section
        me.bindEditableEvents(d.find(".js-editable-section"));
        if (type !== "reposition") me.blueEditWrapper(d.find(".js-editable-section"));
        d.removeClass('js-new-dropped');
        if (type !== "reposition") d.find(".js-edit-section").attr("add", true).trigger("click");
    };

    generateTemplate.blueEditWrapper = function (el) {
        el.append(Mustache.render($(".js-blue-wrapper").html()));
    };

    generateTemplate.fillEmpty = function () {
        var me = this;
        var placeholder = '<div class="nocontent-placeholder js-no-content">Drop content here</div>'
        var el = api.getViewCache("iframe").find(".js-drop-zone");
        var item = api.getViewCache("iframe").find(".js-drop-item");
        if (item.length == 0) {
            el.append(placeholder);
            var nc = api.getViewCache("iframe").find('.js-no-content')
            nc.on('drop', function (event) {
                me.dropEvent(event, me.dragType, me.dragEl, true);
                event.preventDefault();
            });
            nc.on('dragenter dragover', function (event) {
                event.preventDefault();
            });
        };
    };

    generateTemplate.customizeTemplate = function (edit, currentHtml) {
        //3rd step main actions
        var modal = api.getViewCache("generateTemplate");
        var me = this, html;

        modal.find(".js-modal-content").attr("step", 3);
        modal.find(".js-modal-title").text(me.settings.name);

        //we store iframe for future use 
        api.setViewCache("iframe", modal.find(".js-edit-zone").contents());
        //we store iframe for current use
        var iframe = api.getViewCache("iframe");

        modal.find(".js-template-state").on('click', function () {
            $(this).attr("active", true);
            modal.find(".js-template-state").not(this).removeAttr("active");
            me.previewTemplate($(this).attr("state"));
            //new implementation since draggable split was added
            if (modal.find(".js-step-three .ui-layout-toggler").hasClass("ui-layout-toggler-east-open") && $(this).attr("state") == "preview"){
                modal.find(".ui-layout-toggler").trigger("click");
            };
            if (modal.find(".js-step-three .ui-layout-toggler").hasClass("ui-layout-toggler-east-closed") && $(this).attr("state") == "edit"){
                modal.find(".ui-layout-toggler").trigger("click");
            };
        })

        if (edit) {
            //we don't want to user to be able to select another theme when editing
            modal.find(".js-back").hide();
            //we add the template we are about to edit
            var d = modal.find(".js-edit-zone")[0].contentWindow.document;
            d.open();
            d.write(Mustache.render($(".js-iframe-base").html(), { "html": currentHtml }));
            d.close();
            //me.themeId is used in order to override default sections if files such as: e.g sections-003 are available
            me.themeId = iframe.find('.js-drop-zone').attr("theme");
        };

        me.loadSections(edit);
        me.fillEmpty();

        //bind events
        me.bindEditableEvents(api.getViewCache("iframe").find(".js-editable-section"));

        //back button event
        modal.find(".js-back").off("click").on('click', function () {
            modal.find(".js-modal-content").attr("step", 2);
            //close any editing section
            modal.find(".js-cancel-edit").trigger('click');
            generateTemplate.preview = false;
            //step 2 actions
            me.chooseTheme();
            //remove created template sections
            modal.find(".js-template-section").remove();
        });

        if (me.action != undefined && me.action == "create"){
            templateStudio.initializeDraggableSplit(2);
        };

        var downloadPdfButton = modal.find(".js-download-pdf");
        (me.themeId == 0) ? downloadPdfButton.show() : downloadPdfButton.hide();
        downloadPdfButton.off('click').on('click', function(e){
            me.downloadPdf(e.currentTarget);
        });
    };

    generateTemplate.downloadPdf = function (button) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            content = $(modal.find(".js-edit-zone").contents()[0]).find("html")[0],
            pdfsettings = { //A4 at 300dpi
                'page-count': Math.ceil($(content).find(".js-drop-zone").height()/1400),
                "page-height": "11.69in", //3507px
                "page-width": "8.266in"   //2480px
            };

        api.processPdfBrochure({ "content": encodeURIComponent(content.outerHTML),
            title: modal.find(".js-modal-title").text(),
            pdfsettings: JSON.stringify(pdfsettings)
        }, $(button), $('<span class="loader"/>').append("<i class='icon-spinner icon-spin'></i>"), function (response) {
            if (response.Status) {
                api.getUtilityServiceContext({}, function (data) {
                    $("<iframe/>").attr({
                        src: data.ServiceUrl + "/pdf/" + response.Data,
                        style: "visibility:hidden;display:none"
                    }).appendTo('body');
                });
            } else {
                Growl.error({ title: "Error", text: "Not able to download brochure." });
            }
        });
    };

    generateTemplate.previewTemplate = function (state) {
        var modal = api.getViewCache("generateTemplate");
        var me = this;

        if (state == 'preview') {
            modal.find(".js-step-three").attr("preview", true);
            me.preview = true;
            //close any edit section
            modal.find(".js-cancel-edit").trigger('click');
        } else {
            me.preview = false;
            modal.find(".js-step-three").removeAttr("preview");
        }
    };

    generateTemplate.bindEditableEvents = function (mainEl) {
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = modal.find(".js-edit-zone").contents();

        mainEl.on("mouseenter", function () {
            if (me.editSectionActive === false && me.preview === false) {
                me.blueEditWrapper($(this));
            }
        });

        mainEl.on("mouseleave", function () {
            if (me.editSectionActive === false && me.preview === false) {
                iframe.find(".js-edit-container").remove();
            }
        });

        mainEl.on("click", ".js-edit-section", function () {
            if (!modal.find('.js-section-container').hasClass('visible')) {
                var el = $(this).closest(mainEl);

                var type = el.attr("type");
                //new is true when we just added the section and false when we are editing an existing one
                var add = ($(this).attr('add') == 'true') ? true : false;

                me.editSectionActive = true;
                //open edit section
                me.showEditSection(true);
                //add class active to the element we are currently editing
                el.addClass("active");
                //reset image aspect ratio
                templateStudio.config.imageAspectRatio = '';
                switch (type) {
                    case "image":
                    case "chart":
                        me.editImage(el, add);
                        break;
                    case "multiple-images":
                        me.editMutipleImages(el, add);
                        break;  
                    case "slide":
                        me.editSlide(el, add);
                        break;               
                    case "text":
                        me.editText(el, add);
                        break;
                    case "image-text":
                        me.editImageText(el, add);
                        break;
                    case "multiple-imagetext":
                        me.editmultipleimagetext(el, add);
                        break;
                    case "listing":
                        me.editListing(el, add);
                        break;
                    case "agent":
                        me.editAgent(el, add);
                        break;
                    case "media":
                        me.editMedia(el, add);
                        break;
                    case "video":
                        me.editVideo(el, add);
                        break;
                    case "bgtext":
                        me.editBgText(el, add);
                        break;
                    case "bgimagetext":
                        me.editBgImageText(el, add);
                        break;    
                    case "divider":
                        me.editDivider(el, add);
                        break;
                    case "button":
                        me.editButton(el, add);
                        break;
                    case "custom":
                        me.editCustom(el, add);
                        break;
                }
            }
        });

        mainEl.on("click", ".js-clone-section", function () {
            var el = $(this).closest(".js-drop-item"),
                newSection = el.clone();
            modal.find(".js-save-edit").trigger('click');
            el.after(newSection);
            me.bindEditableEvents(newSection.find(".js-editable-section"));
        });

        mainEl.on("click", ".js-delete-section", function () {
            var el = $(this).closest(".js-drop-item");
            el.remove();
            me.fillEmpty();
        });
    };

    generateTemplate.closeEditZone = function (el) {
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = modal.find(".js-edit-zone").contents();

        el.removeClass("active");
        me.showEditSection(false);
        me.editSectionActive = false;
        iframe.find(".js-edit-container").remove();
    };

    generateTemplate.showEditSection = function (open) {
        var modal = api.getViewCache("generateTemplate");
        (open == true) ? modal.find(".js-section-container").addClass("visible") : modal.find(".js-section-container").removeClass("visible");
    };

    generateTemplate.backToTemplate = function (cancel) {
        var modal = api.getViewCache("generateTemplate");
        modal.find(".js-cancel-edit").data("type", "");
        modal.find(".js-save-edit").show();
        //we need to append image or refresh?
        modal.find(".js-template-wrapper").show();
        modal.find(".js-edit-preview-wrapper").show();
        modal.find(".js-chart-wrapper").empty();       
        modal.find(".js-chart-title").empty();

        if (!cancel)
            $(".js-image-container").find("li").last().find(".js-select-photo").trigger("click");
    };

    generateTemplate.showChartUpload = function (id, title) {
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var createImageThumbnail = $.proxy(this.createImageThumbnail, this);
        var backToTemplate = $.proxy(this.backToTemplate, this);
        var iframe = $("<iframe src='' width='100%' height='900px;' class='js-generate-chart'>");

        modal.find(".js-chart-title").html(title);
        modal.find(".js-chart-wrapper").empty().append(iframe.attr("src", api.getChartServiceUrl(id, api.getIdAppUser(), "Save And Insert Chart")));
        modal.find(".js-cancel-edit").attr("data-type", "chartupload");
        modal.find(".js-save-edit").hide();
        

        if (!api.getViewCache("bind")) {
            UIManager.bindMessageEvents(10, function (message) {
                if (message.status) {
                    Growl.success({ title: message.title, text: message.text });
                                      
                    var eleImg = me.createImageThumbnail(message, true);
                    var imageContainer = $(".js-image-container");
                    imageContainer.find("li").last().after(eleImg);

                    imageContainer.find("li img").last().on("load", function () {
                        imageContainer.find(".js-loader").remove();
                    });
                    //bind events after element has been created
                    me.editImageEvents();
                    window.setTimeout(backToTemplate, 1000);
                   
                } else {
                    Growl.error({ title: message.title, text: message.text });
                }
            });
            api.setViewCache("bind", true);
        }
        
        modal.find(".js-template-wrapper").hide();
        modal.find(".js-edit-preview-wrapper").hide();      
    };
       
    generateTemplate.editImage = function (el, add, avoid, sec) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var img = el.find("img");
        templateStudio.config.currentImage.currentWidth = img.width();
        templateStudio.config.currentImage.currentHeight = img.height();
        templateStudio.config.currentImage.currentPadding = img.closest('td').css("padding");

        //default attributes before editing
        me.imageSection = {
            'width': el.find('img').width(),
            'height': el.find('img').height(),
            'padding': el.find('td').css('padding'),
            'href': el.find('a').attr("href") != "javascript:void(0);" ? el.find('a').attr("href") : '',
            'src': el.find('img').attr("src"),
            'color': el.find("td")[0].style.backgroundColor,
            'advanced': (sec) ? false : true
        };
        var type = el.attr("type");
        var templ = $("#image-edit");
        var tag = api.getViewCache("tag");
        var data = $.extend({}, me.imageSection, { charts : me.charts});
        
        if (type == "chart") {
            templ = $("#chart-edit");
            tag = "Charts";           
        }
        modal.find(".js-edit-placeholder").append(Mustache.render(templ.html(), data));
        modal.find(".js-edit-info").tooltip();
        modal.find(".js-color-picker").minicolors({
            control: 'hue',
            format: 'rgb'
        }).on('change', function () {
            el.find("td")[0].style.backgroundColor = $(this).val();
        });

        var createImageThumbnail = $.proxy(this.createImageThumbnail, this);
        api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: tag }, function (response) {
            if (response.Status) {
                var result = response.Data.files;
                var imgArr = '';
                result.forEach(function (ele, ind) {
                    imgArr += createImageThumbnail(ele);
                });
                $($.parseHTML(imgArr)).insertAfter(modal.find(".js-dotted"));

                //bind events after elements have been created
                (sec) ? me.editImageEvents(el): me.editImageEvents(undefined);
            }
        });

        //drag and drop 
        var imageDropZone = modal.find(".js-dotted"),
            selectImage = modal.find(".js-select-image");

        imageDropZone.on('drop dragdrop', function () {
            imageDropZone.removeClass("is-hovered");
            event.preventDefault();
            var file = event.dataTransfer.files[0];
            me.generateImage(event, file);
        });

        imageDropZone.on('dragleave', function () {
            imageDropZone.removeClass("is-hovered");
        });

        imageDropZone.on('dragover', function (event) {
            imageDropZone.addClass("is-hovered");
            event.preventDefault();
        });

        imageDropZone.on('ondragend', function (event) {
            event.preventDefault();
        });

        imageDropZone.on('click', function (event) {
            event.preventDefault();
            selectImage.trigger('click');
        });

        selectImage.on('click', function () {
            $(this).val("");
        });

        selectImage.on('change', function () {
            var file = this.files[0];
            me.generateImage(this, file);
        });

        //type is image or chart
        if (!avoid) me.cancelSaveEvents(type, iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editImageEvents = function (imgtd) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        modal.find('.js-select-photo').off('click').on('click', function (event) {
            var id = $(event.currentTarget).attr("data-id"),
                el = iframe.find(".js-editable-section.active"),
                newImg = $(this).closest('li').find('img'),
                table = el.find('img').closest('table'),
                oldImg = (imgtd != undefined) ? imgtd.find("img") : table.find("img"),
                imageWidth = templateStudio.imageGetNaturalWidth(newImg);

            //reset image aspect ratio
            templateStudio.config.imageAspectRatio = '';

            //set new attributes to the image
            var actualAvailableWidth = table.width() - templateStudio.paddingProcessor(templateStudio.config.currentImage.currentPadding);
            var actualAvailableHeight = table.height() - templateStudio.paddingProcessor(templateStudio.config.currentImage.currentPadding);
            var width = (imageWidth < actualAvailableHeight) ? imageWidth : actualAvailableWidth;
           
            //Adding this for Multiple Image Text Optiion 
            if((imgtd != undefined) && (imgtd.find("img").css("max-width") && imgtd.find("img").css("max-height"))){
                oldImg.attr({ 'src': me.generateImageURL(newImg.attr("src"), parseInt(imgtd.find("img").css("max-width")), parseInt(imgtd.find("img").css("max-height"))), 'name': newImg.attr("name")});
            }else{
                oldImg.attr({ 'src': newImg.attr("src"), 'name': newImg.attr("name"), 'width': width, 'height': '' });
            }

            //update width and height size on the right panel
            var padding = (templateStudio.config.currentImage.currentPadding != undefined) ? templateStudio.config.currentImage.currentPadding : "0px"
            templateStudio.imageUpdatePanelValues(width, oldImg.height(), modal);
            templateStudio.config.currentImage = {
                currentHeight: oldImg.height(),
                currentWidth: width,
                currentPadding: padding
            };
        });

        modal.find('.js-delete-photo').off('click').on('click', function (event) {
            me.deleteImage(event);
        });

        //change image width or height
        modal.find('.js-image-size').off('click').on('focus keyup blur', function (event) {
            me.imageResizeInputEvents(event);
        });

        //change image alignemnt 
        modal.find('.js-image-align').change(function(event) {
            me.imageResizeInputEvents(event);
        });

        modal.find('.js-advanced').off('click').on('click', function () {
            modal.find(".js-advanced-panel").slideToggle("fast");
            $(this).hide();
        });

        modal.find('.js-select-chart').off('click').on('click', function () {
            //we should go to the next step here passing the title and the id

            me.showChartUpload($(this).data("id"), $(this).data("title"));
            //me.showUploadChartStepFour($(this).data("id"), $(this).data("title"));

        });
    };

    generateTemplate.editSlide = function (el, add, avoid) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var img = el.find("img");
        var type = el.attr("type");
        var generateButton = modal.find(".js-slide-generate");

        var defaultValues = {
            width: 600,
            height: 400,
            interval: 3000, //seconds
            title: 'Slide-' + getTodayDate()
        };

        modal.find(".js-edit-placeholder").append(Mustache.render($("#slide-edit").html(), defaultValues));       
        modal.find(".js-slide-inputs input").on('input', function(){
            if ($(this).val() == '' || $(this).val() == 0){
                generateButton.attr('disabled', true);
            } else {
                generateButton.removeAttr('disabled');
            }
        });

        modal.find(".js-slide-generate").on('click', function(){
            $(this).find("span").append("<i class='icon-spinner icon-spin js-icon-spinner'></i>");
            var imgArray = [],
                imageNumber = 3;
            modal.find(".js-image-container img").each(function(){
                if (imageNumber > 0){
                    imgArray.push(encodeURIComponent($(this).attr("src")));
                }
                imageNumber--;
            });
            api.getUtilityServiceContext({}, function (result) {
                $.ajax({
                    url: result.ServiceUrl + '/animate',
                    type: 'POST',
                    data: {
                        uploadMessage: {
                            width: modal.find(".js-slide-size[name='width']").val(),
                            height: modal.find(".js-slide-size[name='height']").val(),
                            images: imgArray,
                            title: modal.find(".js-slide-title").val(),
                            interval: parseInt(modal.find(".js-slide-interval").val())
                        }
                    },
                    dataType: 'json',
                    success: function (response) {
                        if (response.status) {
                            console.log(response.url); //url will return aws url of the uploaded animated gif
                            $(".js-edit-zone").contents().find(".js-editable-section.active img").attr({
                                src: response.url,
                                width: modal.find(".js-slide-size[name='width']").val(),
                                height: modal.find(".js-slide-size[name='height']").val()
                            });
                        } else {
                            console.log(response.error);
                            Growl.error({ title: "Error", text: "Failed to generate gif." });
                        }
                        $(".js-icon-spinner").remove();
                    }
                }).error(function (err, ajaxOptions, thrownError) {
                    console.log(err);
                    Growl.error({ title: "Error", text: "Failed to generate gif." });
                    $(".js-icon-spinner").remove();
                });
            });
        })

        var createImageThumbnail = $.proxy(this.createImageThumbnail, this);
        api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: api.getViewCache("tagSlide") }, function (response) {
            if (response.Status) {
                var result = response.Data.files;
                var imgArr = '';
                result.forEach(function (ele, ind) {
                    imgArr += createImageThumbnail(ele, false, true);
                });
                $($.parseHTML(imgArr)).insertAfter(modal.find(".js-dotted"));

                //bind events after elements have been created
                me.editImageEvents();

                //sort images
                $('.js-image-container').sortable({ items: ".image-container" })
            }
        });

        //drag and drop 
        var imageDropZone = modal.find(".js-dotted"),
            selectImage = modal.find(".js-select-image");

        imageDropZone.on('drop dragdrop', function () {
            imageDropZone.removeClass("is-hovered");
            event.preventDefault();
            var file = event.dataTransfer.files[0];
            me.generateImage(event, file, true);
        });

        imageDropZone.on('dragleave', function () {
            imageDropZone.removeClass("is-hovered");
        });

        imageDropZone.on('dragover', function (event) {
            imageDropZone.addClass("is-hovered");
            event.preventDefault();
        });

        imageDropZone.on('ondragend', function (event) {
            event.preventDefault();
        });

        imageDropZone.on('click', function (event) {
            event.preventDefault();
            selectImage.trigger('click');
        });

        selectImage.on('click', function () {
            $(this).val("");
        });

        selectImage.on('change', function () {
            var file = this.files[0];
            me.generateImage(this, file, true);
        });

        //type is image or chart
        if (!avoid) me.cancelSaveEvents(type, iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editText = function (mainEl, add, avoid) {
        var me = this,
            el = mainEl.find('td'),
            modal = api.getViewCache("generateTemplate"),
            originalHtml = mainEl.html(),
            template = "#text-edit";

        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            'html': el.html()
        }));

        //text live preview, inside iframe
        CKEDITOR.once('instanceCreated', function (e) {
            me.CKEeditor = e.editor;
            e.editor.on('change', function (ev) {
                el.html(ev.editor.getData());
            });
        }),
        CKEDITOR.on('instanceReady', function(){
            //CLM-3203
            //$("[id$='_contents']").css("height", 400);
            $(".cke_contents").css("height", 400);
        });

        //set the CKE editor
        CKEDITOR.replace("textarea-edit", { customConfig: '../ckeditor/config_generate-template.js' });

        if (!avoid) me.cancelSaveEvents('text', mainEl, originalHtml, add);
    };

    generateTemplate.editImageTextOption = function (mainEl, add) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            originalHtml = mainEl.html(),
            iframe = modal.find(".js-edit-zone").contents(),
            pos = iframe.find("#td1").data("pos");

        var layoutOptions = [{ name: 'Image Left / Text Right', selected: "selected" }, { name: 'Image Right / Text Left', selected: false }, { name: 'Image Top / Text Bottom', selected: false}];
            for (i = 0; i < layoutOptions.length; i++) {
                layoutOptions[i].selected = false;
                if ((pos == "left") && (layoutOptions[i].name = "Image Left / Text Right")){
                    layoutOptions[i].selected = "selected";
                }else if ((pos == "right") && (layoutOptions[i].name = "Image Right / Text Left")){
                    layoutOptions[i].selected = "selected";
                }else if ((pos == "top") && (layoutOptions[i].name = "Image Top / Text Bottom")){
                    layoutOptions[i].selected = "selected";
                }else{
                    layoutOptions[0].selected = "selected";
                }
            }

        modal.find(".js-edit-placeholder").append(Mustache.render($('#image-text-option-edit').html(), {
            options: layoutOptions
        }));

        modal.find(".js-image-text-option").on('change', function () {
            if($(this).val() == "Image Left / Text Right"){
                iframe.find("#imgtxtsec").data("pos", "left");
                iframe.find("#td1").attr("width", 260);
                iframe.find("#td2").attr("width", 260);
                iframe.find("#td1").after(iframe.find("#td2"));
            }else if($(this).val() == "Image Right / Text Left"){
                iframe.find("#td1").data("pos", "right");
                iframe.find("#td1").attr("width", 260);
                iframe.find("#td2").attr("width", 260);
                iframe.find("#td2").after(iframe.find("#td1"));
            }else if($(this).val() == "Image Top / Text Bottom"){
                iframe.find("#imgtxtsec").data("pos", "top");
                iframe.find("#imgtxtsec").html('<td><table><tr><td id="td1" align="left" width="540">' + iframe.find("#td1").html() +'</td></tr><tr> <td id="td2" valign="top" align="left" width="540" style="padding-left:15px; padding-right:5px;">' + iframe.find("#td2").html() + "</td></tr></table></td>" );

                modal.find(".js-save-edit").trigger('click');
                modal.find(".js-edit-section").trigger('click');
            }
        });

        me.cancelSaveEvents('image-text-option', iframe.find(".js-editable-section.active"), originalHtml, add);
    };

    generateTemplate.editImageText = function (mainEl, add) {
        var me = this,
            el = mainEl.find('td'),
            modal = api.getViewCache("generateTemplate"),
            originalHtml = mainEl.html(),
            img = mainEl.find(".js-image-section"),
            text = mainEl.find(".js-text-section");

        //add coresponding setting for each section on the right panel
        me.imageTextLayoutOptions();
        me.editImage(img, null, true, false);
        me.editText(text, null, true);

        me.cancelSaveEvents('image-text', mainEl, originalHtml, add);
    };

    generateTemplate.imageTextLayoutOptions = function () {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        //add layout options to the right panel
        modal.find(".js-edit-placeholder").append(Mustache.render($('#imagetext-layoutoptions').html()));

        //change event for options select & layouts handling
        modal.find(".js-imagetext-layouts").on('change', function () {
            var id = $(this).find("option:selected").data("id"),
                activeSectionTable = iframe.find(".js-editable-section.active table"),

                options = { //we keep image source and text in order to use them when other layout is selected
                    "src": activeSectionTable.find(".js-image-section img").attr('src'),
                    "text": activeSectionTable.find(".js-text-section td").html()
                };

            //load selected layout
            activeSectionTable.replaceWith(Mustache.render($('#image-text-layout'+id).html(), options));

            //live text preview of the newly added DOM element
            me.CKEeditor.on('change', function (ev) {
                iframe.find(".js-editable-section.active .js-text-section td").html(ev.editor.getData());
            });
        });
    };

    generateTemplate.handleMultipleImageTextLayouts = function (mainEl) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            layouts = mainEl.find(".js-multipleimagetext"),
            currentSelection,
            editZone = iframe.find(".js-editable-section.active");

        me.lt = layouts.length; //layouts number
        me.lastLayout = mainEl.find(".js-multipleimagetext:last-child");

        // if the desired number of listings is smaller than the available hidden and visible listings we should add a new template (see #listing-new)
        modal.find(".js-multipleimagetext-layout").on('click', function () {
            var n = parseInt($(this).attr("number")); //x is the number of desired listings
            if (n > me.lt) {
                var addMultipleLayout = function (i, w, h, p) {
                    var html = '';
                    for (j = 1; j <= i; j++) {
                        html += Mustache.render($("#multiple-imagetext-new").html(), {
                            imagetext: { width: w, height: h, number: me.lt + j, container: w + p * 2, padding: p }
                        });
                    }
                    me.lt += i;
                    me.lastLayout.after(html);
                }

                //e.g when the user selects the layout with 3 layouts and we have only 2 available on the template, we need do add 1 more
                var i = n - me.lt;
                switch (n) {
                    case 2:
                        addMultipleLayout(i, me.listingSettings[1].containerWidth, me.listingSettings[1].padding);
                        break;
                    case 3:
                        addMultipleLayout(i, me.listingSettings[0].containerWidth, me.listingSettings[0].padding);
                        break;
                };
            };
            me.active(this, '.js-multipleimagetext-layout');

            var changeLayoutSize = function (s) {
                var el = api.getViewCache("generateTemplate").find(".js-edit-zone").contents().find('.js-editable-section.active');
                el.find(".js-multipleimagetext-size").attr("width", s.containerWidth);
                el.find(".js-multipleimagetext img").attr("style", 'max-width:' + s.containerWidth + 'px;max-height:' + s.height + 'px;');
                el.find(".js-multipleimagetext").css({
                    "padding-left": s.padding,
                    "padding-right": s.padding
                });
                el.find('img').each(function () {
                    var str = $(this).attr('src'),
                        url = (str.split('ImageUrl=')[1] != undefined) ? str.split('ImageUrl=')[1] : (str != undefined && str != null) ? str : 'https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg';
                    $(this).attr('src', me.generateImageURL(url, s.containerWidth, s.height));
                });
            }

            switch (n) {    
                case 1:
                    me.selectiveDeletion('hideShow', '.js-multipleimagetext-number', [true, false, false], false); //hide $('.js-listing-number')[1] and [2]
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-multipleimagetext', [true, false, false], true);
                    changeLayoutSize(me.listingSettings[2]);
                    break;
                case 2:
                    me.selectiveDeletion('hideShow', '.js-multipleimagetext-number', [true, true, false], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-multipleimagetext', [true, true, false], true);
                    changeLayoutSize(me.listingSettings[1]);
                    break;
                case 3:
                    me.selectiveDeletion('hideShow', '.js-multipleimagetext-number', [true, true, true], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-multipleimagetext', [true, true, true], true);
                    changeLayoutSize(me.listingSettings[0]);
                    break;
            };
            modal.find('.js-multipleimagetext-number[number="1"]').trigger("click");
        });

        modal.find(".js-multipleimagetext-number").on('click', function () {
            me.active(this, '.js-multipleimagetext-number');
            currentSelection = parseInt(this.getAttribute("number")),
            img = $(editZone.find('.js-multipleimagetext')[currentSelection - 1]).find(".js-image-section[number='"+currentSelection+"']");
            text = $(editZone.find('.js-multipleimagetext')[currentSelection - 1]).find(".js-text-section[number='"+currentSelection+"']");

            modal.find(".text-section").remove();
            modal.find(".image-section").remove();

            me.editImage(img, null, true, true);
            me.editText(text, null, true);
        });

        var layoutSelector = (mainEl.find('.js-multipleimagetext[number="2"]').css("display") == "none") ? "1" : (mainEl.find('.js-multipleimagetext[number="3"]').css("display") == "none") ? "2" : "3";
        //based on the listings number returned activate the coresponding layout number
        modal.find('.js-multipleimagetext-layout[number=' + layoutSelector + ']').trigger("click");
    };

    generateTemplate.editmultipleimagetext = function (mainEl, add) {
        //add/edit listing section
        var me = this,
            el = mainEl.find('td'),
            modal = api.getViewCache("generateTemplate"),
            originalHtml = mainEl.html(),
            iframe = modal.find(".js-edit-zone").contents(),
            img = mainEl.find(".js-image-section"),
            text = mainEl.find(".js-text-section");

        var template = "#multipleimagetext-edit";
       
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {}));

        // me.editImage(img, null, true);
        // me.editText(text, null, true);

        me.handleMultipleImageTextLayouts(mainEl);

        me.cancelSaveEvents('multiple-imagetext', iframe.find(".js-editable-section.active"), null, add);
    };  

    generateTemplate.editMutipleImages = function (mainEl, add) {
        var me = this,
            el = mainEl.find('td'),
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            originalHtml = mainEl.html(),
            img = mainEl.find(".js-image-section"),
            editZone = iframe.find(".js-editable-section.active");

        //add coresponding setting for each section on the right panel
        me.multipleImagesSelect();
        if (!me.sectionHasMultipleImages) {
            me.sectionHasMultipleImages = 1;
        };

        for (i=0; i<$(editZone).find("img").parent().length; i++){
            me.multipleImagesInformation[i] = $($(editZone).find("img")[i]).parent().attr("href");
        };
        me.editImage($(img[me.sectionHasMultipleImages-1]), null, true, true);
        console.log(me.multipleImagesInformation);
        modal.find(".js-href-image").val(me.multipleImagesInformation[0]);
        me.storeImageHref();
        me.cancelSaveEvents('multiple-images', mainEl, originalHtml, add);
    };  

    generateTemplate.multipleImagesSelect = function () {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            editZone = iframe.find(".js-editable-section.active");

        //add layout options to the right panel
        modal.find(".js-edit-placeholder").append(Mustache.render($('#multiple-images-select').html()));

        modal.find(".js-image-select").on('click', function () {
            me.sectionHasMultipleImages = parseInt($(this).attr("number"));
            modal.find(".image-section").remove();
            modal.find(".js-image-select").removeAttr("active");
            $(this).attr("active", true);
            me.editImage($(iframe.find(".js-editable-section.active img")[me.sectionHasMultipleImages-1]).closest("tr"), null, true, true);
            if (me.multipleImagesInformation[me.sectionHasMultipleImages-1]!=undefined && me.multipleImagesInformation[me.sectionHasMultipleImages-1]!=''){
                modal.find(".js-href-image").val(me.multipleImagesInformation[me.sectionHasMultipleImages-1]);
            };
            me.storeImageHref();
        });
    };

    generateTemplate.storeImageHref = function(){
        var me = this,
            modal = api.getViewCache("generateTemplate");

        modal.find(".js-href-image").on('change', function(){
            var linkInput = modal.find(".js-href-image"),
                url = linkInput.val();
            if (url.indexOf('http') == -1){
                url = 'http://' + url;
                linkInput.val(url);
            };
            me.multipleImagesInformation[me.sectionHasMultipleImages-1] = url;
            console.log(me.multipleImagesInformation);
        })
    };

    generateTemplate.editListing = function (mainEl, add) {
        //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var template = "#listing-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {}));
        me.handleListingLayouts(mainEl);

        me.cancelSaveEvents('listing', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editAgent = function (mainEl, add) {
        //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        if (add) { me.showOfficeInformation = true };

        me.editAgentCommon('#agent-default-section', false);
        me.cancelSaveEvents('agent', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editAgentCommon = function(id, text){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            hasOfficeLayout = false;
        
        var showOffice = (iframe.find(".js-editable-section.active").attr("show-office") == "true") ? true : false;
        var autoPopulate = (iframe.find(".js-editable-section.active").attr("auto-populate") == "true") ? true : false;

        me.showOfficeInformation = (iframe.find(".js-editable-section.active").attr("show-office") != undefined) ? showOffice : me.showOfficeInformation;
        me.autoPopulatedAgentInformation = (iframe.find(".js-editable-section.active").attr("auto-populate") != undefined) ? autoPopulate : false;

        if (iframe.find(".js-office-information").length > 0){
            iframe.find(".js-editable-section.active").attr("has-office", true);
            hasOfficeLayout = true;
        } else {
            hasOfficeLayout = false;
        };
        if (iframe.find(".js-editable-section.active").attr("has-office") != undefined){
            hasOfficeLayout = (iframe.find(".js-editable-section.active").attr("has-office") == "true") ? true : false ;
        };

        var options = {
            "autoPopulatedAgentInformation": me.autoPopulatedAgentInformation,
            "showOfficeInformation": me.showOfficeInformation,
            "officeInformationIsAvailable": hasOfficeLayout
        };
        modal.find(".js-edit-placeholder").append(Mustache.render($("#agent-edit").html(), options));

        //select agent
        modal.find(".js-agents-list > input").select2({ 
            "data": api.getViewCache("agents-data"), 
            "placeholder": me.placeholderText 
        }).on('change', function(){
            var agentId = this.value, i,
                agents = api.getViewCache("agents"),
                obj = agents.filter(function (obj) {
                    return obj.IdAgent == agentId;
                }),
                selectedAgent = obj[0];

            me.agentSection.currentSelection = jQuery.extend({}, selectedAgent);
            me.agentSection.withoutTokens = jQuery.extend({}, selectedAgent);

            me.placeholderText = selectedAgent.AgentNameFirst + ' ' + selectedAgent.AgentNameLast;
            renderAgent(id);
            if (text) mainEl.find('.js-text').parent().html(mainEl.find('.js-text')); //restore the text section
        });

        //show office
        modal.find('.js-show-office input[type="radio"]').click(function(){
            me.showOfficeInformation = ($(this).val() == "show") ? true : false;
            api.getViewCache("iframe").find(".js-editable-section.active").attr("show-office", me.showOfficeInformation);
            renderAgent(id);
        });

        //auto populate
        modal.find('.js-auto-populate').on('change', function(){
            me.autoPopulatedAgentInformation = ($(this).is(':checked')) ? true : false;
            api.getViewCache("iframe").find(".js-editable-section.active").attr("auto-populate", me.autoPopulatedAgentInformation);
            renderAgent(id);
        });

        function renderAgent(id){
            if (me.autoPopulatedAgentInformation) {
                if (me.agentSection.withTokens == '') { 
                    me.agentSection.withTokens = jQuery.extend({}, me.agentData);
                };
                me.agentSection.currentSelection = me.agentTokenize(jQuery.extend({}, me.agentSection.withTokens));
                me.agentSection.withTokens = jQuery.extend({}, me.agentSection.currentSelection);
            } else {
                me.agentSection.currentSelection = jQuery.extend({}, me.agentSection.withoutTokens);
            };
            var selectedAgent = me.agentSection.currentSelection;
            $.extend(selectedAgent, { 
                'showOfficeInformation': me.showOfficeInformation,
            });
            var agentDefaultSection = Mustache.render($("#agent-default-section").html(), selectedAgent);
            $.extend(selectedAgent, {
                'agentDefaultSection': agentDefaultSection
            });
            iframe.find('.js-editable-section.active > table').replaceWith(me.agentDataGeneration(selectedAgent, id));
        };
    };

    generateTemplate.agentTokenize = function(agent){
        for(var name in agent) {
            var token = "{{"+name+"}}";
            agent[name] = token;
        }
        return agent;
    };

    generateTemplate.agentDataGeneration = function (obj, template) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            html = '', brokerAddress = '';

        $.extend(obj, {'font': me.font});
        html = Mustache.render($(template).html(), obj);
        return html;
    };

    generateTemplate.editMedia = function (mainEl, add) {
        //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var x = [], i = 0,
            url = 'https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icons/socialmedia/',
            a = ["Rss", "Facebook", "Twitter", "LinkedIn", "Instagram", "Pinterest", "YouTube","Blog","Googleplus","Vimeo"],
            b = ["icon_rss.png", "icon_facebook.png", "icon_twitter.png", "icon_linkedin.png", "icon_instagram.png", "icon_pinterest.png", "icon_youtube.png","icon_blog.png","icon_google.png","icon_vimeo.png"];

        for (i = 0; i < a.length; i++) {
            x[i] = { img: url + b[i], name: a[i], link: '', checked: '' };

            mainEl.find('.js-item').each(function () {
                if (a[i] == $(this).find('img').attr('alt')) {
                    x[i].link = $(this).attr('href');
                    x[i].checked = 'checked';
                }
            });
        };

        var template = "#media-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            item: x
        }));

        me.cancelSaveEvents('media', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editBgText = function (mainEl, add) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            textVal = mainEl.find('h2').data("text"),
            fontSizeVal = parseInt(mainEl.find('h2').css("font-size")),
            topVal =  parseInt(mainEl.find('h2').css("top")),
            leftVal = parseInt(mainEl.find('h2').css("left"));

        var template = "#bgtext-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            text: textVal,
            left:leftVal,
            top:topVal,
            fontSize: fontSizeVal
        }));

        modal.find(".js-bgtext-text").on('change', function () {
            mainEl.find('h2').text($(this).val().toString());
        });

        me.cancelSaveEvents('bgtext', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editBgImageText = function (mainEl, add) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            textVal = mainEl.find('h2').data("text"),
            fontSizeVal = parseInt(mainEl.find('h2').css("font-size")),
            topVal =  parseInt(mainEl.find('h2').css("top")),
            leftVal = parseInt(mainEl.find('h2').css("left"));

        var template = "#bgimagetext-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            text: textVal,
            left:leftVal,
            top:topVal,
            fontSize: fontSizeVal
        }));

        modal.find(".js-bgimagetext-text").on('change', function () {
            mainEl.find('h2').text($(this).val().toString());
        });

       modal.find(".js-fontcolor-picker").minicolors({
            control: 'hue',
            format: 'rgb'
        }).on('change', function () {
            mainEl.find('h2').css("color",$(this).val());
            mainEl.find('js-bgimagetext-text').text($(this).val().toString());
        }); 

        modal.find(".js-bgimagetext-left").on('change', function () {
            var size = (!isNaN(parseInt($(this).val()))>0) ? mainEl.find('h2').css("left",parseInt($(this).val())+"px") : '';
             mainEl.find('js-bgimagetext-text').text($(this).val().toString());
        });

        modal.find(".js-bgimagetext-top").on('change', function () {
            var size = (!isNaN(parseInt($(this).val()))>0) ? mainEl.find('h2').css("top",parseInt($(this).val())+"px") : '';
             mainEl.find('js-bgtext-text').text($(this).val().toString());
        });

        modal.find('.js-bgimagetext').off('click').on('click', function () {
            modal.find(".js-bgimagetext-panel").slideToggle("fast");
            $(this).hide();
        });

        modal.find(".js-bgimagetext-font").on('change', function () {
            var size = (!isNaN(parseInt($(this).val()))>0) ? mainEl.find('h2').css("font-size",parseInt($(this).val())+"px") : '';
            mainEl.find('js-bgimagetext-text').text($(this).val().toString());
        });

        var img = mainEl.find(".js-image-section");
        me.editImage(img, null, true, false);
         
        //enable this to show image edit options in bgtext widget

        me.cancelSaveEvents('bgimagetext', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editVideo = function (mainEl, add) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var template = "#video-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            link: ''
        }));

        me.cancelSaveEvents('video', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editDivider = function (mainEl, add) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var border = mainEl.find(".js-border");
        var edit = (border.length > 0);

        var borderType = [{ name: 'Solid', selected: "selected" }, { name: 'Dashed', selected: false }, { name: 'Dotted', selected: false}];
        if (edit) {
            for (i = 0; i < borderType.length; i++) {
                borderType[i].selected = false;
                if (borderType[i].name.toLowerCase() == border.css("border-top-style")) {
                    borderType[i].selected = "selected";
                }
            }
        };

        modal.find(".js-edit-placeholder").append(Mustache.render($('#divider-edit').html(), {
            color: (edit) ? border.css("border-top-color") : '#CCCCCC',
            width: (edit) ? border.css("border-top-width") : '1px',
            type: borderType
        }));

        modal.find(".js-color-picker").minicolors({
            control: 'hue',
            format: 'rgb'
        }).on('change', function () {
            border.css("border-top-color", $(this).val());
        });

        modal.find(".js-divider-type").on('change', function () {
            border.css("border-top-style", $(this).val());
        });

        modal.find(".js-change-size").on('change', function () {
            border.css("border-top-width", Math.abs(parseInt($(this).val())) + 'px');
        });

        me.cancelSaveEvents('divider', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editButton = function (mainEl, add) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            button = $(mainEl.find('a')[0]),
            options;

        var fontFamilies = [
            {'name': "Arial", 'selected': false},
            {'name': "Comic Sans", 'selected': false},
            {'name': "Courier New", 'selected': false},
            {'name': "Georgia", 'selected': false},
            {'name': "Helvetica", 'selected': false},
            {'name': "Lucida", 'selected': false},
            {'name': "Tahoma", 'selected': false},
            {'name': "Times New Roman", 'selected': false},
            {'name': "Trebuchet MS", 'selected': false},
            {'name': "Verdana", 'selected': false}
        ];

        var font = (add) ? me.button.default.font.split(',')[0] : button.css("font-family").split(',')[0];
        for (i=0; i<fontFamilies.length; i++){
            if (fontFamilies[i].name.split(' ')[0] == font) {
                fontFamilies[i].selected = true;
            }
        };

        var buttonType = button.attr("type");
        var link = [
            { 'type': "web",      'name': "Web Address",    'selected': buttonType == 'web' },
            { 'type': "email",    'name': "Email Address",  'selected': buttonType == 'email'},
            { 'type': "calendar", 'name': "Calendar Event", 'selected': buttonType == 'calendar'}/*,
            { 'type': "file",     'name': "File",           'selected': buttonType == 'file'}*/
        ];

        if (add){
            options = {
                'link': link,
                'backgroundColor': me.button.default.backgroundColor,
                'color': me.button.default.color,
                'text': me.button.default.text,
                'padding': me.button.default.padding,
                'target': me.button.default.target == "_blank",
                'alignLeft': me.button.default.align == "left",
                'alignCenter': me.button.default.align == "center",
                'alignRight': me.button.default.align == "right",
                'fitWidth': me.button.default.display == "inline-block",
                'fullWidth': me.button.default.display == "block",
                'fontFamilies': fontFamilies
            }
        } else {
            options = {
                'link': link,
                'backgroundColor': me.rgb2hex(button.css("background-color")),
                'color': me.rgb2hex(button.css("color")),
                'linkValue': button.attr("href").replace("mailto:",""),
                'text': button.text(),
                'padding': parseInt(button.css("padding")),
                'target': button.attr("target") == "_blank",
                'alignLeft': button.parent().attr("align") == "left",
                'alignCenter': button.parent().attr("align") == "center",
                'alignRight': button.parent().attr("align") == "right",
                'fitWidth': button.css("display") == "inline-block",
                'fullWidth': button.css("display") == "block",
                'fontFamilies': fontFamilies
            };
            me.button.initial = options;
        };

        modal.find(".js-edit-placeholder").append(Mustache.render($('#button-edit').html(), options));

        if (buttonType == 'calendar' && !add) {
            modal.find(".js-button-linkvalue").hide();
            modal.find(".js-open-blank").hide();
            modal.find(".js-calendar-form").parent().show();
        };

        /*if (buttonType == 'file' && !add) {
            modal.find(".js-button-linkvalue").hide();
            modal.find(".js-open-blank").hide();
            modal.find(".js-calendar-form").parent().hide();
            modal.find(".js-files").show();
            me.buttonFileUpload(button);
        };*/

        modal.find(".js-button-text").on('input', function () {
            button.text($(this).val());
            button.attr("title", $(this).val());
        });

        modal.find(".js-button-link").on('change', function () {
            modal.find(".js-link-type").text($(this).val());
            var type = $(this).find(":selected").attr("type");
            switch (type){
                case "web":
                    modal.find(".js-open-blank").show();
                    modal.find(".js-button-linkvalue").val("").attr("placeholder", "http://www.crm.net");
                    modal.find(".js-button-linkvalue").show();
                    modal.find(".js-calendar-form").parent().hide();
                    //modal.find(".js-files").hide();
                break
                case "email":
                    modal.find(".js-open-blank").show();
                    modal.find(".js-button-linkvalue").val("").attr("placeholder", "johnsmith@crm.com");
                    modal.find(".js-button-linkvalue").show();
                    modal.find(".js-calendar-form").parent().hide();
                    //modal.find(".js-files").hide();
                break;
                case "calendar":
                    modal.find(".js-button-linkvalue").hide();
                    modal.find(".js-open-blank").hide();
                    modal.find(".js-calendar-form").parent().show();
                    //modal.find(".js-files").hide();
                    /*modal.find(".js-calendar-date").datetimepicker({
                        format: "mm/dd/yyyy",
                    });*/
                    //modal.find(".js-calendar-date").val('2017-05-17');
                    //$.fullCalendar.formatDate(new Date(), "yyyy-MM-dd");
                break;
                /*case "file":
                    modal.find(".js-button-linkvalue").hide();
                    modal.find(".js-open-blank").hide();
                    modal.find(".js-calendar-form").parent().hide();
                    modal.find(".js-files").show();
                    me.buttonFileUpload(button);
                break;*/
            };
            button.attr("type", type);
        });

        modal.find('.js-validate-calendar').on('click', function(){
            var form = modal.find(".js-calendar-form");
            for (i=0; i < form.find("input[required]").length; i++){
                if ($(form.find("input[required]")[i]).val() == ""){
                    Growl.error({ title: "Error", text: "Saving event failed." });
                    break;
                }; 
                if (i == modal.find(".js-calendar-form input[required]").length - 1){
                    var location = form.find("input[name='location']").val();
                    location = (location != "") ? '&location=' + encodeURI(location) : '';
                    var url = form.find("input[name='url']").val();
                    if (url.indexOf('http') == -1){
                        url = 'http://' + url;
                    };
                    url = (url != "") ? '&url=' + encodeURI(url) : '';
                    var link = 'https://fileservice.crm.gabriels.net/iCalendar?start=' + 
                    $.fullCalendar.formatDate(new Date(form.find("input[name='date']").val()), "yyyy-MM-dd") +
                    '%20' + form.find("select[name='startTime']").val() + 
                    '&end=' + $.fullCalendar.formatDate(new Date(form.find("input[name='date']").val()), "yyyy-MM-dd") + 
                    '%20' + form.find("select[name='endTime']").val() + 
                    '&title=' + encodeURI( form.find("input[name='title']").val()) +
                    '&description=' + encodeURI(form.find("input[name='description']").val()) + 
                    location + 
                    url;
                    jQuery.getJSON(link, function(data) {
                        if (data.status){
                            console.log(data.url);
                            button.attr({
                                "href": data.url,
                                "target": "_blank"
                            });
                            Growl.success({ title: "Success", text: "Event was saved as link." });
                        } else {
                            Growl.error({ title: "Error", text: "Error saving event."});
                        }
                    })
                }
            } 
        });

        modal.find(".js-button-linkvalue").on('change', function () {
            var string = $(this).val();
            if (modal.find(".js-button-link").find(":selected").attr("type") == 'email'){
                string = 'mailto:' + string;
                button.attr('href', string);
            } else {
                if (string.indexOf('http') == -1){
                    string = 'http://' + string;
                }
            };
            button.attr('href', string);
        });

        modal.find(".js-button-target").on('click', function () {
            if ($(this).is(':checked')){
                button.attr('target', "_blank");
            } else {
                button.attr('target', "_self");
            }
        });

        modal.find(".js-button-align").on('click', function(){
            button.parent().attr("align", $(this).attr("value"));
        });

        modal.find(".js-button-width").on('click', function(){
            button.css('display', $(this).attr("value"));
        });

        modal.find(".js-color-text").minicolors({
            control: 'hue',
            format: 'hex'
        }).on('change', function () {
            button.css("color", $(this).val());
        });

        modal.find(".js-color-background").minicolors({
            control: 'hue',
            format: 'hex'
        }).on('change', function () {
            button.css("background-color", $(this).val());
        });

        modal.find(".js-button-padding").on('input', function () {
            button.css('padding', $(this).val());
        });

        modal.find(".js-button-font").on('change', function () {
            button.css("font-family", $(this).val());
        });

        me.cancelSaveEvents('button', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.rgb2hex = function(rgb) {
        rgb = rgb.match(/^rgb\((\d+),\s*(\d+),\s*(\d+)\)$/);
        function hex(x) {
            return ("0" + parseInt(x).toString(16)).slice(-2);
        }
        return "#" + hex(rgb[1]) + hex(rgb[2]) + hex(rgb[3]);
    };

    generateTemplate.editCustom = function (mainEl, add) {
        var me = this,
            options = {
                'me': me,
                'modal': api.getViewCache("generateTemplate"),
                'id': mainEl.data("id"),
                'Mustache': Mustache,
                'api': api,
                'add': add,
                'mainEl': mainEl
            };

        var sectionID = mainEl.data("id");
        //load custom sections with AJAX
        $.getScript("/includes/templates/themes/components/js/section-" + me.themeId + ".js").done(function (data, textStatus, jqxhr) {
            s.handleCustomLayouts(options);
        }).fail(function (jqxhr, settings, exception) {
            console.log(exception);
            Growl.error({ title: "Error", text: "Section is not available at this time" });
        });
    };

    generateTemplate.handleListingLayouts = function (mainEl) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            listings = mainEl.find(".js-listing"),
            currentSelection,
            editZone = iframe.find(".js-editable-section.active");

        me.ln = listings.length; //listings number
        me.lastListing = mainEl.find(".js-listing:last-child");

        // if the desired number of listings is smaller than the available hidden and visible listings we should add a new template (see #listing-new)
        modal.find(".js-listing-layout").on('click', function () {
            var n = parseInt($(this).attr("number")); //x is the number of desired listings
            if (n > me.ln) {
                var addListing = function (i, w, h, p) {
                    var html = '';
                    for (j = 1; j <= i; j++) {
                        html += Mustache.render($("#listing-new-predefined").html(), {
                            listing: { width: w, height: h, number: me.ln + j, container: w + p * 2, padding: p }
                        });
                    }
                    me.ln += i;
                    me.lastListing.after(html);
                }
                //e.g when the user selects the layout with 3 listings and we have only 2 available on the template, we need do add 1 more
                var i = n - me.ln;
                switch (n) {
                    case 2:
                        addListing(i, me.listingSettings[1].containerWidth, me.listingSettings[1].padding);
                        break;
                    case 3:
                        addListing(i, me.listingSettings[0].containerWidth, me.listingSettings[0].padding);
                        break;
                };
            };
            me.active(this, '.js-listing-layout');
            switch (n) {
                //total width 520px     
                case 1:
                    me.selectiveDeletion('hideShow', '.js-listing-number', [true, false, false], false); //hide $('.js-listing-number')[1] and [2]
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true, false, false], true);
                    me.changeListingSize(me.listingSettings[2]);
                    me.listingsNumber = 1;
                    break;
                case 2:
                    me.selectiveDeletion('hideShow', '.js-listing-number', [true, true, false], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true, true, false], true);
                    me.changeListingSize(me.listingSettings[1]);
                    me.listingsNumber = 2;
                    break;
                case 3:
                    me.selectiveDeletion('hideShow', '.js-listing-number', [true, true, true], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true, true, true], true);
                    me.changeListingSize(me.listingSettings[0]);
                    me.listingsNumber = 3;
                    break;
            };
            modal.find('.js-listing-number[number="1"]').trigger("click");
        });

        modal.find(".js-listing-number").on('click', function () {
            me.active(this, '.js-listing-number');
            currentSelection = parseInt(this.getAttribute("number"));
            modal.find(".js-search-form").show();
            modal.find(".js-search-form .uniform").uniform();
        });

        modal.find(".js-search-listing").on('click', function () {
            var resultsContainer = modal.find(".js-listing-results");
            var val = modal.find(".js-search-form input").val();
            var filters = { keyword: val };
            var listingsCallback = function (response) {
                var html = '';
                if (response.Status) {
                    var result = response.Data.listings;
                    if (result != '') {
                        $.each(result, function (i, l) {
                            html += Mustache.render($("#search-listing").html(), {
                                listing: { id: i, URL: me.generateImageURL(l.PropertyThumbnail, 120, 86), address: l.AddressDisplay, price: l.Price, link: l.SeoURL }
                            });
                        })
                        api.setViewCache("listings", result);
                        resultsContainer.empty().show().html(html);
                        modal.find(".js-select-listing").on('click', function () {
                            var l = api.getViewCache("listings")[this.id]; //selected listing
                            var s = me.listingSettings[Math.abs(me.listingsNumber - 3)]; //current settings based on the number of listings
                            html = Mustache.render($("#listing-new").html(), {
                                listing: {
                                    font: me.font,
                                    width: s.width,
                                    height: s.height,
                                    number: currentSelection,
                                    imageURL: me.generateImageURL(l.PropertyThumbnail, s.width, s.height),
                                    address: l.AddressDisplay,
                                    price: l.Price,
                                    link: l.SeoURL,
                                    container: s.containerWidth,
                                    padding: s.padding
                                }
                            });
                            $(editZone.find('.js-listing')[currentSelection - 1]).replaceWith(html);
                        })
                    } else {
                        resultsContainer.empty().show().html('<p>No results</p>');
                    }
                }
            };
            api.getListings(filters, listingsCallback);
        });

        //based on the listings number returned activate the coresponding layout number
        modal.find('.js-listing-layout[number=' + me.ln + ']').trigger("click");
    };

    generateTemplate.active = function (el, ele) {
        var modal = api.getViewCache("generateTemplate");

        modal.find(ele).attr("active", false);
        $(el).attr("active", true);
    };

    generateTemplate.selectiveDeletion = function (action, el, n, x) {
        //this will handle both deletion and hidding actions
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var mainEl = x ? iframe : modal;

        for (i = 0; i < n.length; i++) {
            var e = mainEl.find(el).eq(i);
            switch (action) {
                case 'hideShow':
                    (n[i]) ? e.show() : e.hide();
                    break;
                case "delete":
                    //(n[i]) ?
                    break;
            }
        }
    };

    generateTemplate.changeListingSize = function (s) {
        var me = this;
        //TODO:rdumitrescu worst selector ever: modify
        var el = api.getViewCache("generateTemplate").find(".js-edit-zone").contents().find('.js-editable-section.active');
        //TODO:rdumitrescu you need to request bigger images for one image layout
        el.find(".js-listing-size").attr("width", s.containerWidth);
        el.find(".js-listing img").attr("style", 'max-width:' + s.width + 'px;max-height:' + s.height + 'px;');
        el.find(".js-listing").css({
            "padding-left": s.padding,
            "padding-right": s.padding
        });

        me.getNewImages(el, s);
    };

    generateTemplate.getNewImages = function (el, s) {
        var me = this;
        el.find('img').each(function () {
            var str = $(this).attr('src'),
                url = (str.split('ImageUrl=')[1] != undefined) ? str.split('ImageUrl=')[1] : 'https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg';
            $(this).attr('src', me.generateImageURL(url, s.width, s.height));
        })
    };

    generateTemplate.cancelSaveEvents = function (type, el, html, add) {
        //add==true  when we add section; add==false when we edit section
        console.log("cancelSaveEvents.."+type);
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            cancel = modal.find(".js-cancel-edit"),
            table = el.find('img').closest("table"),
            save = modal.find(".js-save-edit"),
            htmlCopy = el.html();
        var backToTemplate = $.proxy(this.backToTemplate, this);
        //cancel editing
       
        cancel.on('click', function (e) {
            var chartUploadActive = ($(cancel).data("type") == "chartupload");
            console.log("chartUploadActive = " + chartUploadActive);
            if (chartUploadActive) {
                $(this).data("type", "");
                backToTemplate(true);
                cancel.trigger("click");
                return;
            }          
            if (add) {                
                //remove new added section
                el.closest('.js-drop-item').remove();
            } else {
                switch (type) {
                    case "image":
                    case "chart":
                        table.find('img').attr({
                            "width": me.imageSection.width,
                            "height": me.imageSection.height,
                            "src": me.imageSection.src
                        });
                        table.find('a').attr("href", me.imageSection.href);
                        table.find('td').css("padding", me.imageSection.padding);
                        table.find('td').css("background-color", me.imageSection.color);                                                  
                        break;
                    case "multiple-images":
                        me.sectionHasMultipleImages = false;
                        break;
                    case "text":
                        el.html(html);
                        break;
                    case "image-text":
                        el.html(html);
                        break;
                    case "image-text-bg":
                        el.html(html);
                        break;
                    default:
                        el.html(htmlCopy);
                };
            };
            defuse();
            me.fillEmpty();  
        });

        //save edit
        save.on('click', function (e) {         
                switch (type) {
                    case "image":
                    case "chart":
                    case "image-text":
                    case "multiple-imagetext":
                        table.find('a').attr("href", $(".js-href-image").val());
                        break;
                    case "multiple-images":
                        for (i=0; i<table.find('a').length; i++){
                            $(table.parent().find('a')[i]).attr("href", me.multipleImagesInformation[i]);
                        };
                        me.sectionHasMultipleImages = false;
                        break;
                    case "listing":
                        el.find(".js-listing:hidden").remove();
                        break;
                    case "media":
                        me.saveMedia(el);
                        break;
                    case "video":
                        me.generateVideoPreview(el);
                        break; 
                    case "bgtext":
                        me.generateBgText(el);
                        break;                    
                    case "bgimagetext":
                        me.generateBgImageText(el);
                        break; 
                };
                defuse();           
           
        });

        //bind drag and drop events for the newly created element
        
        me.bindSectionEvents(el.closest('.js-drop-item'));

        var defuse = function () {
            me.closeEditZone(el);
            //remove event handlers
            cancel.off('click');
            save.off('click');
            //delete the current editor instance
            var editor = CKEDITOR.instances['textarea-edit'];
            if (editor) editor.destroy();
            //remove sections
            modal.find(".js-edit-placeholder").empty();
        }
    };

    generateTemplate.generateBgText = function (el) {
        el.find('h2').css("display", 'block');

        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            imageDataOriginalSrc = el.find('img').data('original'),
            textVal = modal.find(".js-bgtext-text").val(),
            imgCurrentSrc = el.find('img').attr('src'),
            imgWidth = isNaN(parseInt(el.find('img').attr("width"))) ? 0 : parseInt(el.find('img').attr("width")),
            imgHeight = isNaN(parseInt(el.find('img').attr("height"))) ? 0 : parseInt(el.find('img').attr("height")),
            fontCustom = el.find('h2').data('fontCustom'),
            h2Style = el.find('h2').attr('style'),
            tdStyle = el.find('td').attr('style'),
            fontStyle = false;
            /*fontColor = el.find('h2').css('color'),
            fontSize = el.find('h2').css('font-size'),
            font = el.find('h2').css('font-family'),
            topVal = el.find('h2').css('top'),
            leftVal = el.find('h2').css('left'),
            textDecoration = el.find('h2').css('text-decoration'),
            letterSpacing = el.find('h2').css('letter-spacing'),
            textAlign = el.find('h2').css('text-align'),*/
            

            //textDecoration = (textDecoration.indexOf("underline")> -1) ? "underline" : textDecoration;

            if (fontCustom != undefined && isNaN(fontCustom)) {
                fontStyle = '';
                var fontCustomName = "", 
                    fontsArray = (fontCustom.indexOf(",")) ? fontCustom.split(",") : fontsArray.push(fontCustom);
                for (i = 0; i < fontsArray.length; i++) {
                    if(fontsArray[i].indexOf(".")){
                        fontCustomName = fontsArray[i].split(".");
                        fontCustomName = fontCustomName[0];
                    }
                    var url = 'https://s3.amazonaws.com/xcelerate-us/assets/fonts/' + fontsArray[i];
                    fontStyle += (fontsArray[i] != undefined) ? ('@font-face {font-family: "' + fontCustomName + '"; src: url("' + url + '");}') : '';
                };
                // if(font.indexOf('FreigDisProMed'))
                //  fontStyle += ('@font-face {font-family:"FreigDisProMed"; src: url("https://s3.amazonaws.com/xcelerate-us/assets/fonts/FreigDisProMed.otf");}');
            }

            html = Mustache.render($("#bgtext-temp").html(), {
                url: imageDataOriginalSrc,
                imgWidth : imgWidth,
                imgHeight: imgHeight,
                text: textVal,
                tdStyle: tdStyle,
                h2Style: h2Style
                /*color: fontColor,
                fontSize:fontSize,
                fontStyle:fontStyle,
                textDecoration:textDecoration,
                letterSpacing:letterSpacing,
                textAlign:textAlign,
                font:font,
                top: topVal,
                left: leftVal*/
            });

            //console.log("bgtext:1512 >> "+html);

            var post = $.post('https://fileservice.crm.gabriels.net/htmlToImage', { width: imgWidth, data: html });
            post.done(function (data) {
                el.find('h2').data("text", textVal);
                /*el.find('h2').css("top", topVal);
                el.find('h2').css("left", leftVal);
                el.find('h2').css("letter-spacing", letterSpacing);
                el.find('h2').css("text-align", textAlign);
                el.find('h2').css("text-decoration", textDecoration);*/
                el.find('h2').attr("style",h2Style);
                el.find('td').attr("style",tdStyle);
                el.find('h2').empty();
                el.find('h2').css("display", 'none');
                el.find('img').attr('src', JSON.parse(data).Data);
            }).fail(function () {
                Growl.error({ title: 'Error', text: 'Failed to load preview' });
                modal.find(".js-cancel-edit").trigger('click');
            });
    };

    generateTemplate.generateBgImageText = function (el) {
        el.find('h2').css("display", 'block');

        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            imageDataOriginalSrc = el.find('img').data('original'),
            textVal = modal.find(".js-bgimagetext-text").val(),
            fontColor = el.find('h2').css('color'),
            fontSize = el.find('h2').css('font-size'),
            font = el.find('h2').css('font-family'),
            fontCustom = el.find('h2').data('fontCustom'),
            imgCurrentSrc = el.find('img').attr('src'),
            imgWidth = isNaN(parseInt(el.find('img').attr("width"))) ? 0 : parseInt(el.find('img').attr("width")),
            imgHeight = isNaN(parseInt(el.find('img').attr("height"))) ? 0 : parseInt(el.find('img').attr("height")),
            topVal =  el.find('h2').css('top'),
            leftVal =  el.find('h2').css('left'),
            fontStyle = false;

            if (fontCustom != undefined && isNaN(fontCustom)) {
                fontStyle = '';
                var fontCustomName = "", 
                    fontsArray = (fontCustom.indexOf(",")) ? fontCustom.split(",") : fontsArray.push(fontCustom);
                for (i = 0; i < fontsArray.length; i++) {
                    if(fontsArray[i].indexOf(".")){
                        fontCustomName = fontsArray[i].split(".");
                        fontCustomName = fontCustomName[0];
                    }
                    var url = 'https://s3.amazonaws.com/xcelerate-us/assets/fonts/' + fontsArray[i];
                    fontStyle += (fontsArray[i] != undefined) ? ('@font-face {font-family: "' + fontCustomName + '"; src: url("' + url + '");}') : '';
                };
                // if(font.indexOf('FreigDisProMed'))
                //  fontStyle += ('@font-face {font-family:"FreigDisProMed"; src: url("https://s3.amazonaws.com/xcelerate-us/assets/fonts/FreigDisProMed.otf");}');
            }
            
            var imgNewSelectedPath = api.getViewCache("imgfile");
            if(imgNewSelectedPath != null){
                if(imageDataOriginalSrc != imgNewSelectedPath){ 
                  el.find('img').data("original", imgNewSelectedPath);
                  imageDataOriginalSrc = el.find('img').data('original');
                }
            }

            html = Mustache.render($("#bgimagetext-temp").html(), {
                url: imageDataOriginalSrc,
                imgWidth : imgWidth,
                imgHeight: imgHeight,
                color: fontColor,
                fontSize:fontSize,
                font:font,
                fontStyle:fontStyle,
                text: textVal,
                top: topVal,
                left: leftVal
            });

           // console.log(html);

            var post = $.post('https://fileservice.crm.gabriels.net/htmlToImage', { width: imgWidth, data: html });
            post.done(function (data) {
                el.find('h2').data("text", textVal);
                el.find('h2').css("top", topVal);
                el.find('h2').css("left", leftVal);
                el.find('h2').empty();
                el.find('h2').css("display", 'none');
                el.find('img').attr('src', JSON.parse(data).Data);
            }).fail(function () {
                Growl.error({ title: 'Error', text: 'Failed to load preview' });
                modal.find(".js-cancel-edit").trigger('click');
            });

    };

    generateTemplate.generateVideoPreview = function (el) {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            imageURL, videoWidth = 540;

        var youtubeParser = function (url) {
            var regExp = /^.*((youtu.be\/)|(v\/)|(\/u\/\w\/)|(embed\/)|(watch\?))\??v?=?([^#\&\?]*).*/;
            var match = url.match(regExp);
            return (match && match[7].length == 11) ? match[7] : false;
        };

        //send in the html in order to generate video preview image
        var generatePreview = function (url) {
            html = Mustache.render($("#video-player").html(), {
                url: imageURL,
                width: videoWidth
            });
            var post = $.post('https://fileservice.crm.gabriels.net/htmlToImage', { width: videoWidth, data: html });
            post.done(function (data) {
                el.find('a').attr('href', videoURL);
                el.find('img').attr('src', JSON.parse(data).Data);
            }).fail(function () {
                Growl.error({ title: 'Error', text: 'Failed to load video preview' });
                modal.find(".js-cancel-edit").trigger('click');
            })
        }

        var videoURL = modal.find(".js-video-link").val();
        //Vimeo
        if (videoURL.indexOf("vimeo") != -1) {
            var regExp = /^.*(vimeo\.com\/)((channels\/[A-z]+\/)|(groups\/[A-z]+\/videos\/))?([0-9]+)/;
            var match = videoURL.match(regExp);

            if (match) {
                $.ajax({
                    type: 'GET',
                    url: 'https://vimeo.com/api/v2/video/' + match[5] + '.json',
                    jsonp: 'callback',
                    dataType: 'jsonp',
                    success: function (data) {
                        imageURL = data[0].thumbnail_large;
                        generatePreview(imageURL);
                    }
                });
            } else {
                Growl.error({ title: 'Error', text: 'Failed to load video preview' });
                modal.find(".js-cancel-edit").trigger('click');
            }
        };
        //YouTube
        if (videoURL.indexOf("youtu") != -1) {
            imageURL = 'https://i.ytimg.com/vi/' + youtubeParser(videoURL) + '/hqdefault.jpg';
            generatePreview(imageURL);
        };

        if (videoURL.indexOf("youtu") === -1 && videoURL.indexOf("vimeo") === -1) {
            Growl.error({ title: 'Error', text: 'Not a valid link' });
            modal.find(".js-cancel-edit").trigger('click');
        }
    };

    generateTemplate.saveMedia = function (el) {
        var me = this,
            modal = api.getViewCache("generateTemplate");
        var x = [], i = 0, options = {} ;

        modal.find('.js-media-item').each(function () {
            var available = $(this).find('input[type="checkbox"]').is(':checked'),
                condition = $(this).find('img').attr('alt'),
                link = $(this).find('input[type="text"]').val();
            switch(condition){
                case 'Rss':
                    available ? $.extend(options, {'rss': {'link': link}}) : $.extend(options, {'rss': false});
                break;
                case 'Facebook':
                    available ? $.extend(options, {'facebook': {'link': link}}) : $.extend(options, {'facebook': false});
                break;
                case 'Twitter':
                    available ? $.extend(options, {'twitter': {'link': link}}) : $.extend(options, {'twitter': false});
                break;
                case 'LinkedIn':
                    available ? $.extend(options, {'linkedin': {'link': link}}) : $.extend(options, {'linkedin': false});
                break;
                case 'Instagram':
                    available ? $.extend(options, {'instagram': {'link': link}}) : $.extend(options, {'instagram': false});
                break;
                case 'Pinterest':
                    available ? $.extend(options, {'pinterest': {'link': link}}) : $.extend(options, {'pinterest': false});
                break;
                case 'YouTube':
                    available ? $.extend(options, {'youtube': {'link': link}}) : $.extend(options, {'youtube': false});
                break;
                case 'Blog':
                    available ? $.extend(options, {'blog': {'link': link}}) : $.extend(options, {'blog': false});
                break;
                case 'Googleplus':
                    available ? $.extend(options, {'googleplus': {'link': link}}) : $.extend(options, {'googleplus': false});
                break;
                case 'Vimeo':
                    available ? $.extend(options, {'vimeo': {'link': link}}) : $.extend(options, {'vimeo': false});
                break;
            }
        });

        html = Mustache.render($("#media-default-section").html(), options);
        el.children('table').replaceWith(html);
    };

    generateTemplate.imageResizeInputEvents = function (event) {
        var me = this;

        templateStudio.imageResizeInputEvents(event, api.getViewCache("generateTemplate"), api.getViewCache("iframe"));
    };

    generateTemplate.generateImageURL = function (u, w, h) {
        var url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + w + '&H=' + h + '&Option=P&BestFit=true&ImageUrl=' + u;
        return url;
    };

    generateTemplate.generateImage = function (e, file, isSlideshowSection) {
        var me = this;
        var modal = api.getViewCache("generateTemplate");

        api.getUtilityServiceContext({}, function (result) {
            var uri = result.ServiceUrl + '/uploadpublic',
            token = result.Token,
            type = FileTypeEnum.MEDIA;
            imageContainer = modal.find(".js-image-container");

            var xmlHttpRequest = new XMLHttpRequest();
            xmlHttpRequest.onreadystatechange = function (e) {
                //we cant access status or most of the xmlHttpRequest data...

                if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                    try {
                        var message = JSON.parse(xmlHttpRequest.responseText);
                        console.log(message);
                        if (message.status) {
                            api.setViewCache("imgfile",message.Url);
                            var eleImg = me.createImageThumbnail(message, true, isSlideshowSection);
                            imageContainer.find("li").last().after(eleImg);
                            imageContainer.find("li img").last().on("load", function () {
                                imageContainer.find(".js-loader").remove();
                                Growl.success({ title: message.title, text: message.text });
                            });
                            //bind events after element has been created
                            me.editImageEvents();
                        }
                        else {
                            Growl.error({ title: message.title, text: message.text });
                        }
                    } catch (ex) {
                        console.log(ex);
                    }
                }
            };

            xmlHttpRequest.open("POST", uri, true);
            var formData = new FormData();
            formData.append("uploadedFile", file);
            formData.append("Token", token);
            formData.append("IdFileType", type);
            if (isSlideshowSection) {
                formData.append("Tag", api.getViewCache("tagSlide"));
            } else {
                formData.append("Tag", api.getViewCache("tag"));
            };
            formData.append("postMessageToParent", false);
            xmlHttpRequest.send(formData);
        });
    };

    generateTemplate.createImageThumbnail = function(ele, preload, slide){
        var selector = slide ? $(".js-slide-thumbnail") : $(".js-image-template"),
            thumbnail = Mustache.render(selector.html(), { 
            'preloader': preload, 
            'element': ele 
        });
        return thumbnail;
    };

    generateTemplate.deleteImage = function (event) {
        var id = $(event.currentTarget).attr("data-id");
        var el = $(event.currentTarget).closest('li');
        api.deleteFile({ "IdFile": id }, function (result) {
            if (result.Status) {
                el.remove();
                Growl.success({ title: "Deleted", text: "Image deleted" });
            }
        });
    };

    generateTemplate.loadSections = function(edit){ //load sections to the dom 
        var me = this, modal = api.getViewCache("generateTemplate"),
            sectionTypes = ['common', me.themeId, 'website-' + me.IdWebsite],
            i, sectionsHtmlString = '';

        //we load common sections, then template overrides, then website overrides 
        for (i = 0; i < sectionTypes.length; i++) {
            var htmlString = templateStudio.getSections(sectionTypes[i]);
            if (htmlString != null) {
                sectionsHtmlString += htmlString; 
            };
            if (sectionTypes.length-1 == i){
                modal.find(".js-modal-content").append(Mustache.render(sectionsHtmlString));
                //remove unused templates with available overrides
                modal.find(".js-template-section[override='true']").each(function () {
                    var priority = undefined;
                    //priority is undefined for templates from 'sections-common.txt'
                    //priorities are set to 1 and 2, 1 is the biggest
                    for (i=0; i<modal.find('[id="' + this.id + '"]').length; i++){
                        var currentPriority = parseInt(modal.find('[id="' + this.id + '"]')[i].getAttribute('priority'));
                        if (!isNaN(currentPriority)){
                            if (currentPriority < priority || priority == undefined){
                                priority = currentPriority;
                            }   
                        }
                    };
                    if (priority != undefined){
                        modal.find('[id="' + this.id + '"]:not([priority="'+priority+'"])').remove();
                    }
                });
                if (!edit) me.getTemplate(me.themeId);
            }
        };
    };

    generateTemplate.getTemplate = function (id) {
        var me = this, html = '',
            iframe = api.getViewCache("iframe");

        var generateTemplateParameters = function(){
            var params = me.agentData;

            var color = 'rgb(0,44,97)';                           //default color
            me.colors = [{'id': 533, 'color': 'rgb(192,51,49)' }, //mandy
                         {'id': 514, 'color': 'rgb(63,7,48)'}]    //cabernet

            me.colors.filter(function (obj) {
                if (obj.id == me.IdWebsite) color = obj.color
            });

            var agentDefaultSection = Mustache.render($("#agent-default-section").html(), me.agentData);
            me.agentSection.withoutTokens = jQuery.extend({}, me.agentData);
            me.agentSection.currentSelection = jQuery.extend({}, me.agentData);
            $.extend(params, { 
                'color': color, 
                'font': me.font,
                'TemplateHeaderLogo': api.getViewCache('agentData').TemplateHeaderLogo,
                'TemplateHeaderLogoDark': api.getViewCache('agentData').TemplateHeaderLogoDark,
                'agentDefaultSection': agentDefaultSection
            });

            return params
        };

        $.ajax({
            url: "/includes/templates/themes/" + id + ".txt?v=2.0.1",
            dataType: "text",
            async: false,
            success: function (data) {
                html = Mustache.render(data, generateTemplateParameters());
                templateStudio.insertIframeContent($(".js-edit-zone")[0], html);
                api.setViewCache("iframe", $(".js-edit-zone").contents());
            }
        });
    };

    return generateTemplate;
});
