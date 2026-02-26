Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Text
Imports System.Drawing.Printing
Imports System.Windows           ' For MessageBox
Imports System.Windows.Controls   ' For PrintDialog

Imports System.Windows.Media      ' For DrawingVisual, FormattedText, etc.
Imports System.Windows.Media.Imaging


' Cart item class
   

 Public Class CartItem
        Implements INotifyPropertyChanged

        Private _productID As Integer
        Private _productName As String
        Private _quantity As Integer
        Private _unitPrice As Decimal
        Private _stock As Integer

        Public Property ProductID As Integer
            Get
                Return _productID
            End Get
            Set(value As Integer)
                _productID = value
            End Set
        End Property

        Public Property ProductName As String
            Get
                Return _productName
            End Get
            Set(value As String)
                _productName = value
            End Set
        End Property

        Public Property Quantity As Integer
            Get
                Return _quantity
            End Get
            Set(value As Integer)
                If _quantity <> value Then
                    _quantity = value
                    OnPropertyChanged("Quantity")
                    OnPropertyChanged("LineTotal")
                End If
            End Set
        End Property

        Public Property UnitPrice As Decimal
            Get
                Return _unitPrice
            End Get
            Set(value As Decimal)
                If _unitPrice <> value Then
                    _unitPrice = value
                    OnPropertyChanged("UnitPrice")
                    OnPropertyChanged("LineTotal")
                End If
            End Set
        End Property

        Public Property Stock As Integer
            Get
                Return _stock
            End Get
            Set(value As Integer)
                _stock = value
            End Set
        End Property

        Public ReadOnly Property LineTotal As Decimal
            Get
                Return Quantity * UnitPrice
            End Get
        End Property

        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

        Protected Sub OnPropertyChanged(propertyName As String)
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
        End Sub
    End Class

Class MainWindow
    
     Private cartItems As New ObservableCollection(Of CartItem)

    Private db As New DatabaseHelper()
    Private currentUserID As Integer = 1   ' Placeholder; will be set after login

    ' Discount fields
    Private discountType As String = "Percent"   ' "Percent" or "Fixed"
    Private discountValue As Decimal = 0

    ' Flag to indicate the window is fully loaded
    Private isLoaded As Boolean = False
Public Sub New()
    Try
        InitializeComponent()
    Catch ex As Exception
        MessageBox.Show("Constructor error: " & ex.ToString())
        Console.WriteLine("Constructor error: " & ex.ToString())
        Application.Current.Shutdown()
    End Try
End Sub

   Private Sub Window_Loaded(sender As Object, e As RoutedEventArgs)
    isLoaded = True
    Try
        LoadCategories()
        LoadProducts()
        LoadCustomers()
        dgCart.ItemsSource = cartItems
    Catch ex As Exception
        MessageBox.Show("Error during initialization: " & ex.Message & vbCrLf & ex.StackTrace, "Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error)
        Console.WriteLine("ERROR: " & ex.ToString())
        Application.Current.Shutdown()
    End Try
End Sub

    Private Sub LoadCategories()
        Dim dt As DataTable = db.GetDataTable("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName")
        cmbCategory.ItemsSource = dt.DefaultView
        cmbCategory.DisplayMemberPath = "CategoryName"
        cmbCategory.SelectedValuePath = "CategoryID"
        ' Optionally add "All Categories" item
        Dim allRow = dt.NewRow()
        allRow("CategoryID") = 0
        allRow("CategoryName") = "All Categories"
        dt.Rows.InsertAt(allRow, 0)
        cmbCategory.SelectedIndex = 0
    End Sub

    Private Sub LoadProducts(Optional categoryID As Integer = 0)
        Dim query As String
        If categoryID = 0 Then
            query = "SELECT ProductID, ProductCode, ProductName, UnitPrice, StockQuantity FROM Products WHERE IsActive = 1"
        Else
            query = $"SELECT ProductID, ProductCode, ProductName, UnitPrice, StockQuantity FROM Products WHERE CategoryID = {categoryID} AND IsActive = 1"
        End If
        Dim dt As DataTable = db.GetDataTable(query)
        dgProducts.ItemsSource = dt.DefaultView
    End Sub

    Private Sub LoadCustomers()
        Dim dt As DataTable = db.GetDataTable("SELECT CustomerID, FullName FROM Customers ORDER BY FullName")
        Dim view = dt.DefaultView
        ' Insert "Walk-in Customer" as default
        Dim walkInRow = dt.NewRow()
        walkInRow("CustomerID") = 0
        walkInRow("FullName") = "Walk-in Customer"
        dt.Rows.InsertAt(walkInRow, 0)
        cmbCustomer.ItemsSource = view
        cmbCustomer.SelectedIndex = 0
    End Sub

    Private Sub cmbCategory_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
        If cmbCategory.SelectedValue IsNot Nothing Then
            Dim catID As Integer = CInt(cmbCategory.SelectedValue)
            LoadProducts(catID)
        End If
    End Sub

    Private Sub dgProducts_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)
        ' Add selected product to cart
        If dgProducts.SelectedItem IsNot Nothing Then
            Dim row = CType(dgProducts.SelectedItem, DataRowView)
            Dim prodID = CInt(row("ProductID"))
            Dim prodName = row("ProductName").ToString()
            Dim price = CDec(row("UnitPrice"))
            Dim stock = CInt(row("StockQuantity"))

            ' Check if product already in cart
            Dim existing = cartItems.FirstOrDefault(Function(c) c.ProductID = prodID)
            If existing IsNot Nothing Then
                If existing.Quantity + 1 <= stock Then
                    existing.Quantity += 1
                Else
                    MessageBox.Show("Not enough stock!")
                End If
            Else
                If stock > 0 Then
                    cartItems.Add(New CartItem With {
                        .ProductID = prodID,
                        .ProductName = prodName,
                        .Quantity = 1,
                        .UnitPrice = price,
                        .Stock = stock
                    })
                Else
                    MessageBox.Show("Out of stock!")
                End If
            End If
            UpdateTotals()
        End If
    End Sub

    ' Quantity adjustment handlers
    Private Sub IncrementQuantity_Click(sender As Object, e As RoutedEventArgs)
        Dim btn = CType(sender, Button)
        Dim item = CType(btn.Tag, CartItem)
        If item.Quantity + 1 <= item.Stock Then
            item.Quantity += 1
            UpdateTotals()
        Else
            MessageBox.Show("Not enough stock!")
        End If
    End Sub

    Private Sub DecrementQuantity_Click(sender As Object, e As RoutedEventArgs)
        Dim btn = CType(sender, Button)
        Dim item = CType(btn.Tag, CartItem)
        If item.Quantity > 1 Then
            item.Quantity -= 1
            UpdateTotals()
        End If
    End Sub

    Private Sub RemoveItem_Click(sender As Object, e As RoutedEventArgs)
        Dim btn = CType(sender, Button)
        Dim item = CType(btn.Tag, CartItem)
        cartItems.Remove(item)
        UpdateTotals()
    End Sub
Private Sub DiscountTypeChanged(sender As Object, e As RoutedEventArgs)
    If Not isLoaded Then Return
    If rbDiscountPercent.IsChecked Then
        discountType = "Percent"
    Else
        discountType = "Fixed"
    End If
    UpdateTotals()
End Sub

Private Sub DiscountValueChanged(sender As Object, e As TextChangedEventArgs)
    If Not isLoaded Then Return
    If Decimal.TryParse(txtDiscountValue.Text, discountValue) Then
        If discountValue < 0 Then discountValue = 0
    Else
        discountValue = 0
    End If
    UpdateTotals()
End Sub


    Private Sub UpdateTotals()
        If lblSubtotal Is Nothing Then Return
        Dim subtotal = cartItems.Sum(Function(c) c.LineTotal)
        Dim discountAmount As Decimal = 0

        If discountType = "Percent" Then
            discountAmount = subtotal * (discountValue / 100)
        Else ' Fixed
            discountAmount = discountValue
        End If

        ' Ensure discount does not exceed subtotal
        If discountAmount > subtotal Then discountAmount = subtotal

        Dim taxableAmount = subtotal - discountAmount
        Dim tax = taxableAmount * 0.1D   ' 10% tax
        Dim total = taxableAmount + tax

        lblDiscountAmount.Text = $"Discount: -{discountAmount:C}"
        lblSubtotal.Text = subtotal.ToString("C")
        lblTax.Text = tax.ToString("C")
        lblTotal.Text = total.ToString("C")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As RoutedEventArgs)
        cartItems.Clear()
        UpdateTotals()
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As RoutedEventArgs)
        If cartItems.Count = 0 Then
            MessageBox.Show("Cart is empty!")
            Return
        End If

        ' Determine customer ID
        Dim customerID As Integer
        If chkWalkIn.IsChecked = True Then
            customerID = 0   ' or NULL; we can handle in DB with NULL
        Else
            customerID = CInt(cmbCustomer.SelectedValue)
        End If

        ' Generate order number (e.g., datetime based)
        Dim orderNumber = "ORD" & DateTime.Now.ToString("yyyyMMddHHmmss")

        ' Calculate totals (using discount)
        Dim subtotal = cartItems.Sum(Function(c) c.LineTotal)
        Dim discountAmount As Decimal = 0
        If discountType = "Percent" Then
            discountAmount = subtotal * (discountValue / 100)
        Else
            discountAmount = discountValue
        End If
        If discountAmount > subtotal Then discountAmount = subtotal
        Dim taxableAmount = subtotal - discountAmount
        Dim tax = taxableAmount * 0.1D
        Dim total = taxableAmount + tax

        ' Insert order and details (use transaction)
        Using conn As New SqlConnection(db.DatabaseConnectionString)
            conn.Open()
            Using tran = conn.BeginTransaction()
                Try
                    ' Insert Order
                    Dim orderCmd As New SqlCommand("INSERT INTO Orders (OrderNumber, OrderDate, CustomerID, UserID, SubTotal, Tax, Discount, TotalAmount, PaymentStatus) OUTPUT INSERTED.OrderID VALUES (@OrderNumber, GETDATE(), @CustomerID, @UserID, @SubTotal, @Tax, @Discount, @Total, 'Paid')", conn, tran)
                    orderCmd.Parameters.AddWithValue("@OrderNumber", orderNumber)
                    orderCmd.Parameters.AddWithValue("@CustomerID", If(customerID = 0, DBNull.Value, customerID))
                    orderCmd.Parameters.AddWithValue("@UserID", currentUserID)
                    orderCmd.Parameters.AddWithValue("@SubTotal", subtotal)
                    orderCmd.Parameters.AddWithValue("@Tax", tax)
                    orderCmd.Parameters.AddWithValue("@Discount", discountAmount)
                    orderCmd.Parameters.AddWithValue("@Total", total)
                    Dim orderID = CInt(orderCmd.ExecuteScalar())

                    ' Insert order details and update stock
                    For Each item In cartItems
                        Dim detailCmd As New SqlCommand("INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice, LineTotal) VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice, @LineTotal)", conn, tran)
                        detailCmd.Parameters.AddWithValue("@OrderID", orderID)
                        detailCmd.Parameters.AddWithValue("@ProductID", item.ProductID)
                        detailCmd.Parameters.AddWithValue("@Quantity", item.Quantity)
                        detailCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice)
                        detailCmd.Parameters.AddWithValue("@LineTotal", item.LineTotal)
                        detailCmd.ExecuteNonQuery()

                        ' Update stock
                        Dim stockCmd As New SqlCommand("UPDATE Products SET StockQuantity = StockQuantity - @Quantity WHERE ProductID = @ProductID", conn, tran)
                        stockCmd.Parameters.AddWithValue("@Quantity", item.Quantity)
                        stockCmd.Parameters.AddWithValue("@ProductID", item.ProductID)
                        stockCmd.ExecuteNonQuery()
                    Next

                    tran.Commit()
                    MessageBox.Show($"Order completed! Order #: {orderNumber}")

                    ' Ask to print receipt
                    If MessageBox.Show("Print receipt?", "Receipt", MessageBoxButton.YesNo) = MessageBoxResult.Yes Then
                        ReceiptPrinter.PrintReceipt(orderNumber, DateTime.Now, cartItems, subtotal, discountAmount, tax, total)
                    End If

                    cartItems.Clear()
                    UpdateTotals()
                    LoadProducts()   ' refresh stock display
                Catch ex As Exception
                    tran.Rollback()
                    MessageBox.Show("Error during checkout: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub chkWalkIn_Checked(sender As Object, e As RoutedEventArgs)
        cmbCustomer.IsEnabled = Not chkWalkIn.IsChecked
        If chkWalkIn.IsChecked Then
            cmbCustomer.SelectedIndex = 0
        End If
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As RoutedEventArgs)
        ' Return to login window (you'll need to implement Login window)
        MessageBox.Show("Logout clicked – implement navigation to login.")
    End Sub
End Class

Public Class ReceiptPrinter
    Public Shared Sub PrintReceipt(orderNumber As String, orderDate As DateTime,
                                   items As IEnumerable(Of CartItem),
                                   subtotal As Decimal, discount As Decimal, tax As Decimal, total As Decimal)
        Dim printDialog As New PrintDialog()
        If printDialog.ShowDialog() = True Then
            ' Build receipt text
            Dim receipt As New StringBuilder()
            receipt.AppendLine("      COMPANY POS")
            receipt.AppendLine("   " & orderDate.ToString("yyyy-MM-dd HH:mm"))
            receipt.AppendLine("--------------------------------")
            receipt.AppendLine($"Order #: {orderNumber}")
            receipt.AppendLine("--------------------------------")
            For Each item In items
                receipt.AppendLine($"{item.ProductName}")
                receipt.AppendLine($"  {item.Quantity} x {item.UnitPrice:C} = {item.LineTotal:C}")
            Next
            receipt.AppendLine("--------------------------------")
            receipt.AppendLine($"Subtotal: {subtotal:C}")
            If discount > 0 Then
                receipt.AppendLine($"Discount: -{discount:C}")
            End If
            receipt.AppendLine($"Tax (10%): {tax:C}")
            receipt.AppendLine($"Total: {total:C}")
            receipt.AppendLine("--------------------------------")
            receipt.AppendLine("  Thank you for your purchase!")

            ' Create a visual to draw the receipt
            Dim visual As New DrawingVisual()
            Using dc As DrawingContext = visual.RenderOpen()
                Dim typeface As New Typeface("Consolas")
                Dim fontSize As Double = 10
                Dim lineHeight As Double = fontSize * 1.2
                Dim leftMargin As Double = 50
                Dim topMargin As Double = 50
                Dim yPos As Double = topMargin

                For Each line As String In receipt.ToString().Split({Environment.NewLine}, StringSplitOptions.None)
                    Dim formattedText As New FormattedText(line,
                        Globalization.CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        typeface,
                        fontSize,
                        Brushes.Black,
                        VisualTreeHelper.GetDpi(visual).PixelsPerDip)
                    dc.DrawText(formattedText, New Point(leftMargin, yPos))
                    yPos += lineHeight
                Next
            End Using

            ' Print the visual
            printDialog.PrintVisual(visual, "POS Receipt")
        End If
    End Sub
End Class