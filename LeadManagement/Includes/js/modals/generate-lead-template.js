define(["uimanager", "api", "config", "mustache", "ckeditor-jquery", "minicolors", "ellipsis"], function (UIManager, api, config, Mustache) {
    var generateTemplate = {};

    generateTemplate.settings = { name: '', subject: '', group: '', shared: ''};

    //the section object is used when the user tries to edit a section of the template; we store the content inside this object
    generateTemplate.imageSection = { width: '', height: '', href: '', src: '', padding: '', color:'' }
    generateTemplate.editSectionActive = false;
    generateTemplate.imageFitWidth = false;
    generateTemplate.currentImage = { oldHeight: 0, oldWidth: 0, oldPadding:0, currentHeight: '', currentWidth: '', currentPadding: ''};
    generateTemplate.CKEeditor = '';
    generateTemplate.editTemplateCKEeditor = '';
    generateTemplate.dragType = '';
    generateTemplate.dragEl = undefined;
    generateTemplate.preview = false;
    generateTemplate.access = config.enableTemplateStudio;
    generateTemplate.ln = 0; //listings number per section
    generateTemplate.lastListing = '';
    generateTemplate.sectionPosition = false; //false above, true under
    generateTemplate.listingSettings = [{width: 173, height: 115, containerWidth: 183, padding: 5}, {width: 260, height: 152, containerWidth: 275, padding: 7.5}, {width: 520, height: 303, containerWidth: 550, padding: 15}];
    generateTemplate.listingsNumber = 3; //3 is the number of listings shown by default
    generateTemplate.affiliates = [180,288,225,401,479,286,295,395,243,453,222,467,452,397,279,242,280,469,258,223,375,499,274,198,478,328,272,310,338,391,398,352,451,436,458,470,449,487,488]; //SIR Affiliates
    generateTemplate.agentData = '';
    generateTemplate.AgentEmail = '';
    generateTemplate.templatesList = '';
    generateTemplate.templateCreationMethod = '';
    generateTemplate.selectedTemplateId = '';
    generateTemplate.agents = '';
    generateTemplate.templateDetails = '';
    generateTemplate.generatedStepOne = false;
    generateTemplate.quickMessagesTable = '';

    generateTemplate.render = function (IdWebsite, el, leadDetails) {
        var me = this, modal,

        setVariables = function(){
            api.setViewCache("generateTemplate", modal);
            api.setViewCache("tag", "template_studio");
        };

        me.IdWebsite = IdWebsite;

        api.getAgentContactInfo({}, function (response) { 
            if (response.Status) { 
                me.agentData = response.Data.agentContactInfo;
            }
        });

        modal = UIManager.loadModal('modal-template-lead', { "title": "Send email", "idContact": leadDetails.idContact, /*"agentName": leadDetails.agentName,*/ "leadEmail": leadDetails.email, "leadName": leadDetails.name, "defaultCC": "", "defaultBCC": ""}, null,
            function (formData, modalComplete) {
                var body = api.getViewCache("iframe").find(".js-main").html();
                var leadContext = api.getViewCache("leadContext");
                var data = $.extend({ "body": body, "idcontacts": leadContext.IdContact }, formData)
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
                var id = $(this).data('id');
                modal.find(".js-step-two").attr("active-tab", 1);
                api.setViewCache("subject",$(this).attr('subject'));
                me.customizeTemplate(currentTabStepOne(), id);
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
                    $.getJSON("/includes/templates/quickmessages/components/quick-messages.json", function(data){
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

            $.getJSON("/includes/templates/themes/components/themes.json", function(data){ //we are getting only the thumbnail image, description etc, not the whole theme
                var themes = [];
                data.filter(function(theme){ //filter themes based on privateGroup, privateID; we have themes that are available only for privateIDs
                    if (theme.lead == true) themes.push(theme);
                });
                modal.find(".js-themes-placeholder").replaceWith(Mustache.render($('.js-theme-thumbnail').html(),{"themes": themes}));
                bindButtonEvents();
            }).fail(function() { Growl.error({ title: 'Error', text: 'Failed to load themes'})});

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
                    if (creationMethod ==2){
                        //from existing templates
                        me.insertIframeContent(modal.find(".js-preview-big iframe")[0], api.getViewCache("CKEditorContent"));
                    } else {
                        //quick message and theme library
                        me.insertIframeContent(modal.find(".js-preview-big iframe")[0], currentIframe.contents().find("html").html());
                    };
                };
            };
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

        var iframeCallback = function(){
            var iframe = api.getViewCache("iframe");
            //bind events
            me.bindEditableEvents(api.getViewCache("iframe").find(".js-editable-section"), iframe);
            //get common sections
            var content = me.getSectionTemplates('common');
            if (content != null) html += content;
            //append common sections
            modal.find(".js-modal-content").append(html);
            me.bindSectionEvents();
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
                        iframeCallback();
                    }
                }
            break;
            case 2:
            //choose layout
                api.getTemplate({ IdEmailTemplate: id }, function (response) {
                    if (response.Status) {
                        me.templateDetails = response.Data.template;
                        if (me.editTemplateCKEeditor == '') {
                            me.editTemplateCKEeditor = CKEDITOR.replace("existing-template-editor", { customConfig: '../ckeditor/config_generate-template.js'});
                            me.editTemplateCKEeditor.setData(me.templateDetails.Body);

                            //the CKEditor does not have a method in order to dinamically change height
                            me.editTemplateCKEeditor.on('instanceReady', function(){
                                $("#cke_1_contents").css("height", 600);
                            });
                        } else {
                            me.editTemplateCKEeditor.setData(me.templateDetails.Body);
                        };
                        api.setViewCache("CKEditorContent", me.templateDetails.Body);
                    }
                });
            break;
            case 3:
            //choose theme
                html = me.getTemplate(id);
                insertIframeHtml(modal.find(".js-themes-edit iframe"), html);
                //get section templates from the components folder
                var sectionTypes = ['common', id], i, html = '';
                for (i=0; i<sectionTypes.length; i++){
                    var content = me.getSectionTemplates(sectionTypes[i]);
                    if (content != null) html += content;
                };
                modal.find(".js-modal-content").append(html);
                //remove templates that have overrides
                modal.find(".js-template-section[override='true']").each(function(){
                    modal.find('[id="'+this.id+'"]:not([override])').remove(); 
                });
                var iframe = api.getViewCache("iframe");
                //bind events
                me.bindEditableEvents(api.getViewCache("iframe").find(".js-editable-section"), iframe);
                me.bindSectionEvents();
            break;
        };

        modal.find(".js-subject").val(api.getViewCache("subject"));
        //load agents data
        var callback = function (result) {
            var agents = $.extend(true, [], result);
            var data = [];

            for (var i = 0; i < agents.length; i++) {
                data.push({ id: agents[i].IdAgent, text: agents[i].AgentNameFirst + ' ' + agents[i].AgentNameLast });
            };
            api.setViewCache("agents", agents);
            api.setViewCache("agents-data", data);
        };
        api.getAgentsAllFields(callback);

        modal.find(".js-modal-content").attr("step", 2);
        backButton.on('click', function(){
            modal.find(".js-modal-content").attr("step", 1);
            //step 1 actions
            me.chooseTheme();
        });
        //modal.find(".js-modal-title").text(me.settings.name);

        me.fillEmpty();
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
                    images : [{container: c, width: w, height: h, number: 1},
                              {container: c, width: w, height: h, number: 2},
                              {container: c, width: w, height: h, number: 3}] 
                });
            break;
            case "reposition":
                html = (movedEl !== undefined) ? movedEl : html;
            break;
            case "agent-new":
                html = me.agentDataGeneration(me.agents[0], '#agent-new');
            break;
            case "media-new":
                html = Mustache.render($(template).html(), {
                    item: [{img: "https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icon_rss.png", name: "Blog", link: ""},
                           {img: "https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icon_facebook.png", name: "Facebook", link: ""},
                           {img: "https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icon_twitter.png", name: "Twitter", link: ""},
                           {img: "https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icon_linkedin.png", name: "LinkedIn", link: ""},
                           {img: "https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icon_instagram.png", name: "Instagram", link: ""},
                           {img: "https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icon_pinterest.png", name: "Pinterest", link: ""},
                           {img: "https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/icon_youtube.png", name: "YouTube", link: ""}]
                });
            break;
            case "video-new":
                html = Mustache.render($(template).html(), { link: '' });
            break;
            default:
                html = Mustache.render($(template).html(), {});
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
        me.currentImage.currentWidth = img.width();
        me.currentImage.currentHeight = img.height();
        me.currentImage.currentPadding = img.closest('td').css("padding");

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

    generateTemplate.editImageEvents = function(){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        modal.find('.js-select-photo').off('click').on('click', function(event){
            var id = $(event.currentTarget).attr("data-id"),
                el = iframe.find(".js-editable-section.active"),
                newImg = $(this).closest('li').find('img'),
                table = el.find('img').closest('table'),
                oldImg = table.find("img"),
                imageWidth = me.getImageNaturalWidth(newImg);

            //set new attributes to the image
            var width = (imageWidth < table.width()) ? imageWidth : table.width();
            oldImg.attr({ 'src': newImg.attr("src"), 'name': newImg.attr("name"), 'width': width, 'height': ''});

            //update panel values
            var properties = { src: newImg.attr("src"), width: width, height: oldImg.height()};
            me.updatePanelValues('image', properties);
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
            originalHtml = el.html(),
            template = "#text-edit";

        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            'html' : originalHtml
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

        me.editImage(img, null, true);
        me.editText(text, null, true);
        /*modal.find(".js-accordion").accordion({
          heightStyle: "content"
        });*/

        me.cancelSaveEvents('image-text', mainEl, originalHtml, add);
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

    generateTemplate.editAgent = function(mainEl, add){
    //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var template = "#agent-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html()));
        modal.find(".js-agents-list > input").select2({ data: api.getViewCache("agents-data"), placeholder: "Select Agent" }).on('change', function(){
            var id = this.value, i,
                agents = api.getViewCache("agents");
            var obj = agents.filter(function (obj) {
                return obj.IdAgent == id;
            });
            var a = obj[0]; //selected agent
            console.log(a);
            iframe.find('.js-editable-section.active > table').replaceWith(me.agentDataGeneration(a, '#agent-new-section'));
        });
        me.cancelSaveEvents('agent', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.agentDataGeneration = function(obj, template){
        var modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe"),
            html = '', brokerAddress = '';

        html = Mustache.render($(template).html(), obj);
        return html;
    };

    generateTemplate.editMedia = function(mainEl, add){
    //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe");

        var x = [], i=0,
            url = 'https://xcelerate-us.s3.amazonaws.com/assets/templatestudio/',
            a = ["Blog", "Facebook", "Twitter", "LinkedIn", "Instagram", "Pinterest", "YouTube"],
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
        $.getScript("/includes/templates/themes/components/js/section-" + me.selectedTemplateId + ".js").done(function (data, textStatus, jqxhr) {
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
                    case "listing":
                        el.html(htmlCopy);
                    break;
                    case "image-text":
                        el.html(html);
                    break;
                    case "agent":
                        el.html(htmlCopy);
                    break;
                    case "media":
                        el.html(htmlCopy);
                    break;
                    case "divider":
                        el.html(htmlCopy);
                    break;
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
                    url: 'http://vimeo.com/api/v2/video/' + match[5] + '.json',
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

    generateTemplate.saveMedia = function (el){
        var me = this, 
            modal = api.getViewCache("generateTemplate");
        var x = [], i=0;

        modal.find('.js-media-item').each(function(){
            if ($(this).find('input[type="checkbox"]').is(':checked') != false){
                x[i] = { img: $(this).find('img').attr('src'), 
                         name: $(this).find('img').attr('alt'), 
                         link: $(this).find('input[type="text"]').val()};
                i+=1;
            }
        })

        html = Mustache.render($("#media-new-section").html(), {
            item: x
        });

        el.children('table').replaceWith(html);
    };

    generateTemplate.imageResizeInputEvents = function (event){
        var me = this, 
            modal = api.getViewCache("generateTemplate"),
            iframe = api.getViewCache("iframe"),
            el = event.currentTarget, sum,
            x = (el.name === "width") ? true : false,  //when x === true we handle the width change; when x === false the height
            c = me.currentImage, //we take parent width as reference in order to know how far to go
            error = modal.find(".js-edit-error"),
            maxWidth = iframe.find(".js-editable-section.active img").closest('table').width();

        var paddingProcessor = function(padding) {
            var paddingArray = padding.split(' ');
            switch (paddingArray.length){
                case 1: //e.g. padding: 20px; ==> 20*2
                    padding = parseInt(paddingArray[0])*2;
                break;
                case 2: //e.g. padding: 20px 10px; ==> 10*2
                    padding = parseInt(paddingArray[1])*2;
                break;
                case 3: //e.g. padding: 20px 10px 15px; ==> 10*2
                    padding = parseInt(paddingArray[1])*2;
                break;
                case 4: //e.g. padding: 20px 10px 15px 18px; ==> 10+18
                    padding = parseInt(paddingArray[1]) + parseInt(paddingArray[3]);
                break;
            }
            return padding; //total padding size we should take in consideration
        }
        
        switch(event.type){

            /*CASE 1 when this event occurs we need to store the default image size and padding 
            in order to be able to calculate aspect ratio or to restore the defaults*/
            case 'focus':
                c.oldWidth = c.currentWidth;
                c.oldHeight = c.currentHeight;
                c.oldPadding = c.currentPadding;
            break;

            /*CASE 2 when this event occurs we calculate the aspect ratio and we find out the 
            new height or width */
            case 'keyup':
                if (el.name == "padding") { 
                    c.currentPadding = el.value;
                    var aspR = c.oldWidth / c.oldHeight;
                    var maxImageWidth = maxWidth - paddingProcessor(c.currentPadding);
                    if (c.currentWidth > maxImageWidth) {
                        error.show().text("Padding is too big!");
                    } else {
                        error.hide();
                        iframe.find(".js-editable-section.active img").closest('td')[0].style.padding = c.currentPadding;
                     }
                } else { 
                    var maxImageWidth = maxWidth - paddingProcessor(c.currentPadding);
                    var measure = x ? "Width" : "Height"
                    if (el.value > maxImageWidth) {
                        error.show().text(measure + " is too big!");
                    } else {
                        error.hide();

                        //calculate aspect ratio
                        var aspR = c.oldWidth / c.oldHeight;
                        var s = el.value;  
                        var size = Math.ceil(x ? s/aspR : s*aspR); 
                            size = (isNaN(size)) ? 0 : size; 

                        modal.find(x ? '.js-image-size[name="height"]' : '.js-image-size[name="width"]').val(size);

                        //add values to our main object
                        c.currentWidth = x ? s : size;
                        c.currentHeight = x ? size : s;

                        //change the size of the image
                        me.changeImageSize('values');
                    }
                }
            break;

            /*CASE 3 when this event occurs we set back the old values if the value of inputs
            are '' or equal to 0*/
            case 'blur':
                var current = x ? c.currentWidth : c.currentHeight;
                if (current == 0 || current == ""){
                    c.currentWidth = c.oldWidth;
                    c.currentHeight = c.oldHeight;

                    //change the size of the image
                    me.changeImageSize('values');
                }
                //update width and height size on the right panel
                me.updateImageSize(c.currentWidth, c.currentHeight);
            break;
            }
    };

    generateTemplate.updateImageSize = function (width, height){
        var modal = api.getViewCache("generateTemplate");

        modal.find('.js-image-size[name="width"]').val(width);
        modal.find('.js-image-size[name="height"]').val(height);
    };

    generateTemplate.updatePanelValues = function (type, properties){
        var me = this;
        var modal = api.getViewCache("generateTemplate");

        switch (type){
            case 'image':
                //var fit = modal.find(".js-fit-width");

                //update width and height size on the right panel
                me.updateImageSize(properties.width, properties.height);

                //(properties.fit) ? fit.prop('checked', true) : fit.prop('checked', false);
                //update name and src
                /*modal.find('.js-image-name').text(properties.name);
                modal.find('.js-upload-preview img').attr("src", properties.src);*/

                me.currentImage = { 
                    currentHeight: properties.height, 
                    currentWidth: properties.width, 
                    currentPadding: properties.padding };
                //me.imageFitWidth = properties.fit;
            break;
        }
    };

    generateTemplate.changeImageSize = function(action){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            el = api.getViewCache("iframe").find(".js-editable-section.active"),
            img = el.find("img"),
            table = img.closest("table"), //we use parent table width as max width
            c = me.currentImage;

        switch (action){
            //when user uses "Fit Width" input
            /*case 'fit':
                var imageWidth = me.getImageNaturalWidth(img);       

                //get the available width of the container where the image will be placed
                var maxWidth = (me.imageFitWidth === true) ? table.width() : table.width() - parseInt(c.padding) * 2;

                if (me.imageFitWidth === true){
                    img.removeAttr("height");
                    var width = (imageWidth < maxWidth) ? imageWidth : maxWidth;
                    img.attr("width", width);
                    c.currentWidth = width;
                    //reset padding
                    table.find("td").css("padding", 0);
                    //disable inputs
                    modal.find(".js-image-size").attr("disabled", true);
                } else {
                    if (c.currentWidth + c.padding * 2 > table.width()) c.currentWidth = c.currentWidth - c.padding * 2;
                    img.attr("width", c.currentWidth);
                    table.find("td").css("padding", c.padding);
                    //disable inputs
                    modal.find(".js-image-size").attr("disabled", false);
                }
                //update the panel information
                var properties = { src: img.attr("src"), name: img.attr("name"), width: img.width(), height: img.height(), fit: me.imageFitWidth };
                me.updatePanelValues ('image', properties);
            break;*/
            //when user inputs new values for width and height
            case 'values':
                img.attr({
                    "width": c.currentWidth,
                    "height": c.currentHeight,
                    "padding": c.currentPadding
                });
            break;
        }
    };

    generateTemplate.getImageNaturalWidth = function(image){
        var Img = new Image();
        Img.src = image.attr("src");
        var imageWidth = Img.width;

        return imageWidth;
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

    generateTemplate.colorGenerator = function (){
        var me = this,
            color = 'rgb(0,44,97)';                          //default color
        me.colors = [{'id': 533, 'color': 'rgb(192,51,49)'}, //mandy
                     {'id': 514, 'color': 'rgb(63,7,48)'}]   //cabernet

        me.colors.filter(function(obj){
            if (obj.id == me.IdWebsite) color = obj.color
        });

        return {'Color': color};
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

    generateTemplate.getTemplate =  function (id){
        var me = this, x = {}, template, html = '';

        $.ajax({
            url: "/includes/templates/themes/" + id + ".txt?v=2.0.1",
            dataType: "text",
            async: false,
            success: function (data) {
                html = Mustache.render(data, $.extend(me.agentData, me.colorGenerator()));
            }
        });
        return html;
    };

    generateTemplate.getSectionTemplates =  function (name){
        var template;
            $.ajax({
                url: "/includes/templates/themes/components/sections-"+ name +".txt?v=2.0.1",
                dataType: "text",
                async: false,
                success: function (data) {
                    template = data;
                },
                statusCode: {
                    404: function() {
                        console.log('No overrides available');
                        template = null;
                    }
                }
            });

        return Mustache.render(template);
    };

    return generateTemplate;
});