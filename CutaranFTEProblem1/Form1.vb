Public Class Form1


    Private artworks As New List(Of Artwork)


    Private Sub btnAddArtwork_Click(sender As Object, e As EventArgs) Handles btnAddArtwork.Click
        Try
            ' 1️⃣ Get values from UI inputs
            Dim title As String = txtTitle.Text.Trim()
            Dim artist As String = txtArtist.Text.Trim()
            Dim price As Decimal = numPrice.Value
            Dim category As String = ""

            If ComboBox1.SelectedIndex <> -1 Then
                category = ComboBox1.SelectedItem.ToString()
            End If


            If title = "" Or artist = "" Or category = "" Then
                MessageBox.Show("Please fill in all fields before adding an artwork.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            Dim art As New Artwork(title, artist, price, category)
            artworks.Add(art)


            Button2.DataSource = Nothing
            Button2.DataSource = artworks


            txtTitle.Clear()
            txtArtist.Clear()
            numPrice.Value = 0
            ComboBox1.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class


Public Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Price As Decimal
        Public Property Category As String

        Public Sub New(t As String, a As String, p As Decimal, c As String)
            Title = t
            Artist = a
            Price = p
            Category = c
        End Sub
    End Class



