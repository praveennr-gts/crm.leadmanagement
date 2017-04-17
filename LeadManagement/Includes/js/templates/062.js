var template = {                   
  "version": 2.1,                  
  "documenttype":"flyer",          
  "templayouts": { 
    "agent": 0,                   
    "text": 0                      
  },
  "imageasbackground": true,
  "multipleagents": true,          
  "pdfsettings": {
    "page-height" : "11in",     
    "page-width" : "8.5in", //1335px 
    "page-count" : 1
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Medium', file: 'BentonSans-Medium.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image":{
        "active":true,
        "availableOnPage": 1,
        "layouts":[         
          {"id":0, "active":true , "name":"1 image"},
          {"id":1, "active":false , "name":"2 images"}
        ]
      },
      "agent": {
        "active":false,
      },
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
  "header":   'content1',
  "text":   'content2',
  "image":   'content3',
  "textpage":   'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [{
      'id': 0,
      'text':  me.agentData.WebsiteURL,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 2,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 3,
      'text': 'Ure, nostrum comniae si od etur? Epro est accabor aut veliqui cupta erumquiducia cus dolupta quaspelibus erchil ea',
      'type': "single-row"
    },{
      'id': 4,
      'text':'Sotheby’s International Realty is a licensed trademark to Sotheby’s International Realty Affiliates LLC. An Equal Opportunity Company. Equal Housing Opportunity. Each Office is Independently Owned and Operated.',
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true, "layout");
    me.template.changeTextPageLayout("0", me, true);
    // me.template.changeTextLayout("0", me, true);  
    // me.template.pageTwoImageLayout(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'logo': { 'url': p.LogoURLDark}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
   changeTextLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
       var p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
   changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-image:visible");
    var showImage = true;
    switch (layout) {
    case "0":
    var size = [1054, 298, 0, 0]; 
    var images = me.renderImage(size);
    var options = {
      
       // small: { images: [{height: size[2], width: size[3],   url: images[1], urlO: me.cachedImages[1], padding: '50px 15px 30px 54px', containerwidth: '353'},
       //                        {height: size[2], width: size[3],   url: images[2], urlO: me.cachedImages[2], padding: '50px 15px 30px 15px', containerwidth: '314'}
       //                        ] 
       //              },
            Big:  { 'images': [{height: size[1], width: size[0], url: images[0], urlO: me.cachedImages[0]}]
                                  }
    };
    me.renderSection(section, "#imagelayout1", options, "image");
    break;
    case "1":
    var size = [511, 298, 0, 0]; 
    var images = me.renderImage(size);
    var options = {
        small: { 'images': [{height: size[1], width: size[0],   url: images[1], urlO: me.cachedImages[1], padding: '0 16px 0 0'},
                {height: size[1], width: size[0],   url: images[2], urlO: me.cachedImages[2], padding: '0 0 0 0'}] 
                    }
    };
    me.renderSection(section, "#imagelayout2", options, "image");
    break;
  }
  },
   updateAgentMenu: function(me) {
      modifier = function(action, layout, attribute, state) {
          me.modal.find('.js-activate-suboption[action="' + action + '"][layout="' + layout + '"]').attr(attribute, state)
      };
      switch (JSON.stringify(me.agentScheme)) {
          case '[0,0,0]':
          case '[0,1,0]':
              modifier('source', 1, 'active', false);
              me.updateMenuSettings('agent', 0, 'source');
              break;
          case '[1,0,0]':
              modifier('layout', 0, 'available', true),
                  modifier('content', 0, 'available', true),
                  modifier('source', 1, 'available', true),
                  modifier('content', 0, 'active', true),
                  modifier('content', 1, 'active', false);
              me.updateMenuSettings('agent', 0, 'content');
              break;
          case '[1,0,1]':
              modifier('layout', 0, 'active', false);
              modifier('content', 0, 'available', true),
              me.updateMenuSettings('agent', 1, 'layout');
              break;
          case '[1,1,0]':
              modifier('layout', 0, 'available', true),
                  modifier('content', 0, 'available', true),
                  modifier('source', 1, 'available', true);
              break;
          case '[1,1,1]':
              modifier('layout', 0, 'available', false),
                  modifier('layout', 0, 'active', false),
                  modifier('layout', 1, 'active', true),
                  modifier('content', 0, 'available', true),
                  modifier('content', 1, 'active', true),
              me.updateMenuSettings('agent', 1, 'layout');
              me.updateMenuSettings('agent', 1, 'content');
              break;
      }
  },
  changeTextPageLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-one:visible");
       var p = me.currentTemplateParams;
  
    var options = {
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3],
      'text4': me.textEditorCollection[4]
    };
    me.renderSection(section, "#textpagelayout1", options, "textpage");
  }

}
