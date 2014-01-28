<div class="modal fade" data-title="{{title}}">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                <h6 id="modal-formLabel">{{title}}</h6>
            </div>
            <div class="modal-body">
                <form class="form-horizontal fill-up separate-sections" >
                    <div>
                        <label>Agent</label>
                        <select class="chzn-select" name="idagent" >
                            {{#each agents}}
                            <option value="{{Key}}">
                              {{Value}}
                            </option>
                            {{/each}}
                        </select>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button class="btn btn-default" data-dismiss="modal">Cancel</button>
                <button class="btn btn-blue btn-submit btn-once">Reassign</button>
            </div>
        </div>
    </div>
</div>