Public Class Form1

    Dim isFindMe As Boolean = False
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Button2.Visible = False
        TextBox1.Focus()


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Class1.insertProvince(TextBox1.Text, ComboBox1.Text)


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim provID As Integer = CInt(Me.proID.Text)
        Class1.updateProvince(provID, TextBox1.Text, ComboBox1.Text)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        If String.IsNullOrWhiteSpace(TextBox1.Text) AndAlso
   String.IsNullOrWhiteSpace(ComboBox1.Text) Then

            ' Clear the DataGridView

            Form2.provinceDGV.DataSource = Nothing
            MsgBox("nothing ka sakin")

        Else
            ' Load filtered data
            Form2.provinceDGV.DataSource = Class1.GetProvinces(TextBox1.Text,
                                                         ComboBox1.Text)
            Form2.ShowDialog()

        End If

    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        ' Clear all input fields
        TextBox1.Clear()
        ComboBox1.SelectedIndex = -1

        TextBox1.BackColor = Color.Yellow
        ComboBox1.BackColor = Color.Yellow

        TextBox1.ForeColor = Color.Black
        ComboBox1.ForeColor = Color.Black

        TextBox1.Focus()


        ToggleFindMe()
    End Sub

    Private Sub ToggleFindMe()

        Panel1.Visible = True
        Panel2.Visible = False

    End Sub

    Private Sub cancelBtn_Click(sender As Object, e As EventArgs) Handles cancelBtn.Click

        Panel1.Visible = False
        Panel2.Visible = True
        Button2.Visible = False


        TextBox1.Clear()
        ComboBox1.SelectedIndex = -1


        TextBox1.BackColor = Color.White
        ComboBox1.BackColor = Color.White

        TextBox1.ForeColor = Color.Black
        ComboBox1.ForeColor = Color.Black

        TextBox1.Focus()
    End Sub
End Class
