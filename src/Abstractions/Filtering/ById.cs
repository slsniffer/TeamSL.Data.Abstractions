using System.Linq;
using TeamSL.Data.Abstractions.Entity;

namespace TeamSL.Data.Abstractions.Filtering
{
    /// <summary>
    /// Matches the record with the given <see cref="IRecord{TKey}.Id"/>.
    /// <c>Id</c> can be get-only (or have a protected setter) and can be a strongly typed id.
    /// Use with Find / Exists / Count, e.g. <c>repository.Find(new ById&lt;Order, long&gt;(id))</c>.
    /// </summary>
    public class ById<TRecord, TKey> : IQuerySpecification<TRecord>
        where TRecord : IRecord<TKey>
    {
        private readonly TKey _id;

        public ById(TKey id) => _id = id;

        public IQueryable<TRecord> Satisfy(IQueryable<TRecord> candidates)
            => candidates.Where(x => x.Id!.Equals(_id));
    }
}
