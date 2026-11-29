namespace TeamSL.Data.Abstractions.Entity
{
    /// <summary>
    /// A record with a <see cref="PublicId"/> that is safe to expose externally. Independent of <see cref="IRecord{TKey}"/>:
    /// a record with both an internal Id and a PublicId implements both, e.g. <c>class User : IRecord&lt;long&gt;, IPublicRecord&lt;Guid&gt;</c>.
    /// </summary>
    /// <typeparam name="TPublicKey">Type of <see cref="PublicId"/>.</typeparam>
    public interface IPublicRecord<out TPublicKey>
    {
        TPublicKey PublicId { get; }
    }
}
