//Warburg Listing Showsheet - 4 Pages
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
    "page-height" : "11.25in",    //0.125 bleed added; 1350px used
    "page-width" : "17.25in",     //XTR-69             2070px used
    "page-count" : 2              
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "custompreview": true,          //this document needs to preview 2 pages per line and the pdf file should have 2 pages per line
  "pageperview": 2,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},
            {name: 'FreigSanMedSC',   file: 'FreigSanMedSC.otf'}],
  "menu": {
    "cover":{
        "active":true,
        "availableOnPage": 2,
        "layouts":[
             {"id":0, "active":true , "name":"Cream Header"},
             {"id":1, "active":false, "name":"White Header"},
             {"id":2, "active":false, "name":"Grey Header"},
             {"id":3, "active":false, "name":"Full Bleed"}
        ]
       },
      "header":{
        "active":false,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"Gray Logo"},
            {"id":1, "active":false, "name":"White Logo"},
            {"id":2, "active":false, "name":"Red Logo"}
          ]
        }
      },
      "image":{
         "active":false,
         "availableOnPage": 4,
          "layouts":[
             {"id":0, "active":true , "name":"3 Horizontal Images"},
             {"id":1, "active":false, "name":"2 Horizontal + 2 Square Images"},
             {"id":2, "active":false, "name":"2 Square + 1 Horizontal + 2 Square"},
             {"id":3, "active":false, "name":"1 Horizontal + 3 Square Images + 1 Square Text"},
             {"id":4, "active":false, "name":"1 Image with text"}
          ]
      },
      "text":false,
      "agent": {
        "active":false,
        "availableOnPage": 1,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"},
            {"id":2, "active":false, "name":"3 agents"}
          ]
        },
        "content":{
          "options":[
             {"id":0, "active":true , "name":"Headshot"},
             {"id":1, "active":false, "name":"Text-Only"}
          ]
        },
        "source":{
          "options":[
            {"id":0, "active":true , "name":"listing agent"},
            {"id":1, "active":false, "name":"current agent"}
          ]
        }
      },
      "footer":false,
      "theme": false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "cover": 'content1',
    "agent":  'content2',
    "text":   'content3',
    "textpageoneone":  'content6',
    "textonepagetwo": 'content5',
    "textonepagethree": 'content7'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent
    // me.headerScheme = [0];
    // console.log(me);
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

     me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
       'type': "property-description"
     },
     {
      'id': 1,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     },{
      'id': 2,
      'text': "",
       'type': "single-row"
     },{
      'id': 3,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "property-description",
      'mandatory': true
     },{
      'id': 4,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 5,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 6,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 7,
      'height':'35px',
      'width':961,
      'text': me.buildString([me.listingData.Neighborhood, me.listingData.AddrCity, me.listingData.AddrStateAbbr]),
      'type': "single-row",
      'color':"#FFF"
     },{
      'id': 8,
      'height':'35px',
      'width':961,
      'text':  me.listingData.Address,
      'type': "single-row",
      'color':"#FFF"
     },{
      'id': 9,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 10,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 11,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 12,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 13,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 14,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 15,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 16,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 17,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 18,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 19,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 20,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 21,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 22,
      'height':'35px',
      'text': "Optional text here. Please update or delete.",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 23,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
     }]; 
    //load each section
    me.template.changeCoverLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.textOnePageTwo(me);
    me.template.textOnePageThree(me);
  },

  changeImageLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-one:visible");
        p = me.currentTemplateParams;

        switch (layout) {
         case "0":
            var options = {
              "text0": me.textEditorCollection[4],
              "text1": me.textEditorCollection[5],
              "text2": me.textEditorCollection[6]
            }; 
          me.renderSection(section, "#textpageoneonelayout1", options, "textpageoneone");
          break;
          case "1":
            var options = {
              "text0": me.textEditorCollection[9],
              "text1": me.textEditorCollection[10],
              "text2": me.textEditorCollection[11],
              "text3": me.textEditorCollection[12]
            }; 
          me.renderSection(section, "#textpageonetwolayout1", options, "textpageoneone");
          break;
          case "2":
            var options = {
              "text0": me.textEditorCollection[13],
              "text1": me.textEditorCollection[14],
              "text2": me.textEditorCollection[15],
              "text3": me.textEditorCollection[16],
              "text4": me.textEditorCollection[17]
            }; 
          me.renderSection(section, "#textpageonethreelayout1", options, "textpageoneone");
          break;
          case "3":
            var options = {
              "text0": me.textEditorCollection[18],
              "text1": me.textEditorCollection[19],
              "text2": me.textEditorCollection[20],
              "text3": me.textEditorCollection[21],
              "text4": me.textEditorCollection[1]
            }; 
          me.renderSection(section, "#textpageonefourlayout1", options, "textpageoneone");
          break;
          case "4":
            var options = {
              "text0": me.textEditorCollection[22],
              "text1": me.textEditorCollection[23]
            }; 
          me.renderSection(section, "#textpageonefivelayout1", options, "textpageoneone");
          break;
       }   
  },

  modifier :function(me, action, layout, attribute, state){
     me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)
   },

  changeCoverLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-cover:visible"),
        p = me.currentTemplateParams;

    me.storeImages();
    switch (layout) {
      case "0":
        var size = [1031, 635]; 
        var images = me.renderImage(size);
        var options = {
          text1: me.textEditorCollection[7],
          text2: me.textEditorCollection[8],
          logo : "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-gray.png",
          pos :"absolute",
          bgcol: "#796F6E",
          headerbg : "#FCFBF0",
          IMAGE: { height : size[0]}
        };

        me.template.modifier(me, 'layout',  0, 'active', true );
        me.template.modifier(me, 'layout',  1, 'active', false );
        me.template.modifier(me, 'layout',  2, 'active', false );

        //, url: images[0], urlO: me.cachedImages[0] 

        me.textEditorCollection[7].color = "#FFF";
        me.textEditorCollection[8].color = "#FFF";

        me.renderSection(section, "#coverlayout1", options, "cover");
      break;
      case "1":
        var size = [814, 635]; 
        var images = me.renderImage(size);
        var options = {
           text1: me.textEditorCollection[7],
           text2: me.textEditorCollection[8],
           logo : "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-gray.png",
           pos :"static",
           bgcol: "#FFF",
           headerbg : "#FFF",
           IMAGE: { height : size[0]}
        };

        me.template.modifier(me, 'layout',  0, 'active', true );
        me.template.modifier(me, 'layout',  1, 'active', false );
        me.template.modifier(me, 'layout',  2, 'active', false );

        //, url: images[0], urlO: me.cachedImages[0] 

        me.textEditorCollection[7].color = "#796F6E";
        me.textEditorCollection[8].color = "#796F6E";

        me.renderSection(section, "#coverlayout2", options, "cover");        
      break;
      case "2":
        var size = [1031, 635]; 
        var images = me.renderImage(size);
        var options = {
           text1: me.textEditorCollection[7],
           text2: me.textEditorCollection[8],
           logo : "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-white.png",
           pos :"absolute",
           bgcol: "#796F6E",
           headerbg : "#796F6E",
           IMAGE: { height : size[0]}
        };

        me.template.modifier(me, 'layout',  0, 'active', false );
        me.template.modifier(me, 'layout',  1, 'active', true );
        me.template.modifier(me, 'layout',  2, 'active', false );

        //, url: images[0], urlO: me.cachedImages[0] 

        me.textEditorCollection[7].color = "#FFF";
        me.textEditorCollection[8].color = "#FFF";

        me.renderSection(section, "#coverlayout1", options, "cover");        
      break;
      case "3":
        var size = [1350, 635]; 
        var images = me.renderImage(size);
        var options = {
           text1: me.textEditorCollection[7],
           text2: me.textEditorCollection[8],
           logo : "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-white.png",
           pos :"absolute",
           bgcol: "#796F6E",
           IMAGE: { height : size[0]}
        };

        me.template.modifier(me, 'layout',  0, 'active', false );
        me.template.modifier(me, 'layout',  1, 'active', true );
        me.template.modifier(me, 'layout',  2, 'active', false );

        //, url: images[0], urlO: me.cachedImages[0] 

        me.textEditorCollection[7].color = "#FFF";
        me.textEditorCollection[8].color = "#FFF";

        me.renderSection(section, "#coverlayout1", options, "cover");        
      break;
    }
  },

  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");

    switch (layout) {
      case "0":
        var options = {
           "header": {"logo": "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-gray.png"}
        };
         me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "1":
        var options = {
           "header": {"logo": "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-white.png"}
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "2":
        var options = {
           "header": {"logo": "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-red.png"}
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
    }
  },
  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions; 

    switch (action){
      case "layout":
        conditions = [ me.agentScheme[2] == 1, layout == 1 && me.agentScheme[2] == 0,  me.agentScheme[1] == 0, layout == 0 , layout == 2 && me.agentScheme[2] == 0];
        me.template.changeData(me, 0, layout, section, conditions);
      break;
      case "content":
        conditions = [ me.agentScheme[2] == 1, me.agentScheme[0] == 1 && me.agentScheme[2] == 0, layout == 0, me.agentScheme[1] == 1 && me.agentScheme[0] == 0, me.agentScheme[0] == 2 && me.agentScheme[2] == 0 ]; 
        me.template.changeData(me, 1, layout, section, conditions);
      break;
      case "source":
        conditions = [ layout == 1, me.agentScheme[0] == 1 && me.agentScheme[1] == 0, me.agentScheme[1] == 0, me.agentScheme[0] == 0 || layout == 1, me.agentScheme[2] == 0];
        me.template.changeData(me, 2, layout, section, conditions);       
      break;
      // [1,1,0]
      // console.log(me.agentScheme[0] == 1 && me.agentScheme[1] == 0)
    }
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var l = me.currentTemplateParams.Listing, words = 50;
    // console.log(l)
    var options = {  
        text4: {'id': 0, 
               'bedroom': l.Bedroom,
               'baths':   l.BathsFull,
               'price':   l.Price,
               'charges': l.MonthlyCCMaintainence,
               'type':    l.DecodePropertyType,
               'surface': l.SqFeetInteriorDisplay,
               'mls':     l.IdMLS,
               'rooms': parseInt(l.Bedroom) + parseInt(l.BathsFull),
               'amenities': l.Inclusions.split(",").join(";<br>") ,
               'tax': l.RealEstateTaxMonthly,
               'pet': (l.CatchAll = 'Pet PolicyPets Allowed.') ? 'Yes'  : 'No',
               'chargesText': ((l.DecodePropertyType == "Condominium" || l.DecodePropertyType == "Condo") ? 'Common Charge' : ((l.DecodePropertyType == "Coop" || l.DecodePropertyType == "Cooperative" || l.DecodePropertyType == "Co-op") ? 'Maintenance' : false)),
               'bedroomText': ((l.Bedroom)>1) ? 'BEDS' : 'BED',
               'roomText': ((parseInt(l.Bedroom) + parseInt(l.BathsFull))>1) ? 'ROOMS' : 'ROOM',
               'bathText': ((l.BathsFull)>1) ? 'BATHS' : 'BATH'
             }
        };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  textOnePageTwo : function(me){
    var options = {
      "text1": me.textEditorCollection[0]
    };
    me.renderSection(true, null, options, "textonepagetwo");
  },
  textOnePageThree : function(me){
    var options = {
      "text1": me.textEditorCollection[3]
    };
    me.renderSection(true, null, options, "textonepagethree");
  },
  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  2, 'available', true );
      break;
      case '[0,0,1]':
      case '[1,0,1]':
      case '[2,0,1]':
      case '[0,1,1]':
      case '[1,1,1]':
      case '[2,1,1]':
        modifier('layout',  1, 'active', false ),
        modifier('layout',  1, 'available', false ),
        modifier('layout',  2, 'active', false ),
        modifier('layout',  2, 'available', false ),
        modifier('layout',  0, 'active', true);
        me.updateMenuSettings('agent', 0, 'layout');
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active', false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
      case '[2,0,0]':
      case '[2,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  2, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active', false );
      break;
      case '[1,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'available', true );
        modifier('layout',  0, 'active', false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
    }
  },
  agentOptions: function(me, A1, A2, A3, image, imageWidth, imageHeight) {
    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
            'AgentPhoneMobile': a.AgentPhoneMobile.replace(/\+1/g,""),
            'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, false) : false,
            'imageWidth': imageWidth,
            'imageHeight': imageHeight
      }
    };
    return { 'Agent1': modifier(A1), 'Agent2': modifier(A2), 'Agent3': modifier(A3)  }
  },
  changeData: function(me, schemeNumber, layout, section, conditions){
    p = me.currentTemplateParams,
    A1   = conditions[0] ? p.DefaultAgent : (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
    A2   = conditions[1] ? p.Agent2 : conditions[4] ? p.Agent2 : false;
    A3   = conditions[4] ? p.Agent3 : false;
    img  = conditions[2] ? true : false;
    name = conditions[3] ? "#agentlayout1" : conditions[4] ? "#agentlayout3" : "#agentlayout2"; //layout1 for single agent (image on the left and text on the right); layout2 - two agents (image on top and text below)

    imageWidth = conditions[3] ? 280 : conditions[4] ? 150 : 300;
    imageHeight = conditions[3] ? 280 : conditions[4] ? 150 : 180;

    options = me.template.agentOptions(me, A1, A2, A3, img, imageWidth, imageHeight);      //generated JSON for the mustache template
    me.renderSection(section, name, options, "agent");        //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout);          //update scheme
    me.template.updateAgentMenu(me);                          //update UI
  },

  textEditor : function(e, me){
    var el = $(e.currentTarget),
        content = '',
        listingData = me.listingData;
    var x = [], y = [], i;

    $.each($(".js-property-details tr"), function(index, value ) {
      x[index] = $(value).find("td:first-child").text();
      y[index] = $(value).find("td:last-child").text();
    });

    for ( i=0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
        '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
            '<div class="js-add-info add-info">Add new</div>' +
            '<div class="wrap-btn">' +
                '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
            '</div>' +
            '<div class="js-info-overlay info-overlay">'+
              '<div><input name="name" type="text" placeholder="Name"></div>' +
              '<div><input name="value" type="text" placeholder="Value"></div>' +
              '<div>' +
                '<button style="margin-right: 4px;" type="button" class="js-cancel-adding btn btn-default">Cancel</button>' +
                '<button type="button" class="js-add-input btn btn-blue">Add</button>' +
              '</div>' +
            '</div>'
        '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
        $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function () {
        $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function () {
        $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function () {
        var content = '',i = 0,j = 0,x = [],y = [],color;
        $.each($(".js-editing-textarea > div"), function(index, value ) {
          if ($(value).find('input').val() != ''){
            x[index] = $(value).find('input').val();
            y[index] = $(value).find('label').text().toUpperCase();
          };
        });
        $(".js-edit-box").remove();
        
        for ( i=0; i < x.length; i++) {
          color =  (i % 2 === 0)  ? '#796F6E' : '#958A88';
           //if(y[i].toLowerCase().trim() == "amenities") 
            x[i] = x[i].split(";").join(";<br>");
          
          content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="'+color+'"><td height="20" width="130" align="left"><div style="padding:12px 15px; overflow: hidden;">'+y[i]+'</div></td><td height="20" width="130" align="left" style="border-left:2px solid #FFF; font-family:FreigTexProBook; font-size: 18px;"><div style="padding:12px 15px; overflow: hidden;">'+ x[i]+'</div></td></tr>' : '';
        };
        $(".js-property-details tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function () {
      if ($(".js-editing-textarea input").length < 7){
        $(".js-info-overlay").show();
      }
    });

    $('.js-add-input').on('click', function () {
      var overlay = $(".js-info-overlay");
      var name = overlay.find("input[name='name']").val();
      var value = overlay.find("input[name='value']").val();
      if (name != '') {
        $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">'+ name +'</label><input type="text" value="'+ value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
      };
      overlay.find("input").val('');
      overlay.hide();
    });

    $('.js-cancel-adding').on('click', function () {
      $(".js-info-overlay").hide();
    });
  }
}