using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace MasonLab.DomainVerification;

/// <summary>Refuses a record prefix that DNS or the customer's DNS provider would reject, and a lifetime that is not positive.</summary>
internal sealed partial class DomainVerificationOptionsValidator : IValidateOptions<DomainVerificationOptions>
{
    public ValidateOptionsResult Validate(string? name, DomainVerificationOptions options)
    {
        var failures = new List<string>();
        if (options.RecordPrefix != DomainVerificationOptions.DomainItself && !Prefix().IsMatch(options.RecordPrefix))
        {
            failures.Add($"DomainVerification:RecordPrefix '{options.RecordPrefix}' must be one label that starts with an underscore, such as _example-challenge (lower-case letters, digits and hyphens), or @ for the domain itself.");
        }

        if (options.TokenLifetime <= TimeSpan.Zero)
        {
            failures.Add("DomainVerification:TokenLifetime must be positive.");
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    [GeneratedRegex("^_[a-z0-9]([a-z0-9-]{0,60}[a-z0-9])?$")]
    private static partial Regex Prefix();
}
