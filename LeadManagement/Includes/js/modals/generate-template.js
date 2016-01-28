define(["uimanager", "api", "config", "mustache", "ckeditor-jquery", "minicolors"], function (UIManager, api, config, Mustache) {
    var generateTemplate = {};

    generateTemplate.settings = { name: '', subject: '', group: '', shared: ''};

    //the section object is used when the user tries to edit a section of the template; we store the content inside this object
    generateTemplate.imageSection = { name: '', width: '', height: '', href: '', src: '', padding: '' }
    generateTemplate.editSectionActive = false;
    generateTemplate.imageFitWidth = false;
    generateTemplate.currentImage = { oldHeight: 0, oldWidth: 0, currentHeight: '', currentWidth: '', padding: '30'};
    generateTemplate.CKEeditor = '';
    generateTemplate.dragType = '';
    generateTemplate.dragEl = undefined;
    generateTemplate.preview = false;
    generateTemplate.access = config.enableTemplateStudio;
    generateTemplate.ln = 0; //listings number per section
    generateTemplate.lastListing = '';

    generateTemplate.render = function (IdWebsite, edit, param, html) {
        var me = this;
        var modal;

        if (edit){
            me.settings.name = param.Name;
            modal = UIManager.loadModal('modal-template', param);
            if (!modal.loaded) {
                modal.find('.js-update-template').bind('click', function(){
                    var iframe = modal.find('iframe').contents();
                    iframe.find('.js-placeholder').remove();
                    api.setViewCache("iframe", iframe.find('.js-main').html());
                    //replace previous html
                    $('.js-iframe').contents().find('html').html(api.getViewCache("iframe"));
                    //update template
                    $(".btn-update").trigger('click');
                })
            }
            api.setViewCache("generateTemplate", modal);
            api.setViewCache("tag", "generate-template");
            //jump to step 3
            me.jumpToStep(html);
        } else {
            modal = UIManager.getModal(
                'modal-template',
                { "title": "Add Template", "Name": "", "IdEmailTemplateGroup": 0, "DefaultCC": "", "DefaultBCC": "", "Subject": "", IsShared: api.getUserType() == "Broker" ? "Y" : "N" },
                function (formData, modalComplete) {

                    var params = $.extend({ "Body": "", IsShared: $('.isShared').prop('checked') ? "Y" : "N" }, formData);
                        params.Subject = name.val();

                    if (modal.find('.js-write').prop('checked')){
                        api.addTemplate(params, function (result) {
                            modalComplete(result);
                            if (result.Status) {
                                setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate }); }, 500);
                            }
                        });
                    } else {
                        var iframe = modal.find(".js-edit-zone").contents();   
                            iframe.find('.js-placeholder').remove();
                        $.extend(params, { "Body": iframe.find('.js-main').html(), IdEmailTemplateType: 500 });
                        api.addTemplate(params, function (result) {
                            modalComplete(result);
                            if (result.Status) {
                                setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate }); }, 500);
                        }
                    });
                }
            });

            api.setViewCache("generateTemplate", modal);
            api.setViewCache("tag", "generate-template");

            modal.find('.icheck').prop('checked', (api.getUserType() == "Broker"));
            modal.find(".js-write").prop('checked', true);
            modal.find('.icheck').iCheck('update');
            
            var b =  modal.find(".js-create-button");
            var g = modal.find(".js-generate");
            modal.find(".js-write").on('ifChecked',function(){
                b.addClass("btn-submit");
            });
            g.on('ifChecked', function(){
                b.removeClass("btn-submit");
            });
            modal.find(".js-themes-wrapper").attr("id-website", (IdWebsite == 510) ? 510 : 'other');
            var name = modal.find('input[name="Name"]');
            b.on('click', function(){
                if (g.prop('checked')){
                    if (name.val()== ''){
                        name.validationEngine('showPrompt', 'Name is required!', 'load');
                    } else {
                        me.settings.name = name.val();
                        me.chooseTheme();
                    }
                }
            });
        };

        //limit access to the template studio
        if (me.access) modal.find(".js-not-show").removeClass("hide");
        modal.modal("show");
    };

    generateTemplate.jumpToStep = function(html){
        //jump to 3rd step
        var me = this;

        me.customizeTemplate(true, html);
        me.bindSectionEvents();
    };

    // 2nd Step
    generateTemplate.chooseTheme = function (){
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = modal.find(".js-edit-zone").contents();

        //move first step out of the user view
        modal.find(".js-step-one").attr("position", "right");
        modal.find(".js-modal-body").addClass("no-overflow");

        //show content of the second step
        modal.find(".js-step-two").show();
        modal.find(".js-modal-title").text("Select theme");
        setTimeout(function(){ 
            modal.find(".js-step-one").hide();
            modal.find(".js-step-two").addClass("visible");
        }, 500);

        //select theme
        modal.find(".js-select-theme").off('click').on('click', function(){
            modal.find(".js-select-theme[disabled]").removeAttr('disabled').text("Select");
            $(this).prop('disabled', true).text("Selected");
            modal.find(".js-theme").removeAttr("active");
            $(this).closest(".js-theme").attr("active", true);

            var image = $(this).parent().parent().find(".js-theme-image").css("background-image");
            if (image == "none"){
                modal.find(".js-theme-preview").empty().css("background-image", "none").html('<span>No preview available</span>');
            } else {
                modal.find(".js-theme-preview").empty().css("background-image", image);
            }

            modal.find(".js-toolbar").attr('visible', true);
            modal.find(".preview-overflow").addClass("smaller");
        });

        //search themes
        modal.find(".js-search-themes").off('keyup').on('keyup', function(){
            var name = modal.find(".js-search-themes").val().toLowerCase();
            modal.find(".js-theme h5").each(function(){ 
                var id = $(this).data("id");
                ($(this).text().toLowerCase().indexOf(name) !== -1) ? modal.find(".js-theme[data-id=" + id + "]").show() : modal.find(".js-theme[data-id=" + id + "]").hide();
            });
        });

        //collapse panel when we don't have enough space to display the information
        modal.find(".js-collapse").off('click').on('click', function(){
            ($(this).parent().hasClass("open")) ? $(this).parent().removeClass("open") : $(this).parent().addClass("open");
        });

        //go to 3rd step
        modal.find(".js-next").off('click').on('click', function(){
            me.customizeTemplate(false);
            me.bindSectionEvents();
        });
    };

    generateTemplate.bindSectionEvents = function (dropzone){
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var el = modal.find(".js-drag-add");                  //this element will be dragged from outside the template and dropped inside - new content
        var iframe = modal.find(".js-edit-zone").contents();
        var dropZone = (dropzone === undefined) ? iframe.find(".js-drop-item") : iframe.find(dropzone); // this is used as a target/reference for the newly created content
        var movedEl, placeholder = iframe.find(".js-placeholder");
        
        //the drag events from jquery UI didn't have the proper behavior so we need to use native drag and drop events
        el.on('dragstart', function (event) {
            me.dragType = $(event.currentTarget).attr("type"); //type is used for the drop event where we need to know what type of content to add
        });

        dropZone.on('dragenter', function (event) {
            placeholder.hide();
            me.dragEvent(event);
            event.preventDefault();
        });

        dropZone.on('dragover', function (event) {
            event.preventDefault();
        });

        dropZone.on('dragleave', function (event) {
            event.preventDefault();
        });

        dropZone.on('drop', function (event) {
            me.dropEvent(event, me.dragType, me.dragEl);
            event.preventDefault();
        });

        el.on('dragend', function (event) {
            placeholder.hide();
            event.preventDefault();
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
                placeholder.hide();
                event.preventDefault();
            }
        }); 
    };

    generateTemplate.dragEvent = function(ev){
        var me = this;

        var currentPos = ev.originalEvent.clientY; //the position of the dragged element
        var referencePos = ev.currentTarget.offsetTop; //the position of the reference element where the dragged element will be dropped (above or under)
        var referenceHeight = ev.currentTarget.clientHeight;

        var middle = referenceHeight / 2 + referencePos;
        (currentPos < middle) ?
            me.placeholderHandle(ev, true): //position = true (above)
            me.placeholderHandle(ev, false); //position = false (under)
    };

    generateTemplate.placeholderHandle = function (ev, position){
        var modal = api.getViewCache("generateTemplate");
        var iframe = modal.find(".js-edit-zone").contents();
        var placeholder = iframe.find(".js-placeholder").show();

        if (position) { 
            $(ev.currentTarget).before(placeholder);
        } else { 
            $(ev.currentTarget).after(placeholder);
        }
    };

    generateTemplate.dropEvent = function(ev, type, movedEl){
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = modal.find(".js-edit-zone").contents();
        var placeholder = iframe.find(".js-placeholder");
        var html = '', d;

        var template = "#"+type;
        switch (type){
            case "multiple-listings-new":
                html = Mustache.render($(template).html(), { 
                    // we add three images as default
                    images : [{container: 183, width: 173, number: 1}, {container: 183, width: 173, number: 2}, {container: 183, width: 173, number: 3}] 
                });
            break;
            case "reposition":
                html = (movedEl !== undefined) ? movedEl : html;
            break;
            case "agent-new":
                html = me.agentDataGeneration(api.getViewCache("agents")[0], '#agent-new');
            break;
            case "media-new":
                html = Mustache.render($(template).html(), {
                    item: [{img: "http://warrenlewis.rezora.com/themes/default/images/icon_rss.png", name: "Blog", link: ""},
                           {img: "http://warrenlewis.rezora.com/themes/default/images/icon_facebook.png", name: "Facebook", link: ""},
                           {img: "http://warrenlewis.rezora.com/themes/default/images/icon_pinterest.png", name: "Pinterest", link: ""},
                           {img: "http://warrenlewis.rezora.com/themes/default/images/icon_linkedin.png", name: "LinkedIn", link: ""},
                           {img: "http://warrenlewis.rezora.com/themes/default/images/icon_twitter.png", name: "Twitter", link: ""},
                           {img: "http://warrenlewis.rezora.com/themes/default/images/icon_youtube.png", name: "YouTube", link: ""}]
                });
            break;
            case "video-new":
                html = Mustache.render($(template).html(), {
                    link: ''
                });
            break;
            default:
                html = Mustache.render($(template).html(), {});
        }
        
        //add new section and hide placeholder
        placeholder.after(html);
        placeholder.hide();

        //each new dropped element should have js-new-dropped class and this class should be removed after each edit process
        //we have two cases: new drop and move 
        d = iframe.find(".js-new-dropped");
        me.bindEditableEvents(d.find(".js-editable-section"));
        if (type !== "reposition") me.blueEditWrapper(d.find(".js-editable-section"));
        d.removeClass('js-new-dropped');
        if (type !== "reposition") d.find(".js-edit-section").attr("add", true).trigger("click");  
    };

    generateTemplate.blueEditWrapper = function(el){
        el.append('<div class="edit-container js-edit-container">' +
                            '<div class="icon-wrap">' +
                                '<a class="drag icon js-drag-section"></a>' +
                                '<a class="edit icon js-edit-section"></a>' +
                                '<a class="delete icon js-delete-section"></a>' +
                            '</div>' +
                    '</div>');
    };

    generateTemplate.fillEmpty = function(){
        var modal = api.getViewCache("generateTemplate");
        var me = this;
        var el = modal.find("iframe").contents().find(".js-drop-item");

        if (el.length == 1) el.show();
    };

    generateTemplate.customizeTemplate = function(edit, currentHtml){
        //3rd step main actions
        var modal = api.getViewCache("generateTemplate");
        var me = this, html;

        //TODO: rdumitrescu remove all this logic and do all the changes based on 1 class
        modal.find(".js-step-two, .js-step-one").hide();
        modal.find(".js-modal-body").addClass("no-overflow");
        modal.find(".preview-overflow").addClass("smaller");
        modal.find(".js-toolbar").attr('visible', true);
        modal.find(".js-modal-content").addClass("step-3");
        modal.find(".js-modal-title").text(me.settings.name);

        modal.find(".js-template-state").on('click', function(){
            $(this).attr("active", true);
            modal.find(".js-template-state").not(this).removeAttr("active");
            me.previewTemplate($(this).attr("state"));
        })

        //adding template content to an iframe
        var id = modal.find(".js-theme[active='true']").data("id");
        if (edit) {
            html = me.getTemplate("000");
            modal.find(".js-back").hide();
        } else {
            html = me.getTemplate(id);
        };
        modal.find(".js-edit-zone").contents().find('html').html(html);
        if (edit == true) modal.find(".js-edit-zone").contents().find('.js-main').html(currentHtml);

        var placeholder = '<tr style="display:none" class="js-placeholder js-drop-item placeholder" name="self"><td>Drop content here</td></tr>';
        modal.find(".js-edit-zone").contents().find('.js-drop-zone').append(placeholder);
        me.fillEmpty();

        //bind events
        var iframe = modal.find(".js-edit-zone").contents();
        me.bindEditableEvents(iframe.find(".js-editable-section"));

        //back button event
        modal.find(".js-back").on('click', function(){
            modal.find(".js-step-two").show().addClass('visible');
            modal.find(".js-modal-content").removeClass("step-3");
             //close any edit section
            modal.find(".js-cancel-edit").trigger('click');
            //modal.find(".js-toolbar").attr("visible", false);
            generateTemplate.preview = false;
            me.chooseTheme();
            //remove created template sections
            modal.find(".js-template-section").remove();
        });

        //get section templates from the components folder
        var sectionTypes = ['common', id], i, html = '';
        for (i=0; i<sectionTypes.length; i++){
            var content = me.getSectionTemplates(sectionTypes[i]);
            if (content != null) html += content;
        };
        modal.find(".js-modal-content").append(html);

        modal.find(".js-template-section[override='true']").each(function(){
            modal.find('[id="'+this.id+'"]:not([override])').remove(); //remove templates that have overrides
        });

        //load agents data
        var callback = function (result) {
            var agents = $.extend(true, [], result);
            var data = [];

            for (var i = 0; i < agents.length; i++) {
                data.push({ id: agents[i].IdAgent, text: agents[i].AgentNameFirst + ' ' + agents[i].AgentNameLast });
            };
            api.setViewCache("agents", agents);
            api.setViewCache("agents-data", data);
        }
        api.getAgentsAllFields(callback);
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

    generateTemplate.bindEditableEvents = function(mainEl){
        var me = this;
        var modal = api.getViewCache("generateTemplate");
        var iframe = modal.find(".js-edit-zone").contents();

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
            if (!modal.find('.js-section-container').hasClass('visible')){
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
        var iframe = modal.find(".js-edit-zone").contents();

        el.removeClass("active");
        me.showEditSection(false);
        me.editSectionActive = false;
        iframe.find(".js-edit-container").remove();
    };

    generateTemplate.showEditSection =  function (open){
        var modal = api.getViewCache("generateTemplate");
        (open == true) ? modal.find(".js-section-container").addClass("visible") : modal.find(".js-section-container").removeClass("visible");
    };

    generateTemplate.editImage = function (el, add, avoid){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var img = el.find("img");
        me.currentImage.currentWidth = img.width();
        me.currentImage.currentHeight = img.height();

        //default attributes before editing
        me.imageSection = {
            name: el.find('img').attr("name"),
            width: el.find('img').width(),
            height: el.find('img').height(),
            href: el.find('a').attr("href"),
            src: el.find('img').attr("src")
        }

        //see if the image has padding an preserve it in case the user hits cancel in the edit process
        me.imageSection.padding = (parseInt(el.find('td').css('padding')) == me.currentImage.padding) ? true : false;

        //append the edit image template
        var template = "#image-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            'name' : me.imageSection.name,
            'width' : me.imageSection.width,
            'height' : me.imageSection.height,
            'link' : me.imageSection.href,
            'src': me.imageSection.src
            }));

        var createEle = $.proxy(this.createEle, this);
        api.getPublicFiles({ IdFileType: FileTypeEnum.MEDIA, tag: api.getViewCache("tag") }, function (response) {
            if (response.Status) {
                var result = response.Data.files;
                var imgArr = '';
                result.forEach(function (ele, ind) {
                    imgArr += createEle(ele);
                });
                $(imgArr).insertBefore(".js-dotted");
            }
        });

        modal.on('click', '.js-delete-photo', function(event){
            me.deleteImage(event);
        });

        //change image width or height
        modal.find('.js-image-size').on('focus keyup blur', function(event) {
            me.imageResizeInputEvents(event);
        });

        modal.find('.js-fit-width').on('click', function(){
            if ($(this).is(":checked")) { 
                me.imageFitWidth = true;
            } else {
                me.imageFitWidth = false;
            }
            //call a method that will change the width based on parameters
            me.changeImageSize("fit");
        });

        //change image source
        modal.on('click', '.js-select-photo', function(){
            var id = $(event.currentTarget).attr("data-id");
            var el = iframe.find(".js-editable-section.active");
            var newImg = $(this).closest('li').find('img');
            var table = el.find('img').closest('table');
            var oldImg = table.find("img");

            var imageWidth = me.getImageNaturalWidth(newImg);

            //remove padding
            table.find("td").css("padding", 0);

            //set new attributes to the image
            var width = (imageWidth < table.width()) ? imageWidth : table.width();
            oldImg.attr({ 'src': newImg.attr("src"), 'name': newImg.attr("name"), 'width': width, 'height': ''});

            //disable inputs
            modal.find(".js-image-size").attr("disabled", true);
            //update panel values
            var properties = { src: newImg.attr("src"), name: newImg.attr("name"), width: width, height: oldImg.height(), fit: true };
            me.updatePanelValues('image', properties);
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
            iframe = modal.find(".js-edit-zone").contents();

        var template = "#listing-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {}));
        me.handleListingLayouts(mainEl);

        me.cancelSaveEvents('listing', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editAgent = function(mainEl, add){
    //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var template = "#agent-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {}));
        modal.find(".js-agents-list > input").select2({ data: api.getViewCache("agents-data"), placeholder: "Select Agent" }).on('change', function(){
            var id = this.value, i,
                agents = api.getViewCache("agents");
            var obj = agents.filter(function (obj) {
                return obj.IdAgent == id;
            });
            var a = obj[0]; //selected agent
            iframe.find('.js-editable-section.active > table').replaceWith(me.agentDataGeneration(a, '#agent-new-section'));
        });
        me.cancelSaveEvents('agent', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.agentDataGeneration = function(a, template){
        var modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            html = '', brokerAddress = '';

        var add = [a.BrokerAddress1, a.BrokerAddressCity, a.BrokerAddressCountry, a.BrokerAddressState, a.BrokerAddressZip];
        for (i = 0; i<add.length; i++){
            var c = (i == 0) ? '' : ', ';
            brokerAddress += (add[i]!= null) ? c + add[i] : '';
        };

        html = Mustache.render($(template).html(), {
            firstname: (a.AgentNameFirst != null) ? a.AgentNameFirst : '',
            lastname: (a.AgentNameLast != null) ? a.AgentNameLast : '',
            img: (a.AgentPhoto != null) ? a.AgentPhoto : '',
            designation: (a.AgentDesignation != null) ? a.AgentDesignation : '',
            title: (a.AgentTitle != null) ? a.AgentTitle : '',
            address: (a.AgentAddressHTML != null) ? a.AgentAddressHTML.replace(/<\/?[^>]+(>|$)/g, "") : '',
            email: (a.AgentEmail != null) ? a.AgentEmail : '',
            phone: (a.AgentPhonePrimary != null) ? a.AgentPhonePrimary : '', 
            phoneM: (a.AgentPhoneMobile != null) ? a.AgentPhoneMobile : '',
            phoneO: (a.AgentPhoneOffice != null) ? a.AgentPhoneOffice : '',
            url: (a.AgentUrl != null) ? a.AgentUrl : '',
            brokername: (a.BrokerName != null) ? a.BrokerName : '',
            brokerlink: (a.BrokerOfficeName != null) ? a.BrokerOfficeName : '',
            brokeremail: (a.BrokerEmail != null) ? a.BrokerEmail : '',
            brokeraddress: brokerAddress,
            brokerphone: (a.BrokerPhone != null) ? a.BrokerPhone : ''
        });
        return html;
    };

    generateTemplate.editMedia = function(mainEl, add){
    //add/edit listing section
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

        var x = [], i=0,
            url = 'http://warrenlewis.rezora.com/themes/default/images/',
            a = ["Blog", "Facebook", "Pinterest", "LinkedIn", "Twitter", "YouTube"],
            b = ["icon_rss.png", "icon_facebook.png", "icon_pinterest.png", "icon_linkedin.png", "icon_twitter.png", "icon_youtube.png"];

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
            iframe = modal.find(".js-edit-zone").contents();

        var template = "#video-edit";
        modal.find(".js-edit-placeholder").append(Mustache.render($(template).html(), {
            link: ''
        }));

        me.cancelSaveEvents('video', iframe.find(".js-editable-section.active"), null, add);
    };

    generateTemplate.editDivider = function(mainEl, add){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents();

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

    generateTemplate.handleListingLayouts = function (mainEl){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
            listings = mainEl.find(".js-listing"),
            currentSelection,
            editZone = iframe.find(".js-editable-section.active");

        me.ln = listings.length; //listings number
        me.lastListing = mainEl.find(".js-listing:last-child");

        // if the desired number of listings is smaller than the available hidden and visible listings we should add a new template (see #listing-new)
        modal.find(".js-listing-layout").on('click', function(){
            var n = parseInt($(this).attr("number")); //x is the number of desired listings
            if (n > me.ln){
                var addListing = function(i, w, p){
                    var html = '';
                    for (j=1; j<=i; j++){
                        html += Mustache.render($("#listing-new-predefined").html(), { 
                            listing : { width: w, number: me.ln + j, container: w + p * 2, padding: p} 
                        });
                    }
                    me.ln += i;
                    me.lastListing.after(html);
                }
                //e.g when the user selects the layout with 3 listings and we have only 2 available on the template, we need do add 1 more
                var i = n - me.ln;
                switch (n){
                    case 2: 
                        addListing(i, 275, 7.5);
                    break;
                    case 3: 
                        addListing(i, 183, 5);
                    break;
                };
            };
            me.active(this, '.js-listing-layout');
            switch (n){
                //total width 520px
                case 1: 
                    me.selectiveDeletion('hideShow', '.js-listing-number',                      [true , false, false], false); //hide $('.js-listing-number')[1] and [2]
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true , false, false], true );
                    me.changeListingWidth(550, 15);
                break;
                case 2: 
                    me.selectiveDeletion('hideShow', '.js-listing-number',                      [true , true , false], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true , true , false], true );
                    me.changeListingWidth(275, 7.5);
                break;
                case 3: 
                    me.selectiveDeletion('hideShow', '.js-listing-number',                      [true , true,  true ], false);
                    me.selectiveDeletion('hideShow', '.js-editable-section.active .js-listing', [true , true,  true ], true );
                    me.changeListingWidth(183, 5);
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
                                listing : {id: i, image:l.PropertyThumbnail , address:l.AddressDisplay ,price:l.Price ,link:l.SeoURL}
                            });
                        })
                        api.setViewCache("listings", result);
                        resultsContainer.empty().show().html(html);
                        modal.find(".js-select-listing").on('click', function(){
                            var selectedListing = api.getViewCache("listings")[this.id];
                            var el = $(editZone.find('.js-listing')[currentSelection - 1]);
                            html = Mustache.render($("#listing-new").html(), { 
                                listing : { 
                                    width: el.find('img').attr('width'),
                                    number: currentSelection,
                                    image: selectedListing.PropertyThumbnail,
                                    address: selectedListing.AddressDisplay,
                                    price: selectedListing.Price,
                                    link: selectedListing.SeoURL,
                                    container: parseInt(el.find('img').attr('width')) + parseInt(el.css('padding-left')) * 2,
                                    padding: el.css('padding-left')
                                } 
                            });
                            el.replaceWith(html);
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
            iframe = modal.find(".js-edit-zone").contents();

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

    generateTemplate.changeListingWidth = function (width, padding){
        var iframe = api.getViewCache("generateTemplate").find(".js-edit-zone").contents();
        iframe.find(".js-listing-size").attr("width", width);
        iframe.find(".js-listing img").attr("width", width - padding*2);
        iframe.find(".js-listing").css({
            "padding-left": padding,
            "padding-right": padding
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
                        table.find('img').attr({ "name": me.imageSection.name, "width": me.imageSection.width, "height": me.imageSection.height,"src": me.imageSection.src});
                        table.find('a').attr("href", me.imageSection.href);
                        if (me.imageSection.padding == true) { 
                            table.find('td').css("padding", me.currentImage.padding); 
                        } else {
                            table.find('td').css("padding", 0); 
                        };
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
                    me.imageSection = { name: table.find('img').attr("name"), width: table.find('img').width(), height: table.find('img').height(), href: table.find('a').attr("href", modal.find('.js-href-image').val()),src: table.find('img').attr("src")};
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
            //destroy accordion
            //if(modal.find(".js-accordion").data("ui-accordion")) modal.find(".js-accordion").accordion("destroy");
        }
    };

    generateTemplate.generateVideoPreview = function(el){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            iframe = modal.find(".js-edit-zone").contents(),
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
            var post = $.post('http://fileservice.crm.gabriels.net/htmlToImage', {width: videoWidth, data: html});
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

            x = (event.currentTarget.name === "width") ? true : false, //when x === true we handle the width change; when x === false the height
            c = me.currentImage;

        switch(event.type){

            /*CASE 1 when this event occurs we need to store the default image size in order
              to be able to calculate aspect ratio or to restore the default image size*/
            case 'focus':
                c.oldWidth = c.currentWidth;
                c.oldHeight = c.currentHeight;
            break;

            /*CASE 2 when this event occurs we calculate the aspect ratio and we find out the 
            new height or width */
            case 'keyup':
                //calculate aspect ratio
                var aspR = c.oldWidth / c.oldHeight;
                var s = event.currentTarget.value;  
                var size = Math.ceil(x ? s/aspR : s*aspR); 
                    size = (isNaN(size)) ? 0 : size; 

                modal.find(x ? '.js-image-size[name="height"]' : '.js-image-size[name="width"]').val(size);

                //add values to our main object
                c.currentWidth = x ? s : size;
                c.currentHeight = x ? size : s;

                //change the size of the image
                me.changeImageSize('values');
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
                var fit = modal.find(".js-fit-width");

                //update width and height size on the right panel
                me.updateImageSize(properties.width, properties.height);

                (properties.fit) ? fit.prop('checked', true) : fit.prop('checked', false);
                //update name and src
                modal.find('.js-image-name').text(properties.name);
                modal.find('.js-upload-preview img').attr("src", properties.src);

                me.currentImage = { currentHeight: properties.height, currentWidth: properties.width, padding: me.currentImage.padding };
                me.imageFitWidth = properties.fit;
            break;
        }
    };

    generateTemplate.changeImageSize = function(action){
        var me = this,
            modal = api.getViewCache("generateTemplate"),
            el = modal.find(".js-edit-zone").contents().find(".js-editable-section.active"),
            img = el.find("img"),
            table = img.closest("table"), //we use parent table width as max width
            c = me.currentImage;

        switch (action){
            //when user uses "Fit Width" input
            case 'fit':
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
                    if (c.currentWidth + c.padding * 2 > table.width()){
                        c.currentWidth = c.currentWidth - c.padding * 2,
                        c.currentHeight = c.currentHeight - c.padding * 2
                    }
                    img.attr({
                        "width": c.currentWidth ,
                        "height": c.currentHeight
                    });
                    table.find("td").css("padding", c.padding);
                    //disable inputs
                    modal.find(".js-image-size").attr("disabled", false);
                }
                //update the panel information
                var properties = { src: img.attr("src"), name: img.attr("name"), width: img.width(), height: img.height(), fit: me.imageFitWidth };
                me.updatePanelValues ('image', properties);
            break;
            //when user inputs new values for width and height
            case 'values':
                img.attr({
                    "width": c.currentWidth,
                    "height": c.currentHeight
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
                            imageContainer.find("li").last().before($(eleImg));
                            imageContainer.find("li img").last().on("load", function () {
                                imageContainer.find(".js-loader").remove();
                                Growl.success({ title: message.title, text: message.text });
                            });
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
        var preloader = (preload === true) ? '<i class="icon-spinner icon-spin js-loader"></i>' : '';
        var imgEle = '<li class="image-container">' + preloader +
                        '<div class="thumb">' +
                            '<div class="centered">' +
                                '<img data-id="' + ele.IdFile + '" src="' + ele.Url + '" name="' + ele.FileName + '">' +
                            '</div>' +
                        '</div>' +
                        '<div class="image-container__wrap">' +
                            '<div class="icon-wrapper js-select-photo">' +
                                '<a class="js-select-photo" title="Select" data-id="' + ele.IdFile + '">' +
                                    '<i class="icon-arrow-up"></i>' +
                                '</a>' +
                            '</div>' +
                            '<div class="photo-name js-select-photo">' +
                                '<div class="name js-name">' + ele.FileName + '</div>' +
                            '</div>' +
                            '<div class="icon-wrapper">' +
                                '<a class="js-delete-photo" title="Delete" data-id="' + ele.IdFile + '">' +
                                    '<i class="icon-trash"></i>' +
                                '</a>' +
                            '</div>' +
                        '</div>' +
                    '</li>';
        return imgEle;
    };

    generateTemplate.deleteImage = function (event) {
        var id = $(event.currentTarget).attr("data-id");
        var el = $(event.currentTarget).closest('li');
        api.deleteFile({ "IdFile": id }, function (result) {
            if (result.Status) {
                el.remove();
                Growl.success({ title: "Deleted", text: "The image was deleted" });
            }
        });
    };

    generateTemplate.getTemplate =  function (id){
        var x = {}, template;

            $.ajax({
                url: "/includes/templates/themes/" + id + ".txt?v=2.0.1",
                dataType: "text",
                async: false,
                success: function (data) {
                    x[id] = template = data;
                }
            });

        return Mustache.render(template);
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
