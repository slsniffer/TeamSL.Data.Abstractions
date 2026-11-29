using TeamSL.Data.Abstractions.Filtering;

namespace TeamSL.Data.Abstractions.Tests;

public class ByIdTests
{
    private static readonly IQueryable<User> Users = new[]
    {
        new User { Id = 1, Name = "one" },
        new User { Id = 2, Name = "two" },
        new User { Id = 3, Name = "three" },
    }.AsQueryable();

    [Fact]
    public void Matches_the_record_with_the_id() => Assert.Equal("two", new ById<User, long>(2).Satisfy(Users).Single().Name);

    [Fact]
    public void Matches_nothing_for_an_unknown_id() => Assert.Empty(new ById<User, long>(99).Satisfy(Users));

    [Fact]
    public void Works_with_guid_keys()
    {
        var id = Guid.NewGuid();
        var orders = new[] { new Order { Id = Guid.NewGuid(), Code = "x" }, new Order { Id = id, Code = "y" } }.AsQueryable();

        Assert.Equal("y", new ById<Order, Guid>(id).Satisfy(orders).Single().Code);
    }

    [Fact]
    public void Works_with_string_keys()
    {
        var tags = new[] { new Tag { Id = "a" }, new Tag { Id = "b" } }.AsQueryable();

        Assert.Equal("b", new ById<Tag, string>("b").Satisfy(tags).Single().Id);
        Assert.Empty(new ById<Tag, string>("c").Satisfy(tags));
    }
}

public class ByIdWithReadOnlyKeysTests
{
    [Fact]
    public void Works_with_a_get_only_strongly_typed_id()
    {
        var products = new[] { new Product(new ProductId(1), "a"), new Product(new ProductId(2), "b") }.AsQueryable();

        Assert.Equal("b", new ById<Product, ProductId>(new ProductId(2)).Satisfy(products).Single().Name);
        Assert.Empty(new ById<Product, ProductId>(new ProductId(3)).Satisfy(products));
    }

    [Fact]
    public void Falls_back_to_Equals_for_a_struct_id_without_an_equality_operator()
    {
        var items = new[] { new Legacy { Id = new LegacyId(1) }, new Legacy { Id = new LegacyId(2) } }.AsQueryable();

        Assert.Equal(2, new ById<Legacy, LegacyId>(new LegacyId(2)).Satisfy(items).Single().Id.Value);
    }
}
