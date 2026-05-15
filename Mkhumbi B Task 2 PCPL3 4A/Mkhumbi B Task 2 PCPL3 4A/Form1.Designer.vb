<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtName = New TextBox()
        txtSurname = New TextBox()
        txtEmail = New TextBox()
        mskContact = New MaskedTextBox()
        lstDisplay = New ListBox()
        GroupBox1 = New GroupBox()
        btnSave = New Button()
        btnClear = New Button()
        btnExit = New Button()
        btnDisplay = New Button()
        btnSearch = New Button()
        btnSort = New Button()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(6, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(45, 15)
        Label1.TabIndex = 0
        Label1.Text = "Name :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 79)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 15)
        Label2.TabIndex = 1
        Label2.Text = "Surname :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(276, 42)
        Label3.Name = "Label3"
        Label3.Size = New Size(55, 15)
        Label3.TabIndex = 2
        Label3.Text = "Contact :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(276, 79)
        Label4.Name = "Label4"
        Label4.Size = New Size(42, 15)
        Label4.TabIndex = 3
        Label4.Text = "Email :"
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(87, 34)
        txtName.Name = "txtName"
        txtName.Size = New Size(100, 23)
        txtName.TabIndex = 4
        ' 
        ' txtSurname
        ' 
        txtSurname.Location = New Point(87, 71)
        txtSurname.Name = "txtSurname"
        txtSurname.Size = New Size(100, 23)
        txtSurname.TabIndex = 5
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(367, 71)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(100, 23)
        txtEmail.TabIndex = 6
        ' 
        ' mskContact
        ' 
        mskContact.Location = New Point(367, 34)
        mskContact.Mask = "(999) 000-0000"
        mskContact.Name = "mskContact"
        mskContact.Size = New Size(100, 23)
        mskContact.TabIndex = 7
        ' 
        ' lstDisplay
        ' 
        lstDisplay.FormattingEnabled = True
        lstDisplay.ItemHeight = 15
        lstDisplay.Location = New Point(18, 195)
        lstDisplay.Name = "lstDisplay"
        lstDisplay.Size = New Size(645, 199)
        lstDisplay.TabIndex = 8
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtName)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(txtSurname)
        GroupBox1.Controls.Add(txtEmail)
        GroupBox1.Controls.Add(mskContact)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Location = New Point(12, 43)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(651, 111)
        GroupBox1.TabIndex = 9
        GroupBox1.TabStop = False
        GroupBox1.Text = "Personal Information :"
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(18, 160)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(75, 29)
        btnSave.TabIndex = 10
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(288, 409)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 29)
        btnClear.TabIndex = 11
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(588, 409)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(75, 29)
        btnExit.TabIndex = 12
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnDisplay
        ' 
        btnDisplay.Location = New Point(288, 160)
        btnDisplay.Name = "btnDisplay"
        btnDisplay.Size = New Size(75, 29)
        btnDisplay.TabIndex = 16
        btnDisplay.Text = "Dispaly"
        btnDisplay.UseVisualStyleBackColor = True
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(18, 409)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(75, 29)
        btnSearch.TabIndex = 17
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' btnSort
        ' 
        btnSort.Location = New Point(588, 160)
        btnSort.Name = "btnSort"
        btnSort.Size = New Size(75, 29)
        btnSort.TabIndex = 18
        btnSort.Text = "Sort"
        btnSort.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnSort)
        Controls.Add(btnSearch)
        Controls.Add(btnDisplay)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnSave)
        Controls.Add(GroupBox1)
        Controls.Add(lstDisplay)
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtSurname As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents mskContact As MaskedTextBox
    Friend WithEvents lstDisplay As ListBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnDisplay As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnSort As Button

End Class
