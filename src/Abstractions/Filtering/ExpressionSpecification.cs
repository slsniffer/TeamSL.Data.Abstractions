using System;
using System.Linq;
using System.Linq.Expressions;

namespace TeamSL.Data.Abstractions.Filtering
{
    /// <summary>
    /// A specification defined by one expression, passed to the constructor:
    /// <c>class Adults() : ExpressionSpecification&lt;User&gt;(u =&gt; u.Age &gt;= 18)</c>.
    /// A specification that needs more than a filter implements <see cref="IQuerySpecification{TRecord}"/> directly.
    /// </summary>
    public abstract class ExpressionSpecification<TRecord> : IQuerySpecification<TRecord>
    {
        private readonly Expression<Func<TRecord, bool>> _expression;

        protected ExpressionSpecification(Expression<Func<TRecord, bool>> expression)
        {
            Checks.NotNull(expression, nameof(expression));
            _expression = expression;
        }

        public IQueryable<TRecord> Satisfy(IQueryable<TRecord> candidates) => candidates.Where(_expression);
    }
}
