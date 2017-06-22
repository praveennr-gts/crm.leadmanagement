var template = {
  "version": 2,                   //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                     //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },                              //agent images are used as div image background because of the reason below
  "imageasbackground": false,     //we have a weird behaviour when images are used in the bottom of the page (PDF) so we use them as background to avoid the content going on two pages
  "multipleagents": false,         //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "11.13in",    //1449px
    "page-width" : "8.63in",      //1124px
    "page-count" : 2            
  },
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'white',
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent": {
        "active":true,
        "layout": false,
        "content":false,
        "source":{
          "options":[
            { "id":0, "active":true , "name":"listing agent"},
            { "id":1, "active":false, "name":"current agent"}
          ]
        }
      },
      "footer":false,
      "theme": false,
      "page": false,
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "agent":  'content2',
  },
  //-------------render--------------
  render : function (me) {

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false;

   me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1
    }; 
    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true); 
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
    //for this type of layout we don't have any options available so we only need to load the default content
    var width = "";   
    var options = {
       text1: { 'id': 1, 'text': p.Listing.Address, 'width': 650},
       text2: { 'id': 2, 'text': p.Listing.AddrCity+', '+p.Listing.AddrStateAbbr+','+p.Listing.AddrZip, 'width': 650}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeAgentLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.iframe.find(".js-agent");
    var p = me.currentTemplateParams,
        AgentURl = p.DefaultAgent.WebsiteURL;

    layout == 0 ? (A1 = p.Agent1) : (A1 = p.DefaultAgent);
    var options = me.template.agentOptions(me, A1, AgentURl);
    me.renderSection(section, "#agentlayout1", options, "agent");          
  },
  agentOptions: function(me, A1, AgentURl){
    modifier = function(A){
      return (A == false) ? false : {
            'AgentEmail': A.AgentEmail,
            'AgentPhonePrimary': A.AgentPhonePrimary.replace("+1",""),            
            'AgentUrl' : (AgentURl == false) ? false : AgentURl
      }
    }
    return {
        'Agent1': modifier(A1)
    }
  },  
  textEditor : function(e, me){
    var el = $(e.currentTarget),
        content = '',
        listingData = me.listingData;
    var x = [], y = [], i;

    $.each(me.iframe.find(".js-property-details tr"), function(index, value ) {
      x[index] = $(value).find("td:first-child").text();
      y[index] = $(value).find("td:last-child").text();
    });

    for ( i=0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>'+ x[i] +'</label><input type="text" value="'+ y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
        '<div class="js-edit-box edit-box small" height="70" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea" height="70" style="height:70px">' + content + '</div>' +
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
    me.modal.find(".js-modal-content").append(html);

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
          content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="'+color+'"><td height="20" width="173" align="left" style="padding:12px 15px; letter-spacing: 1pt;">'+y[i]+'</td><td height="20" width="175" align="left" style="padding:12px 15px; border-left:2px solid #FFF; font-family:FreigTexProBook; font-size: 19px;">'+ x[i] +'</td></tr>' : '';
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
}