Public Class Class1
    Public Shared Sub insertProvince(ByVal province As String, proStatus As String)

        ' Validate province name
        If String.IsNullOrWhiteSpace(province) Then
            MessageBox.Show("Please Input Province Name",
                       "Error",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Error)
            Return
        End If

        ' Trim the province name for consistency
        Dim trimmedProvince As String = province.Trim()

        ' Check for duplicates (case-insensitive)
        Dim existingProvince = (From p In db.MD_provinces
                                Where p.ProName.ToLower() = trimmedProvince.ToLower()
                                Select p).FirstOrDefault()

        If existingProvince IsNot Nothing Then
            MessageBox.Show($"Province '{trimmedProvince}' already exists!" & vbCrLf &
                       "Please enter a different province name.",
                       "Duplicate Entry",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Warning)
            Return
        End If

        ' Check if proStatus is empty
        If String.IsNullOrWhiteSpace(proStatus) Then
            MessageBox.Show("Please select a status",
                       "Error",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Error)
            Return
        End If

        ' Create and insert new province
        Dim newprovince As New MD_province With {
        .ProName = trimmedProvince,
        .ProStatus = proStatus,
        .DateAdded = Date.Today
    }

        Try
            db.MD_provinces.InsertOnSubmit(newprovince)
            db.SubmitChanges()

            MessageBox.Show($"Province '{trimmedProvince}' successfully added!",
                       "Saved",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Information)

            ' Clear the form fields
            Form1.TextBox1.Clear() ' Province ID (if applicable)
            Form1.ComboBox1.SelectedIndex = -1 ' Clear status

            ' Set yellow highlight on empty fields
            Form1.ComboBox1.BackColor = Color.Yellow
            Form1.ComboBox1.ForeColor = Color.Black

            Form1.TextBox1.Focus()

        Catch ex As Exception
            MessageBox.Show("Error saving province: " & ex.Message,
                       "Database Error",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Error)
        End Try
    End Sub

    Public Shared Sub updateProvince(ByVal proID As Integer, ByVal province As String, ByVal proStatus As String)

        Dim updateProvince = (From p In db.MD_provinces
                              Where p.ProvinceID = proID
                              Select p).FirstOrDefault()

        If updateProvince IsNot Nothing Then
            updateProvince.ProName = province
            updateProvince.ProStatus = proStatus
            updateProvince.DateUpdated = Date.Today
            db.SubmitChanges()

            MessageBox.Show("Province successfully Updated!",
                            "Saved",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
        Else
            MessageBox.Show("Province ID not found!",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End If

    End Sub

    Public Shared Function GetProvinces(ByVal provinceName As String, proStatus As String) As Object

        Dim queryProvince = (From p In db.MD_provinces
                             Where p.ProName.Contains(provinceName) AndAlso p.ProStatus.Contains(proStatus)
                             Order By p.ProvinceID
                             Select p).ToList()



        Return queryProvince
    End Function

End Class
