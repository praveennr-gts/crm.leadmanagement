var template = {                   
  "version": 2.1,                  //version 1.2; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.71in",  //1522px     //height per page 1031px - 4 pages //after refactoring 1)1027px, 2)1028px 3)1027px 4)1028px
    "page-width" : "9.21in",     //1197px
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'TrajanBold', file: 'TrajanBold.ttf'},
            {name: 'MyriadPro-Light', file: 'MyriadPro-Light.otf'},
            {name: 'MyriadPro-Regular', file: 'MyriadPro-Regular.otf'},
            {name: 'MyriadPro-Cond', file: 'MyriadPro-Cond.otf'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent": false,
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "imagepageone":  'content1',
    "footer":         'content1',
    "imagepagetwo":   'content2',
    "header":         'content2',
    "textpagethree":   'content3',
    "imagepagethree":  'content3',
    "image": 'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text': 'Rodeo Realty Inc. does not guarantee the accuracy of square footage, lot size or other information concerning the property by the seller. This is not intended as a solicitation if your property is currently listed..  Rodeo Realty Marketing Department',
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.AddrDisplay+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 3,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    }, {
      'id': 4,
      'text': 'www.rodeore.com',
      'type': "single-row"
    }];

    //load each section
    me.template.pageOneImageLayout(me); 
    me.template.changeFooterLayout("0", me, true);
    me.template.pageTwoImageLayout(me);
    me.template.changeHeaderLayout(me);
    me.template.pageThreeImageLayout(me);
    me.template.pageThreeTextLayout(me);
    me.template.changeImageLayout("0", me, true); 
    
  },
  //-------------sections--------------
  pageOneImageLayout: function (me) {
   
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 558, "width": 1335 }
    };

   me.renderSection(true, null, options, "imagepageone");

  },
  changeFooterLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-footer:visible"),
        p = me.currentTemplateParams,
        agentData = (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
        console.log(me.agentData)
    var options = {
      "agent": me.template.agentOptions(me, agentData, true, 148, 171, 0, 400),
      'logo': { 'url': p.LogoURL},
      'text1': me.textEditorCollection[0]
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },
  pageTwoImageLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 558, "width": 1335 }
    };
    me.renderSection(true, null, options, "imagepagetwo");
  },
  changeHeaderLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      'text4': me.textEditorCollection[1],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(true, null, options, "header");
  },
  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
        p = me.currentTemplateParams;

        me.storeImages();
        switch (layout) {
        case "0":
          //          H  , W   , h  , w 
          var size =  ['', '',360, 548]; 
          var images = me.renderImage(size);
          var options = {
              left:  { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '0px 10px 10px 40px'},
                                {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0px 10px 0px 40px'}]
                     },
              right: { images: [{height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '0px 40px 10px 0px'},
                                {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], padding: '0px 40px 0px 0px'}]
                     }
            };
          me.renderSection(section, "#imagelayout1", options, "image");
          break;
        case "1":
            //          H  , W   , h  , w 
            var size = [590, 548, 290, 548]; 
            var images = me.renderImage(size);
            var options = {
              small: { images: [{height: size[2], width: size[3], url: images[0], urlO: me.cachedImages[0], padding: '40px 10px 10px 40px'},
                                {height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], padding: '0px 10px 40px 40px'}]
                      },
                IMAGE: {  height: size[0], width: size[3], url: images[2], urlO: me.cachedImages[2], padding: '40px 40px 40px 0px'}
            };

           me.renderSection(section, "#imagelayout2", options, 'image');
        break;
        }
  },
  pageThreeTextLayout : function(me){
    var p = me.currentTemplateParams;

    var options = {
      "text5": me.textEditorCollection[0],
      "text6": me.textEditorCollection[2],
      "text7": me.textEditorCollection[3],
      "text8": me.textEditorCollection[4]
    };
    me.renderSection(true, null, options, "textpagethree");
  },
  pageThreeImageLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "image": {"height": 420, "padding": '5px 100px 0px 100px;'}
    };
    me.renderSection(true, null, options, "imagepagethree");
  },
   agentOptions: function(me, agent, image, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': agent.AgentPhonePrimary, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'websiteURL': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  }
}