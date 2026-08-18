using System;
using System.Diagnostics.Contracts;
using SafedGames.UnionTypes.Options;

namespace SafedGames.UnionTypes
{
    public abstract class Quantity<T>
    {
        [Pure]
        public bool IsMany => this is Many<T>;

        [Pure]
        public bool IsOne => this is One<T>;

        [Pure]
        public bool IsZero => this is Zero<T>;

        public T[] ManyValues =>
            this switch
            {
                Many<T> many => many.Values,
                One<T> one => new[] { one.Value },
                _ => Array.Empty<T>(),
            };

        public Option<T> OneValue =>
            this switch
            {
                Many<T> many => many.Values.Length > 0 ? Some<T>.Of(many.Values[0]) : None<T>.Object,
                One<T> one => Some<T>.Of(one.Value),
                _ => None<T>.Object,
            };

        public T[] ManyValuesOr(T[] ifZero) =>
            this switch
            {
                Many<T> many => many.Values,
                One<T> one => new[] { one.Value },
                _ => ifZero,
            };

        public T OneValueOr(T ifZero) =>
            this switch
            {
                Many<T> many => many.Values.Length > 0 ? many.Values[0] : ifZero,
                One<T> one => one.Value,
                _ => ifZero,
            };

        public Option<T> this[int i] =>
            this switch
            {
                Many<T> many => many.Values.Length > i ? Some<T>.Of(many.Values[i]) : None<T>.Object,
                One<T> one => i is 0 ? Some<T>.Of(one.Value) : None<T>.Object,
                _ => None<T>.Object,
            };

        public void Match(Action<T[]> ifMany, Action<T> ifOne, Action ifZero)
        {
            if (ifMany is null)
            {
                throw new ArgumentNullException(nameof(ifMany));
            }

            if (ifOne is null)
            {
                throw new ArgumentNullException(nameof(ifOne));
            }

            if (ifZero is null)
            {
                throw new ArgumentNullException(nameof(ifZero));
            }

            switch (this)
            {
                case Many<T> many:
                    ifMany.Invoke(many.Values);
                    return;
                case One<T> one:
                    ifOne.Invoke(one.Value);
                    break;
                default:
                    ifZero.Invoke();
                    break;
            }
        }

        public TReturn Match<TReturn>(Func<T[], TReturn> ifMany, Func<T, TReturn> ifOne, Func<TReturn> ifZero)
        {
            if (ifMany is null)
            {
                throw new ArgumentNullException(nameof(ifMany));
            }

            if (ifOne is null)
            {
                throw new ArgumentNullException(nameof(ifOne));
            }

            if (ifZero is null)
            {
                throw new ArgumentNullException(nameof(ifZero));
            }

            return this switch
            {
                Many<T> many => ifMany.Invoke(many.Values),
                One<T> one => ifOne.Invoke(one.Value),
                _ => ifZero.Invoke()
            };
        }
    }

    public sealed class Many<T> : Quantity<T>
    {
        internal readonly T[] Values;

        private Many(params T[] values) => Values = values;

        public static Many<T> Of(params T[] values) => new(values);
    }

    public sealed class One<T> : Quantity<T>
    {
        internal readonly T Value;

        private One(T value) => Value = value;

        public static One<T> Of(T values) => new(values);
    }

    public sealed class Zero<T> : Quantity<T>
    {
        private Zero() { }

        public static Zero<T> Object => new();
    }
}
