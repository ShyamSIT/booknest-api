using System;
using System.Collections.Generic;

namespace BookNest.Domain.Model.DbModel;

public partial class Users
{
    public long Userid { get; set; }

    public string? Username { get; set; }

    public string? Email { get; set; }

    public string? Passwordhash { get; set; }

    public string? Authprovider { get; set; }

    public string? Provideruserid { get; set; }

    public string? Passwordresettoken { get; set; }

    public DateTime? Passwordresettokenexpiry { get; set; }

    public string? Refreshtoken { get; set; }

    public DateTime? Refreshtokenexpiry { get; set; }

    public bool Isemailverified { get; set; }

    public string? Emailverificationotp { get; set; }

    public DateTime? Emailverificationotpexpiry { get; set; }
}
