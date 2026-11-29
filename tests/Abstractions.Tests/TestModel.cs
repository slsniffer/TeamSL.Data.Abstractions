using System.Linq.Expressions;
using TeamSL.Data.Abstractions.Entity;
using TeamSL.Data.Abstractions.Fetching;
using TeamSL.Data.Abstractions.Filtering;

namespace TeamSL.Data.Abstractions.Tests;

public class User : IRecord<long>, IPublicRecord<Guid>
{
    public long Id { get; set; }
    public Guid PublicId { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }

    public override string ToString() => $"{Name}{Age}";
}

public class Order : IRecord<Guid>, IPublicRecord<Guid>
{
    public Guid Id { get; set; }
    public Guid PublicId { get; set; }
    public string Code { get; set; } = "";
}

public class Tag : IRecord<string>
{
    public string Id { get; set; } = "";
}

public class Article : IRecord<long>, IPublicRecord<string>
{
    public long Id { get; set; }
    public string PublicId { get; set; } = "";
    public string Title { get; set; } = "";
}

public class OlderThan(int age) : ExpressionSpecification<User>(u => u.Age > age);

/// <summary>A value-object id with no setter on the record, the usual DDD shape.</summary>
public readonly record struct ProductId(int Value);

public class Product : IRecord<ProductId>
{
    public Product(ProductId id, string name)
    {
        Id = id;
        Name = name;
    }

    public ProductId Id { get; }
    public string Name { get; }
}

/// <summary>A struct id with no == operator, so the spec falls back to Equals.</summary>
public readonly struct LegacyId(int value)
{
    public int Value { get; } = value;
}

public class Legacy : IRecord<LegacyId>
{
    public LegacyId Id { get; init; }
}

/// <summary>Records the query it was applied to, so tests can see what reached the fetch step.</summary>
public class RecordingFetch : IFetchStrategy<User>
{
    public IQueryable<User>? Received { get; private set; }

    public IQueryable<User> Apply(IQueryable<User> queryable)
    {
        Received = queryable;
        return queryable;
    }
}
