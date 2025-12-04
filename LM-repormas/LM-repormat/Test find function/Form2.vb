Public Class Form2


    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub getProvince1()
        If String.IsNullOrWhiteSpace(Form1.TextBox1.Text) AndAlso
   String.IsNullOrWhiteSpace(Form1.ComboBox1.Text) Then

            ' Clear the DataGridView

            provinceDGV.DataSource = Nothing
            MsgBox("nothing ka sakin")

        Else
            ' Load filtered data
            provinceDGV.DataSource = Class1.GetProvinces(Form1.TextBox1.Text,
                                                         Form1.ComboBox1.Text)
        End If


    End Sub

    Public Sub InsertSelectedItemNew(rowIndex As Integer)
        If rowIndex >= 0 Then

            Dim selectedrow As DataGridViewRow = provinceDGV.Rows(rowIndex)

            Form1.proID.Text = CStr(selectedrow.Cells(0).Value)
            Form1.TextBox1.Text = CStr(selectedrow.Cells(1).Value)
            Form1.ComboBox1.Text = CStr(selectedrow.Cells(2).Value)
            Me.Close()

        End If
    End Sub

    Private Sub provinceDGV_DoubleClick(sender As Object, e As EventArgs) Handles provinceDGV.DoubleClick
        If provinceDGV.CurrentRow IsNot Nothing Then
            Dim row As DataGridViewRow = provinceDGV.CurrentRow
            InsertSelectedItemNew(row.Index)
        End If
    End Sub

    Private Sub choose_Click(sender As Object, e As EventArgs) Handles choose.Click
        If provinceDGV.CurrentRow IsNot Nothing Then
            Dim row As DataGridViewRow = provinceDGV.CurrentRow
            InsertSelectedItemNew(row.Index)
        End If
    End Sub


End Class