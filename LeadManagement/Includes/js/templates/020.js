//Warburg Listing Showsheet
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
    "page-height" : "11.25in",    //with 0.125" bleed
    "page-width" : "8.75in",      
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "fonts": [{name: 'FreigTexProBook', file: 'FreigTexProBook.otf'},
            {name: 'FreigSanMedSC',   file: 'FreigSanMedSC.otf'},
            {name: 'FreigDisProMed',  file: 'FreigDisProMed.otf'}],
  "menu": {
      "header": {
        "active":true,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"Copy Banner on Photo"},
            {"id":1, "active":false, "name":"Copy under Photo"}
          ]
        }
      },
      "image":false,
      "text":false,
      "agent": {
        "active":false,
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
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "agent":  'content2',
    "text":   'content3',
    "textonepage": 'content4',
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;
        //console.log('AD: '+AD+' A1: '+A1.AgentName+' A2 ' +A2.AgentName+'A3: '+me.newAgentData[3]);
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
      'width': 877,
      'text': me.listingData.Neighborhood + ', ' + me.listingData.AddrCity+', ' +me.listingData.AddrStateAbbr,
      'type': "single-row"
    }, {
      'id': 1,
      'width': 877,
      'text': me.listingData.Address,
      'type': "single-row"
    }, {
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'words': 250,
      'wordsPerLine': 8
     }, {
      'id': 3, 
      'bedroom': me.listingData.Bedroom,
      'baths':   me.listingData.BathsFull,
      'price':   me.listingData.Price,
      'charges': me.listingData.RealEstateTaxMonthly,
      'type':    me.listingData.DecodePropertyType,
      'surface': me.listingData.SqFeetInteriorDisplay,
      'amenities': me.listingData.Inclusions.split(",").join("<br>") ,
      'mls':     me.listingData.IdMLS,
      'chargesText': ((me.listingData.DecodePropertyType == "Condominium" || me.listingData.DecodePropertyType == "Condo") ? 'COMMON CHARGE' : ((me.listingData.DecodePropertyType == "Coop" || me.listingData.DecodePropertyType == "Cooperative" || me.listingData.DecodePropertyType == "Co-op") ? 'Maintenance' : false)),
      'bedroomText': ((me.listingData.Bedroom)>1) ? 'BEDROOMS' : 'BEDROOM',
      'bathText': ((me.listingData.BathsFull)>1) ? 'BATHS' : 'BATH'
    }, {
      'id': 4,
      'text': "Your view is our command.",
      'type': "single-row"
    }];
    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeTextLayout("0", me, true);
    me.template.textOnePage(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
        p = me.currentTemplateParams;
         me.storeImages();
    //for this type of layout we don't have any options available so we only need to load the default content
    switch (layout) {
      case "0":
        var size = ['', '', 1040, 400];
                var images = me.renderImage(size);
                console.log(images);
        var options = {
        "bottom": { images: [{height: size[2], width: size[3], url: images[0], url0: me.cachedImages[0]}]
                         },
           text1: me.textEditorCollection[0],
           text2: me.textEditorCollection[1]
        };
         console.log(options);
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
       case "1":
         var size = ['', '', 870, 400];
                var images = me.renderImage(size);
                console.log(images);
        var options = {
          "bottom": { images: [{height: size[2], width: size[3], url: images[0], url0: me.cachedImages[0]}]
                         },
           text1: me.textEditorCollection[0],
           text2: me.textEditorCollection[1]
        };
         console.log(options);
        me.renderSection(section, "#headerlayout2", options, "header");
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
    var l = me.currentTemplateParams.Listing, words = 250;

    var options = {
       text3: me.textEditorCollection[2],
       text4: me.textEditorCollection[3]
     };

    me.renderSection(section, "#textlayout1", options, "text");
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
        modifier('layout',  1, 'active',    false ),
        modifier('layout',  1, 'available', false ),
        modifier('layout',  2, 'active',    false ),
        modifier('layout',  2, 'available', false ),
        modifier('layout',  0, 'active',    true);
        me.updateMenuSettings('agent', 0, 'layout');
      break;
      case '[1,0,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active',    true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active',    false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
      case '[2,0,0]':
      case '[2,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  2, 'active',    true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'active',    false );
        me.updateMenuSettings('agent', 2, 'layout');
      break;
      case '[1,1,0]':
        modifier('layout',  1, 'available', true ),
        modifier('layout',  1, 'active',    true ),
        modifier('layout',  2, 'available', true ),
        modifier('layout',  0, 'available', true );
        modifier('layout',  0, 'active',    false );
        me.updateMenuSettings('agent', 1, 'layout');
      break;
    }
  },
  agentOptions: function(me, A1, A2, A3, image){
    var imageWidth = 100,
        imageHeight = 120;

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

    A1   = conditions[0] ? p.DefaultAgent : p.Agent1;
    A2   = conditions[1] ? p.Agent2 : conditions[4] ? p.Agent2 : false;
    A3   = conditions[4] ? p.Agent3 : false;
    img  = conditions[2] ? true : false;
    name = conditions[3] ? "#agentlayout1" : conditions[4] ? "#agentlayout3" : "#agentlayout2"; //layout1 for single agent (image on the left and text on the right); layout2 - two agents (image on top and text below)
    // console.log(conditions);
    options = me.template.agentOptions(me, A1, A2, A3, img);      //generated JSON for the mustache template
    // console.log(options);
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
      y[index] = $(value).find("td:last-child").html();
    });

    for ( i=0; i < x.length; i++) {
      content += 
      '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i].split('<br>').join(';') + '"/><i class="js-remove-item icon-minus-sign"></i></div>';0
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
            x[i] = x[i].split(';').join('<br>');
          
          content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="'+color+'"><td height="20" width="173" align="left" style="padding:12px 15px; letter-spacing: 1pt;">'+y[i]+'</td><td height="20" width="175" align="left" style="padding:12px 15px; border-left:2px solid #FFF; font-family:FreigTexProBook; font-size: 21px;">'+ x[i] +'</td></tr>' : '';
        };
        $(".js-property-details tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function () {
      if ($(".js-editing-textarea input").length < 10){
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
  },
  textOnePage : function(me){
    var options = {
      text5: me.textEditorCollection[4]
    };
    me.renderSection(true, null, options, "textonepage");
  }
}