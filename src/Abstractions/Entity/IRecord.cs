namespace TeamSL.Data.Abstractions.Entity;

/// <summary>A record with an <see cref="Id"/> of type <typeparamref name="TKey"/>.</summary>
public interface IRecord<out TKey>
{
    TKey Id { get; }
}