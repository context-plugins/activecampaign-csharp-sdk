using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.AnyOf;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

/// <summary>
/// This class is not useful other than for the OpenAPI Schema.
/// </summary>
public record FlowStepEdit
{
    [JsonPropertyName("flow_version")]
    public required Guid FlowVersion { get; init; }

    [JsonPropertyName("name")]
    [MaxLength(100)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("step_type")]
    [MaxLength(100)]
    public required string StepType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_step_default_idx")]
    [Minimum(0)]
    [Maximum(32767)]
    public int? NextStepDefaultIdx { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_step_default")]
    public Guid? NextStepDefault { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_step_alternate")]
    public Guid? NextStepAlternate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_failed_next_step")]
    public Guid? AnswerFailedNextStep { get; init; }

    [JsonPropertyName("next_steps_for_options")]
    public required IReadOnlyList<Guid> NextStepsForOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_type")]
    public AnswerType? AnswerType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body")]
    public string? Body { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body_type")]
    public BodyType? BodyType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body_file_url")]
    [MaxLength(2000)]
    [Format(FormatKind.Uri)]
    public string? BodyFileUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body_file_type")]
    public BodyFileType? BodyFileType { get; init; }

    [JsonPropertyName("body_file")]
    public required UploadedAccountFile BodyFile
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_validation_message")]
    public string? AnswerValidationMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_instructions")]
    public string? AnswerInstructions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_options")]
    public IReadOnlyList<string>? AnswerOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_phone_default_country")]
    public AnswerPhoneDefaultCountry? AnswerPhoneDefaultCountry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_step_alternate_idx")]
    [Minimum(0)]
    [Maximum(32767)]
    public int? NextStepAlternateIdx { get; init; }

    [JsonPropertyName("conditions")]
    public required IReadOnlyList<StepConditionalCondition> Conditions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delay_type")]
    [MaxLength(20)]
    public string? DelayType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delay_until")]
    public DateTimeOffset? DelayUntil { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action_request_method")]
    public ActionRequestMethod? ActionRequestMethod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action_request_url")]
    [MaxLength(2000)]
    [Format(FormatKind.Uri)]
    public string? ActionRequestUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action_request_headers")]
    public IReadOnlyDictionary<string, string?>? ActionRequestHeaders
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action_request_params")]
    public IReadOnlyDictionary<string, string?>? ActionRequestParams
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action_request_body")]
    public string? ActionRequestBody { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("action_test_response_data")]
    public Guid? ActionTestResponseData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_allow_decimals")]
    public bool? AnswerAllowDecimals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_range_min")]
    [MaxLength(50)]
    public string? AnswerRangeMin { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_range_max")]
    [MaxLength(50)]
    public string? AnswerRangeMax { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_has_range")]
    public bool? AnswerHasRange { get; init; }

    [JsonPropertyName("assign_to_users")]
    public required IReadOnlyList<int> AssignToUsers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ordering_idx")]
    [Minimum(0)]
    [Maximum(32767)]
    public int? OrderingIdx { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_options_from_variable")]
    public bool? HasOptionsFromVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("option_from_variable_value")]
    public string? OptionFromVariableValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("options_from_variable")]
    public string? OptionsFromVariable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("option_from_variable_title")]
    public string? OptionFromVariableTitle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("option_from_variable_description")]
    public string? OptionFromVariableDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missing_options_message")]
    public string? MissingOptionsMessage { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>BUTTONS</c> - Buttons</description></item>
    ///   <item><description><c>LIST</c> - List</description></item>
    ///   <item><description><c>EMOJIS</c> - Emojis</description></item>
    ///   <item><description><c>NUMBERS</c> - Numbers</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_options_render")]
    public AnswerOptionsRenderEnum? AnswerOptionsRender { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_options_render_list_button_title")]
    [MaxLength(20)]
    public string? AnswerOptionsRenderListButtonTitle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_option_descriptions")]
    public IReadOnlyList<string?>? AnswerOptionDescriptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_steps_for_options_idx")]
    public IReadOnlyList<int?>? NextStepsForOptionsIdx { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_tags")]
    public IReadOnlyList<string>? ContactTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conversation_tags")]
    public IReadOnlyList<string>? ConversationTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("append_tags")]
    public bool? AppendTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_wait_time_amount")]
    [Minimum(0)]
    [Maximum(32767)]
    public int? MaxWaitTimeAmount { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>SECOND</c> - Second</description></item>
    ///   <item><description><c>MINUTE</c> - Minute</description></item>
    ///   <item><description><c>HOUR</c> - Hour</description></item>
    ///   <item><description><c>DAY</c> - Day</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_wait_time_unit")]
    public MaxWaitTimeUnitEnum? MaxWaitTimeUnit { get; init; }

    [JsonPropertyName("time_windows")]
    public required IReadOnlyList<FlowStepTimeWindow> TimeWindows
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_max_wait_time")]
    public bool? HasMaxWaitTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("set_time_window")]
    public bool? SetTimeWindow { get; init; }

    [JsonPropertyName("assign_to_teams")]
    public required IReadOnlyList<int> AssignToTeams
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("time_window_type")]
    public TimeWindowType? TimeWindowType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_max_answer_attempts")]
    public bool? HasMaxAnswerAttempts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_answer_attempts")]
    [Minimum(0)]
    [Maximum(32767)]
    public int? MaxAnswerAttempts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answer_failed_next_step_idx")]
    [Minimum(0)]
    [Maximum(32767)]
    public int? AnswerFailedNextStepIdx { get; init; }

    [JsonPropertyName("whatsapp_template")]
    public required Guid WhatsappTemplate { get; init; }

    [JsonPropertyName("whatsapp_template_variables")]
    public required JsonElement WhatsappTemplateVariables { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("save_contact_answer")]
    public bool? SaveContactAnswer { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validate_answer_with_buttons")]
    public bool? ValidateAnswerWithButtons { get; init; } = false;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_custom_properties")]
    public IReadOnlyList<FlowStepContactUpdateCustomProperty>? ContactCustomProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_first_name")]
    public string? ContactFirstName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_last_name")]
    public string? ContactLastName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_email")]
    public string? ContactEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_external_url")]
    public string? ContactExternalUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_flow")]
    public string? NextFlow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paths")]
    public IReadOnlyList<StepConditionalMultilpePath>? Paths { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstname")]
    public string? Firstname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastname")]
    public string? Lastname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("custom_properties")]
    public IReadOnlyList<string>? CustomProperties { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>ANY_RESPONSE</c> - Any Response</description></item>
    ///   <item><description><c>BUTTON_RESPONSE</c> - Button Response</description></item>
    ///   <item><description><c>CONTINUE</c> - Continue</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_action")]
    public NextActionEnum? NextAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowStepEdit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowVersion.ValueEquals(other.FlowVersion)
            && Name.ValueEquals(other.Name)
            && StepType.ValueEquals(other.StepType)
            && NextStepDefaultIdx.ValueEquals(other.NextStepDefaultIdx)
            && Id.ValueEquals(other.Id)
            && NextStepDefault.ValueEquals(other.NextStepDefault)
            && NextStepAlternate.ValueEquals(other.NextStepAlternate)
            && AnswerFailedNextStep.ValueEquals(other.AnswerFailedNextStep)
            && NextStepsForOptions.ValueEquals(other.NextStepsForOptions)
            && AnswerType.ValueEquals(other.AnswerType)
            && Body.ValueEquals(other.Body)
            && BodyType.ValueEquals(other.BodyType)
            && BodyFileUrl.ValueEquals(other.BodyFileUrl)
            && BodyFileType.ValueEquals(other.BodyFileType)
            && BodyFile.ValueEquals(other.BodyFile)
            && AnswerValidationMessage.ValueEquals(other.AnswerValidationMessage)
            && AnswerInstructions.ValueEquals(other.AnswerInstructions)
            && AnswerOptions.ValueEquals(other.AnswerOptions)
            && AnswerPhoneDefaultCountry.ValueEquals(other.AnswerPhoneDefaultCountry)
            && NextStepAlternateIdx.ValueEquals(other.NextStepAlternateIdx)
            && Conditions.ValueEquals(other.Conditions)
            && DelayType.ValueEquals(other.DelayType)
            && DelayUntil.ValueEquals(other.DelayUntil)
            && ActionRequestMethod.ValueEquals(other.ActionRequestMethod)
            && ActionRequestUrl.ValueEquals(other.ActionRequestUrl)
            && ActionRequestHeaders.ValueEquals(other.ActionRequestHeaders)
            && ActionRequestParams.ValueEquals(other.ActionRequestParams)
            && ActionRequestBody.ValueEquals(other.ActionRequestBody)
            && ActionTestResponseData.ValueEquals(other.ActionTestResponseData)
            && AnswerAllowDecimals.ValueEquals(other.AnswerAllowDecimals)
            && AnswerRangeMin.ValueEquals(other.AnswerRangeMin)
            && AnswerRangeMax.ValueEquals(other.AnswerRangeMax)
            && AnswerHasRange.ValueEquals(other.AnswerHasRange)
            && AssignToUsers.ValueEquals(other.AssignToUsers)
            && OrderingIdx.ValueEquals(other.OrderingIdx)
            && HasOptionsFromVariable.ValueEquals(other.HasOptionsFromVariable)
            && OptionFromVariableValue.ValueEquals(other.OptionFromVariableValue)
            && OptionsFromVariable.ValueEquals(other.OptionsFromVariable)
            && OptionFromVariableTitle.ValueEquals(other.OptionFromVariableTitle)
            && OptionFromVariableDescription.ValueEquals(other.OptionFromVariableDescription)
            && MissingOptionsMessage.ValueEquals(other.MissingOptionsMessage)
            && AnswerOptionsRender.ValueEquals(other.AnswerOptionsRender)
            && AnswerOptionsRenderListButtonTitle.ValueEquals(other.AnswerOptionsRenderListButtonTitle)
            && AnswerOptionDescriptions.ValueEquals(other.AnswerOptionDescriptions)
            && NextStepsForOptionsIdx.ValueEquals(other.NextStepsForOptionsIdx)
            && ContactTags.ValueEquals(other.ContactTags)
            && ConversationTags.ValueEquals(other.ConversationTags)
            && AppendTags.ValueEquals(other.AppendTags)
            && MaxWaitTimeAmount.ValueEquals(other.MaxWaitTimeAmount)
            && MaxWaitTimeUnit.ValueEquals(other.MaxWaitTimeUnit)
            && TimeWindows.ValueEquals(other.TimeWindows)
            && HasMaxWaitTime.ValueEquals(other.HasMaxWaitTime)
            && SetTimeWindow.ValueEquals(other.SetTimeWindow)
            && AssignToTeams.ValueEquals(other.AssignToTeams)
            && TimeWindowType.ValueEquals(other.TimeWindowType)
            && HasMaxAnswerAttempts.ValueEquals(other.HasMaxAnswerAttempts)
            && MaxAnswerAttempts.ValueEquals(other.MaxAnswerAttempts)
            && AnswerFailedNextStepIdx.ValueEquals(other.AnswerFailedNextStepIdx)
            && WhatsappTemplate.ValueEquals(other.WhatsappTemplate)
            && WhatsappTemplateVariables.ValueEquals(other.WhatsappTemplateVariables)
            && SaveContactAnswer.ValueEquals(other.SaveContactAnswer)
            && ValidateAnswerWithButtons.ValueEquals(other.ValidateAnswerWithButtons)
            && ContactCustomProperties.ValueEquals(other.ContactCustomProperties)
            && ContactFirstName.ValueEquals(other.ContactFirstName)
            && ContactLastName.ValueEquals(other.ContactLastName)
            && ContactEmail.ValueEquals(other.ContactEmail)
            && ContactExternalUrl.ValueEquals(other.ContactExternalUrl)
            && NextFlow.ValueEquals(other.NextFlow)
            && Paths.ValueEquals(other.Paths)
            && Firstname.ValueEquals(other.Firstname)
            && Lastname.ValueEquals(other.Lastname)
            && Email.ValueEquals(other.Email)
            && CustomProperties.ValueEquals(other.CustomProperties)
            && NextAction.ValueEquals(other.NextAction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowVersion);
        hash.AddValue(Name);
        hash.AddValue(StepType);
        hash.AddValue(NextStepDefaultIdx);
        hash.AddValue(Id);
        hash.AddValue(NextStepDefault);
        hash.AddValue(NextStepAlternate);
        hash.AddValue(AnswerFailedNextStep);
        hash.AddValue(NextStepsForOptions);
        hash.AddValue(AnswerType);
        hash.AddValue(Body);
        hash.AddValue(BodyType);
        hash.AddValue(BodyFileUrl);
        hash.AddValue(BodyFileType);
        hash.AddValue(BodyFile);
        hash.AddValue(AnswerValidationMessage);
        hash.AddValue(AnswerInstructions);
        hash.AddValue(AnswerOptions);
        hash.AddValue(AnswerPhoneDefaultCountry);
        hash.AddValue(NextStepAlternateIdx);
        hash.AddValue(Conditions);
        hash.AddValue(DelayType);
        hash.AddValue(DelayUntil);
        hash.AddValue(ActionRequestMethod);
        hash.AddValue(ActionRequestUrl);
        hash.AddValue(ActionRequestHeaders);
        hash.AddValue(ActionRequestParams);
        hash.AddValue(ActionRequestBody);
        hash.AddValue(ActionTestResponseData);
        hash.AddValue(AnswerAllowDecimals);
        hash.AddValue(AnswerRangeMin);
        hash.AddValue(AnswerRangeMax);
        hash.AddValue(AnswerHasRange);
        hash.AddValue(AssignToUsers);
        hash.AddValue(OrderingIdx);
        hash.AddValue(HasOptionsFromVariable);
        hash.AddValue(OptionFromVariableValue);
        hash.AddValue(OptionsFromVariable);
        hash.AddValue(OptionFromVariableTitle);
        hash.AddValue(OptionFromVariableDescription);
        hash.AddValue(MissingOptionsMessage);
        hash.AddValue(AnswerOptionsRender);
        hash.AddValue(AnswerOptionsRenderListButtonTitle);
        hash.AddValue(AnswerOptionDescriptions);
        hash.AddValue(NextStepsForOptionsIdx);
        hash.AddValue(ContactTags);
        hash.AddValue(ConversationTags);
        hash.AddValue(AppendTags);
        hash.AddValue(MaxWaitTimeAmount);
        hash.AddValue(MaxWaitTimeUnit);
        hash.AddValue(TimeWindows);
        hash.AddValue(HasMaxWaitTime);
        hash.AddValue(SetTimeWindow);
        hash.AddValue(AssignToTeams);
        hash.AddValue(TimeWindowType);
        hash.AddValue(HasMaxAnswerAttempts);
        hash.AddValue(MaxAnswerAttempts);
        hash.AddValue(AnswerFailedNextStepIdx);
        hash.AddValue(WhatsappTemplate);
        hash.AddValue(WhatsappTemplateVariables);
        hash.AddValue(SaveContactAnswer);
        hash.AddValue(ValidateAnswerWithButtons);
        hash.AddValue(ContactCustomProperties);
        hash.AddValue(ContactFirstName);
        hash.AddValue(ContactLastName);
        hash.AddValue(ContactEmail);
        hash.AddValue(ContactExternalUrl);
        hash.AddValue(NextFlow);
        hash.AddValue(Paths);
        hash.AddValue(Firstname);
        hash.AddValue(Lastname);
        hash.AddValue(Email);
        hash.AddValue(CustomProperties);
        hash.AddValue(NextAction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
