//Today Showsheet-V
var template = {
  "version": 2.1,
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px
    "page-width" : "8.63in",     //1124
    "page-count" : 1
  },
  "fontFamily" : 0,   // 0: "Didot-Bold", 1: "Gotham-Light"
  "fonts": [{name: 'Gotham-Bold', file: 'Gotham-Bold.otf'},
            {name: 'Gotham-BoldItalic', file: 'Gotham-BoldItalic.otf'},
            {name: 'Gotham-Light', file: 'Gotham-Light.otf'},
            {name: 'Didot-Bold', file: 'Didot-Bold.ttf'}],
  "menu": {
    "header":{
      "active":true,
      "availableOnPage": 3,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"white logo"},
          {"id":1, "active":false, "name":"black logo"}
        ]
      },
      "content":{
        "options":[
          {"id":0, "active":true, "name":"DIDOT Font"},
          {"id":1, "active":false, "name":"GOTHAM Font"}
        ]
      }
    },
    "image":false,
    "text":false,
    "agent": false,
    "footer":false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
  },
  render : function (me) {
    var AD =  me.newAgentData[0];

    //general parameters
    me.currentTemplateParams = {      
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData
    };

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
     }, {
      'id': 1,
      'text': me.listingData.AddrCity,
      'type': "single-row"
     }];

     me.template.changeHeaderLayout("0", me, true, "layout");

   },

//-------------sections--------------
  changeHeaderLayout : function(layout, me, add, action){
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
        me.storeImages();
    //          H  , W   
    var size = [1449, 1124]; 
    var images = me.renderImage(size); 
    //for this type of layout we don't have any options available so we only need to load the default content
    var headerLayout = ($('.js-activate-suboption[element="header"][active="true"]').attr("layout"));
    // console.log(layoutName);
    switch (action) {
      case "layout":
        switch (layout) {
          case 0:
            var options = {
               logo: {'url': p.LogoURLWhite},
               color: "#FFFFFF",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": (me.template.fontFamily == 0) ? "Didot-Bold" : "Gotham-Bold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case 1:
            var options = {
               logo: {'url': p.LogoURLDark},
               color: "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": (me.template.fontFamily == 0) ? "Didot-Bold" : "Gotham-Bold"
            };
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
      break;
      case "content":
        switch (layout) {
          case 0:
            var options = {
               logo: {'url': (headerLayout == 0) ? p.LogoURLWhite : p.LogoURLDark},
               color: (headerLayout == 0) ? "#FFFFFF" : "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": "Didot-Bold"
            };
            me.template.fontFamily = 0;
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
          case 1:
            var options = {
               logo: {'url': (headerLayout == 0) ? p.LogoURLWhite : p.LogoURLDark},
               color: (headerLayout == 0) ? "#FFFFFF" : "#000000",
               "text0": me.textEditorCollection[0],
               "text1": me.textEditorCollection[1],
               'bigImage': { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0], containerwidth: size[1]},
               "fontFamily": "Gotham-Bold"
            };
            me.template.fontFamily = 1;
            me.renderSection(section, "#headerlayout1", options, "header");
          break;
        }
    }
  },
}