define(["uimanager", "api", "config", "mustache", "ckeditor-jquery", "minicolors", "ellipsis", "templateStudio"], function (UIManager, api, config, Mustache) {

    var generateTemplate = {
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
        'editTemplateCKEeditor': '',
        'AgentEmail': '',
        'templatesList': '',
        'templateCreationMethod': '',
        'agents': '',
        'templateDetails': '',
        'generatedStepOne': false,
        'quickMessagesTable': '',
        'agentSection': {
            'currentSelection': '',
            'withTokens': '',
            'withoutTokens': ''
        }
    };
    $.extend(generateTemplate, templateStudio.config);

    generateTemplate.render = function (IdWebsite, el, leadDetails) {
        var me = this, modal,

        setVariables = function(){
            api.setViewCache("generateTemplate", modal);
            api.setViewCache("tag", "template_studio");
        };

        me.IdWebsite = IdWebsite;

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
        };
        api.getAgentsAllFields(callback);

        api.getAgentContactInfo({}, function (response) { 
            if (response.Status) { 
                me.agentData = response.Data.agentContactInfo;
            }
        });

        //remove any remaining sections from other templates
        $(".js-template-section").remove();

        modal = UIManager.loadModal('modal-template-lead', { "title": "Send email", "idContact": leadDetails.idContact, /*"agentName": leadDetails.agentName,*/ "leadEmail": leadDetails.email, "leadName": leadDetails.name, "defaultCC": "", "defaultBCC": ""}, null,
            function (formData, modalComplete) {
                var body = (modal.find(".js-modal-content").attr('creation-method')==2) ? me.editTemplateCKEeditor.getData() : api.getViewCache("iframe").find(".js-main").html();
                var leadContext = api.getViewCache("leadContext");
                var data = $.extend({ "body": body, "idcontacts": leadContext.IdContact }, formData)
                data.body = data.body.replace('../includes/images/agent-error.png', '{{AgentPhoto}}');
                if (modal.find(".js-subject").val()==''){
                    modal.find(".js-subject").validationEngine("showPrompt","Subject is required!","load")
                } else {

                    api.emailLeads($.extend({ "body": body}, data), function (result) {
                        if (result.Status) {
                            Growl.success({ title: "Success", text: "Email message sent"});
                            $("button.close").trigger('click');
                        } else {
                            Growl.error({ title: "Error", text: "Error sending email"});
                        }
                    });
                };
            }
        );

        setVariables();
        if (!modal.loaded) {}

        modal.modal("show");
        el.find(".icon-spinner").remove();
        modal.on('hidden.bs.modal', function () {
            el.find(".icon-spinner").remove();
        })
        me.chooseTheme();
    };

    // 1st Step
    generateTemplate.chooseTheme = function (){
        var me = this;
        var modal = api.getViewCache("generateTemplate");

        var loadCallback = $.proxy(function(result, callback) {
            callback({ "data": result });
        }, this);

        api.getLeadEmailContext(api.getViewCache("idLead"), function (result) {
            if (result){
                api.setViewCache("leadContext", result.Data.leadEmailContext);
            }
        });

        var currentTabStepOne = function(){
            return parseInt(modal.find(".js-step-one").attr('active-tab'));
        };

        var loadRowData = function (nRow, aData, column, ellipsis) {
            var buttons = "<a class='tip btn btn-green js-preview' title='Preview' data-id='"+aData.id+"'><i class='icon-eye-open'></i></a>" + 
                          "<a class='tip btn btn-blue js-select' title='Select' data-id='"+aData.id+"' subject='"+aData.subject+"''><i class='icon-arrow-right'></i></a>";
            $('td:eq('+column+')', nRow).html(buttons);
            if (ellipsis) $('td:eq(2)', nRow).html('<div class="ellipsis">'+aData.description+'</div>');
        };

        var bindButtonEvents = function(){
            modal.find(".js-preview").off().on('click', function(){
                me.showPreloader(true);
                modal.find(".js-placeholder").css("z-index", 1);
                var id = $(this).data('id');
                switch (currentTabStepOne()){
                    case 1:
                        var quickMessages = api.getViewCache("quickmessages");
                        for (i=0; i<quickMessages.length; i++){
                            if (quickMessages[i].id==id){
                                api.setViewCache("currentMessage", quickMessages[i]);
                                var renderedMessage = Mustache.render(api.getViewCache("currentMessage").description, api.getViewCache("leadContext"));
                                var html = me.getQuickMessageHtml("000", renderedMessage);
                                me.insertIframeContent(modal.find(".js-html-previev")[0], html);
                                me.showPreloader(false);
                            }
                        }
                    break;
                    case 2:
                        api.getTemplate({ IdEmailTemplate: id }, function(result){
                            var html = result.Data.template.Body;
                            me.insertIframeContent(modal.find(".js-html-previev")[0], html);
                            me.showPreloader(false);
                        });
                    break;
                    case 3:
                        var src = $(this).attr("preview-image");
                        if (src == undefined) {
                            modal.find(".js-placeholder").css("z-index", 2);
                        } else {
                            modal.find(".js-image-preview").attr("src", src);
                        };
                        me.showPreloader(false);
                    break;
                };
                return false;
            });
            modal.find(".js-select").off().on('click', function(){
                modal.find(".js-step-two").attr("active-tab", 1);
                api.setViewCache("subject",$(this).attr('subject'));
                me.customizeTemplate(currentTabStepOne(), $(this).data('id'));
                return false;
            });
        };

        if (!me.generatedStepOne){
            me.showPreloader(true);
            me.quickMessagesTable = $(".js-quick-messages table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No predefined messages found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"p>",
                "ajax": function (data, callback) {
                    $.getJSON("/includes/templates/quickmessages/components/quick-messages.json?v=" + APP_VERSION, function(data){
                        api.setViewCache("quickmessages", data);
                        callback({ "data": data });
                        bindButtonEvents();
                        me.showPreloader(false);
                    });
                },
                "columns": [
                    { "data": "name", "width": "200px" },
                    { "data": "subject", "width": "250px" },
                    { "data": "description" },
                    { "data": null, "width": "110px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2, 3] },
                    { "className": "ellipsed", "targets": [2] }
                ],
                "rowCallback": function (nRow, aData) {
                    loadRowData(nRow, aData, 3, true);
                }
            });

            me.quickMessagesTable.on('init.dt', function ( e, settings, json, xhr ) {
                //TODO:rdumitrescu remove timeout and find a better solution
                setTimeout(function(){ modal.find(".ellipsis").dotdotdot(); }, 100);
            });

            me.quickMessagesTable.on('draw.dt', function () {
                modal.find(".ellipsis").dotdotdot();
                bindButtonEvents();
            });

            me.quickMessagesTable.on('page.dt', function () {
                setTimeout(function(){ 
                    bindButtonEvents();
                    modal.find(".ellipsis").dotdotdot();
                }, 100);
            });

            api.getTemplates({ Type: 20 }, function (response) {
                //var isAdminMode = (api.getUserType() == "Broker");
                if (response.Status) {
                    var existingTemplates = response.Data.templates;
                    modal.find(".js-layouts-wrapper").append(Mustache.render($('.js-existing-templates').html(),{"templates": existingTemplates})); 
                    bindButtonEvents();
                }
            });                   

            api.getThemes({ Section: "lead" }, function (response) {
                me.themes = response.Data.themes;
                $(".js-themes-placeholder").replaceWith(Mustache.render($('.js-theme-thumbnail').html(), { "themes": me.themes }));
                bindButtonEvents();
            });

            me.generatedStepOne = true;
        };

        var doneTypingInterval = 200;
        var timer = setTimeout(function () { return true; }, 1);
        api.setViewCache("timer", timer);

        //search themes
        modal.find(".js-search").off('keyup').on('keyup', function(){
            var name = $(this).val().toLowerCase();
            //searching existing templates and theme library
            modal.find(".js-theme h5").each(function(){ 
                var id = $(this).data("id");
                ($(this).text().toLowerCase().indexOf(name) !== -1) ? modal.find(".js-theme[data-id=" + id + "]").show() : modal.find(".js-theme[data-id=" + id + "]").hide();
            });
            //searching quick messages
            if (api.getViewCache("timer")) clearTimeout(api.getViewCache("timer"));
            var value = this.value;
            timer = setTimeout(function () {
                me.quickMessagesTable.search(name).draw();
                modal.find(".ellipsis").dotdotdot();
                bindButtonEvents();
            }, doneTypingInterval);
            api.setViewCache("timer", timer);
        });

        //collapse panel when we don't have enough space to display the information
        modal.find(".js-collapse").off('click').on('click', function () {
            ($(this).parent().hasClass("open")) ? $(this).parent().removeClass("open") : $(this).parent().addClass("open");
        });

        //Tabs
        modal.find(".js-tab").off('click').on('click', function(){
            var currentIframe =  modal.find('iframe:visible'),
                activeTabNumber = $(this).attr("tab-number"),
                step = modal.find(".js-modal-content").attr('step'),
                creationMethod = modal.find(".js-modal-content").attr('creation-method');
            
            //Step 1 
            if (step == 1){
                modal.find(".js-step-one").attr("active-tab", activeTabNumber);
                modal.find(".js-modal-content").attr("creation-method", activeTabNumber);
            } else {
            //Step 2 
                modal.find(".js-step-two").attr("active-tab", activeTabNumber);
                if (activeTabNumber==2){
                    //Preview Tab
                    modal.find(".js-preview-big iframe").empty();
                    if (creationMethod == 2){
                        //from existing templates
                        me.insertIframeContent(modal.find(".js-preview-big iframe")[0], me.editTemplateCKEeditor.getData());
                    } else {
                        //quick message and theme library
                        me.insertIframeContent(modal.find(".js-preview-big iframe")[0], currentIframe.contents().find("html").html());
                    };
                };
            };
        });

        api.getAgentContactInfo({}, function (response) {
            if (response.Status) {
                api.setViewCache('agentData', response.Data.agentContactInfo);
            }
        });
    };

    // 2nd Step
    generateTemplate.customizeTemplate = function(type, id, subject){
        //3rd step main actions
        var modal = api.getViewCache("generateTemplate"),
            me = this, html,
            backButton = modal.find(".js-back");

        var insertIframeHtml = function(el, html){
            me.insertIframeContent(el[0], html);

            //we store iframe content for future use 
            api.setViewCache("iframe", el.contents());
        };

        switch(type){
            case 1:
                //quick message
                //TODO: rdumitrescu this is duplicated, move to one place
                var quickMessages = api.getViewCache("quickmessages");
                for (i=0; i<quickMessages.length; i++){
                    if (quickMessages[i].id==id){
                        api.setViewCache("currentMessage", quickMessages[i]);
                        var renderedMessage = Mustache.render(api.getViewCache("currentMessage").description, api.getViewCache("leadContext"));
                        var html = me.getQuickMessageHtml("000", renderedMessage);
                        insertIframeHtml(modal.find(".js-messages-edit iframe"), html);
                        me.loadSections(false);
                        me.bindEditableEvents(api.getViewCache("iframe").find(".js-editable-section"), iframe);
                        me.bindSectionEvents();
                    }
                }
            break;
            case 2:
            //choose layout
                api.getTemplate({ IdEmailTemplate: id }, function (response) {
                    if (response.Status) {
                        me.templateDetails = response.Data.template;
                        var body = Mustache.render(me.templateDetails.Body, api.getViewCache("leadContext"));
                        if (me.editTemplateCKEeditor == '') {
                            me.editTemplateCKEeditor = CKEDITOR.replace("existing-template-editor", { customConfig: '../ckeditor/config_generate-template.js'});
                            me.editTemplateCKEeditor.setData(body);

                            //the CKEditor does not have a method in order to dinamically change height
                            me.editTemplateCKEeditor.on('instanceReady', function(){
                                $("#cke_1_contents").css("height", 600);
                            });
                        } else {
                            me.editTemplateCKEeditor.setData(body);
                        };
                    }
                });
            break;
            case 3:
            //choose theme
                me.themeId = id;
                //html = me.getTemplate(id);
                //we have two fonts: one from theme and one from the client - the one from the client has the priority
                 me.font = (me.themeId == "000") ?
                    templateStudio.getThemeFont([getObjectById(me.clientsFont, api.getViewCache("IdWebsite")).font], me.font) :
                    templateStudio.getThemeFont([getObjectById(me.themes, id).font, getObjectById(me.clientsFont, api.getViewCache("IdWebsite")).font], me.font);

                me.button.default.font = me.font;

                var iframe = modal.find('.js-themes-edit iframe').contents();
                api.setViewCache("iframe", iframe);

                //modal.find(".js-themes-edit iframe");
                me.loadSections(false);
                var iframe = api.getViewCache("iframe");
                //bind events
                me.bindEditableEvents(api.getViewCache("iframe").find(".js-editable-section"), iframe);
                me.bindSectionEvents();
                me.fillEmpty();
            break;
        };

        modal.find(".js-subject").val(api.getViewCache("subject"));

        modal.find(".js-modal-content").attr("step", 2);
        backButton.on('click', function(){
            modal.find(".js-modal-content").attr("step", 1);
            //step 1 actions
            me.chooseTheme();
        });
    };

    generateTemplate.insertIframeContent = function(targetIframe, html){
        var document = targetIframe.contentWindow.document;

        document.open();
        document.write(html);
        document.close();
    };

    generateTemplate.bindSectionEvents = function (dropzone){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            el = modal.find(".js-drag-add"),                  //this element will be dragged from outside the template and dropped inside - new content
            iframe = api.getViewCache('iframe'),
            dropZone = (dropzone === undefined) ? iframe.find(".js-drop-item") : iframe.find(dropzone), // this is used as a target/reference for the newly created content
            movedEl;
        
        //the drag events from jquery UI didn't have the proper behavior so we need to use native drag and drop events
        el.on('dragstart', function (event) {
            event.originalEvent.dataTransfer.setData('application/node type', this); //Firefox requires that dataTransfer is set before the drag event is fired
            me.dragType = $(event.currentTarget).attr("type"); //type is used for the drop event where we need to know what type of content to add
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
            if (me.preview === false){
                me.dragEl = $(event.currentTarget).addClass('js-new-dropped');
                me.dragType = 'reposition';
            }
        });

        dropZone.on('dragend', function (event) {
            if (me.preview === false){
                api.getViewCache("iframe").find(".js-placeholder").remove();
                event.preventDefault();
            }
        });
    };

    generateTemplate.dragEvent = function(ev){
        var me = this;
        var p = api.getViewCache("iframe").find(".js-placeholder");
        var c = api.getViewCache("iframe").find('.js-drop-zone'); //the drop container is vertical aligned in the middle; we need to take this in consideration 
        var e = $(ev.currentTarget).find(".js-editable-section");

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

    generateTemplate.dropEvent = function(ev, type, movedEl, empty){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            placeholder = (empty) ? api.getViewCache("iframe").find(".js-no-content") : api.getViewCache("iframe").find(".js-placeholder"),
            targetPlace = (empty) ? placeholder : placeholder.closest(".js-drop-item"),
            html = '', d, 
            w = me.listingSettings[0].width,
            h = me.listingSettings[0].height,
            c = me.listingSettings[0].width + 10;

        var template = "#"+type;
        switch (type){
            case "multiple-listings-new":
                html = Mustache.render($(template).html(), {
                    // we add three images as default
                    'images': [{ container: c, width: w, height: h, number: 1 },
                               { container: c, width: w, height: h, number: 2 },
                               { container: c, width: w, height: h, number: 3 }],
                    'font': me.font
                });
                break;
            case "reposition":
                html = (movedEl !== undefined) ? movedEl : html;
                break;
            case "agent-new":
                var agent = api.getViewCache("agents")[0];
                $.extend(agent, { 
                    'showOfficeInformation': me.showOfficeInformation                           
                });
                me.agentSection.currentSelection = jQuery.extend({}, agent);
                me.agentSection.withTokens = jQuery.extend({}, agent);
                api.setViewCache('selectedAgent', agent);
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
                    'youtube':   {link: ''}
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

    generateTemplate.blueEditWrapper = function(el){
        el.append(Mustache.render($(".js-blue-wrapper").html()));
    };

    generateTemplate.fillEmpty = function(){
        var me = this;
        var placeholder = '<tr class="js-no-content"><td><div class="nocontent-placeholder">Drop content here</div></td></tr>'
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

    generateTemplate.showPreloader = function(show){
        var target = api.getViewCache("generateTemplate").find(".js-modal-body");

        show ? target.attr("overlay", true) : target.attr("overlay", false);
    };

    generateTemplate.previewTemplate = function(state){
        var modal = api.getViewCache("generateTemplate");
        var me = this;

        if (state == 'preview'){
            modal.find(".js-step-three").attr("preview", true);
            me.preview = true;
            //close any edit section
            modal.find(".js-cancel-edit").trigger('click');
        } else {
            me.preview = false;
            modal.find(".js-step-three").removeAttr("preview");
        }
    };

    generateTemplate.bindEditableEvents = function(mainEl, iframe){
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = api.getViewCache('iframe');

        mainEl.on("mouseenter", function(){
            if (me.editSectionActive === false && me.preview === false){
                me.blueEditWrapper($(this));
            }
        });

        mainEl.on("mouseleave", function(){
            if (me.editSectionActive === false && me.preview === false){
                iframe.find(".js-edit-container").remove();
            }
        });

        mainEl.on("click", ".js-edit-section", function() {
            if (!modal.find('.js-panel-edit').hasClass('visible')){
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
                switch (type){
                    case "image": 
                        me.editImage(el, add);
                    break;
                    case "text": 
                        me.editText(el, add);
                    break;
                    case "image-text": 
                        me.editImageText(el, add);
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

        mainEl.on("click", ".js-delete-section", function() {
            var el = $(this).closest(".js-drop-item");
            el.remove();
            me.fillEmpty();
        });
    };

    generateTemplate.closeEditZone =  function (el){
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = api.getViewCache("iframe");

        el.removeClass("active");
        me.showEditSection(false);
        me.editSectionActive = false;
        iframe.find(".js-edit-container").remove();
    };

    generateTemplate.showEditSection =  function (open){
        var modal = api.getViewCache("generateTemplate");
        (open == true) ? modal.find(".js-panel-edit").addClass("visible") : modal.find(".js-panel-edit").removeClass("visible");
    };

    generateTemplate.editImage = function (el, add, avoid){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var img = el.find("img");
        templateStudio.config.currentImage.currentWidth = img.width();
        templateStudio.config.currentImage.currentHeight = img.height();
        templateStudio.config.currentImage.currentPadding = img.closest('td').css("padding");

        //default attributes before editing
        me.imageSection = {
            'width':    el.find('img').width(),
            'height':   el.find('img').height(),
            'padding':  el.find('td').css('padding'),
            'href':     el.find('a').attr("href") != "javascript:void(0);" ? el.find('a').attr("href") : '',
            'src':      el.find('img').attr("src"),
            'color':    el.find("td")[0].style.backgroundColor
        }

        modal.find(".js-edit-placeholder").append(Mustache.render($("#image-edit").html(), me.imageSection));
        modal.find(".js-edit-info").tooltip();
        modal.find(".js-color-picker").minicolors({
            control: 'hue',
            format: 'rgb'
        }).on('change', function(){
            el.find("td")[0].style.backgroundColor = $(this).val();
        });

        var createEle = $.proxy(this.createEle, this);
        api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: api.getViewCache("tag") }, function (response) {
            if (response.Status) {
                var result = response.Data.files;
                var imgArr = '';
                result.forEach(function (ele, ind) {
                    imgArr += createEle(ele);
                });
                $($.parseHTML(imgArr)).insertAfter(modal.find(".js-dotted"));

                //bind events after elements have been created
                me.editImageEvents();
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

        if (!avoid) me.cancelSaveEvents('image', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editImageEvents = function () {
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        modal.find('.js-select-photo').off('click').on('click', function (event) {
            var id = $(event.currentTarget).attr("data-id"),
                el = iframe.find(".js-editable-section.active"),
                newImg = $(this).closest('li').find('img'),
                table = el.find('img').closest('table'),
                oldImg = table.find("img"),
                imageWidth = templateStudio.imageGetNaturalWidth(newImg);

            //reset image aspect ratio
            templateStudio.config.imageAspectRatio = '';

            //set new attributes to the image
            var actualAvailableWidth = table.width() - templateStudio.paddingProcessor(templateStudio.config.currentImage.currentPadding);
            var actualAvailableHeight = table.height() - templateStudio.paddingProcessor(templateStudio.config.currentImage.currentPadding);
            var width = (imageWidth < actualAvailableHeight) ? imageWidth : actualAvailableWidth;
            oldImg.attr({ 'src': newImg.attr("src"), 'name': newImg.attr("name"), 'width': width, 'height': '' });

            //update width and height size on the right panel
            var padding = (templateStudio.config.currentImage.currentPadding != undefined) ? templateStudio.config.currentImage.currentPadding : "0px"
            templateStudio.imageUpdatePanelValues(width, oldImg.height(), modal);
            templateStudio.config.currentImage = {
                currentHeight: oldImg.height(),
                currentWidth: width,
                currentPadding: padding
            };
        });

        modal.find('.js-delete-photo').off('click').on('click', function(event){
            me.deleteImage(event);
        });

        //change image width or height
        modal.find('.js-image-size').off('click').on('focus keyup blur', function(event) {
            me.imageResizeInputEvents(event);
        });

        modal.find('.js-advanced').off('click').on('click', function(){
            modal.find(".js-advanced-panel").slideToggle("fast");
            $(this).hide();
        });
    };

    generateTemplate.editText = function(mainEl, add, avoid){
        var me = this,
            el = mainEl.find('td'),
            modal = api.getViewCache("generateTemplate"),
            originalHtml = mainEl.html(),
            template = "#text-edit";

        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            'html' : el.html()
        }));

        //preview text inside iframe
        CKEDITOR.once('instanceCreated', function(e){
            me.CKEeditor = e.editor;
            e.editor.on('change', function(ev){
                el.html(ev.editor.getData());
            });
        });

        //set the CKE editor
        CKEDITOR.replace("textarea-edit", { customConfig: '../ckeditor/config_generate-template.js'});

        if (!avoid) me.cancelSaveEvents('text', el, originalHtml, add);
    };

    generateTemplate.editImageText = function(mainEl, add){
        var me = this,
            el = mainEl.find('td'),
            modal = api.getViewCache("generateTemplate"),
            originalHtml = mainEl.html(),
            img = mainEl.find(".js-image-section"),
            text = mainEl.find(".js-text-section");

        //add coresponding setting for each section on the right panel
        me.imageTextLayoutOptions();
        me.editImage(img, null, true);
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

    generateTemplate.editListing = function(mainEl, add){
    //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var template = "#listing-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {}));
        me.handleListingLayouts(mainEl);

        me.cancelSaveEvents('listing', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editAgent = function (mainEl, add) {
        //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        if (add) { me.showOfficeInformation = true };
        me.editAgentCommon('#agent-default-section', false);
        me.cancelSaveEvents('agent', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editAgentCommon = function(id, text){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe"),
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

    generateTemplate.agentDataGeneration = function(obj, template){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            html = '', brokerAddress = '';

        $.extend(obj, {'font': me.font});
        html = Mustache.render($(template).html(), obj);
        return html;
    };

    generateTemplate.editMedia = function(mainEl, add){
    //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var x = [], i = 0,
            url = 'https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icons/socialmedia/',
            a = ["Rss", "Facebook", "Twitter", "LinkedIn", "Instagram", "Pinterest", "YouTube"],
            b = ["icon_rss.png", "icon_facebook.png", "icon_twitter.png", "icon_linkedin.png", "icon_instagram.png", "icon_pinterest.png", "icon_youtube.png"];

        for (i=0; i<a.length; i++){
            x[i] = { img: url + b[i], name: a[i], link: '', checked: ''};

            mainEl.find('.js-item').each(function(){
                if (a[i] == $(this).find('img').attr('alt')){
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

    generateTemplate.editVideo = function(mainEl, add){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var template = "#video-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            link: ''
        }));

        me.cancelSaveEvents('video', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editDivider = function(mainEl, add){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var border = mainEl.find(".js-border");
        var edit = (border.length > 0);

        var borderType = [{name: 'Solid', selected: "selected"}, {name: 'Dashed', selected: false}, {name: 'Dotted', selected: false}];
        if (edit){
            for (i=0; i<borderType.length; i++){
                borderType[i].selected = false;
                if (borderType[i].name.toLowerCase() == border.css("border-top-style")){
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
        }).on('change', function(){
            border.css("border-top-color", $(this).val());
        });

        modal.find(".js-divider-type").on('change', function(){
             border.css("border-top-style", $(this).val());
        });

        modal.find(".js-change-size").on('change', function(){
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
            { 'type': "calendar", 'name': "Calendar Event", 'selected': buttonType == 'calendar'},
            { 'type': "file",     'name': "File",           'selected': buttonType == 'file'}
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

        if (buttonType == 'file' && !add) {
            modal.find(".js-button-linkvalue").hide();
            modal.find(".js-open-blank").hide();
            modal.find(".js-calendar-form").parent().hide();
            modal.find(".js-files").show();
            me.buttonFileUpload(button);
        };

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
                    modal.find(".js-files").hide();
                break
                case "email":
                    modal.find(".js-open-blank").show();
                    modal.find(".js-button-linkvalue").val("").attr("placeholder", "johnsmith@crm.com");
                    modal.find(".js-button-linkvalue").show();
                    modal.find(".js-calendar-form").parent().hide();
                    modal.find(".js-files").hide();
                break;
                case "calendar":
                    modal.find(".js-button-linkvalue").hide();
                    modal.find(".js-open-blank").hide();
                    modal.find(".js-calendar-form").parent().show();
                    modal.find(".js-files").hide();
                    /*modal.find(".js-calendar-date").datetimepicker({
                        format: "mm/dd/yyyy",
                    });*/
                    //modal.find(".js-calendar-date").val('2017-05-17');
                    //$.fullCalendar.formatDate(new Date(), "yyyy-MM-dd");
                break;
                case "file":
                    modal.find(".js-button-linkvalue").hide();
                    modal.find(".js-open-blank").hide();
                    modal.find(".js-calendar-form").parent().hide();
                    modal.find(".js-files").show();
                    me.buttonFileUpload(button);
                break;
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

    generateTemplate.buttonFileUpload = function(button){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        api.setViewCache("selectedFile",{"IdParentFile":0});

        //permission level is the same as  'start folder' folders id - depending on who logged in, that user will have access to 
        // his own folder tree that starts from 'start folder'(agents or office or broker folder), and any node in it will have 
        // level in parents array or will be a 'start folder' (as agents, office or broker) id.
        var isAgentAccount = (api.getUserRecordType() == "Agent");
        var isCorporateAccount = (api.getUserRecordType() == "Virtual");
        var isOfficeAccount = (api.getUserRecordType() == "Broker");

        var level = "0";

        if (isOfficeAccount) {
            level = "20";
        } else if (isCorporateAccount) {
            level = "10";
        } else if (isAgentAccount) {
            level = "30";
        };

        api.setViewCache("level", level); //setting it for custom menu logic
        //api.setViewCache("selectedPathId", 0); // used to upload in particular path //GaneshKumar
        var customMenu = function (node) {
            var Now = function () {
                var date = new Date();
                var hours = date.getHours();
                var ampm = "AM";
                if (hours >= 12) {
                    ampm = "PM";
                    hours = hours - 12;
                }
                hours = ((hours < 10) ? "0" : "") + hours;

                return ((date.getDate() < 10) ? "0" : "") + date.getDate() + "/" + (((date.getMonth() + 1) < 10) ? "0" : "") + (date.getMonth() + 1) + "/" + date.getFullYear() + " " + hours + ":" + ((date.getMinutes() < 10) ? "0" : "") + date.getMinutes() + ":" + ((date.getSeconds() < 10) ? "0" : "") + date.getSeconds() + " " + ampm;
            };
            var items = {
                "create": {
                    "label": "New Folder",
                    "action": function (data) {
                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        if (obj.type == "folder") {
                            var testdata = { "id": "", "type": "folder", "IdFile": "", "FileName": "New Folder", "Url": "", "DateCreated": Now(), "FileType": "folder" };
                            inst.create_node(obj, testdata, "last", function (new_node) {
                                setTimeout(function () { inst.edit(new_node); }, 0);
                            });
                        }
                    }
                },
                "cut": {
                    "label": "Cut",
                    "action": function (data) {
                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        inst.cut(obj);
                    }
                },
                "copy": {
                    "label": "Copy",
                    "action": function (data) {

                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        //api.pasteFile() goes here
                        inst.copy(obj);
                    }
                },
                "paste": {
                    "label": "Paste",
                    "action": function (data) {

                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        //api.pasteFile() goes here
                        inst.paste(obj);
                    }
                },

                "remove": {
                    "label": "Remove",
                    "action": function (data) {
                        var inst = $.jstree.reference(data.reference), obj = inst.get_node(data.reference);
                        api.deleteFile({ IdFile: obj.original.IdFile }, function (result) {
                            UIManager.promptResult(result, "Delete File");

                            if (result.Status) inst.delete_node(obj);
                        });
                    }
                },
                "rename": {
                    "separator_before": false,
                    "separator_after": false,
                    "label": "Rename",
                    "action": function (data) {
                        var inst = $.jstree.reference(data.reference)
                        inst.edit(node);                      
                    }
                
                }
            };


            if (node.children.length != 0) {
                delete items.remove;
            }
            if (node.type !== "folder") {
                delete items.create;
                delete items.paste;
            }
            var level = api.getViewCache("level");

            /*
            root cannot be modified
           
            */
            console.log(node.parents);

            if ($.inArray(level, node.parents) == -1 && node.id != level) {

                delete items.create;
                delete items.paste;
                delete items.cut;
                delete items.remove;
                delete items.rename;
            }


            if (node.id == level || (node.id == "15" && level == "10")) {
                items = { "create": items.create,
                    "paste": items.paste,
                    "rename":items.rename
                };
            }

            var rootfolders = ["0", "10", "20", "30"];

            var index = $.inArray(level, rootfolders);
            rootfolders.splice(index, 1);
            console.log(rootfolders);
            if ($.inArray(node.id, rootfolders) > -1) {
                items = {};
            }

            return items;
        };

        modal.find('.js-available-files').jstree({
            "core": {
                "animation": 0,
                "check_callback": function (operation, node, parent, position, more) {
                   
                    if (operation === "move_node" || operation === "copy_node") {

                        if (parent.type !== "folder") {
                            return false;
                            // prevent moving a file into non-folder element
                        }
                        if (node.id == "10" ||
                        node.id == "20" ||
                        node.id == "30") return false;
                    }
                    if (operation === "move_node") {
                        if (!(parent.id == level || $.inArray(level, parent.parents) != -1)) return false;
                        if ($.inArray(level, node.parents) == -1) return false;
                    }

                    if (operation === "copy_node") {
                        if (!(parent.id == level || $.inArray(level, parent.parents) != -1)) return false;
                    }
                    if (operation === "move_node" || operation === "copy_node") {
                        
                        if (!more.dnd) {
                            var params = { IdParentFile: parent.original.IdFile, IdFile: node.id, FileName: node.text };
                            console.log(params);
                            api.updateFile(params, function (result) {
                                if (result.Status) {
                                    node.original.parent = parent.id;
                                }
                                return result.Status;
                            });
                        }
                    }

                    return true; // allow everything else
                },

                "data": function (obj, cb) {
                    api.getPublicFiles({ IdFileType: FileTypeEnum.DOCUMENT }, function (response) {
                        if (response.Status) {
                            //api.setViewCache("documents", result);
                            var result = response.Data.files;
                            var rootName = response.Data.root;
                            //console.log(rootName);

                            result = api.getViewCache("addon").addDefaultFolders(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName);

                            var managerFolder = api.getViewCache("addon").getManagerFolder();
                            if (managerFolder != null) {
                                result.splice(2, 0, managerFolder);
                            }

                            cb.call(this, result);
                        }
                    });
                },
                "multiple": true //enable multi select
            },
            "contextmenu": { "items": customMenu },
            "types": {
                "image": { "icon": "icon-picture" },
                "folder": { "icon": "icon-folder-close" },
                "document": { "icon": "icon-file-alt" }
            },
            //                "sort": function (a, b) {
            //                    return (this.get_node(a).IdFile > this.get_node(b).IdFile) ? 1 : -1;
            //                },
            //                "plugins": ["contextmenu", "dnd", "types", "wholerow", "sort"]
            "plugins": ["contextmenu", "dnd", "types", "wholerow", "search",]
        });

        //related UI change on #fileDetail
        modal.find('.js-available-files').on("changed.jstree", function (e, data) {
            console.log("here");
            if (data.selected.length == 0 || data.selected == "fileroot") {
                //$("#fileDetail").html("");
            } else {
                var ele = {};
                var selected = data.instance.get_node(data.selected[0]).original;
                api.setViewCache("selectedFile",{"IdParentFile":(selected.type !== "folder") ? selected.parent : selected.IdFile}); 
                modal.find('input[name="IdParentFile"]').val(api.getViewCache("selectedFile").IdParentFile);
                ele.FileName = selected.FileName;
                if (ele.Url !== "") {
                    button.attr("href", selected.Url).attr("target","_blank");
                };
            }
        }).on("rename_node.jstree", function (e, data) {
            console.log(e);
            console.log(data);
           
            if (data.text == "") {
                return;
            }

            var IdParentFile = data.instance.get_node(data.node.parents[0]).original.IdFile;
            console.log(data.node.original.IdFile);
            if (data.node.original.IdFile=="") {
                
                api.createFolder({ IdFileType: FileTypeEnum.DOCUMENT, FileName: data.text, IdParentFile: IdParentFile }, function (response) {
                    if (response.Status) {
                        var result = response.Data.idFile;
                        Growl.success({
                            title: "New Folder",
                            text: "Success Create New Folder"
                        });
                        data.node.original.IdFile = result;
                        data.node.original.FileName = data.text;
                        data.node.original.Url = "";
                    } else {
                        Growl.error({
                            title: "New Folder",
                            text: "Create new folder failed. Please retry."
                        });
                    }
                });
            }
            else {

                var params = { IdParentFile: IdParentFile, IdFile: data.node.id, FileName: data.text };
                console.log(params);
                api.updateFile(params, function (result) {
                    if (result.Status) {
                        data.node.original.FileName = data.text;
                        var ele = {};
                        ele.FileName = data.node.original.FileName;
                        if (ele.Url !== "") ele.Url = data.node.original.Url;
                        ele.DateCreated = data.node.original.DateCreated;
                        var html = Mustache.render($("#file_detail").text(), ele);
                        $("#fileDetail").html(html);
                        Growl.success({
                            title: "Rename " + (data.node.type == "folder" ? "Folder":"File"),
                            text: "Success Rename " + (data.node.type == "folder" ? "Folder" : "File")
                        });
                    } else{
                        Growl.error({
                            title: "Rename " + data.node.type == "folder" ? "Folder" : "File",
                            text: ("Rename " + data.node.type == "folder" ? "Folder" : "File") + " failed.Please retry."
                        });
                    }
                    
                });
            }
            
        });

        var fileManagerDefaults = {
            IdFileType: 11,
            fileTypes: null
        };

        api.getUtilityServiceContext({}, function (result) {
            fileManagerContext = $.extend({}, fileManagerDefaults, result);
            modal.find(".js-upload-file").attr("action", fileManagerContext.ServiceUrl + "/uploadpublicmulti");
            modal.find('input[name="IdParentFile"]').val(api.getViewCache("selectedFile").IdParentFile);
            modal.find('input[name="Token"]').val(fileManagerContext.Token);
            modal.find('input[name="IdFileType"]').val(fileManagerContext.IdFileType);

            modal.on("change", "input[type='file']", function (e) {
                var typesPrompt = "The file type is not supported."
                var isMac = (navigator.platform.toLowerCase().indexOf('mac') != -1);
                $.each(e.target.files, function (key, value) {
                    console.log(value);
                   
                    var extension = (/[.]/.exec(value.name)) ? /[^.]+$/.exec(value.name) : undefined;
                    console.log(extension);
                    if (extension) {
                        isInvalidType = ($.inArray(extension[0], ['txt', 'jpeg', 'jpg', 'gif', 'png', 'bmp', 'pdf', 'doc', 'docx', 'xlsx', 'xls', 'csv', 'eps','psd','xml', 'msg','pptx', 'ppt','indd','vcf']) == -1);
                    }                        

                    if (isInvalidType) {
                        modal.find(".error").html(typesPrompt).css('color','red').show();
                        $("input[type = 'file']").val("");
                        $.uniform.update();
                        modal.find(".js-upload-btn").hide();
                    } else {
                        // modal.find(".error").hide();
                        var appendMsg = ($("input:file")[0].files.length > 1) ? " Files selected." : " File selected."
                        modal.find(".error").html($("input:file")[0].files.length + appendMsg).css('color','#337ca1').show();
                        modal.find(".js-upload-btn").show();
                        modal.find(".js-upload-btn").on('click', function(){
                            modal.find(".js-upload-file")[0].submit();
                            $.jstree.reference('.js-available-files').refresh();
                        })
                    }
                });
            });
        });
    };

    generateTemplate.rgb2hex = function(rgb) {
        rgb = rgb.match(/^rgb\((\d+),\s*(\d+),\s*(\d+)\)$/);
        function hex(x) {
            return ("0" + parseInt(x).toString(16)).slice(-2);
        }
        return "#" + hex(rgb[1]) + hex(rgb[2]) + hex(rgb[3]);
    };

    generateTemplate.editCustom = function(mainEl, add){
        var me = this,
            options = { 
                'me' : me,
                'modal' : api.getViewCache("generateTemplate"),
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

    generateTemplate.handleListingLayouts = function (mainEl){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe"),
            listings = mainEl.find(".js-listing"),
            currentSelection,
            editZone = iframe.find(".js-editable-section.active");

        me.ln = listings.length; //listings number
        me.lastListing = mainEl.find(".js-listing:last-child");

        // if the desired number of listings is smaller than the available hidden and visible listings we should add a new template (see #listing-new)
        modal.find(".js-listing-layout").on('click', function(){
            var n = parseInt($(this).attr("number")); //x is the number of desired listings
            if (n > me.ln){
                var addListing = function(i, w, h, p){
                    var html = '';
                    for (j=1; j<=i; j++){
                        html += Mustache.render($("#listing-new-predefined").html(), { 
                            listing : { width: w, height: h, number: me.ln + j, container: w + p * 2, padding: p} 
                        });
                    }
                    me.ln += i;
                    me.lastListing.after(html);
                }
                //e.g when the user selects the layout with 3 listings and we have only 2 available on the template, we need do add 1 more
                var i = n - me.ln;
                switch (n){
                    case 2: 
                        addListing(i, me.listingSettings[1].containerWidth, me.listingSettings[1].padding);
                    break;
                    case 3: 
                        addListing(i, me.listingSettings[0].containerWidth, me.listingSettings[0].padding);
                    break;
                };
            };
            me.active(this, '.js-listing-layout');
            switch (n){
                //total width 520px
                case 1: 
                    me.selectiveDeletion('hideShow', '.js-listing-number',                      [true , false, false], false); //hide $('.js-listing-number')[1] and [2]
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true , false, false], true );
                    me.changeListingSize(me.listingSettings[2]);
                    me.listingsNumber = 1;
                break;
                case 2: 
                    me.selectiveDeletion('hideShow', '.js-listing-number',                      [true , true , false], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true , true , false], true );
                    me.changeListingSize(me.listingSettings[1]);
                    me.listingsNumber = 2;
                break;
                case 3: 
                    me.selectiveDeletion('hideShow', '.js-listing-number',                      [true , true,  true ], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true , true,  true ], true );
                    me.changeListingSize(me.listingSettings[0]);
                    me.listingsNumber = 3;
                break;
            };
            modal.find('.js-listing-number[number="1"]').trigger("click");
        });

        modal.find(".js-listing-number").on('click',function(){
            me.active(this, '.js-listing-number');
            currentSelection = parseInt(this.getAttribute("number"));
            modal.find(".js-search-form").show();
            modal.find(".js-search-form .uniform").uniform();
        });

        modal.find(".js-search-listing").on('click',function(){
            var resultsContainer = modal.find(".js-listing-results");
            var val = modal.find(".js-search-form input").val();
            var filters = { keyword: val };
            var listingsCallback = function (response) {
                var html = '';
                if (response.Status) {
                    var result = response.Data.listings;
                    if (result != ''){
                        $.each(result, function (i, l) {
                            html += Mustache.render($("#search-listing").html(), { 
                                listing : {id: i, URL:me.generateImageURL(l.PropertyThumbnail, 120, 86), address:l.AddressDisplay ,price:l.Price ,link:l.SeoURL}
                            });
                        })
                        api.setViewCache("listings", result);
                        resultsContainer.empty().show().html(html);
                        modal.find(".js-select-listing").on('click', function(){
                            var l = api.getViewCache("listings")[this.id]; //selected listing
                            var s = me.listingSettings[Math.abs(me.listingsNumber-3)]; //current settings based on the number of listings
                            html = Mustache.render($("#listing-new").html(), { 
                                listing : { 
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
        modal.find('.js-listing-layout[number='+ me.ln +']').trigger("click");
    };

    generateTemplate.active = function (el, ele){
        var modal = api.getViewCache("generateTemplate");

        modal.find(ele).attr("active", false);
        $(el).attr("active", true);
    };

    generateTemplate.selectiveDeletion = function (action, el, n, x){
        //this will handle both deletion and hidding actions
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var mainEl = x ? iframe : modal;

        for (i=0; i<n.length; i++){
            var e = mainEl.find(el).eq(i);
            switch(action){
                case 'hideShow':
                    (n[i]) ? e.show() : e.hide();
                break;
                case "delete":
                    //(n[i]) ?
                break;
            }
        }
    };

    generateTemplate.changeListingSize = function (s){
        var me = this;
        //TODO:rdumitrescu worst selector ever: modify
        //var el = api.getViewCache("generateTemplate").find(".js-edit-zone").contents().find('.js-editable-section.active');
        var el = api.getViewCache("iframe").find('.js-editable-section.active');
        //TODO:rdumitrescu you need to request bigger images for one image layout
        el.find(".js-listing-size").attr("width", s.containerWidth);
        el.find(".js-listing img").attr("style", 'max-width:'+s.width+'px;max-height:'+s.height+'px;');
        el.find(".js-listing").css({
            "padding-left": s.padding,
            "padding-right": s.padding
        });

        me.getNewImages(el, s);
    };

    generateTemplate.getNewImages = function(el, s){
        var me = this;
        el.find('img').each(function(){
            var str = $(this).attr('src'),
                url = (str.split('ImageUrl=')[1] != undefined) ? str.split('ImageUrl=')[1] : 'https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/placeholder.jpg';
                $(this).attr('src', me.generateImageURL(url, s.width, s.height)); 
        })
    };

    generateTemplate.cancelSaveEvents = function(type, el, html, add){
        //add==true  when we add section; add==false when we edit section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            cancel = modal.find(".js-cancel-edit"),
            table = el.find('img').closest("table"),
            save = modal.find(".js-save-edit"),
            htmlCopy = el.html();

        //cancel editing
        cancel.on('click', function(){
            if (add){
                //remove new added section
                el.closest('.js-drop-item').remove();
            } else {
                switch (type){
                    case "image": 
                        table.find('img').attr({ 
                             "width": me.imageSection.width,
                             "height": me.imageSection.height,
                             "src": me.imageSection.src});
                        table.find('a').attr("href", me.imageSection.href);
                        table.find('td').css("padding", me.imageSection.padding); 
                        table.find('td').css("background-color", me.imageSection.color); 
                    break;
                    case "text": 
                        el.html(html);
                    break;
                    case "image-text":
                        el.html(html);
                    break;
                    default:
                        el.html(htmlCopy);
                };
            }
            defuse();
            me.fillEmpty();
        });

        //save edit
        save.on('click', function(){
            switch (type){
                case "image":
                case "image-text":
                    table.find('a').attr("href", $(".js-href-image").val());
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
            };
            defuse();
        });

        //bind drag and drop events for the newly created element
        me.bindSectionEvents(el.closest('.js-drop-item'));

        var defuse = function(){
            me.closeEditZone(el);
            //remove event handlers
            cancel.off('click');
            save.off('click');
            //delete the current editor instance
            var editor = CKEDITOR.instances['textarea-edit'];
            if(editor) editor.destroy();
            //remove sections
            modal.find(".js-edit-placeholder").empty();
        }
    };

    generateTemplate.generateVideoPreview = function(el){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe"),
            imageURL, videoWidth = 540;

        var youtubeParser = function(url){
            var regExp = /^.*((youtu.be\/)|(v\/)|(\/u\/\w\/)|(embed\/)|(watch\?))\??v?=?([^#\&\?]*).*/;
            var match = url.match(regExp);
            return (match&&match[7].length==11)? match[7] : false;
        };

        //send in the html in order to generate video preview image
        var generatePreview = function(url){
            html = Mustache.render($("#video-player").html(), {
                url: imageURL,
                width: videoWidth 
            });
            var post = $.post('https://fileservice.crm.gabriels.net/htmlToImage', {width: videoWidth, data: html});
            post.done(function(data) {
                el.find('a').attr('href', videoURL);
                el.find('img').attr('src', JSON.parse(data).Data);
            }).fail(function() {
                Growl.error({ title: 'Error', text: 'Failed to load video preview'});
                modal.find(".js-cancel-edit").trigger('click');
            }) 
        }

        var videoURL = modal.find(".js-video-link").val();
        //Vimeo
        if (videoURL.indexOf("vimeo") != -1){
            var regExp = /^.*(vimeo\.com\/)((channels\/[A-z]+\/)|(groups\/[A-z]+\/videos\/))?([0-9]+)/;
            var match = videoURL.match(regExp);

            if (match){
                $.ajax({
                    type:'GET',
                    url: 'https://vimeo.com/api/v2/video/' + match[5] + '.json',
                    jsonp: 'callback',
                    dataType: 'jsonp',
                    success: function(data){
                        imageURL = data[0].thumbnail_large;
                        generatePreview(imageURL);
                    }
                });
            } else {
                Growl.error({ title: 'Error', text: 'Failed to load video preview'});
                modal.find(".js-cancel-edit").trigger('click');
            }
        };
        //YouTube
        if (videoURL.indexOf("youtu") != -1){
            imageURL = 'https://i.ytimg.com/vi/'+ youtubeParser(videoURL) +'/hqdefault.jpg';
            generatePreview(imageURL);
        };

        if (videoURL.indexOf("youtu") === -1 && videoURL.indexOf("vimeo") === -1){
            Growl.error({ title: 'Error', text: 'Not a valid link'});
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
            }
        });

        html = Mustache.render($("#media-default-section").html(), options);
        el.children('table').replaceWith(html);
    };

    generateTemplate.imageResizeInputEvents = function (event) {
        templateStudio.imageResizeInputEvents(event, api.getViewCache("generateTemplate"), api.getViewCache("iframe"));
    };

    generateTemplate.generateImageURL = function(u, w, h){
        var url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W='+w+'&H='+h+'&Option=P&BestFit=true&ImageUrl='+u;
        return url;
    };

    generateTemplate.generateImage = function(e, file){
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
                        if (message.status) {
                            var eleImg = me.createEle(message, true);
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
            formData.append("Tag", api.getViewCache("tag"));
            formData.append("postMessageToParent", false);
            xmlHttpRequest.send(formData);
        });
    };

    generateTemplate.createEle = function (ele, preload) {
        var imgEle = Mustache.render($(".js-image-template").html(), {'preloader':preload, 'element': ele});
        return imgEle;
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

    generateTemplate.getQuickMessageHtml =  function (id, message){
        var me = this, x = {}, template, html = '';

        $.ajax({
            url: "/includes/templates/quickmessages/" + id + ".txt?v=2.0.1",
            dataType: "text",
            async: false,
            success: function (data) {
                html = Mustache.render(data, $.extend(api.getViewCache("leadContext"), { 'message': message}));
            }
        });
        return html;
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
                iframe.find('html').html(html);
            }
        });
    };

    return generateTemplate;
});