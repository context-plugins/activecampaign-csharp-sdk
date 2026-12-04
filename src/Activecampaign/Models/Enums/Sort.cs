using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sort>))]
public sealed class Sort : OpenStringEnum<Sort>
{
    private Sort(string value) : base(value)
    {
    }

    public static readonly Sort Id = new("id");

    public static readonly Sort Id2 = new("-id");

    public static readonly Sort Email = new("email");

    public static readonly Sort Email2 = new("-email");

    public static readonly Sort Phone = new("phone");

    public static readonly Sort Phone2 = new("-phone");

    public static readonly Sort FirstName = new("first_name");

    public static readonly Sort FirstName2 = new("-first_name");

    public static readonly Sort LastName = new("last_name");

    public static readonly Sort LastName2 = new("-last_name");

    public static readonly Sort FullName = new("full_name");

    public static readonly Sort FullName2 = new("-full_name");

    public static readonly Sort Cdate = new("cdate");

    public static readonly Sort Cdate2 = new("-cdate");

    public static readonly Sort Udate = new("udate");

    public static readonly Sort Udate2 = new("-udate");

    public static readonly Sort AccountName = new("account_name");

    public static readonly Sort AccountName2 = new("-account_name");

    public static readonly Sort Score = new("score");

    public static readonly Sort Score2 = new("-score");

    public static readonly Sort ScoreScoreId = new("score<score-id>");

    public static readonly Sort ScoreScoreId2 = new("-score<score-id>");

    public static readonly Sort FieldCustomFieldId = new("field<custom-field-id>");

    public static readonly Sort FieldCustomFieldId2 = new("-field<custom-field-id>");

    public TResult Match<TResult>(Func<TResult> onId,
        Func<TResult> onId2,
        Func<TResult> onEmail,
        Func<TResult> onEmail2,
        Func<TResult> onPhone,
        Func<TResult> onPhone2,
        Func<TResult> onFirstName,
        Func<TResult> onFirstName2,
        Func<TResult> onLastName,
        Func<TResult> onLastName2,
        Func<TResult> onFullName,
        Func<TResult> onFullName2,
        Func<TResult> onCdate,
        Func<TResult> onCdate2,
        Func<TResult> onUdate,
        Func<TResult> onUdate2,
        Func<TResult> onAccountName,
        Func<TResult> onAccountName2,
        Func<TResult> onScore,
        Func<TResult> onScore2,
        Func<TResult> onScoreScoreId,
        Func<TResult> onScoreScoreId2,
        Func<TResult> onFieldCustomFieldId,
        Func<TResult> onFieldCustomFieldId2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Id => onId(),
            _ when this == Id2 => onId2(),
            _ when this == Email => onEmail(),
            _ when this == Email2 => onEmail2(),
            _ when this == Phone => onPhone(),
            _ when this == Phone2 => onPhone2(),
            _ when this == FirstName => onFirstName(),
            _ when this == FirstName2 => onFirstName2(),
            _ when this == LastName => onLastName(),
            _ when this == LastName2 => onLastName2(),
            _ when this == FullName => onFullName(),
            _ when this == FullName2 => onFullName2(),
            _ when this == Cdate => onCdate(),
            _ when this == Cdate2 => onCdate2(),
            _ when this == Udate => onUdate(),
            _ when this == Udate2 => onUdate2(),
            _ when this == AccountName => onAccountName(),
            _ when this == AccountName2 => onAccountName2(),
            _ when this == Score => onScore(),
            _ when this == Score2 => onScore2(),
            _ when this == ScoreScoreId => onScoreScoreId(),
            _ when this == ScoreScoreId2 => onScoreScoreId2(),
            _ when this == FieldCustomFieldId => onFieldCustomFieldId(),
            _ when this == FieldCustomFieldId2 => onFieldCustomFieldId2(),
            _ => otherwise(Value)
        };

    public void Match(Action onId,
        Action onId2,
        Action onEmail,
        Action onEmail2,
        Action onPhone,
        Action onPhone2,
        Action onFirstName,
        Action onFirstName2,
        Action onLastName,
        Action onLastName2,
        Action onFullName,
        Action onFullName2,
        Action onCdate,
        Action onCdate2,
        Action onUdate,
        Action onUdate2,
        Action onAccountName,
        Action onAccountName2,
        Action onScore,
        Action onScore2,
        Action onScoreScoreId,
        Action onScoreScoreId2,
        Action onFieldCustomFieldId,
        Action onFieldCustomFieldId2,
        Action<string> otherwise)
    {
        if (this == Id) onId();
        else if (this == Id2) onId2();
        else if (this == Email) onEmail();
        else if (this == Email2) onEmail2();
        else if (this == Phone) onPhone();
        else if (this == Phone2) onPhone2();
        else if (this == FirstName) onFirstName();
        else if (this == FirstName2) onFirstName2();
        else if (this == LastName) onLastName();
        else if (this == LastName2) onLastName2();
        else if (this == FullName) onFullName();
        else if (this == FullName2) onFullName2();
        else if (this == Cdate) onCdate();
        else if (this == Cdate2) onCdate2();
        else if (this == Udate) onUdate();
        else if (this == Udate2) onUdate2();
        else if (this == AccountName) onAccountName();
        else if (this == AccountName2) onAccountName2();
        else if (this == Score) onScore();
        else if (this == Score2) onScore2();
        else if (this == ScoreScoreId) onScoreScoreId();
        else if (this == ScoreScoreId2) onScoreScoreId2();
        else if (this == FieldCustomFieldId) onFieldCustomFieldId();
        else if (this == FieldCustomFieldId2) onFieldCustomFieldId2();
        else otherwise(Value);
    }
}
