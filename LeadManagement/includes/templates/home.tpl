<div class="col-md-4 col-md-offset-4">
    <div class="padded">
        <div class="login box" style="margin-top: 80px;">

            <div class="box-header">
                <span class="title">Login</span>
            </div>

            <div class="box-content padded">
                <form id="frm_login" class="separate-sections">
                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-home"></i>
                        </span>
                        <div id="mulAccounts">
                            <select class="chzn-select" id="account" name="account"class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Account is required!">
                             </select>
                        </div>
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-user"></i>
                        </span>
                        <input type="text" placeholder="username" name="username" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Username is required!" />
                    </div>

                    <div class="input-group addon-left">
                        <span class="input-group-addon" href="#">
                            <i class="icon-key"></i>
                        </span>
                        <input type="password" placeholder="password" name="password" id="txtPassword" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Password is required!" />
                    </div>

                    <div class="div-group">
                        <input type="checkbox" class="icheck" name="remember" />
                        <label for="remember">Remember me</label>
                    </div>

                    <div class="div-group">
                        <a class="btn btn-blue btn-block" id="btnLogin">
                            Login <i class="icon-signin"></i>
                        </a>
                    </div>
                </form>
            </div>
        </div>
    </div>
</div>