//Warburg Listing Showsheet - 6 Pages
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
    "page-height" : "11.13in",    //1449px changed to 1336 and 120px/in resolution 
    "page-width" : "25.63in",     //3337px changed to 3076 and 120px/in resolution (because of the "empty row issue") -0.084
    "page-count" : 2
  },
  "custompreview": true, 
  "pageperview": 3,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},
            {name: 'FreigSanMedSC',   file: 'FreigSanMedSC.otf'},
            {name: 'FreigDisProMed',  file: 'FreigDisProMed.otf'}],
  "menu": {
      "header":{
        "active":true,
        "availableOnPage": 3,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"gray logo"},
            {"id":1, "active":false, "name":"white logo"}
          ]
        }
      },
      "image":false,
      "text":false,
      "agent": {
        "active":false,
        "availableOnPage": 2,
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
    "agent":  'content2',
    "text":   'content3',
    "image":  'content4',
    "textonepagetwo": 'content5',
    "texttwopagetwo": 'content6',
    "textonepageone":'content7',
    "texttwopageone":'content8',
    "textthreepageone":'content13',
    "textonepagefour":'content9',
    "textonepagesix":'content10',
    "texttwopagesix":'content11',
    "textthreepagesix":'content12'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent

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
      'height':'35px',
      'text': "Optional text here. Please update or delete. ",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 3,
      'height':'35px',
      'text': "Optional text here. Please update or delete. ",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 4,
      'height':'35px',
      'text': "Optional text here. Please update or delete. ",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 5,
      'height':'35px',
      'text': "Optional text here. Please update or delete. ",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 6,
      'height':'35px',
      'text': "Optional text here. Please update or delete. ",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 7,
      'height':'35px',
      'text': "Optional text here. Please update or delete. ",
      'type': "single-row",
      'mandatory': true
     },{
      'id': 8,
      'width': 865,
      'text': me.buildString([me.listingData.Neighborhood,me.listingData.AddrCity, me.listingData.AddrStateAbbr]),
      'type': "single-row"
     }, {
      'id': 9,
      'width': 856,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 10,
      'height':'35px',
      'text': "Optional text here. Please update or delete. ",
      'type': "single-row",
      'mandatory': true
     },];

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.textOnePageTwo(me);
    me.template.textTwoPageTwo(me);

    me.template.textOnePageOne(me);
    me.template.textTwoPageOne(me);
    me.template.textThreePageOne(me);
    me.template.textOnePageFour(me);
    me.template.textOnePageSix(me);
    me.template.textTwoPageSix(me);
    me.template.textThreePageSix(me);
  },
  textOnePageOne : function(me){
    var options = {
      "text1": me.textEditorCollection[2]
    };
    me.renderSection(true, null, options, "textonepageone");
  },
  textTwoPageOne : function(me){
    var options = {
      "text1": me.textEditorCollection[3]
    };
    me.renderSection(true, null, options, "texttwopageone");
  },
  textThreePageOne: function(me){
    var options = {
      "text1": me.textEditorCollection[10]
    };
    me.renderSection(true, null, options, "textthreepageone");
  },
  textOnePageFour : function(me){
    var options = {
      "text1": me.textEditorCollection[4]
    };
    me.renderSection(true, null, options, "textonepagefour");
  },
  textOnePageSix : function(me){
    var options = {
      "text1": me.textEditorCollection[5]
    };
    me.renderSection(true, null, options, "textonepagesix");
  },
  textTwoPageSix : function(me){
    var options = {
      "text1": me.textEditorCollection[6]
    };
    me.renderSection(true, null, options, "texttwopagesix");
  },
  textThreePageSix : function(me){
    var options = {
      "text1": me.textEditorCollection[7]
    };
    me.renderSection(true, null, options, "textthreepagesix");
  },
  
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
    // console.log(layout,add);
    //for this type of layout we don't have any options available so we only need to load the default content
    switch (layout) {
      case 0:
        var options = {
           logo: "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-gray.png",
           color: "#FFFFFF"
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case 1:
        var options = {
           logo: "https://xcelerate-us.s3.amazonaws.com/logos/custom/warburg/warburg-logo-white.png",
           color: "#796F6E"
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
    }
  },
  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions,conditions1; 

    switch (action){
      case "layout":
        conditions = [ me.agentScheme[2] == 1, layout == 1 && me.agentScheme[2] == 0,  me.agentScheme[1] == 0, layout == 0 , layout == 2 && me.agentScheme[2] == 0];
        me.template.changeData(me, 0, layout, section, conditions);
      break;
      case "content":
        conditions = [ me.agentScheme[2] == 1, me.agentScheme[0] == 1 && me.agentScheme[2] == 0, layout == 0, me.agentScheme[0] == 0, me.agentScheme[0] == 2 && me.agentScheme[2] == 0 ]; 
        me.template.changeData(me, 1, layout, section, conditions);
      break;
      case "source":
        conditions = [ layout == 1, me.agentScheme[0] == 1 && me.agentScheme[1] == 0, me.agentScheme[1] == 0, me.agentScheme[0] == 0 || layout == 1, me.agentScheme[0] == 2];
        me.template.changeData(me, 2, layout, section, conditions);       
      break;
    }
  },
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var l = me.currentTemplateParams.Listing, words = 50;
    // console.log(l)
    var options = {    
        text4: {'id': 0, 
                'price':   l.Price,
                'charges': l.MonthlyCCMaintainence,
                'type':    l.DecodePropertyType,
                'mls':     l.IdMLS,
                'amenities': l.Inclusions.split(",").join(";<br>") ,
                'tax': l.RealEstateTaxMonthly,
                'pet': (l.CatchAll = 'Pet PolicyPets Allowed.') ? 'Yes'  : 'No',
                'bedroom': l.Bedroom,
                'baths':   l.BathsFull,
                'rooms': parseInt(l.Bedroom) + parseInt(l.BathsFull),
                'surface': l.SqFeetInteriorDisplay,
                'chargesText': ((l.DecodePropertyType == "Condominium" || l.DecodePropertyType == "Condo") ? 'Common Charge' : ((l.DecodePropertyType == "Coop" || l.DecodePropertyType == "Cooperative" || l.DecodePropertyType == "Co-op") ? 'Maintenance' : false)),
                'bedroomText': ((l.Bedroom)>1) ? 'BEDS' : 'BED',
                'roomText': ((parseInt(l.Bedroom) + parseInt(l.BathsFull))>1) ? 'ROOMS' : 'ROOM',
                'bathText': ((l.BathsFull)>1) ? 'BATHS' : 'BATH'
              }
        };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  changeImageLayout : function(layout, me, add) {
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-image:visible");
        p = me.currentTemplateParams;
    var options = {
      "text8": me.textEditorCollection[8],
      "text9": me.textEditorCollection[9],
       // text1: { 'id': 1, 'text': me.buildString([p.Listing.Neighborhood, p.Listing.AddrCity, p.Listing.AddrStateAbbr]), 'width': 914},
       // text2: { 'id': 2, 'text': p.Listing.Address, 'width': 914},
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  textOnePageTwo : function(me){
    var options = {
      "text1": me.textEditorCollection[0]
    };
    me.renderSection(true, null, options, "textonepagetwo");
  },
  textTwoPageTwo : function(me){ 
    var options = {
      "text2": me.textEditorCollection[1]
    }; 
    //console.log("options.."+JSON.stringify(options));
    me.renderSection(true, null, options, "texttwopagetwo");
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
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active', true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active', false );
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
      break;
    }
    // console.log(me.agentScheme);
  },
  agentOptions: function(me, A1, A2, A3, image, imageWidth, imageHeight){
    // var imageWidth = 100,
    //     imageHeight = 130;

    modifier = function(a){
      return (a == false) ? false : {
        'AgentName': a.AgentName,
        'AgentTitle': a.AgentTitle,
        'AgentEmail': a.AgentEmail,
        'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),        
        'AgentPhoneMobile': a.AgentPhoneMobile.replace(/\+1/g,""),
        'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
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
    imageWidth = conditions[3] ? 280 : conditions[4] ? 150 : 291;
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
      if ($(".js-editing-textarea input").length < 6){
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