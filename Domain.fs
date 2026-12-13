namespace StoreSimulator

/// A product sold in the store. Records are immutable by default in F#.
type Product =
    { Name: string
      Price: decimal
      Description: string }

