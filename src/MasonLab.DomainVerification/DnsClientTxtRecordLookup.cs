using DnsClient;
using DnsClient.Protocol;

namespace MasonLab.DomainVerification;

/// <summary>
/// Reads TXT records with DnsClient. Pass a client with its cache off, so a record the customer just added is seen at
/// once (<c>AddDomainVerification</c> sets one up).
/// </summary>
public sealed class DnsClientTxtRecordLookup(ILookupClient client) : ITxtRecordLookup
{
    /// <inheritdoc />
    public async Task<TxtRecords> LookupAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        try
        {
            var response = await client.QueryAsync(name, QueryType.TXT, QueryClass.IN, cancellationToken).ConfigureAwait(false);
            if (response.HasError)
            {
                return response.Header.ResponseCode == DnsHeaderResponseCode.NotExistentDomain ? TxtRecords.Found([]) : TxtRecords.Failed;
            }

            return TxtRecords.Found(response.Answers.OfType<TxtRecord>().Select(record => string.Concat(record.Text)));
        }
        catch (DnsResponseException)
        {
            return TxtRecords.Failed;
        }
    }
}
