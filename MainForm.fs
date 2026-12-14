namespace StoreSimulator

open System
open System.Drawing
open System.Windows.Forms

/// All Windows Forms code. Business logic is delegated to the Store module.
module MainForm =

    let create () : Form =

        // The cart itself is immutable. This reference cell only remembers
        // the latest immutable cart value.
        let cartState = ref ([]: Cart)

        // ---------- Controls ----------
        let form =
            new Form(
                Text = "Simple Store Simulator",
                ClientSize = Size(750, 530),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false)

        let catalogLabel =
            new Label(Text = "Product Catalog:", Location = Point(15, 10), AutoSize = true)

        let productList =
            new ListView(
                Location = Point(15, 32),
                Size = Size(720, 170),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                HideSelection = false)
        productList.Columns.Add("Name", 140) |> ignore
        productList.Columns.Add("Price", 90) |> ignore
        productList.Columns.Add("Description", 470) |> ignore

        let chooseLabel =
            new Label(Text = "Choose a product:", Location = Point(15, 220), AutoSize = true)

        let productCombo =
            new ComboBox(
                Location = Point(135, 216),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList)

        let addButton =
            new Button(Text = "Add to Cart", Location = Point(335, 214), Size = Size(120, 28))

        let cartLabel =
            new Label(Text = "Your Cart:", Location = Point(15, 262), AutoSize = true)

        let cartBox =
            new ListBox(Location = Point(15, 284), Size = Size(440, 190))

        let removeButton =
            new Button(Text = "Remove Selected", Location = Point(480, 284), Size = Size(150, 32))

        let viewButton =
            new Button(Text = "View Cart", Location = Point(480, 326), Size = Size(150, 32))

        let checkoutButton =
            new Button(Text = "Checkout", Location = Point(480, 368), Size = Size(150, 32))

        let totalLabel =
            new Label(
                Text = "Total: $0.00",
                Location = Point(480, 420),
                AutoSize = true,
                Font = new Font("Segoe UI", 12.0f, FontStyle.Bold))

        let statusLabel =
            new Label(Location = Point(15, 490), Size = Size(720, 28), AutoSize = false)

        // ---------- Helper functions ----------

        /// Shows a message at the bottom of the window.
        let showStatus (msg: string) : unit =
            statusLabel.Text <- msg

        /// Redraws the cart ListBox and the total from the current cart value.
        let refreshCart () : unit =
            let cart = cartState.Value
            cartBox.BeginUpdate()
            cartBox.Items.Clear()
            cart |> List.iter (fun name -> cartBox.Items.Add(name) |> ignore)
            cartBox.EndUpdate()
            totalLabel.Text <- sprintf "Total: %s" (Store.formatPrice (Store.cartTotal cart))

        /// Applies a cart operation (a function passed as an argument) to the
        /// current cart and reacts to its Result using pattern matching.
        let applyCartOp
            (op: Cart -> Result<Cart, CartError>)
            (successMsg: string)
            : unit =
            match op cartState.Value with
            | Ok newCart ->
                cartState.Value <- newCart
                refreshCart ()
                showStatus successMsg
            | Error err ->
                showStatus (Store.describeError err)

        // ---------- Fill the catalog (sorted by name) ----------
        Store.catalog
        |> Map.toList
        |> List.map snd
        |> List.sortBy (fun (p: Product) -> p.Name)
        |> List.iter (fun p ->
            let item =
                ListViewItem([| p.Name; Store.formatPrice p.Price; p.Description |])
            productList.Items.Add(item) |> ignore
            productCombo.Items.Add(p.Name) |> ignore)

        // ---------- Event handlers ----------

        // Selecting a row in the catalog selects the same product in the ComboBox.
        productList.SelectedIndexChanged.Add(fun _ ->
            match productList.SelectedItems |> Seq.cast<ListViewItem> |> Seq.tryHead with
            | Some item -> productCombo.SelectedItem <- box item.Text
            | None -> ())

        addButton.Click.Add(fun _ ->
            match productCombo.SelectedItem with
            | :? string as name ->
                applyCartOp (Store.addToCart name) (sprintf "Added %s to your cart." name)
            | _ ->
                showStatus "Please choose a product first.")

        removeButton.Click.Add(fun _ ->
            match cartBox.SelectedItem with
            | :? string as name ->
                applyCartOp (Store.removeFromCart name) (sprintf "Removed %s from your cart." name)
            | _ ->
                showStatus "Please select an item in your cart first.")

        viewButton.Click.Add(fun _ ->
            MessageBox.Show(Store.receipt cartState.Value, "Your Cart") |> ignore)

        checkoutButton.Click.Add(fun _ ->
            match cartState.Value with
            | [] ->
                showStatus "Your cart is empty. Add something first."
            | cart ->
                MessageBox.Show(
                    Store.receipt cart,
                    "Checkout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
                |> ignore
                cartState.Value <- []
                refreshCart ()
                showStatus "Thank you for shopping!")

        // ---------- Assemble the form ----------
        form.Controls.AddRange(
            [| catalogLabel :> Control
               productList :> Control
               chooseLabel :> Control
               productCombo :> Control
               addButton :> Control
               cartLabel :> Control
               cartBox :> Control
               removeButton :> Control
               viewButton :> Control
               checkoutButton :> Control
               totalLabel :> Control
               statusLabel :> Control |])

        refreshCart ()
        showStatus "Welcome! Browse the catalog and add items to your cart."
        form
