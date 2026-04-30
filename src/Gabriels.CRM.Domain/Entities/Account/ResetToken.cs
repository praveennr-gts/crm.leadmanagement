using Gabriels.CRM.Domain.Enums;

namespace Gabriels.CRM.Domain.Entities.Account;

public class ResetToken
{
    private string _email = string.Empty;

    public string Email
    {
        get => !string.IsNullOrWhiteSpace(_email) ? _email : string.Empty;
        set => _email = !string.IsNullOrWhiteSpace(value) ? value : string.Empty;
    }

    public int IdTokenStatus { get; set; }

    public ResetTokenStatus TokenStatus
    {
        get
        {
            if (IdTokenStatus < 0 || IdTokenStatus > 3)
                IdTokenStatus = 3;
            return (ResetTokenStatus)IdTokenStatus;
        }
        set => IdTokenStatus = (int)value;
    }
}
