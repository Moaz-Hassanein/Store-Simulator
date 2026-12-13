namespace StoreSimulator

/// A product sold in the store. Records are immutable by default in F#.
type Product =
    { Name: string
      Price: decimal
      Description: string }

/// The cart is an immutable list of product names.
/// Duplicates are allowed: ["Mouse"; "Mouse"] means two mice.
type Cart = string list

/// Everything that can go wrong when changing the cart.
type CartError =
    | UnknownProduct of string
    | NotInCart of string


