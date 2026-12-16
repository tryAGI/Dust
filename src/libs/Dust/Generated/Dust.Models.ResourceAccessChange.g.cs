#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Dust
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ResourceAccessChange : global::System.IEquatable<ResourceAccessChange>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Dust.ResourceAccessChangeVariant1? ResourceAccessChangeVariant1 { get; init; }
#else
        public global::Dust.ResourceAccessChangeVariant1? ResourceAccessChangeVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResourceAccessChangeVariant1))]
#endif
        public bool IsResourceAccessChangeVariant1 => ResourceAccessChangeVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResourceAccessChangeVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Dust.ResourceAccessChangeVariant1? value)
        {
            value = ResourceAccessChangeVariant1;
            return IsResourceAccessChangeVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Dust.ResourceAccessChangeVariant1 PickResourceAccessChangeVariant1() => ResourceAccessChangeVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResourceAccessChangeVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Dust.ResourceAccessChangeVariant2? ResourceAccessChangeVariant2 { get; init; }
#else
        public global::Dust.ResourceAccessChangeVariant2? ResourceAccessChangeVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResourceAccessChangeVariant2))]
#endif
        public bool IsResourceAccessChangeVariant2 => ResourceAccessChangeVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResourceAccessChangeVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Dust.ResourceAccessChangeVariant2? value)
        {
            value = ResourceAccessChangeVariant2;
            return IsResourceAccessChangeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Dust.ResourceAccessChangeVariant2 PickResourceAccessChangeVariant2() => ResourceAccessChangeVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResourceAccessChangeVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResourceAccessChange(global::Dust.ResourceAccessChangeVariant1 value) => new ResourceAccessChange((global::Dust.ResourceAccessChangeVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Dust.ResourceAccessChangeVariant1?(ResourceAccessChange @this) => @this.ResourceAccessChangeVariant1;

        /// <summary>
        ///
        /// </summary>
        public ResourceAccessChange(global::Dust.ResourceAccessChangeVariant1? value)
        {
            ResourceAccessChangeVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResourceAccessChange FromResourceAccessChangeVariant1(global::Dust.ResourceAccessChangeVariant1? value) => new ResourceAccessChange(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResourceAccessChange(global::Dust.ResourceAccessChangeVariant2 value) => new ResourceAccessChange((global::Dust.ResourceAccessChangeVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Dust.ResourceAccessChangeVariant2?(ResourceAccessChange @this) => @this.ResourceAccessChangeVariant2;

        /// <summary>
        ///
        /// </summary>
        public ResourceAccessChange(global::Dust.ResourceAccessChangeVariant2? value)
        {
            ResourceAccessChangeVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResourceAccessChange FromResourceAccessChangeVariant2(global::Dust.ResourceAccessChangeVariant2? value) => new ResourceAccessChange(value);

        /// <summary>
        ///
        /// </summary>
        public ResourceAccessChange(
            global::Dust.ResourceAccessChangeVariant1? resourceAccessChangeVariant1,
            global::Dust.ResourceAccessChangeVariant2? resourceAccessChangeVariant2
            )
        {
            ResourceAccessChangeVariant1 = resourceAccessChangeVariant1;
            ResourceAccessChangeVariant2 = resourceAccessChangeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ResourceAccessChangeVariant2 as object ??
            ResourceAccessChangeVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ResourceAccessChangeVariant1?.ToString() ??
            ResourceAccessChangeVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsResourceAccessChangeVariant1 && !IsResourceAccessChangeVariant2 || !IsResourceAccessChangeVariant1 && IsResourceAccessChangeVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Dust.ResourceAccessChangeVariant1, TResult>? resourceAccessChangeVariant1 = null,
            global::System.Func<global::Dust.ResourceAccessChangeVariant2, TResult>? resourceAccessChangeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResourceAccessChangeVariant1 is { } __value0 && resourceAccessChangeVariant1 != null)
            {
                return resourceAccessChangeVariant1(__value0);
            }
            else if (ResourceAccessChangeVariant2 is { } __value1 && resourceAccessChangeVariant2 != null)
            {
                return resourceAccessChangeVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Dust.ResourceAccessChangeVariant1>? resourceAccessChangeVariant1 = null,

            global::System.Action<global::Dust.ResourceAccessChangeVariant2>? resourceAccessChangeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResourceAccessChangeVariant1 is { } __value0)
            {
                resourceAccessChangeVariant1?.Invoke(__value0);
            }
            else if (ResourceAccessChangeVariant2 is { } __value1)
            {
                resourceAccessChangeVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Dust.ResourceAccessChangeVariant1>? resourceAccessChangeVariant1 = null,
            global::System.Action<global::Dust.ResourceAccessChangeVariant2>? resourceAccessChangeVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResourceAccessChangeVariant1 is { } __value0)
            {
                resourceAccessChangeVariant1?.Invoke(__value0);
            }
            else if (ResourceAccessChangeVariant2 is { } __value1)
            {
                resourceAccessChangeVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ResourceAccessChangeVariant1,
                typeof(global::Dust.ResourceAccessChangeVariant1),
                ResourceAccessChangeVariant2,
                typeof(global::Dust.ResourceAccessChangeVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(ResourceAccessChange other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Dust.ResourceAccessChangeVariant1?>.Default.Equals(ResourceAccessChangeVariant1, other.ResourceAccessChangeVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Dust.ResourceAccessChangeVariant2?>.Default.Equals(ResourceAccessChangeVariant2, other.ResourceAccessChangeVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResourceAccessChange obj1, ResourceAccessChange obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResourceAccessChange>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResourceAccessChange obj1, ResourceAccessChange obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResourceAccessChange o && Equals(o);
        }
    }
}
