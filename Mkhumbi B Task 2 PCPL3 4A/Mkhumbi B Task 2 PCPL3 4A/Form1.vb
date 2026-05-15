Imports System.Runtime.Intrinsics
Imports System.Configuration
Imports System.Numerics
Imports System.IO
Imports System.ComponentModel.DataAnnotations
Public Class Form1
    Dim filePath As String = "C:\School Work\PCP L3\Mkhumbi B Task 2 PCPL3 4A\Customer Information.txt"
    Dim clients(14) As Client
    Dim currentClientIndex As Integer = 0

    Structure Client
        Dim Surname As String
        Dim Name As String
        Dim Contact As String
        Dim Email As String
    End Structure

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Dim intAnswer As Integer
        intAnswer = MessageBox.Show("are you sure?", "Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If DialogResult.Yes = intAnswer Then
            txtEmail.Clear()
            txtName.Clear()
            txtSurname.Clear()
            mskContact.Clear()
            lstDisplay.Items.Clear()
            txtName.Focus()
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim intAnswer As Integer
        intAnswer = MessageBox.Show("Do you want to exit?", "Exit", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
        If DialogResult.OK = intAnswer Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If currentClientIndex < clients.Length Then
            Dim client As New Client
            client.Surname = txtSurname.Text
            client.Name = txtName.Text
            client.Contact = mskContact.Text
            client.Email = txtEmail.Text
            clients(currentClientIndex) = client
            currentClientIndex += 1
            Dim clientInfo As String = $"{client.Surname}, {client.Name}, {client.Contact}, {client.Email}"
            If IO.File.Exists(filePath) = True Then
                IO.File.AppendAllLines(filePath, {clientInfo})
                MessageBox.Show("Saved Successfully")
            Else
                IO.File.WriteAllLines(filePath, {clientInfo})
            End If
        Else
            MessageBox.Show("Customer List is full")
        End If
    End Sub

    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click
        lstDisplay.Items.Clear()

        Try
            Using sr As New StreamReader(filePath)
                While Not sr.EndOfStream
                    Dim line As String = sr.ReadLine()
                    lstDisplay.Items.Add(line)
                End While
            End Using
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnSort_Click(sender As Object, e As EventArgs) Handles btnSort.Click
        Dim lines As New List(Of String)
        Dim intAnswer As Integer
        intAnswer = MessageBox.Show("Do you want to sort these personal details?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        If DialogResult.Yes = intAnswer Then

        End If
        Using sr As New StreamReader(filePath)
            While Not sr.EndOfStream
                lines.Add(sr.ReadLine())
            End While
        End Using

        For i As Integer = 0 To lines.Count - 2
            For j As Integer = 0 To lines.Count - 2 - i
                If String.Compare(lines(j), lines(j + 1), StringComparison.OrdinalIgnoreCase) > 0 Then
                    Dim temp As String = lines(j)
                    lines(j) = lines(j + 1)
                    lines(j + 1) = temp
                End If
            Next
        Next
        lstDisplay.Items.Clear()
        lstDisplay.Items.AddRange(lines.ToArray())
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchName As String = InputBox("Enter the name to search for: ", "Search for client")
        Dim found As Boolean = False
        lstDisplay.Items.Clear()

        If IO.File.Exists(filePath) Then
            Dim lines() As String = IO.File.ReadAllLines(filePath)
            For Each line As String In lines
                Dim parts() As String = line.Split(", ")
                If parts.Length = 4 AndAlso parts(0).ToLower() = searchName.ToLower() Then
                    lstDisplay.Items.Add($"{parts(0)}, {parts(1)}, {parts(2)}, {parts(3)}")
                    found = True
                End If
            Next
        Else
            MessageBox.Show("Client file not found")
        End If
        If Not found Then
            MessageBox.Show("Client is not found")
        End If
    End Sub
End Class
