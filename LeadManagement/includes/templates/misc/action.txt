  {{#row}}
  <div class="btn-group" data-idagent="{{idagent}}" data-idlead="{{idlead}}">
    <button class="btn btn-default dropdown-default activity" data-type='0'>
      <i class="icon-cog"></i> Follow-Up
    </button>
    <button class="btn btn-default dropdown-toggle" data-toggle="dropdown">
      <span class="caret"></span>
    </button>
    <ul class="dropdown-menu">
      <li>
        <a href="javascript:void(0)" class="activity" data-type='10'>Email Sent</a>
      </li>
      <li>
        <a href="javascript:void(0)" class="activity" data-type='20'>Called</a>
      </li>
      <li class="divider"></li>
      <li>
        <a href="javascript:void(0)" class="activity" data-type='1' >Reassign</a>
      </li>
      <li>
        <a href="javascript:void(0)" class="activity" data-type='30'>Add Note</a>
      </li>
    </ul>
  </div>
  {{/row}}
