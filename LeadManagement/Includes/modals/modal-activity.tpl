<div class="modal fade" data-title="{{title}}">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                <h6 id="modal-formLabel">{{title}}</h6>
            </div>
            <div class="modal-body">
                <form id="frm_activity" class="form-horizontal fill-up separate-sections" >
                    {{#showActivityTypeDropdown}}
                    <label>Activity Type</label>
                    <select name="activitytype" class="uniform">
                        <option value="0">--Select Activity--</option>
                        <option value="10">Email Sent</option>
                        <option value="20">Called</option>
                    </select>
                  {{/showActivityTypeDropdown}}
                  {{^showActivityTypeDropdown}}
                  <input type="hidden" name="activitytype" />
                  {{/showActivityTypeDropdown}}
                  <label>{{commentsLabel}}</label>
                    <textarea rows="6" name="comments" class="validate[required] textarea" data-prompt-position="topLeft" data-errormessage-value-missing="Your {{CommentsLabel}}  Required!"/>
                </form>
            </div>
            <div class="modal-footer">
                <button class="btn btn-default" data-dismiss="modal">Cancel</button>
                <button class="btn btn-blue btn-submit">Submit</button>
            </div>
        </div>
    </div>
</div>