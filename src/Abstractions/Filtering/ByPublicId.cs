using TeamSL.Data.Abstractions.Entity;

namespace TeamSL.Data.Abstractions.Filtering
{
    /// <summary>
    /// Matches the record with the given <see cref="IPublicRecord{TPublicKey}.PublicId"/>.
    /// Use with Find / Exists / Count, e.g. <c>repository.Find(new ByPublicId&lt;Order, Guid&gt;(publicId))</c>.
    /// </summary>
    public class ByPublicId<TRecord, TPublicKey>(TPublicKey publicId)
        : ExpressionSpecification<TRecord>(x => x.PublicId!.Equals(publicId))
        where TRecord : IPublicRecord<TPublicKey>
    {
    }
}
