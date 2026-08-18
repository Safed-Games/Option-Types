# Option Types

This package is made to implement an `Option<T>` type for use in Unity, based on the [rust option](https://doc.rust-lang.org/std/option/).

The package implements a lot of basic functions using an `out` parameter and turns them into Options, as well as a few common use cases where `Option<T>` may be useful in Unity.

I'm sure there are plenty I have missed and they will likely be added at some point, but for now this is the base that we have to work with.

If you plan to make a lot of use of the `Option<T>` varaints, it may be useful to include the following in your using statements in a Unity template script.

```csharp
using static SafedGames.UnionTypes.Options.OptionUtilities;
```

# Quantity Types

Based on the implementation of `Option<T>`, this package also implements a `Quantity<T>` type, which allows you to more easily react to functions where you may receive zero, one, or many results. Although no Utility methods are currently implemented (unlike Options), some examples which will likely be included in future would be: Raycast Hits, consolidation of GetComponent style methods with GetComponents style methods (and GetNode for Godot), array searches, etc.

Whole these methods are not currently implemented in the package, they should be easy enough to implement as needed in a project. This update has been pushed withouth these Utility methods for now to support this usage in a seprate game project, which will likely be a test case for which of the Utility methods make it back into the package.
