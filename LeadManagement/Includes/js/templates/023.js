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
    "page-height" : "11.13in",    //1449px
    "page-width" : "17.13in",     //2230px
    "page-count" : 2              
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "custompreview": true,          //this document needs to preview 2 pages per line and the pdf file should have 2 pages per line
  "pageperview": 2,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},
            {name: 'FreigSanMedSC',   file: 'FreigSanMedSC.otf'},
            {name: 'FreigDisProMed',  file: 'FreigDisProMed.otf'}],
  "menu": {
      "header":{
        "active":true,
        "layouts":[
          {"id":0, "active":true , "name":"gray logo"},
          {"id":1, "active":false, "name":"white logo"}
        ]
      },
      "image":false,
      "text":false,
      "agent": {
        "active":false,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"one agent"},
            {"id":1, "active":false, "name":"two agents"},
            {"id":2, "active":false, "name":"three agents"}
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
    "textonepagethree": 'content7',
    "textonepagefour": 'content8',
    "texttwopagefour": 'content9',
    "textthreepagefour": 'content10'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent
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
      'text': "Optional text here. Please update or delete.<br/><br/>  ",
      'type': "property-description"
     },{
      'id': 4,
      'height':'35px',
      'text': "Optional text here. Please update or delete.<br/><br/>  ",
      'type': "property-description"
     },{
      'id': 5,
      'height':'35px',
      'text': "Optional text here. Please update or delete.<br/><br/>  ",
      'type': "property-description"
     },{
      'id': 6,
      'height':'35px',
      'text': "Optional text here. Please update or delete.<br/><br/>  ",
      'type': "property-description"
     },{
      'id': 7,
      'height':'35px',
      'width':914,
      'text': me.buildString([me.listingData.Neighborhood, me.listingData.AddrCity, me.listingData.AddrStateAbbr]),
      'type': "single-row"
     },{
      'id': 8,
      'height':'35px',
      'width':914,
      'text':  me.listingData.Address,
      'type': "single-row"
     }]; 
    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.textOnePageTwo(me);
    me.template.textTwoPageTwo(me);
    me.template.textOnePageThree(me);
    me.template.textOnePageFour(me);
    me.template.textTwoPageFour(me);
    me.template.textThreePageFour(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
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
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"), conditions; 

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
  textTwoPageTwo : function(me){ 
    var options = {
      "text2": me.textEditorCollection[1]
    }; 
    me.renderSection(true, null, options, "texttwopagetwo");
  },
  textOnePageThree : function(me){
    var options = {
      "text1": me.textEditorCollection[3]
    };
    me.renderSection(true, null, options, "textonepagethree");
  },
  textOnePageFour : function(me){
    var options = {
      "text1": me.textEditorCollection[4]
    };
    me.renderSection(true, null, options, "textonepagefour");
  },
  textTwoPageFour : function(me){
    var options = {
      "text1": me.textEditorCollection[5]
    };
    me.renderSection(true, null, options, "texttwopagefour");
  },
  textThreePageFour : function(me){
    var options = {
      "text1": me.textEditorCollection[6]
    };
    me.renderSection(true, null, options, "textthreepagefour");
  },
  changeImageLayout : function(layout, me, add) {
    layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-image:visible");
        p = me.currentTemplateParams;
    var options = {
       text1: me.textEditorCollection[7],
       text2: me.textEditorCollection[8]
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  //-------------helpers--------------
  updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
     console.log((JSON.stringify(me.agentScheme)));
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
  agentOptions: function(me, A1, A2, A3, image){
    var imageWidth = 130,
        imageHeight = 145;

    modifier = function(a){
      return (a == false) ? false : {
            'AgentName': a.AgentName,
            'AgentTitle': a.AgentTitle,
            'AgentEmail': a.AgentEmail,
            'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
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
    console.log(A1, A2, A3);
    options = me.template.agentOptions(me, A1, A2, A3, img);      //generated JSON for the mustache template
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
          
          content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="'+color+'"><td height="20" width="49%" align="left" style="padding:12px 15px; letter-spacing: 1pt;">'+y[i]+'</td><td height="20" width="50%" align="left" style="padding:12px 15px; border-left:2px solid #FFF; font-family:FreigTexProBook; font-size: 18px;word-break: break-word;text-transform: capitalize;">'+ x[i]+'</td></tr>' : '';
        };
        $(".js-property-details tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function () {
      if ($(".js-editing-textarea input").length < 8){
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