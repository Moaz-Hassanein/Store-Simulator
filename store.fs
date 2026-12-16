namespace StoreSimulator

open System
open System.Globalization

/// Core store logic. Independent of Windows Forms.
module Store =

    /// The product catalog: an immutable Map from product name to Product.
    let catalog: Map<string, Product> =
        [
            { Name = "Laptop"; Price = 899.99M; Description = "14-inch ultrabook with 16 GB RAM" }
            { Name = "Smartphone"; Price = 499.00M; Description = "6.5-inch display, 128 GB storage" }
            { Name = "Monitor"; Price = 219.00M; Description = "27-inch Full HD IPS monitor" }
            { Name = "Keyboard"; Price = 45.00M; Description = "Mechanical keyboard with RGB backlight" }
            { Name = "Headphones"; Price = 59.50M; Description = "Wireless over-ear headphones" }
            { Name = "Mouse"; Price = 19.99M; Description = "Ergonomic wireless mouse" }
        ]
        |> List.map (fun p -> p.Name, p)
        |> Map.ofList

    /// Formats a price like "$1,799.98". Uses the invariant culture so the
    /// output looks the same on every computer, whatever its regional settings.
    let formatPrice (amount: decimal) : string =
        "$" + amount.ToString("N2", CultureInfo.InvariantCulture)

    /// Returns a NEW cart with the product appended (duplicates are kept).
    let addToCart (name: string) (cart: Cart) : Result<Cart, CartError> =
        match Map.tryFind name catalog with
        | Some _ -> Ok (cart @ [ name ])
        | None -> Error (UnknownProduct name)

    /// Returns a NEW cart with only the FIRST occurrence of the product removed.
    let removeFromCart (name: string) (cart: Cart) : Result<Cart, CartError> =
        match List.tryFindIndex ((=) name) cart with
        | Some index -> Ok (List.removeAt index cart)
        | None -> Error (NotInCart name)

    /// Looks every cart item up in the catalog and sums the prices.
    let cartTotal (cart: Cart) : decimal =
        cart
        |> List.choose (fun name -> Map.tryFind name catalog)
        |> List.sumBy (fun p -> p.Price)

    /// Turns an error into a message that can be shown to the user.
    let describeError (err: CartError) : string =
        match err with
        | UnknownProduct name -> sprintf "'%s' is not in the catalog." name
        | NotInCart name -> sprintf "'%s' is not in your cart." name

    /// Builds the purchase summary: one line per product (name, quantity,
    /// line total) followed by the grand total.
    let receipt (cart: Cart) : string =
        match cart with
        | [] -> "Your cart is empty."
        | _ ->
            let lines =
                cart
                |> List.countBy id
                |> List.choose (fun (name, qty) ->
                    Map.tryFind name catalog
                    |> Option.map (fun p ->
                        sprintf "%s x%d  -  %s" name qty (formatPrice (p.Price * decimal qty))))
            let total = cartTotal cart
            String.concat "\n" lines + sprintf "\n\nTotal: %s" (formatPrice total)
